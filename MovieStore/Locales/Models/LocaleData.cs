namespace MovieStore.Locales.Models
{
    public class LocaleData
    {
        public string Code { get; set; } = "";
        public string FakerLocale { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public YearsRange Years { get; set; } = new();
        public List<string> Genres { get; set; } = new List<string>();
        public TitleData Title { get; set; } = new();
        public Dictionary<string, string[]> Reviews { get; set; } = new();
        public TrailerData Trailer { get; set; } = new();
    }
}
