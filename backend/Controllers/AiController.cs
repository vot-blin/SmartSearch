using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSearch.Models.Search;
using SmartSearch.Services.Ai;
using SmartSearch.Services.Product;

namespace SmartSearch.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize]
public class AiController(AiSearchService aiSearch, ProductPresentation presentation) : ControllerBase
{
    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] AiSearchRequest req)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(req.Query))
            return BadRequest(new { message = "Запрос не может быть пустым" });

        var limit = req.Limit > 0 ? Math.Min(req.Limit, 500) : 500;
        var result = await aiSearch.SearchAsync(req.Query, limit);
        result.Products = result.Products.Select(presentation.Apply).ToList();
        return Ok(result);
    }
}
