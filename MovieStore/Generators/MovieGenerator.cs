using Bogus;
using Bogus.DataSets;
using MovieStore.Locales.Models;
using MovieStore.Models;

namespace MovieStore.Generators
{
    public static class MovieGenerator
    {
        public static Movie Build(LocaleData locale, long seed, int page, int index, int pageSize, double likesAvg, double reviewsAvg)
        {
            Randomizer rnd = SeedGenerator.Create(seed, page, index, SeedKind.Core, locale.Code);
            Randomizer likesRnd = SeedGenerator.Create(seed, page, index, SeedKind.Likes, locale.Code);
            Randomizer reviewRnd = SeedGenerator.Create(seed, page, index, SeedKind.Reviews, locale.Code);

            Movie result = new Movie
            {
                Index = (page - 1) * pageSize + index + 1,
                Title = TitleBuilder.Build(locale.Title, rnd),
                Year = rnd.Number(locale.Years.Min, locale.Years.Max),
                Genre = rnd.ListItem(locale.Genres),
                Actors = CreateActors(locale, rnd),
                Likes = SeedGenerator.FractionalCount(likesAvg, likesRnd),
                Reviews = ReviewGenerator.Create(locale, reviewRnd, reviewsAvg),
                DirectedBy = CreateDirectedBy(locale, rnd)
            };

            return result;
        }

        public static List<string> CreateActors(LocaleData locale, Randomizer rnd)
        {
            var names = new Name(locale.FakerLocale) { Random = rnd };
            int countOfActors = rnd.Number(2, 4);
            List<string> result = new List<string>();

            do
            {
                string actor = CreatePerson(rnd, names);
                if (!result.Contains(actor))
                {
                    result.Add(actor);
                }
            }
            while (result.Count < countOfActors);
            return result;
        }

        public static string CreateDirectedBy(LocaleData locale, Randomizer rnd)
        {
            var names = new Name(locale.FakerLocale) { Random = rnd };
            string result = CreatePerson(rnd, names);

            return result;
        }

        public static string CreatePerson(Randomizer rnd, Name names)
        {
            var gender = rnd.Bool() ? Name.Gender.Male : Name.Gender.Female;
            string firstName = names.FirstName(gender);
            string lastName = names.LastName(gender);
            string actor = firstName + " " + lastName;

            return actor;
        }

        public static double ClampAverage(double value)
        {
            if (double.IsNaN(value))
            {
                return 0;
            }

            return Math.Clamp(value, 0, 10);
        }
    }
}
