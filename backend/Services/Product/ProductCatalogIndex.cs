using SmartSearch.Infrastructure.Embeddings;
using SmartSearch.Services.Vector;

namespace SmartSearch.Services.Product;

public sealed class ProductCatalogIndex(
    ProductService products,
    IVectorStore vectorStore,
    IEmbeddingProvider embeddings,
    ILogger<ProductCatalogIndex> logger)
{
    public async Task<int> IndexAsync(bool force = false)
    {
        var count = await products.GetCountAsync();
        if (count == 0)
            throw new InvalidOperationException("The product catalog is empty");

        if (!force && await vectorStore.GetPointsCountAsync() == count)
            return count;

        var catalog = await products.GetAllAsync(page: 1, pageSize: count);
        var texts = catalog.Select(product =>
            string.Join(' ', product.Title, product.Title, product.Breadcrumbs, product.Category,
                product.Description, product.Description == product.Highlights ? "" : product.Highlights,
                product.FormattedSpecifications));
        var vectors = await embeddings.GetEmbeddingsAsync(texts);
        var indexed = catalog.Zip(vectors, (product, vector) => (product, vector)).ToList();
        await vectorStore.IndexProductsAsync(indexed);

        var indexedCount = await vectorStore.GetPointsCountAsync();
        if (indexedCount != count)
            throw new InvalidOperationException($"Expected {count} products in the index, found {indexedCount}");

        logger.LogInformation("Indexed {Count} catalog products", count);
        return count;
    }
}
