using Models;
using WebAPIWithJWTAndIdentity.Response;

public interface IReportLogService
{
    public Task<Response<List<ReportLog>>> GetReportLogAsync();
}