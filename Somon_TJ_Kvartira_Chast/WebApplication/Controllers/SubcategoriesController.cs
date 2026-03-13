using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebAPIWithJWTAndIdentity.Response;

[ApiController]
[Route("api/[controller]")]
public class SubcategoriesController : ControllerBase
{
    private readonly ISubcategoryService subcategoryService;

    public SubcategoriesController(ISubcategoryService subcategoryService)
    {
        this.subcategoryService = subcategoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] SubcategoryFilter filter)
    {
        var result = await subcategoryService.GetSubcategoryAsync(filter);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await subcategoryService.GetSubcategoryByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] SubcategoryCreatDto dto)
    {
        var result = await subcategoryService.AddSubcategoryAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update([FromBody] SubcategoryDto dto)
    {
        var result = await subcategoryService.UpdateSubcategoryAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await subcategoryService.DeleteSubcategoryAsync(id);
        return StatusCode(result.StatusCode, result);
    }
}
