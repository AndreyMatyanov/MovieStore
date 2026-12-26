using Bogus;
using MovieStore.Generators;
using MovieStore.Locales.Models;
using MovieStore.Models;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

LocaleData test = new LocaleData
{
    DisplayName = "English (USA)",
    FakerLocale = "en-US",
    Years = new YearsRange { Min = 1970, Max = 2016 },
    Genres = ["Horror", "Triller"],
    Title = new TitleData
    {
        Patterns = ["{adj} of {noun}"],
        Words = new Dictionary<string, string[]>()
        {
            {"adj", ["Summer", "Letter", "Thinks"] },
            {"noun", ["Pain", "Test"] }
        }
    },
    Reviews = new Dictionary<string, string[]>()
    {
        {"good", ["This is good film for this years", "That awesome!"]},
        {"bad", ["This is bullshit", "WORST what I have saw"] }
    },
    Trailer = new TrailerData
    {
        TagLines = ["For this YEAR", "MADE IN CHINA"],
        Labels = new Dictionary<string, string>()
        {
            {"starring", "STARRING" },
            {"and", "AND" },
            {"directedBy", "DIRECTED BY"},
            {"fromTheMakersOf", "FROM THE MAKERS OF" }
        }
    }
};

var options = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
Console.WriteLine(JsonSerializer.Serialize(test, options));
app.Run();
