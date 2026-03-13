using Domain.DTOs;
using Infrastructure.Interfaces;
using Infrastructure.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;
[ApiController]
[Route("api/[controller]")]

public class CategoryController(ICategoryService service): ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await service.GetCategories();
        return Ok(categories);
    }

    [HttpPost]
    public Task<Response<CategoryDto>> CreateCategory([FromBody] CategoryDto category)
    {
        return service.AddCategory(category);
    } 
}