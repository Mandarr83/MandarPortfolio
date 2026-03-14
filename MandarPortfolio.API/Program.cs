using MandarPortfolio.API.Models;
using MandarPortfolio.API.Services;
using MandarPortfolio.API.Data;

var builder = WebApplication.CreateBuilder(args);

// ─── MongoDB Configuration ───
// Priority: Environment variable > appsettings.json
// Render.com sets env vars; locally falls back to appsettings.json
var mongoConnectionString = Environment.GetEnvironmentVariable("MONGODB_CONNECTION_STRING")
    ?? builder.Configuration["MongoDbSettings:ConnectionString"]
    ?? "mongodb://localhost:27017";

var mongoDatabaseName = Environment.GetEnvironmentVariable("MONGODB_DATABASE_NAME")
    ?? builder.Configuration["MongoDbSettings:DatabaseName"]
    ?? "MandarPortfolioDB";

builder.Services.Configure<MongoDbSettings>(options =>
{
    options.ConnectionString = mongoConnectionString;
    options.DatabaseName = mongoDatabaseName;
});

builder.Services.AddSingleton<MongoDbService>();

// ─── Register Services ───
builder.Services.AddSingleton<EducationService>();
builder.Services.AddSingleton<SkillsService>();
builder.Services.AddSingleton<ProjectsService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5500",
                "http://127.0.0.1:5500",
                "http://localhost:5501",
                "http://127.0.0.1:5501"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ─── Controllers + Swagger ───
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ─── Port Configuration (Render uses PORT env var) ───
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

// ─── Seed Database ───
using (var scope = app.Services.CreateScope())
{
    try
    {
        await SeedData.InitializeAsync(scope.ServiceProvider);
        Console.WriteLine("[SEED] Database seeded successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[SEED] Warning: Could not seed database: {ex.Message}");
    }
}

// ─── Middleware Pipeline ───
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve frontend static files from wwwroot
app.UseDefaultFiles();   // Serves index.html for "/"
app.UseStaticFiles();    // Serves css, js, assets, etc.

app.UseCors("AllowFrontend");
app.MapControllers();

// Fallback: any non-API route serves index.html (SPA support)
app.MapFallbackToFile("index.html");

Console.WriteLine("==================================================");
Console.WriteLine($"  Mandar Portfolio running on port {port}!");
Console.WriteLine($"  Website:  http://localhost:{port}");
Console.WriteLine($"  API:      http://localhost:{port}/api");
Console.WriteLine($"  MongoDB:  {(mongoConnectionString.Contains("mongodb+srv") ? "Atlas (Cloud)" : "Local")}");
Console.WriteLine("==================================================");

app.Run();
