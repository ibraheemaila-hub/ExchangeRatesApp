using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;
using ExchangeRatesApp.Models;

namespace ExchangeRatesApp.Services
{
    public class JsonRateService : IRateProvider
    {
        // أرشيف زمني مرتب حسب التاريخ
        public SortedList<DateTime, DailyRates> Archive { get; private set; }

        public JsonRateService()
        {
            Archive = new SortedList<DateTime, DailyRates>();
        }

        public void LoadJsonFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException("ملف الأسعار غير موجود.", filePath);

            string jsonContent = File.ReadAllText(filePath);

            JObject root;
            try
            {
                root = JObject.Parse(jsonContent);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"تعذر قراءة ملف JSON ({Path.GetFileName(filePath)}): {ex.Message}", ex);
            }

            // 1. التحقق من صحة التاريخ بصيغة yyyy-MM-dd
            string dateString = (string)root["date"];
            if (!DateTime.TryParseExact(
                dateString,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsedDate))
            {
                throw new FormatException("صيغة التاريخ غير صحيحة. الصيغة المطلوبة هي yyyy-MM-dd.");
            }

            // 2. التحقق من أن العملة المرجعية هي USD
            string baseCurrency = (string)root["base"];
            if (!string.Equals(baseCurrency, "USD", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("العملة المرجعية (base) يجب أن تكون USD.");
            }

            // 3. قراءة قاموس الأسعار والتحقق من أن جميع الأسعار موجبة
            JObject ratesToken = root["rates"] as JObject;
            if (ratesToken == null || ratesToken.Count == 0)
                throw new InvalidDataException("حقل rates مفقود أو فارغ في ملف JSON.");

            Dictionary<string, decimal> ratesDictionary = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in ratesToken.Properties())
            {
                string currencyCode = item.Name.Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(currencyCode))
                    throw new InvalidDataException("يوجد رمز عملة فارغ في ملف الأسعار.");

                decimal rateValue;
                if (item.Value == null ||
                    (item.Value.Type != JTokenType.Float && item.Value.Type != JTokenType.Integer))
                {
                    throw new InvalidDataException($"سعر الصرف للعملة {currencyCode} يجب أن يكون رقماً موجباً.");
                }

                try
                {
                    rateValue = item.Value.ToObject<decimal>();
                }
                catch
                {
                    throw new InvalidDataException($"سعر الصرف للعملة {currencyCode} يجب أن يكون رقماً موجباً.");
                }

                if (rateValue <= 0m)
                {
                    throw new InvalidDataException($"سعر الصرف للعملة {currencyCode} يجب أن يكون رقماً موجباً.");
                }

                ratesDictionary[currencyCode] = rateValue;
            }

            // 4. التحقق من وجود USD بسعر يساوي 1 (مع سماحية عشرية بسيطة جداً)
            if (!ratesDictionary.ContainsKey("USD") || Math.Abs(ratesDictionary["USD"] - 1m) > 0.000001m)
            {
                throw new InvalidDataException("يجب توفر عملة USD داخل الأسعار بقيمة 1.");
            }

            DailyRates dailyRates = new DailyRates
            {
                Date = parsedDate.Date,
                BaseCurrency = "USD",
                Rates = ratesDictionary
            };

            // حفظ أو تحديث اليوم داخل SortedList
            Archive[dailyRates.Date] = dailyRates;
        }

        public void LoadJsonFiles(IEnumerable<string> filePaths)
        {
            if (filePaths == null)
                throw new ArgumentNullException(nameof(filePaths));

            foreach (string path in filePaths)
            {
                LoadJsonFile(path);
            }
        }

        // استيراد عدة ملفات مع إرجاع قائمة بالأخطاء دون إيقاف الملفات السليمة
        public List<string> LoadJsonFilesWithReport(IEnumerable<string> filePaths, out int loadedCount)
        {
            if (filePaths == null)
                throw new ArgumentNullException(nameof(filePaths));

            List<string> errors = new List<string>();
            loadedCount = 0;

            foreach (string path in filePaths)
            {
                try
                {
                    LoadJsonFile(path);
                    loadedCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"{Path.GetFileName(path)}: {ex.Message}");
                }
            }

            return errors;
        }

        // تحميل مجلد Data الموجود بجانب ملف التشغيل تلقائياً
        public int LoadDefaultRatesFolder(string folderName = "Data")
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string folderPath = Path.Combine(baseDir, folderName);

            if (!Directory.Exists(folderPath))
                return 0;

            string[] files = Directory.GetFiles(folderPath, "*.json", SearchOption.TopDirectoryOnly);
            Array.Sort(files);

            int loadedCount = 0;
            foreach (string file in files)
            {
                LoadJsonFile(file);
                loadedCount++;
            }

            return loadedCount;
        }

        // تحميل مجلد Data مع تقرير أخطاء في حال وجود ملف غير صالح
        public List<string> LoadDefaultRatesFolderWithReport(out int loadedCount, string folderName = "Data")
        {
            loadedCount = 0;
            List<string> errors = new List<string>();

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string folderPath = Path.Combine(baseDir, folderName);

            if (!Directory.Exists(folderPath))
            {
                errors.Add($"مجلد البيانات ({folderName}) غير موجود.");
                return errors;
            }

            string[] files = Directory.GetFiles(folderPath, "*.json", SearchOption.TopDirectoryOnly);
            Array.Sort(files);

            return LoadJsonFilesWithReport(files, out loadedCount);
        }
    }
}