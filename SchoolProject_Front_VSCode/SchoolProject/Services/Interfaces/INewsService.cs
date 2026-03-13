using FinanceHelper.Models.Entities;
using SchoolProject.Models.DTOs;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services.Interfaces;

public interface INewsService
{
    // Новости
    Task<Response<PagedResult<NewsDto>>> GetNewsAsync(int page = 1, int pageSize = 10);
    Task<Response<NewsDto>> GetNewsByIdAsync(int id);
    Task<Response<NewsDto>> CreateNewsAsync(CreateNewsDto dto, int authorId);
    Task<Response<NewsDto>> UpdateNewsAsync(int id, UpdateNewsDto dto, int authorId);
    Task<Response<bool>> DeleteNewsAsync(int id, int authorId);
    Task<Response<bool>> PinNewsAsync(int id, bool isPinned);
    
    // Объявления
    Task<Response<PagedResult<AnnouncementDto>>> GetAnnouncementsAsync(int page = 1, int pageSize = 10, bool onlyActive = true);
    Task<Response<AnnouncementDto>> GetAnnouncementByIdAsync(int id);
    Task<Response<AnnouncementDto>> CreateAnnouncementAsync(CreateAnnouncementDto dto, int authorId);
    Task<Response<AnnouncementDto>> UpdateAnnouncementAsync(int id, UpdateAnnouncementDto dto, int authorId);
    Task<Response<bool>> DeleteAnnouncementAsync(int id, int authorId);
    Task<Response<bool>> MarkAsUrgentAsync(int id, bool isUrgent);
    
    // Категории
    Task<Response<List<NewsCategoryDto>>> GetCategoriesAsync();
}