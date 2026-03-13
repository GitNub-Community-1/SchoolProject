using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPIWithJWTAndIdentity.Response;

[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly IListingService listingService;

    public ListingsController(IListingService listingService)
    {
        this.listingService = listingService;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] ListingCreatDto listing)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim)) return StatusCode(401, new Response<string>(HttpStatusCode.Unauthorized, "Unauthorized"));
        if (!int.TryParse(userIdClaim, out var userId)) return StatusCode(400, new Response<string>(HttpStatusCode.BadRequest, "Invalid user id"));

        listing.UserId = userId;
        var result = await listingService.AddListingAsync(listing, userId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ListingFilterDto filter)
    {
        var result = await listingService.GetListingAsync(filter);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await listingService.GetListingByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> Update([FromBody] ListingDto listing)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim)) return StatusCode(401, new Response<string>(HttpStatusCode.Unauthorized, "Unauthorized"));
        if (!int.TryParse(userIdClaim, out var userId)) return StatusCode(400, new Response<string>(HttpStatusCode.BadRequest, "Invalid user id"));

        var result = await listingService.UpdateListingAsync(listing, userId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Moderator")]
    public async Task<IActionResult> Delete(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim)) return StatusCode(401, new Response<string>(HttpStatusCode.Unauthorized, "Unauthorized"));
        if (!int.TryParse(userIdClaim, out var userId)) return StatusCode(400, new Response<string>(HttpStatusCode.BadRequest, "Invalid user id"));

        var result = await listingService.DeleteListingAsync(id, userId);
        return StatusCode(result.StatusCode, result);
    }
}
