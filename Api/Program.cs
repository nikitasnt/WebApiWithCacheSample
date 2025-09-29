using Api;
using Api.Cache;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<ICache, MemoryCache>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");

app.MapGet("/data/{id:int}", (int id) =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    var data = cache.GetById(id);
    return data is not null ? Results.Ok(data) : Results.NotFound($"No data with ID {id}.");
});

app.MapGet("/data", () =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    return Results.Ok(cache.GetAll());
});

app.MapPost("/data", (DtoData data) =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    return cache.TrySave(data) ? Results.Ok("Saved.") : Results.Conflict($"Data with ID {data.Id} is already exists.");
});

app.MapPut("/data", (DtoData data) =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    return cache.TryUpdate(data) ? Results.Ok("Updated.") : Results.NotFound($"No data with ID {data.Id}.");
});

app.MapDelete("/data/{id:int}", (int id) =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    return cache.TryDelete(id) ? Results.Ok("Deleted.") : Results.NotFound($"No data with ID {id}.");
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}