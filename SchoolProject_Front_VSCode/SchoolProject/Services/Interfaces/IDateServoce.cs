using SchoolProject.Models.DTOs;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services.Interfaces;

public interface IDateService
{
    Task<Response<DateInfoDto>> GetCurrentDateInfoAsync();
    Task<Response<SchoolYearInfoDto>> GetSchoolYearInfoAsync();
    Task<Response<List<HolidayDto>>> GetUpcomingHolidaysAsync(int days = 30);
    Task<Response<DateTime>> GetServerTimeAsync();
}