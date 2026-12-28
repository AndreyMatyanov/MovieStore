using Bogus;
using MovieStore.Locales.Models;
using MovieStore.Models;
using MovieStore.Models.Trailer;
using MovieStore.Stores;
using static MovieStore.Generators.TrailerConstants;

namespace MovieStore.Generators
{
    public class TrailerGenerator
    {
        public static Trailer Create(LocaleData locale, ClipStore clipStore, Movie movie, long seed, int page, int indexPage)
        {
            Randomizer rnd = SeedGenerator.Create(seed, page, indexPage, SeedKind.Trailer, locale.Code);
            List<Clip> clips = clipStore.Get();
            int shotCount = rnd.Number(MinShotCount, MaxShotCount);
            double trailerDuration = Math.Round(rnd.Double(MinTrailerDuration, MaxTrailerDuration), 2);

            Trailer trailer = new Trailer()
            {
                Duration = trailerDuration,
                Shots = ShotGenerator.Create(rnd, clips, shotCount, trailerDuration),
            };
            trailer.Cards = CardGenerator.Create(rnd, movie, locale, trailer);
            trailer.ColorCorrection = rnd.ListItem(ColorCorrections);

            return trailer;
        }

    }
}
