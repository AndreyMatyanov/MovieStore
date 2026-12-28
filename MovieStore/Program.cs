using Bogus;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieStore.Generators;
using MovieStore.Locales.Models;
using MovieStore.Models;
using MovieStore.Models.Trailer;
using MovieStore.Stores;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<LocaleStore>();
builder.Services.AddSingleton<ClipStore>();

var app = builder.Build();
app.UseStaticFiles();

app.MapGet("/", () => "Hello World!");

app.MapGet("/titles", (LocaleStore locales) =>
{
    StringBuilder result = new StringBuilder();
    LocaleData locale = locales.Get("ru_RU");
    for (int i = 0; i < 15; i++)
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
    foreach (string code in codes)
    {
        LocaleData temp = locales.Get(code);
        result.AppendLine($"Locale faker: {temp.FakerLocale}");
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

app.MapGet("/movies-test", (LocaleStore locale, long seed, int page, int pageSize, double likesAvg, double reviewsAvg) =>
{
    StringBuilder result = new StringBuilder();
    for (int i = 0; i <= 10; i++)
    {
        var movie = MovieGenerator.Build(locale.Get("RU_ru"), seed, page, i, pageSize, likesAvg, reviewsAvg);
        result.AppendLine($"Index: {movie.Index}");
        result.AppendLine($"Title: {movie.Title}");
        result.AppendLine($"Year: {movie.Year}");
        result.AppendLine($"Genre: {movie.Genre}");
        result.AppendLine($"Actors: {string.Join(" ", movie.Actors)}");
        result.AppendLine($"Likes: {movie.Likes}");
        result.AppendLine($"Count of reviews: {movie.Reviews.Count}");
        result.AppendLine($"First review. \n Text: {movie.Reviews[0].Text}\nAuthor: {movie.Reviews[0].Author}\nCompany: {movie.Reviews[0].Company}");
        result.AppendLine($"Second review. \n Text: {movie.Reviews[1].Text}\nAuthor: {movie.Reviews[1].Author}\nCompany: {movie.Reviews[1].Company}");
    }

    result.AppendLine("---------------------------");

    for (int i = 0; i <= 10; i++)
    {
        var movie = MovieGenerator.Build(locale.Get("ru_RU"), seed, page, i, pageSize, likesAvg, reviewsAvg);
        result.AppendLine($"Index: {movie.Index}");
        result.AppendLine($"Title: {movie.Title}");
        result.AppendLine($"Year: {movie.Year}");
        result.AppendLine($"Genre: {movie.Genre}");
        result.AppendLine($"Actors: {string.Join(" ", movie.Actors)}");
        result.AppendLine($"Likes: {movie.Likes}");
        result.AppendLine($"Count of reviews: {movie.Reviews.Count}");
        result.AppendLine($"First review. \n Text: {movie.Reviews[0].Text}\nAuthor: {movie.Reviews[0].Author}\nCompany: {movie.Reviews[0].Company}");
        result.AppendLine($"Second review. \n Text: {movie.Reviews[1].Text}\nAuthor: {movie.Reviews[1].Author}\nCompany: {movie.Reviews[1].Company}");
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
            Movie movie = MovieGenerator.Build(locale, 42, page, i, 20, 1, 1);
            int index = locale.Genres.IndexOf(movie.Genre);
            counts[index]++;
        }
    }

    StringBuilder result = new StringBuilder();
    for (int i = 0; i < counts.Length; i++)
    {
        result.AppendLine($"{locale.Genres[i]} - {counts[i]}");
    }
    return result.ToString();
});

app.MapGet("/api/movies", (LocaleStore locales, ClipStore clips, long seed = 0, string lang = "en_US", int page = 1, int pageSize = 20, double likes = 0, double reviews = 0) =>
{
    page = Math.Clamp(page, 1, 1_000_000);
    pageSize = Math.Clamp(pageSize, 1, 100);
    reviews = MovieGenerator.ClampAverage(reviews);
    likes = MovieGenerator.ClampAverage(likes);

    var locale = locales.Get(lang);
    var items = Enumerable.Range(0, pageSize)
                .Select(i => 
                {
                    var movie = MovieGenerator.Build(locale, seed, page, i, pageSize, likes, reviews);
                    var trailer = TrailerGenerator.Create(locale, clips, movie, seed, page, i);
                    return new { movie, trailer };
                }).ToList();
    return Results.Ok(new { page, pageSize, items });
});

app.MapGet("/api/locales", (LocaleStore locales) =>
{
    var locales_key = locales.Codes;
    var items = locales_key.Select(code => new { code = code, displayName = locales.Get(code).DisplayName }).ToList();
    return Results.Ok(new { items });
});

app.MapGet("/test/duration", (LocaleStore locales, ClipStore clipStore) =>
{
    int countOfMistake = 0;
    List<Clip> clips = clipStore.Get();
    StringBuilder result = new StringBuilder();

    for (int i = 0; i < 5000; i++)
    {
        double duration = 0;
        Trailer trailer = TrailerGenerator.Create(locales.Get("en_US"), clipStore, new Movie(), 42, 1, i);
        result.AppendLine($"Trailer {i}");
        foreach (var item in trailer.Shots)
        {
            duration += item.Duration;
            result.AppendLine($"Speed shot {item.File}: {item.Speed}");
            result.Append($"Transition: {item.Transition}");
            Clip? clip = clips.FirstOrDefault(c => c.File == item.File);
            if (clip == null)
            {
                countOfMistake += 1;
                continue;
            }
            result.AppendLine($"Is fit: {item.StartPosition + item.Duration * item.Speed < clip.Duration + 1e-9}");
        }
        result.AppendLine($"{trailer.Duration} - {duration}");
    }

    result.AppendLine($"Count of mistake: {countOfMistake}");

    return result.ToString();
});

app.MapGet("/test/trailer", (LocaleStore localeStore, ClipStore clipStore) =>
{
    var movies = Enumerable.Range(0, 20)
                .Select(i => MovieGenerator.Build(localeStore.Get("ru_RU"), 42, 1, i, 20, 3.7, 2.5)).ToList();

    var items = Enumerable.Range(0, 20)
                .Select(i => TrailerGenerator.Create(localeStore.Get("ru_RU"), clipStore, movies[i], 42, 1, i)).ToList();

    return Results.Ok(new { items });
});

app.MapGet("/test/alotoftrailer/ru", (LocaleStore localeStore, ClipStore clipStore) =>
{
    var movies = Enumerable.Range(0, 5000)
            .Select(i => MovieGenerator.Build(localeStore.Get("ru_RU"), 42, 1, i, 20, 3.7, 2.5)).ToList();

    var items = Enumerable.Range(0, 5000)
                .Select(i => TrailerGenerator.Create(localeStore.Get("ru_RU"), clipStore, movies[i], 42, 1, i)).ToList();

    return Results.Ok(new { items });
});

app.MapGet("/test/alotoftrailer/en", (LocaleStore localeStore, ClipStore clipStore) =>
{
    var movies = Enumerable.Range(0, 5000)
            .Select(i => MovieGenerator.Build(localeStore.Get("en_US"), 42, 1, i, 20, 3.7, 2.5)).ToList();

    var items = Enumerable.Range(0, 5000)
                .Select(i => TrailerGenerator.Create(localeStore.Get("en_US"), clipStore, movies[i], 42, 1, i)).ToList();

    return Results.Ok(new { items });
});

app.Run();
