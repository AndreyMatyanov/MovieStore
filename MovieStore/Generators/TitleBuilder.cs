using Bogus;
using MovieStore.Locales.Models;
using System.Text;
using System.Text.RegularExpressions;

namespace MovieStore.Generators
{
    public static class TitleBuilder
    {
        public static string Build(TitleData title, Randomizer rnd)
        {
            string titlePattern = rnd.ListItem(title.Patterns);
            var pools = new Dictionary<string, List<string>>();
            string result = Regex.Replace(titlePattern, @"\{(\w+?)(\d*)\}", match =>
            {
                string group = match.Groups[1].Value;

                if (!pools.TryGetValue(group, out List<string>? pool))
                {
                    pool = new List<string>(title.Words[group]);
                    pools[group] = pool;
                }
                int indexOfWord = rnd.Number(0, pool.Count - 1);
                string word = pool[indexOfWord];
                pool.RemoveAt(indexOfWord);
                return word;
            });
            return Capitalize(result);
        }

        public static string Capitalize(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return title;
            }

            StringBuilder result = new StringBuilder();
            
            for (int i = 0; i< title.Length; i++)
            {
                if (i == 0 || title[i - 1] == ':' || title[i - 1] == '«')
                {
                    result.Append(char.ToUpperInvariant(title[i]));
                    continue;
                }

                result.Append(title[i]);
            }
            return result.ToString();
        }
    }
}
