using System.Text.RegularExpressions;
using SmartSearch.Infrastructure.Embeddings;
using SmartSearch.Models.Search;
using CatalogProduct = SmartSearch.Models.Product;
using SmartSearch.Services.Vector;

namespace SmartSearch.Services.Ai;

public class AiSearchService
{
    private readonly OpenRouterService _openRouter;
    private readonly IVectorStore _vectorStore;
    private readonly IEmbeddingProvider _embeddings;
    private readonly ILogger<AiSearchService> _logger;

    public AiSearchService(
        OpenRouterService openRouter,
        IVectorStore vectorStore,
        IEmbeddingProvider embeddings,
        ILogger<AiSearchService> logger)
    {
        _openRouter = openRouter;
        _vectorStore = vectorStore;
        _embeddings = embeddings;
        _logger = logger;
    }

    public async Task<AiSearchResponse> SearchAsync(string userQuery, int limit = 500)
    {
        _logger.LogInformation("=== AI SEARCH ===");
        _logger.LogInformation("User query: '{UserQuery}'", userQuery);

        var (analysis, _) = await _openRouter.AnalyzeQueryAsync(userQuery);

        _logger.LogInformation("Analysis - ProductType: {ProductType}, Color: {Color}, Features: {Features}",
            analysis.ProductType, analysis.Color, string.Join(",", analysis.Features));
        _logger.LogInformation("NormalizedQueryEn: '{NormalizedQueryEn}'", analysis.NormalizedQueryEn);

        var searchQuery = !string.IsNullOrEmpty(analysis.NormalizedQueryEn)
            ? analysis.NormalizedQueryEn
            : (!string.IsNullOrEmpty(analysis.NormalizedQueryRu)
                ? analysis.NormalizedQueryRu
                : userQuery);

        _logger.LogInformation("Search query for vector: '{SearchQuery}'", searchQuery);

        var queryVector = await _embeddings.GetEmbeddingAsync(searchQuery);

        var candidates = await _vectorStore.SearchWithScoreAsync(queryVector, Math.Max(limit, 100));
        var typeTerms = GetWords(analysis.ProductType);
        var colorTerms = GetWords(analysis.Color);
        var genderTerms = analysis.Gender.Trim().ToLowerInvariant() switch
        {
            "male" => new[] { "men", "mens", "male", "unisex" },
            "female" => new[] { "women", "womens", "female", "unisex" },
            "kids" => new[] { "kids", "boys", "girls", "children" },
            "unisex" => new[] { "unisex" },
            _ => Array.Empty<string>()
        };
        var products = candidates
            .OrderByDescending(candidate => candidate.score + AttributeScore(candidate.product, typeTerms, colorTerms, genderTerms))
            .Take(limit)
            .Select(candidate => candidate.product)
            .ToList();

        _logger.LogInformation("Found {Count} products", products.Count);

        if (products.Count > 0)
        {
            _logger.LogInformation("First product: {Title}, Images: {Images}",
                products[0].Title, products[0].Images);
        }

        return new AiSearchResponse
        {
            Products = products,
            Analysis = analysis
        };
    }

    private static double AttributeScore(CatalogProduct product, string[] typeTerms, string[] colorTerms, string[] genderTerms)
    {
        // Many Amazon products lack explicit attributes. Use matches to rank results without excluding incomplete records.
        var productWords = GetWords($"{product.Title} {product.SubCategory1} {product.SubCategory2} {product.SubCategory3}")
            .ToHashSet(StringComparer.Ordinal);
        var attributeWords = GetWords($"{product.Title} {product.Breadcrumbs} {product.FormattedSpecifications}")
            .ToHashSet(StringComparer.Ordinal);

        var score = 0.0;
        if (typeTerms.Length > 0 && typeTerms.All(term =>
            productWords.Contains(term) || productWords.Contains(term + "s") || productWords.Contains(term + "es")))
            score += 0.35;
        if (colorTerms.Length > 0 && colorTerms.All(attributeWords.Contains))
            score += 0.15;
        if (genderTerms.Any(attributeWords.Contains))
            score += 0.15;

        return score;
    }

    private static string[] GetWords(string text) =>
        Regex.Matches(text.ToLowerInvariant(), @"[\p{L}\p{N}]+")
            .Select(match => match.Value)
            .ToArray();
}
