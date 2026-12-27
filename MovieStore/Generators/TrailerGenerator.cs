using Bogus;
using MovieStore.Locales.Models;
using MovieStore.Models;
using MovieStore.Models.Trailer;
using MovieStore.Stores;

namespace MovieStore.Generators
{
    public class TrailerGenerator
    {
        private static readonly string[] Transitions = { "fade", "dipToBlack", "flash" };
        public static Trailer Create(LocaleData locale, ClipStore clipStore, Movie movie, long seed, int page, int indexPage)
        {
            Randomizer rnd = SeedGenerator.Create(seed, page, indexPage, SeedKind.Trailer, locale.Code);
            List<Clip> clips = clipStore.Get();
            int shotCount = rnd.Number(2, 3);
            double trailerDuration = Math.Round(rnd.Double(5, 10), 2);
            double baseShotDuration = Math.Round(trailerDuration / shotCount, 2);

            double assignedDuration = 0;

            Trailer trailer = new Trailer()
            {
                Duration = trailerDuration,
            };
            HashSet<Clip> usedClips = new HashSet<Clip>();
            for (int i = 0; i < shotCount; i++)
            {
                double currentShotDuration = 0;
                bool isLast = i == shotCount - 1;
                string currentShotTransition = isLast || rnd.Double() < 0.55 ? "cut" : rnd.ListItem(Transitions); // ТУТ ТОЖЕ КОНСТАНТА

                currentShotDuration = isLast
                    ? trailerDuration - assignedDuration : baseShotDuration;


                double speed = rnd.Double(0.8, 1.2); // потом вынести в const не забыть
                double zoom = rnd.Double(1.0, 1.15);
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
                trailer.Shots.Add(new Shot
                {
                    File = clip.File,
                    Duration = currentShotDuration,
                    Speed = speed,
                    StartPosition = startPosition,
                    Zoom = zoom,
                    Transition = currentShotTransition
                });
            }


            return trailer;
        }
    }
}
