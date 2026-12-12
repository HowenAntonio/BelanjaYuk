using BelanjaYuk.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BelanjaYuk.Controllers;

[ApiController]
[Route("api/v1/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        return Ok(
            await _service.GetCategoriesAsync());
    }
}