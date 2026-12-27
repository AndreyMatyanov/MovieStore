namespace MovieStore.Models.Trailer
{
    public class Card
    {
        public string Text { get; set; } = "";
        public CardContentKind CardContect { get; set; } = CardContentKind.Tagline;
        public double Start { get; set; } = 0;
        public double Duration { get; set; } = 0;
        public Animations Animation { get; set; } = Animations.Zoom;
        public Positions Position { get; set; } = Positions.Center;
    }
}
