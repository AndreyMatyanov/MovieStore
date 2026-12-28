namespace MovieStore.Models.Trailer
{
    public class Card
    {
        public string Text { get; set; } = "";
        public double Start { get; set; } = 0;
        public double Duration { get; set; } = 0;
        public string Animation { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public double Intensity { get; set; } = 1.0;
    }
}
