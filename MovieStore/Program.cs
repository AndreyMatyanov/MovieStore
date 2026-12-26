using Bogus;
using MovieStore.Generators;
using MovieStore.Models;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");


app.Run();
