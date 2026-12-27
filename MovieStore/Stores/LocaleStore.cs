using MovieStore.Locales.Models;
using System.Text.Json;

namespace MovieStore.Stores
{
    public class LocaleStore
    {
        private const string PathOfLocales = "Locales/Data";
        private readonly Dictionary<string, LocaleData> locales = new(StringComparer.OrdinalIgnoreCase);

        public LocaleStore()
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            string folder = Path.Combine(AppContext.BaseDirectory, PathOfLocales);

            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                string json = File.ReadAllText(file);
                LocaleData? data = JsonSerializer.Deserialize<LocaleData>(json, options);

                if (data != null && data.FakerLocale != "")
                {
                    string code = Path.GetFileNameWithoutExtension(file);
                    data.Code = code;
                    locales[code] = data;
                }
                else
                {
                    throw new InvalidOperationException($"Locale file {file} is invalid");
                }
            }
        }

        public IReadOnlyCollection<string> Codes => locales.Keys;

        public LocaleData Get(string code)
        {
            if (locales.TryGetValue(code, out LocaleData? data))
            {
                return data;
            }

            return locales["en_US"];
        }
    }
}
