using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebAPIWithJWTAndIdentity.Response;

[ApiController]
[Route("api/[controller]")]
public class MainCategoriesController : ControllerBase
{
    private readonly IMainCategoryService mainCategoryService;

    public MainCategoriesController(IMainCategoryService mainCategoryService)
    {
        this.mainCategoryService = mainCategoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] MainCategoryFilter filter)
    {
        var result = await mainCategoryService.GetMainCategoryAsync(filter);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await mainCategoryService.GetMainCategoryByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] MainCategoryCreatDto dto)
    {
        var result = await mainCategoryService.AddMainCategoryAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update([FromBody] MainCategoryDto dto)
    {
        var result = await mainCategoryService.UpdateAdvertisementAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await mainCategoryService.DeleteMainCategoryAsync(id);
        return StatusCode(result.StatusCode, result);
    }
}
