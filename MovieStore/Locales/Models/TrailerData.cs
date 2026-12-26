namespace MovieStore.Locales.Models
{
    public class TrailerData
    {
        public string[] TagLines { get; set; } = [];
        public Dictionary<string, string> Labels { get; set; } = new();
    }
}
