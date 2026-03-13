using FinanceHelper.Models.Dtos;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public interface ICategoryService
{
    public  Task<Response<List<CategoryDto>>> GetCategoryAsync(int UserId);
    public  Task<Response<CategoryDto>> AddCategoryAsync(CreatCategoryDto category, int UserId);
    public  Task<Response<CategoryDto>> UpdateCategoryAsync(CategoryDto category);
    public Task<Response<string>> DeleteCategoryAsync(int id);
    public  Task<Response<CategoryDto>> GetCategoryByIdAsync(int id);
}