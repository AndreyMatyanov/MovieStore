namespace MovieStore.Models.Trailer
{
    public class Trailer
    {
        public double Duration { get; set; } = 0;
        public List<Shot> shots { get; set; } = new();
        public List<Card> cards { get; set; } = new();
        public ColorCorrectionType ColorCorrection { get; set; } = ColorCorrectionType.None;
    }
}
