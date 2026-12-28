using Bogus;
using MovieStore.Locales.Models;
using MovieStore.Models;
using MovieStore.Models.Trailer;
using System.Text;
using static MovieStore.Generators.TrailerConstants;

namespace MovieStore.Generators
{
    public static class CardGenerator
    {
        public static List<Card> Create(Randomizer rnd, Movie movie, LocaleData locale, Trailer trailer)
        {
            List<Card> cards = new();

            cards.Add(new Card
            {
                Text = rnd.ListItem(locale.Trailer.TagLines),
                Start = SloganStart,
                Duration = SloganDuration,
                Animation = rnd.ListItem(Animations),
                Position = rnd.ListItem(Positions),
                Intensity = rnd.Double(MinIntensity, MaxIntensity)
            });

            var secondCardKind = rnd.ListItem(CardVariants);

            cards.Add(new Card
            {
                Text = GetCardText(secondCardKind, locale, rnd, movie),
                Start = trailer.Shots[0].Duration,
                Duration = rnd.Double(MinCardDuration, MaxCardDuration),
                Animation = rnd.ListItem(Animations),
                Position = rnd.ListItem(Positions),
                Intensity = rnd.Double(MinIntensity, MaxIntensity)
            });

            double lastCardDuration = rnd.Double(MinCardDuration, MaxCardDuration);
            cards.Add(new Card
            {
                Text = movie.Title,
                Start = trailer.Duration - lastCardDuration,
                Duration = lastCardDuration,
                Animation = rnd.ListItem(Animations),
                Position = rnd.ListItem(Positions),
                Intensity = rnd.Double(MinIntensity, MaxIntensity)
            });

            return cards;
        }


        private static string GetCardText(string kindOfCard, LocaleData locale, Randomizer rnd, Movie movie)
        {
            StringBuilder text = new();
            switch (kindOfCard)
            {
                case "starring":
                    text.Append(locale.Trailer.Labels[kindOfCard] + "\n");
                    List<string> actors = movie.Actors.Take(MaxActorsInCard).ToList();
                    for (int i = 0; i < actors.Count; i++)
                    {
                        if (i == actors.Count - 1 && actors.Count > 1)
                        {
                            text.Append($" {locale.Trailer.Labels["and"]}");
                        }
                        else if (i != 0)
                        {
                            text.Append($",");
                        }
                        text.Append($" {actors[i]}");
                    }
                    break;
                case "directedBy":
                    text.Append($"{locale.Trailer.Labels[kindOfCard]}\n{movie.DirectedBy}");
                    break;
                case "fromTheMakersOf":
                    text.Append($"{locale.Trailer.Labels[kindOfCard]}\n{TitleBuilder.Build(locale.Title, rnd)}");
                    break;
                default: throw new InvalidOperationException("Invalid kind of card");
            }
            return text.ToString();
        }
    }
}
