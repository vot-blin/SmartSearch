using System.ComponentModel.DataAnnotations;

namespace SmartSearch.Models.Search;

public sealed class CatalogSearchFilters : IValidatableObject
{
    public string? Category { get; set; }
    public string? SubCategory { get; set; }
    public string? SubCategory1 { get; set; }
    public string? SubCategory2 { get; set; }
    public string? SubCategory3 { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    [Range(0.0, 5.0)]
    public double? MinRating { get; set; }

    [Range(0, int.MaxValue)]
    public int? MinRatingsCount { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinPrice > MaxPrice)
            yield return new ValidationResult("Минимальная цена не может превышать максимальную", [nameof(MinPrice), nameof(MaxPrice)]);
    }
}
