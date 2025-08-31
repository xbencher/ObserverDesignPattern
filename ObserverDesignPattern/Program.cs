using ObserverDesignPattern.Core.NormalObserverPattern.Enum;
using ObserverDesignPattern.Core.NormalObserverPattern.Imp;

var builder = WebApplication.CreateBuilder(args);

Product p = new Product("Samsung 24 Ultra", 300);
Product p2 = new Product("Samsung 25 Ultra", 300);

Customer c1 = new Customer("Abhishek");
Customer c2 = new Customer("Divya");

p.Attach(c1);
p.Attach(c2);
p2.Attach(c1);

p.SetStockStatus(StockStatus.InStock);
p2.SetStockStatus(StockStatus.InStock);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
    })
    .WithName("GetWeatherForecast")
    .WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}