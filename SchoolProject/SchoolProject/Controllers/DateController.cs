using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.Models.DTOs;
using SchoolProject.Services.Interfaces;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DateController : ControllerBase
{
    private readonly IDateService _dateService;

    public DateController(IDateService dateService)
    {
        _dateService = dateService;
    }

    [HttpGet("current")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<DateInfoDto>>> GetCurrentDateInfo()
    {
        var response = await _dateService.GetCurrentDateInfoAsync();
        return Ok(response);
    }

    [HttpGet("school-year")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<SchoolYearInfoDto>>> GetSchoolYearInfo()
    {
        var response = await _dateService.GetSchoolYearInfoAsync();
        return Ok(response);
    }

    [HttpGet("holidays/upcoming")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<List<HolidayDto>>>> GetUpcomingHolidays([FromQuery] int days = 30)
    {
        var response = await _dateService.GetUpcomingHolidaysAsync(days);
        return Ok(response);
    }

    [HttpGet("server-time")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<DateTime>>> GetServerTime()
    {
        var response = await _dateService.GetServerTimeAsync();
        return Ok(response);
    }
}