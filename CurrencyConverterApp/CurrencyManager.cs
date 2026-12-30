using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace CurrencyConverterApp
{
    public class DailyRateData
    {
        [JsonProperty("date")]
        public string DateString { get; set; }

        [JsonProperty("base")]
        public string Base { get; set; }

        [JsonProperty("rates")]
        public Dictionary<string, decimal> Rates { get; set; }

        public DateTime Date => DateTime.ParseExact(DateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    public struct FavoritePair
    {
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }

        public FavoritePair(string from, string to)
        {
            FromCurrency = from;
            ToCurrency = to;
        }
    }

    public interface ICurrencyConverterService
    {
        decimal Convert(decimal amount, string fromCurrency, string toCurrency, DateTime date);
    }

    public abstract class BaseCurrencyService
    {
        public SortedList<DateTime, DailyRateData> Archive { get; } = new SortedList<DateTime, DailyRateData>();

        public DateTime? GetLatestDate()
        {
            return Archive.Count == 0 ? (DateTime?)null : Archive.Keys[Archive.Count - 1];
        }
    }

    public sealed class CurrencyManager : BaseCurrencyService, ICurrencyConverterService
    {
        public List<FavoritePair> Favorites { get; } = new List<FavoritePair>();

        public CurrencyManager()
        {
            LoadDataFromDirectory();
        }

        public void LoadDataFromDirectory()
        {
            string dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dataPath))
            {
                Directory.CreateDirectory(dataPath);
                return;
            }

            foreach (string file in Directory.GetFiles(dataPath, "*.json"))
            {
                ImportJsonFile(file);
            }
        }

        public bool ImportJsonFile(string filePath)
        {
            try
            {
                string jsonContent = File.ReadAllText(filePath);
                DailyRateData data = JsonConvert.DeserializeObject<DailyRateData>(jsonContent);

                if (data == null || string.IsNullOrWhiteSpace(data.DateString) || data.Rates == null || data.Rates.Count == 0)
                    return false;

                if (!DateTime.TryParseExact(data.DateString, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                    return false;

                if (!data.Rates.TryGetValue("USD", out decimal usdRate) || Math.Abs(usdRate - 1.0m) > 0.0001m)
                    return false;

                if (data.Rates.Values.Any(rate => rate <= 0m))
                    return false;

                Archive[parsedDate] = data;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public decimal Convert(decimal amount, string fromCurrency, string toCurrency, DateTime date)
        {
            if (amount < 0m)
                throw new ArgumentException("المبلغ يجب أن يكون غير سالب.");

            if (!Archive.TryGetValue(date.Date, out DailyRateData dayData))
                throw new InvalidOperationException("بيانات التاريخ المحدد غير متوفرة.");

            if (!dayData.Rates.TryGetValue(fromCurrency, out decimal rateFrom) || !dayData.Rates.TryGetValue(toCurrency, out decimal rateTo))
                throw new InvalidOperationException("إحدى العملات غير متوفرة في هذا التاريخ.");

            return amount * (rateTo / rateFrom);
        }

        public bool AddToFavorites(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency) || fromCurrency == toCurrency)
                return false;

            bool exists = Favorites.Any(f => f.FromCurrency == fromCurrency && f.ToCurrency == toCurrency);
            if (exists)
                return false;

            Favorites.Add(new FavoritePair(fromCurrency, toCurrency));
            return true;
        }

        public void RemoveFromFavorites(int index)
        {
            if (index >= 0 && index < Favorites.Count)
                Favorites.RemoveAt(index);
        }

        public void ClearFavorites()
        {
            Favorites.Clear();
        }
    }
}