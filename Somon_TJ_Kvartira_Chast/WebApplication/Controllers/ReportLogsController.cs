using Microsoft.AspNetCore.Mvc;
using WebAPIWithJWTAndIdentity.Response;

[ApiController]
[Route("api/[controller]")]
public class ReportLogsController : ControllerBase
{
    private readonly IReportLogService reportLogService;

    public ReportLogsController(IReportLogService reportLogService)
    {
        this.reportLogService = reportLogService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await reportLogService.GetReportLogAsync();
        return StatusCode(result.StatusCode, result);
    }
}
