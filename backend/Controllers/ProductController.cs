using Microsoft.AspNetCore.Mvc;
using SmartSearch.Models.Search;
using SmartSearch.Services.Product;

namespace SmartSearch.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly ProductService _products;
    private readonly ProductPresentation _presentation;

    public ProductController(ProductService products, ProductPresentation presentation)
    {
        _products = products;
        _presentation = presentation;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        var results = await _products.GetAllAsync(page, pageSize);
        var products = results.Select(_presentation.Apply);
        var total = await _products.GetCountAsync();
        var totalPages = (int)Math.Ceiling((double)total / pageSize);
        return Ok(new { products, total, page, pageSize, totalPages });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _products.GetByIdAsync(id);
        if (product == null) return NotFound(new { message = "Товар не найден" });
        return Ok(_presentation.WithDetails(product));
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery] CatalogSearchFilters filters,
        [FromQuery] int limit = 200)
    {
        var products = await _products.SearchAsync(q, filters, limit);

        return Ok(new { products = products.Select(_presentation.Apply), total = products.Count, limit });
    }
    
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _products.GetCategoriesAsync();
        return Ok(new { categories });
    }

    [HttpGet("subcategories")]
    public async Task<IActionResult> GetSubCategories([FromQuery] string? category)
    {
        var categories = await _products.GetSubCategoriesAsync(category);
        return Ok(new { categories });
    }
}
