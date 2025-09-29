using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Threading.Channels;
using System.Threading;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using backend;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext for SQLite
builder.Services.AddDbContext<StockDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Ensure database is created and seeded
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<backend.Models.StockDbContext>();
    db.Database.Migrate();
    SeedData.Initialize(services);
}

// Enable CORS
app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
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
});

// Get all stocks from DB
app.MapGet("/stock", async (StockDbContext db) =>
{
    return await db.Stocks.AsNoTracking().OrderByDescending(s => s.StockIssueDate).ToListAsync();
})
.WithName("Investment")
.WithOpenApi();

var stockChannel = Channel.CreateUnbounded<Stock>();

app.MapGet("/stock/stream", async (HttpContext context) =>
{
    context.Response.Headers.Add("Content-Type", "text/event-stream");
    var reader = stockChannel.Reader;
    while (await reader.WaitToReadAsync())
    {
        while (reader.TryRead(out var stock))
        {
            var json = JsonSerializer.Serialize(stock);
            await context.Response.WriteAsync($"data: {json}\n\n");
            await context.Response.Body.FlushAsync();
        }
    }
});

// Helper to map backend.Models.Stock to SSE Stock record
Stock ToSseStock(backend.Models.Stock s) =>
    new Stock(s.StockId, s.StockPrice, s.StockName, s.StockIssueDate, s.StockCode);

// Add new stock to DB and broadcast via SSE
app.MapPost("/stock", async (backend.Models.Stock stock, StockDbContext db) =>
{
    db.Stocks.Add(stock);
    await db.SaveChangesAsync();
    await stockChannel.Writer.WriteAsync(ToSseStock(stock));
    return Results.Ok(stock);
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public record Stock(int StockId, decimal StockPrice, string StockName, DateTime StockIssueDate, string StockCode);
