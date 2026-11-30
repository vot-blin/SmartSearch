namespace SmartSearch.Models.Search;

public sealed record CatalogCategory(string Name, int Count, IReadOnlyList<CatalogSubCategory> SubCategories);

public sealed record CatalogSubCategory(string Value, string Name, int Count, IReadOnlyList<CatalogSubCategory> Children);
