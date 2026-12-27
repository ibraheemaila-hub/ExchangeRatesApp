using System;
using System.Collections.Generic;
using System.Linq;
using ExchangeRatesApp.Models;

namespace ExchangeRatesApp.Services
{
    public class CurrencyService
    {
        // قائمة المفضلة المؤقتة في الذاكرة فقط (من عملة، إلى عملة)
        private readonly List<(string FromCurrency, string ToCurrency)> _favorites;

        public CurrencyService()
        {
            _favorites = new List<(string FromCurrency, string ToCurrency)>();
        }

        // حساب التحويل حسب المعادلة: Amount * (RateTo / RateFrom)
        public decimal ConvertAmount(decimal amount, decimal rateFrom, decimal rateTo)
        {
            if (amount < 0m)
                throw new ArgumentOutOfRangeException(nameof(amount), "المبلغ يجب أن يكون غير سالب.");

            if (rateFrom <= 0m || rateTo <= 0m)
                throw new ArgumentOutOfRangeException("أسعار الصرف يجب أن تكون موجبة.");

            return amount * (rateTo / rateFrom);
        }

        // حساب سعر صرف وحدة واحدة من العملة المصدر مقابل العملة الهدف
        public decimal GetUnitRate(decimal rateFrom, decimal rateTo)
        {
            return ConvertAmount(1m, rateFrom, rateTo);
        }

        // إضافة زوج عملات للمفضلة بدون تكرار
        public bool AddFavorite(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
                return false;

            string from = fromCurrency.Trim().ToUpperInvariant();
            string to = toCurrency.Trim().ToUpperInvariant();

            bool exists = _favorites.Any(x =>
                string.Equals(x.FromCurrency, from, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.ToCurrency, to, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return false;

            _favorites.Add((from, to));
            return true;
        }

        // إرجاع نسخة من قائمة المفضلة
        public List<(string FromCurrency, string ToCurrency)> GetFavorites()
        {
            return new List<(string FromCurrency, string ToCurrency)>(_favorites);
        }

        // حذف زوج محدد من المفضلة
        public bool RemoveFavorite(string fromCurrency, string toCurrency)
        {
            string from = (fromCurrency ?? string.Empty).Trim().ToUpperInvariant();
            string to = (toCurrency ?? string.Empty).Trim().ToUpperInvariant();

            int removed = _favorites.RemoveAll(x =>
                string.Equals(x.FromCurrency, from, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.ToCurrency, to, StringComparison.OrdinalIgnoreCase));

            return removed > 0;
        }

        // مسح جميع عناصر المفضلة (عند تسجيل الخروج أو إغلاق البرنامج)
        public void ClearFavorites()
        {
            _favorites.Clear();
        }

        // الحصول على أحدث يوم متاح في الأرشيف الزمني
        public DailyRates GetLatestDailyRates(SortedList<DateTime, DailyRates> archive)
        {
            if (archive == null || archive.Count == 0)
                return null;

            DateTime latestDate = archive.Keys[archive.Count - 1];
            return archive[latestDate];
        }
    }
}