using System;
using System.Collections.Generic;
using ExchangeRatesApp.Models;

namespace ExchangeRatesApp.Services
{
    public interface IRateProvider
    {
        SortedList<DateTime, DailyRates> Archive { get; }
        void LoadJsonFile(string filePath);
        List<string> LoadDefaultRatesFolderWithReport(out int loadedCount, string folderName = "Data");
    }
}