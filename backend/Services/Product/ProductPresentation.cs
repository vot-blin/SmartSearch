using System.Text.Json;
using SmartSearch.Models;
using CatalogProduct = SmartSearch.Models.Product;

namespace SmartSearch.Services.Product;

public sealed class ProductPresentation
{
    private readonly Dictionary<string, string> _subCategories;

    public ProductPresentation(IWebHostEnvironment environment)
    {
        var dictionaryPath = Path.Combine(environment.ContentRootPath, "catalog-subcategories.ru.json");
        var translations = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(dictionaryPath))
            ?? throw new InvalidDataException("Catalog subcategory translations must contain a JSON object");
        _subCategories = new Dictionary<string, string>(translations, StringComparer.OrdinalIgnoreCase);
    }

    public string? TranslateSubCategory(string value) => _subCategories.GetValueOrDefault(value);

    public string[] FindSubCategories(string? term) =>
        string.IsNullOrWhiteSpace(term)
            ? []
            : _subCategories.Where(pair => pair.Value.Contains(term.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(pair => pair.Key).ToArray();

    public string[] MatchSubCategory(string value)
    {
        var original = _subCategories.Keys.FirstOrDefault(key => key.Equals(value, StringComparison.OrdinalIgnoreCase));
        return original is not null
            ? [original]
            : _subCategories.Where(pair => pair.Value.Equals(value, StringComparison.OrdinalIgnoreCase))
                .Select(pair => pair.Key).Append(value).ToArray();
    }

    public CatalogProduct Apply(CatalogProduct product)
    {
        var response = product.CopyForResponse();
        response.SubCategory1Ru = TranslateSubCategory(product.SubCategory1);
        response.SubCategory2Ru = TranslateSubCategory(product.SubCategory2);
        response.SubCategory3Ru = TranslateSubCategory(product.SubCategory3);
        return response;
    }

    public CatalogProduct WithDetails(CatalogProduct product)
    {
        var images = ParseJson<string[]>(product.Images)
            ?? product.Images.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var features = product.Highlights.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var attributes = ParseJson<Dictionary<string, JsonElement>>(product.Specifications) ?? [];

        var response = Apply(product);
        response.Details = new ProductDetails(
            images.Where(image => Uri.TryCreate(image, UriKind.Absolute, out var url) &&
                (url.Scheme == Uri.UriSchemeHttps || url.Scheme == Uri.UriSchemeHttp))
                .Distinct(StringComparer.Ordinal).ToArray(),
            features.Distinct(StringComparer.Ordinal).ToArray(),
            attributes.Where(pair => !string.IsNullOrWhiteSpace(pair.Key) &&
                    pair.Value.ValueKind != JsonValueKind.Null && !string.IsNullOrWhiteSpace(pair.Value.ToString()))
                .ToDictionary());
        return response;
    }

    private static T? ParseJson<T>(string text) where T : class
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        try
        {
            return JsonSerializer.Deserialize<T>(text);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
