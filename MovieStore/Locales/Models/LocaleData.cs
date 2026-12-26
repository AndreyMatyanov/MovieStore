using MovieStore.Models;

namespace MovieStore.Locales.Models
{
    public class LocaleData
    {
        public string FakerLocale { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public YearsRange Year { get; set; } = new();
        public List<string> Genges { get; set; } = new List<string>();
        public TitleData Title { get; set; } = new();
    }
}
