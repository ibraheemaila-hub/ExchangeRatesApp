using System;
using System.Collections.Generic;

namespace ExchangeRatesApp.Models
{
    public class DailyRates
    {
        private DateTime _date;
        private string _baseCurrency;
        private Dictionary<string, decimal> _rates;

        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }

        public string BaseCurrency
        {
            get { return _baseCurrency; }
            set { _baseCurrency = value; }
        }

        public Dictionary<string, decimal> Rates
        {
            get { return _rates; }
            set { _rates = value ?? new Dictionary<string, decimal>(); }
        }

        public DailyRates()
        {
            _rates = new Dictionary<string, decimal>();
        }
    }
}