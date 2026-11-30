using System.Text;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Qdrant.Client;
using SmartSearch.Data;
using SmartSearch.Infrastructure.Embeddings;
using SmartSearch.Middleware;
using SmartSearch.Services.Ai;
using SmartSearch.Services.Auth;
using SmartSearch.Services.Product;
using SmartSearch.Services.Vector;

var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");
if (File.Exists(envPath))
    Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "public");
        npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
    }));

var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Jwt:Secret is not configured");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "SmartSearch",
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "SmartSearchUsers",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
    ?? new[] { "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("VueFrontend", policy =>
        policy.WithOrigins(corsOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ── Qdrant (with in-memory fallback) ─────────────────────────────────────────
builder.Services.AddSingleton<IVectorStore>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<QdrantVectorStore>>();
    var config = sp.GetRequiredService<IConfiguration>();
    var version = sp.GetRequiredService<AmazonProductCatalog>().IndexVersion;
    var qdrantUrl = Environment.GetEnvironmentVariable("QDRANT_URL")
        ?? config["Qdrant:Url"]
        ?? "http://localhost:6334";

    try
    {
        var uri = new Uri(qdrantUrl);
        var client = new QdrantClient(host: uri.Host, port: uri.Port, https: uri.Scheme == "https");
        client.ListCollectionsAsync().GetAwaiter().GetResult();

        logger.LogInformation("Connected to Qdrant at {Url}", qdrantUrl);
        return new QdrantVectorStore(client, config, logger, version);
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Qdrant unavailable, using in-memory store");
        return new InMemoryVectorStore();
    }
});

// ── Embedding Provider (hash-based, deterministic, no external API needed) ────
builder.Services.AddSingleton<IEmbeddingProvider, HashEmbeddingProvider>();

// ── OpenRouter HTTP Client ───────────────────────────────────────────────────
//builder.Services.AddHttpClient("DeepSeek");
builder.Services.AddHttpClient("DeepSeek", (sp, client) =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", cfg["DeepSeek:ApiKey"]);
    client.Timeout = TimeSpan.FromSeconds(20);
});
// ── Services ──────────────────────────────────────────────────────────────────
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddSingleton<ProductPresentation>();
builder.Services.AddSingleton<OpenRouterService>();
builder.Services.AddScoped<AiSearchService>();
builder.Services.AddSingleton<AmazonProductCatalog>();
builder.Services.AddScoped<ProductCatalogIndex>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
app.Services.GetRequiredService<ProductPresentation>();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseCors("VueFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.GetMigrations().Any())
        await db.Database.MigrateAsync();
    else
        await db.Database.EnsureCreatedAsync();

    var catalog = scope.ServiceProvider.GetRequiredService<AmazonProductCatalog>();
    await catalog.ImportAsync(db);
    await scope.ServiceProvider.GetRequiredService<ProductCatalogIndex>().IndexAsync();
}

app.Run();
