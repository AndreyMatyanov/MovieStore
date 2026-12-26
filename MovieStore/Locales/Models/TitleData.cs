namespace MovieStore.Locales.Models
{
    public class TitleData
    {
        public string[] Patterns { get; set; } = [];
        public Dictionary<string, string[]> Words { get; set; } = new();
    }
}
