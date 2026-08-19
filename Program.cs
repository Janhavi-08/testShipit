var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
    Results.Ok(new
    {
        application = "ShipIt Demo API",
        message = "Hello from ShipIt!",
        timestamp = DateTime.UtcNow
    }));

app.MapGet("/health", () =>
    Results.Ok(new
    {
        status = "Healthy"
    }));

app.Run();