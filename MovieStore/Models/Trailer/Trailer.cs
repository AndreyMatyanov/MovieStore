namespace MovieStore.Models.Trailer
{
    public class Trailer
    {
        public double Duration { get; set; } = 0;
        public List<Shot> Shots { get; set; } = new();
        public List<Card> Cards { get; set; } = new();
        public ColorCorrectionType ColorCorrection { get; set; } = ColorCorrectionType.None;
    }
}
