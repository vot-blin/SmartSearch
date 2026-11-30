using Microsoft.AspNetCore.Mvc;
using SmartSearch.Infrastructure.Embeddings;
using SmartSearch.Services.Product;
using SmartSearch.Services.Vector;

namespace SmartSearch.Controllers;

[ApiController]
[Route("api/vector")]
public class VectorController : ControllerBase
{
    private readonly IVectorStore _vectorStore;
    private readonly IEmbeddingProvider _embeddings;
    private readonly ProductCatalogIndex _catalogIndex;
    private readonly ProductPresentation _presentation;
    private readonly ILogger<VectorController> _logger;

    public VectorController(
        IVectorStore vectorStore,
        IEmbeddingProvider embeddings,
        ProductCatalogIndex catalogIndex,
        ProductPresentation presentation,
        ILogger<VectorController> logger)
    {
        _vectorStore = vectorStore;
        _embeddings = embeddings;
        _catalogIndex = catalogIndex;
        _presentation = presentation;
        _logger = logger;
    }

    [HttpPost("reindex")]
    public async Task<IActionResult> Reindex()
    {
        try
        {
            var count = await _catalogIndex.IndexAsync(force: true);
            return Ok(new { message = $"Reindexed {count} products", count });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Reindex failed");
            return StatusCode(500, new { message = "Indexing error", detail = ex.Message });
        }
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q, [FromQuery] int limit = 10)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest(new { message = "Parameter q is required" });

        var vector = await _embeddings.GetEmbeddingAsync(q);
        var results = await _vectorStore.SearchAsync(vector, limit);
        return Ok(new { products = results.Select(_presentation.Apply) });
    }

    [HttpGet("health")]
    public async Task<IActionResult> Health()
    {
        var healthy = await _vectorStore.IsHealthyAsync();
        var storeType = _vectorStore.GetType().Name;
        var count = await _vectorStore.GetPointsCountAsync();
        return Ok(new { healthy, storeType, pointsCount = count });
    }
}
