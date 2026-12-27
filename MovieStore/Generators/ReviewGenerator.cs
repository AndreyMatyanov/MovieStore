using Bogus;
using Bogus.DataSets;
using MovieStore.Locales.Models;
using MovieStore.Models;

namespace MovieStore.Generators
{
    public static class ReviewGenerator
    {
        public static List<Review> Create(LocaleData locale, Randomizer rnd, double reviewAvg)
        {
            int countOfReviews = SeedGenerator.FractionalCount(reviewAvg, rnd);

            var companies = new Company(locale.FakerLocale) { Random = rnd };
            var names = new Name(locale.FakerLocale) { Random = rnd };

            List<string> keys = locale.Reviews.Keys.ToList();
            List<Review> result = new List<Review>();

            for (int i = 0; i < countOfReviews; i++)
            {
                var review = new Review();

                string group = rnd.ListItem(keys);
                int countOfSentences = Math.Min(rnd.Number(1, 3), locale.Reviews[group].Length);
                List<string> usedSentences = new List<string>();
                do
                {
                    string sentence = rnd.ListItem(locale.Reviews[group]);
                    if (!usedSentences.Contains(sentence))
                    {
                        usedSentences.Add(sentence);
                    }
                }
                while (usedSentences.Count < countOfSentences);
                review.Text = String.Join(" ", usedSentences);
                review.Author = MovieGenerator.CreatePerson(rnd, names);
                review.Company = companies.CompanyName();
                result.Add(review);
            }

            return result;
        }
    }
}
