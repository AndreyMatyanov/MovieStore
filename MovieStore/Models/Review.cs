using MovieStore.Locales.Models;

namespace MovieStore.Models
{
    public class Review
    {
        public string Text { get; set; } = String.Empty;
        public string Author { get; set; } = String.Empty;
        public string Company { get; set; } = String.Empty;
    }
}
