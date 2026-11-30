using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SmartSearch.Data;
using SmartSearch.Models;
using SmartSearch.Models.Search;

namespace SmartSearch.Services.Product;

public class ProductService
{
    private static readonly StringComparer RussianNameOrder = StringComparer.Create(CultureInfo.GetCultureInfo("ru-RU"), false);
    private readonly AppDbContext _db;
    private readonly ProductPresentation _presentation;

    public ProductService(AppDbContext db, ProductPresentation presentation)
    {
        _db = db;
        _presentation = presentation;
    }

    public async Task<List<Models.Product>> GetAllAsync(int page = 1, int pageSize = 100)
    {
        return await _db.Products
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Models.Product?> GetByIdAsync(int id)
    {
        return await _db.Products.FindAsync(id);
    }

    public async Task<Models.Product?> GetByUniqIdAsync(string uniqId)
    {
        return await _db.Products.FirstOrDefaultAsync(p => p.UniqId == uniqId);
    }

    public Task<List<Models.Product>> FindByTitlePhraseAsync(string phrase, int limit)
    {
        var escaped = phrase.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
        return _db.Products.AsNoTracking()
            .Where(product => EF.Functions.ILike(product.Title, $"%{escaped}%", @"\"))
            .OrderBy(product => product.Id)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<List<Models.Product>> SearchAsync(
        string? query, CatalogSearchFilters filters, int limit = 200)
    {
        var q = FilterCatalog(filters);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var lower = query.ToLower();
            q = q.Where(p =>
                EF.Functions.ILike(p.Title, $"%{lower}%") ||
                EF.Functions.ILike(p.Description, $"%{lower}%") ||
                EF.Functions.ILike(p.Category, $"%{lower}%") ||
                EF.Functions.ILike(p.SubCategory1, $"%{lower}%") ||
                EF.Functions.ILike(p.SubCategory2, $"%{lower}%") ||
                EF.Functions.ILike(p.SubCategory3, $"%{lower}%") ||
                EF.Functions.ILike(p.Highlights, $"%{lower}%") ||
                EF.Functions.ILike(p.Breadcrumbs, $"%{lower}%"));
        }

        return await q.OrderBy(p => p.Id).Take(limit).ToListAsync();
    }

    private IQueryable<Models.Product> FilterCatalog(CatalogSearchFilters filters)
    {
        var q = _db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(filters.Category))
            q = q.Where(p => EF.Functions.ILike(p.Category, $"%{filters.Category}%"));

        if (!string.IsNullOrWhiteSpace(filters.SubCategory))
        {
            var subCategory = filters.SubCategory;
            var mapped = _presentation.FindSubCategories(subCategory);
            q = q.Where(p =>
                EF.Functions.ILike(p.SubCategory1, $"%{subCategory}%") ||
                EF.Functions.ILike(p.SubCategory2, $"%{subCategory}%") ||
                EF.Functions.ILike(p.SubCategory3, $"%{subCategory}%") ||
                mapped.Contains(p.SubCategory1) ||
                mapped.Contains(p.SubCategory2) ||
                mapped.Contains(p.SubCategory3));
        }

        if (!string.IsNullOrWhiteSpace(filters.SubCategory1))
        {
            var names = _presentation.MatchSubCategory(filters.SubCategory1.Trim());
            q = q.Where(p => names.Contains(p.SubCategory1));
        }
        if (!string.IsNullOrWhiteSpace(filters.SubCategory2))
        {
            var names = _presentation.MatchSubCategory(filters.SubCategory2.Trim());
            q = q.Where(p => names.Contains(p.SubCategory2));
        }
        if (!string.IsNullOrWhiteSpace(filters.SubCategory3))
        {
            var names = _presentation.MatchSubCategory(filters.SubCategory3.Trim());
            q = q.Where(p => names.Contains(p.SubCategory3));
        }
        if (filters.MinPrice is decimal minPrice)
            q = q.Where(p => p.Price >= minPrice);
        if (filters.MaxPrice is decimal maxPrice)
            q = q.Where(p => p.Price <= maxPrice);
        if (filters.MinRating is double minRating)
            q = q.Where(p => p.AvgRatings >= minRating);
        if (filters.MinRatingsCount is int minRatingsCount)
            q = q.Where(p => p.RatingsCount >= minRatingsCount);

        return q;
    }

    public async Task<List<string>> GetCategoriesAsync()
    {
        return await _db.Products
            .Select(p => p.Category)
            .Where(c => c != null && c != string.Empty)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<CatalogCategory>> GetSubCategoriesAsync(string? category)
    {
        var query = _db.Products.Where(p => p.Category != null && p.Category != string.Empty);
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category.Trim());

        var products = await query.Select(p => new { p.Category, p.SubCategory1, p.SubCategory2, p.SubCategory3 })
            .ToListAsync();
        return products.GroupBy(p => p.Category)
            .Select(group => new CatalogCategory(group.Key, group.Count(),
                BuildSubCategories(group.Select(p => new[] { p.SubCategory1, p.SubCategory2, p.SubCategory3 }), 0)))
            .OrderBy(category => category.Name, RussianNameOrder)
            .ToList();
    }

    private IReadOnlyList<CatalogSubCategory> BuildSubCategories(IEnumerable<string[]> paths, int level)
    {
        if (level == 3)
            return [];

        return paths.Where(path => !string.IsNullOrWhiteSpace(path[level]))
            .GroupBy(path => path[level])
            .Select(group => new CatalogSubCategory(group.Key, _presentation.TranslateSubCategory(group.Key) ?? group.Key,
                group.Count(), BuildSubCategories(group, level + 1)))
            .OrderBy(subCategory => subCategory.Name, RussianNameOrder)
            .ToList();
    }

    public async Task UpsertAsync(IEnumerable<Models.Product> products)
    {
        // Полностью очищаем таблицу
        _db.Products.RemoveRange(_db.Products);
        await _db.SaveChangesAsync();

        // Добавляем товары без Id из CSV
        foreach (var product in products)
        {
            var newProduct = new Models.Product
            {
                Title = product.Title,
                Description = product.Description,
                Category = product.Category,
                Price = product.Price,
                Images = product.Images,
                Url = product.Url,
                Pid = product.Pid,
                FormattedUrl = product.FormattedUrl,
                Currency = product.Currency,
                OriginalPrice = product.OriginalPrice,
                Discount = product.Discount,
                FAssured = product.FAssured,
                Highlights = product.Highlights,
                Seller = product.Seller,
                SellerRating = product.SellerRating,
                Specifications = product.Specifications,
                FormattedSpecifications = product.FormattedSpecifications,
                ReturnPolicy = product.ReturnPolicy,
                SubCategory1 = product.SubCategory1,
                SubCategory2 = product.SubCategory2,
                SubCategory3 = product.SubCategory3,
                Breadcrumbs = product.Breadcrumbs,
                CountryOfOrigin = product.CountryOfOrigin,
                GenericName = product.GenericName,
                ManufacturedBy = product.ManufacturedBy,
                AvgRatings = product.AvgRatings,
                ReviewsCount = product.ReviewsCount,
                RatingsCount = product.RatingsCount,
                UniqId = $"{product.UniqId}_{Guid.NewGuid()}", 
                ScrapedAt = product.ScrapedAt
            };

            await _db.Products.AddAsync(newProduct);
        }

        await _db.SaveChangesAsync();
    }
    public async Task<int> GetCountAsync()
    {
        return await _db.Products.CountAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return false;

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task DeleteAllAsync()
    {
        _db.Products.RemoveRange(_db.Products);
        await _db.SaveChangesAsync();
    }
}
