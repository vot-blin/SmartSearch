using SmartSearch.Infrastructure.Embeddings;
using SmartSearch.Models.Search;
using SmartSearch.Services.Product;
using SmartSearch.Services.Vector;

namespace SmartSearch.Services.Ai;

public class AiSearchService(
    OpenRouterService openRouter,
    IVectorStore vectorStore,
    IEmbeddingProvider embeddings,
    ProductService products,
    ILogger<AiSearchService> logger)
{
    public async Task<AiSearchResponse> SearchAsync(string userQuery, int limit = 500)
    {
        var (analysis, searchQuery) = await openRouter.AnalyzeQueryAsync(userQuery);
        var ranker = new AiProductRanker(analysis, searchQuery);
        var queryVector = await embeddings.GetEmbeddingAsync(searchQuery);
        var candidates = await vectorStore.SearchWithScoreAsync(queryVector, Math.Clamp(limit, 120, 240));

        if (analysis.NamedReference.Length > 0)
        {
            var exactTitleMatches = await products.FindByTitlePhraseAsync(analysis.NamedReference, limit);
            var candidateIds = candidates.Select(candidate => candidate.product.Id).ToHashSet();
            candidates.AddRange(exactTitleMatches.Where(product => !candidateIds.Contains(product.Id))
                .Select(product => (product, 0f)));
        }

        var results = candidates
            .Select(candidate => (candidate.product, score: ranker.Score(candidate.product, candidate.score)))
            .Where(candidate => candidate.score.HasValue)
            .OrderByDescending(candidate => candidate.score)
            .ThenBy(candidate => candidate.product.Id)
            .Take(limit)
            .Select(candidate => candidate.product)
            .ToList();

        logger.LogInformation("AI search returned {Count} relevant products from {Candidates} candidates",
            results.Count, candidates.Count);

        return new AiSearchResponse { Products = results, Analysis = analysis };
    }
}
