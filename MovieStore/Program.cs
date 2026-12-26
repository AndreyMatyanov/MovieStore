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

app.MapGet("/titles", (LocaleStore locale) =>
{
    StringBuilder result = new StringBuilder();
    TitleData title = locale.Get("ru_RU").Title;
    for (int i = 0; i< 15; i++)
    {
        result.AppendLine($"{TitleBuilder.Build(title, SeedGenerator.Create(45, 1, i, SeedKind.Core))}");
    }
    title = locale.Get("en_US").Title;
    for (int i = 0; i < 15; i++)
    {
        result.AppendLine($"{TitleBuilder.Build(title, SeedGenerator.Create(45, 1, i, SeedKind.Core))}");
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



app.Run();
