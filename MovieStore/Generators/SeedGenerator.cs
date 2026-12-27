using Bogus;
using MovieStore.Models;

namespace MovieStore.Generators
{
    public static class SeedGenerator
    {
        public static Randomizer Create(long seed, int page, int index, SeedKind kind, string language)
        {
            long h = seed;
            unchecked
            {
                h = h * 1000003 + page;
                h = h * 1000003 + index;
                h = h * 1000003 + (int)kind;
                h = h * 1000003 + StableHash(language);
                return new Randomizer((int)(h ^ (h >> 32)));
            }
        }

        public static int FractionalCount(double average, Randomizer rnd)
        {
            // get random 
            int count = (int)Math.Floor(average);
            double fractional = average - count;

            if (rnd.Double() < fractional)
            {
                count += 1;
            }

            return count;
        }

        private static long StableHash(string language)
        {
            long hash = 17;
            foreach (char c in language)
            {
                hash = hash * 31 + c;
            }

            return hash;
        }
    }
}
