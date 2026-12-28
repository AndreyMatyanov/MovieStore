namespace MovieStore.Generators
{
    public static class TrailerConstants
    {
        public static readonly string[] Transitions = { "fade", "dipToBlack", "flash" };
        public static readonly string[] ColorCorrections = { "warm", "cold", "faded", "punchy", "noir" };
        public static readonly string[] Animations = ["fadeIn", "zoom", "charByChar", "slideUp", "blurIn"];
        public static readonly string[] Positions = ["top", "center", "bottom"];
        public static readonly string[] CardVariants = { "starring", "directedBy", "fromTheMakersOf" };
        public const string CutTransition = "cut";
        public const double CutProbability = 0.55;
        public const int MinShotCount = 2;
        public const int MaxShotCount = 3;
        public const double MinTrailerDuration = 5;
        public const double MaxTrailerDuration = 10;
        public const double MinShotSpeed = 0.8;
        public const double MaxShotSpeed = 1.2;
        public const double MinShotZoom = 1.0;
        public const double MaxShotZoom = 1.15;

        public const double SloganStart = 0.0;
        public const double SloganDuration = 1.3;
        public const double MinCardDuration = 1.0;
        public const double MaxCardDuration = 1.2;
        public const double MinIntensity = 0.5;
        public const double MaxIntensity = 1.5;
        public const int MaxActorsInCard = 3;
    }
}
