using Bogus;
using MovieStore.Models;

namespace MovieStore.Generators
{
    public static class SeedGenerator
    {
        public static Randomizer Create(long seed, int page, int index, SeedKind kind)
        {
            long h = seed;
            unchecked
            {
                h = h * 1000003 + page;
                h = h * 1000003 + index;
                h = h * 1000003 + (int)kind;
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
    }
}
