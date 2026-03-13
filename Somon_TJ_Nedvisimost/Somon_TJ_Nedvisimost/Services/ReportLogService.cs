using System.Net;
using Microsoft.EntityFrameworkCore;
using Models;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

public class ReportLogService(ApplicationDbContext context) : IReportLogService
{
    public async Task<Response<List<ReportLog>>> GetReportLogAsync()
    {
        var reportLog = await context.ReportLogs.ToListAsync();
        return new Response<List<ReportLog>>
        {
            StatusCode = (int)HttpStatusCode.OK,
            Message = "ReportLog retrieved successfully!",         
            Data = reportLog
        };
    }
}