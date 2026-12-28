    using MovieStore.Generators;
using MovieStore.Stores;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<LocaleStore>();
builder.Services.AddSingleton<ClipStore>();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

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
    return Results.Ok(new { page, pageSize, items } );
});

app.MapGet("/api/locales", (LocaleStore locales) =>
{
    var localesKey = locales.Codes;
    var items = localesKey.Select(code => new { code, displayName = locales.Get(code).DisplayName }).ToList();
    return Results.Ok(new { items });
});

app.Run();
