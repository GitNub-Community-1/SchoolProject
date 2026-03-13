using System.Net;
using Infastructure.Data;
using Microsoft.EntityFrameworkCore;
using Models;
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