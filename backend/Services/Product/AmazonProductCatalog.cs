using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SmartSearch.Data;
using CatalogProduct = SmartSearch.Models.Product;

namespace SmartSearch.Services.Product;

public sealed class AmazonProductCatalog(IWebHostEnvironment environment)
{
    private const int ExpectedCount = 2000;
    private const string ImportFormat = "amazon-v1";
    private string? _indexVersion;

    public string IndexVersion => _indexVersion
        ?? throw new InvalidOperationException("The Amazon catalog has not been imported");

    public async Task ImportAsync(AppDbContext db)
    {
        var path = Path.Combine(environment.ContentRootPath, "amazon_products_2000.json");
        var json = await File.ReadAllBytesAsync(path);
        var source = JsonSerializer.Deserialize<AmazonProduct[]>(json, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        }) ?? throw new InvalidDataException("The Amazon catalog must contain an array of products");

        if (source.Length != ExpectedCount ||
            source.Any(product => product is null || !product.IsValid()) ||
            source.Select(product => product.Id).Distinct(StringComparer.Ordinal).Count() != ExpectedCount)
        {
            throw new InvalidDataException($"The Amazon catalog must contain {ExpectedCount} valid products with unique IDs");
        }

        var version = $"{ImportFormat}-{Convert.ToHexString(SHA256.HashData(json))}";
        var productIds = await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync();

            await db.Database.ExecuteSqlRawAsync("""LOCK TABLE "Products" IN SHARE ROW EXCLUSIVE MODE""");
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "ProductCatalogImport" (
                    "Id" boolean PRIMARY KEY CHECK ("Id"),
                    "Version" text NOT NULL
                )
                """);

            var currentVersion = await db.Database.SqlQuery<string>($"""
                SELECT "Version" AS "Value" FROM "ProductCatalogImport" WHERE "Id" = TRUE
                """).SingleOrDefaultAsync();
            var productCount = await db.Products.CountAsync();

            if (currentVersion != version || productCount != ExpectedCount)
            {
                if (currentVersion is null && productCount > 0)
                {
                    await db.Database.ExecuteSqlRawAsync("""
                        CREATE TABLE IF NOT EXISTS "ProductsBeforeAmazonCatalog" AS TABLE "Products"
                        """);
                }

                await db.Products.ExecuteDeleteAsync();
                db.Products.AddRange(source.Select(MapProduct));
                await db.SaveChangesAsync();
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO "ProductCatalogImport" ("Id", "Version") VALUES (TRUE, {version})
                    ON CONFLICT ("Id") DO UPDATE SET "Version" = EXCLUDED."Version"
                    """);
            }

            var ids = await db.Products.OrderBy(product => product.UniqId)
                .Select(product => product.Id)
                .ToListAsync();
            await transaction.CommitAsync();
            return ids;
        });

        // The same dataset can have different database IDs after a restore or a fresh import.
        var indexInput = Encoding.UTF8.GetBytes($"{version}:{string.Join(",", productIds)}");
        _indexVersion = Convert.ToHexString(SHA256.HashData(indexInput)).ToLowerInvariant()[..24];
    }

    private static CatalogProduct MapProduct(AmazonProduct source)
    {
        var categories = source.OriginalCategories ?? [];
        var details = source.Details ?? [];
        var images = (source.Images ?? []).Prepend(source.ImageUrl)
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .Distinct(StringComparer.Ordinal);
        var features = string.Join("\n", source.Features ?? []);
        var description = string.Join("\n", source.Description ?? []);
        var subcategories = categories.Skip(3).ToArray();

        return new CatalogProduct
        {
            UniqId = source.Id,
            Pid = source.Id,
            Title = source.Title,
            Category = source.CategoryRu,
            SubCategory1 = subcategories.ElementAtOrDefault(0) ?? "",
            SubCategory2 = subcategories.ElementAtOrDefault(1) ?? "",
            SubCategory3 = subcategories.ElementAtOrDefault(2) ?? "",
            Breadcrumbs = string.Join(" | ", categories.Prepend(source.Category)),
            GenericName = subcategories.LastOrDefault() ?? "",
            Description = string.IsNullOrWhiteSpace(description) ? features : description,
            Highlights = features,
            Price = source.Price!.Value,
            Currency = source.Currency,
            Url = source.SourceUrl,
            FormattedUrl = source.SourceUrl,
            Images = JsonSerializer.Serialize(images),
            Seller = source.Store ?? "",
            Specifications = JsonSerializer.Serialize(details),
            FormattedSpecifications = string.Join(" | ", details.Select(detail => $"{detail.Value}:{detail.Key}")),
            CountryOfOrigin = Detail(details, "Country of Origin"),
            ManufacturedBy = Detail(details, "Manufacturer"),
            AvgRatings = source.AverageRating,
            RatingsCount = source.RatingNumber,
            ScrapedAt = DateTime.UtcNow
        };
    }

    private static string Detail(Dictionary<string, JsonElement> details, string key) =>
        details.TryGetValue(key, out var value) ? value.ToString() : "";

    private sealed class AmazonProduct
    {
        public string Id { get; init; } = "";
        public string Title { get; init; } = "";
        public string Category { get; init; } = "";
        public string CategoryRu { get; init; } = "";
        public string[]? OriginalCategories { get; init; }
        public string[]? Description { get; init; }
        public string[]? Features { get; init; }
        public Dictionary<string, JsonElement>? Details { get; init; }
        public decimal? Price { get; init; }
        public string Currency { get; init; } = "";
        public string ImageUrl { get; init; } = "";
        public string[]? Images { get; init; }
        public double? AverageRating { get; init; }
        public int RatingNumber { get; init; }
        public string? Store { get; init; }
        public string SourceUrl { get; init; } = "";

        public bool IsValid() =>
            !string.IsNullOrWhiteSpace(Id) &&
            !string.IsNullOrWhiteSpace(Title) &&
            !string.IsNullOrWhiteSpace(CategoryRu) &&
            Currency == "USD" &&
            Price is > 0 &&
            (!string.IsNullOrWhiteSpace(ImageUrl) || Images?.Any(url => !string.IsNullOrWhiteSpace(url)) == true);
    }
}
