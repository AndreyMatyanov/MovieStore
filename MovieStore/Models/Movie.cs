using MovieStore.Locales.Models;

namespace MovieStore.Models
{
    public class Movie
    {
        public int Index { get; set; } = 0;
        public string Title { get; set; } = "";
        public List<string> Actors { get; set; } = new();
        public string DirectedBy { get; set; } = "";
        public int Year { get; set; } = 0;
        public string Genre { get; set; } = "";
        public int Likes { get; set; } = 0;
        public List<Review> Reviews { get; set; } = new();
    }
}
