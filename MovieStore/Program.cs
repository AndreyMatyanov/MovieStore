using Bogus;
using MovieStore.Generators;
using MovieStore.Locales;
using MovieStore.Locales.Models;
using MovieStore.Models;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<LocaleStore>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/titles", (LocaleStore locales) =>
{
    StringBuilder result = new StringBuilder();
    LocaleData locale = locales.Get("ru_RU");
    for (int i = 0; i< 15; i++)
    {
        result.AppendLine($"{TitleBuilder.Build(locale.Title, SeedGenerator.Create(45, 1, i, SeedKind.Core, locale.FakerLocale))}");
    }
    locale = locales.Get("en_US"); 
    for (int i = 0; i < 15; i++)
    {
        result.AppendLine($"{TitleBuilder.Build(locale.Title, SeedGenerator.Create(45, 1, i, SeedKind.Core, locale.FakerLocale))}");
    }
    return result.ToString();
});

app.MapGet("/locales", (LocaleStore locales) =>
{
    IReadOnlyCollection<string> codes = locales.Codes;
    StringBuilder result = new StringBuilder();


    result.AppendLine($"{locales.Codes.Count} locales is upload.");
    foreach(string code in codes)
    {
        LocaleData temp = locales.Get(code);
        result.AppendLine($"Locale faker: { temp.FakerLocale}");
        result.AppendLine($"Locale display name: {temp.DisplayName}");
        result.AppendLine($"Locale years: {temp.Years.Min} - {temp.Years.Max}");
        result.AppendLine($"Count of genres: {temp.Genres.Count}");
        result.AppendLine($"Title patterns count: {temp.Title.Patterns.Count()}");
        result.AppendLine($"Title words count: {temp.Title.Words.Count()}");
        result.AppendLine($"Reviews. Count of type: {temp.Reviews.Count()}");
        result.AppendLine($"Reviews. Count of good: {temp.Reviews["good"].Count()}");
        result.AppendLine($"Trailer taglines cound: {temp.Trailer.TagLines.Count()}");
        result.AppendLine($"Trailer, labels count: {temp.Trailer.Labels.Count()}");
    }
    return result.ToString();
});

app.MapGet("/movies", (LocaleStore locale, long seed, int page, int pageSize) =>
{
    StringBuilder result = new StringBuilder();
    for (int i = 0; i <= 10; i++)
    {
        var movie = MovieGenerator.Build(locale.Get("RU_ru"), seed, page, i, pageSize);
        result.AppendLine($"Index: {movie.Index}");
        result.AppendLine($"Title: {movie.Title}");
        result.AppendLine($"Year: {movie.Year}");
        result.AppendLine($"Genre: {movie.Genre}");
        result.AppendLine($"Actors: {string.Join(" ", movie.Actors)}");
    }

    result.AppendLine("---------------------------");

    for (int i = 0; i <= 10; i++)
    {
        var movie = MovieGenerator.Build(locale.Get("ru_RU"), seed, page, i, pageSize);
        result.AppendLine($"Index: {movie.Index}");
        result.AppendLine($"Title: {movie.Title}");
        result.AppendLine($"Year: {movie.Year}");
        result.AppendLine($"Genre: {movie.Genre}");
        result.AppendLine($"Actors: {string.Join(" ", movie.Actors)}");
    }

    return result.ToString();
});
 
app.MapGet("/histogram", (LocaleStore store, string lang = "en_US") =>
{
    LocaleData locale = store.Get(lang);    
    int[] counts = new int[locale.Genres.Count];

    for (int page = 1; page <= 500; page++)
    {
        for (int i = 0; i < 20; i++)
        {
            Movie movie = MovieGenerator.Build(locale, 42, page, i, 20);
            int index = locale.Genres.IndexOf(movie.Genre);
            counts[index]++;
        }
    }

    StringBuilder result = new StringBuilder();
    for(int i = 0; i<counts.Length; i++)
    {
        result.AppendLine($"{locale.Genres[i]} - {counts[i]}");
    }
    return result.ToString();
});

app.Run();
