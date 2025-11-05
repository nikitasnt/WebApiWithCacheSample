using Api;
using Api.Cache;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});
builder.Services.AddSingleton<ICache, RedisCache>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/data/{id:int}", async (int id) =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    var data = await cache.GetByIdAsync(id);
    return data is not null ? Results.Ok(data) : Results.NotFound($"No data with ID {id}.");
});

app.MapGet("/data", async () =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    return Results.Ok(await cache.GetAllAsync());
});

app.MapPost("/data", async (DtoData data) =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    return await cache.TrySaveAsync(data)
        ? Results.Ok("Saved.")
        : Results.Conflict($"Data with ID {data.Id} is already exists.");
});

app.MapPut("/data", async (DtoData data) =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    return await cache.TryUpdateAsync(data) ? Results.Ok("Updated.") : Results.NotFound($"No data with ID {data.Id}.");
});

app.MapDelete("/data/{id:int}", async (int id) =>
{
    var cache = app.Services.GetRequiredService<ICache>();
    return await cache.TryDeleteAsync(id) ? Results.Ok("Deleted.") : Results.NotFound($"No data with ID {id}.");
});

app.Run();