using Bogus;
using MovieStore.Models.Trailer;
using static MovieStore.Generators.TrailerConstants;

namespace MovieStore.Generators
{
    public static class ShotGenerator
    {
        public static List<Shot> Create(Randomizer rnd, List<Clip> clips, int shotCount, double trailerDuration)
        {
            List<Shot> shots = new();
            HashSet<Clip> usedClips = new HashSet<Clip>();
            double baseShotDuration = Math.Round(trailerDuration / shotCount, 2);

            double assignedDuration = 0;
            for (int i = 0; i < shotCount; i++)
            {
                double currentShotDuration = 0;
                bool isLast = i == shotCount - 1;

                string currentShotTransition = isLast || rnd.Double() < CutProbability ? CutTransition : rnd.ListItem(Transitions);
                currentShotDuration = isLast ? Math.Round(trailerDuration - assignedDuration, 2) : baseShotDuration;

                double speed = rnd.Double(MinShotSpeed, MaxShotSpeed); 
                double zoom = rnd.Double(MinShotZoom, MaxShotZoom);
                Clip? clip = null;
                do
                {
                    var tempClip = rnd.ListItem(clips);
                    clip = usedClips.Add(tempClip) ? tempClip : null;
                }
                while (clip == null);

                double needDuration = currentShotDuration * speed;
                double startPosition = rnd.Double(0, clip.Duration - needDuration);
                assignedDuration += baseShotDuration;
                shots.Add(new Shot
                {
                    File = clip.File,
                    Duration = currentShotDuration,
                    Speed = speed,
                    StartPosition = startPosition,
                    Zoom = zoom,
                    Transition = currentShotTransition,
                });
            }
            return shots;
        }
    }
}
