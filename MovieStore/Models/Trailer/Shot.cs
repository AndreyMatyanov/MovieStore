namespace MovieStore.Models.Trailer
{
    public class Shot
    {
        public string Name { get; set; } = "";
        public double Duration { get; set; } = 0;
        public double StartPosition { get; set; } = 0;
        public double Speed { get; set; } = 1;
        public double Zoom { get; set; } = 1;
        public TransitionType Transition { get; set; }
    }
}
