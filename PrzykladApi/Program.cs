var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Json(new { status = "ok" }));

app.MapGet("/api/hello/{name}", (string name) => Results.Json(new { message = $"Witaj, {name}!" }));

app.Run();