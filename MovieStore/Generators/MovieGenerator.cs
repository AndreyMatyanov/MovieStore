using Bogus;
using Bogus.DataSets;
using MovieStore.Locales.Models;
using MovieStore.Models;

namespace MovieStore.Generators
{
    public static class MovieGenerator
    {
        public static Movie Build(LocaleData locale, long seed, int page, int index, int pageSize)
        {
            Randomizer rnd = SeedGenerator.Create(seed, page, index, SeedKind.Core, locale.Code);
            Movie result = new Movie
            {
                Index = (page - 1) * pageSize + index + 1,
                Title = TitleBuilder.Build(locale.Title, rnd),
                Year = rnd.Number(locale.Years.Min, locale.Years.Max),
                Genre = rnd.ListItem(locale.Genres),
                Actors = CreateActors(locale, rnd),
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
                var gender = rnd.Bool() ? Name.Gender.Male : Name.Gender.Female;
                string firstName = names.FirstName(gender);
                string lastName = names.LastName(gender);
                string actor = firstName + " " + lastName;
                if (!result.Contains(actor))
                {
                    result.Add(actor);
                }
            }
            while (result.Count < countOfActors);
            return result;
        }
    }
}
