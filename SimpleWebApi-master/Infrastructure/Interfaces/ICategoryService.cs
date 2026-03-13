using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Responses;

namespace Infrastructure.Interfaces;

public interface ICategoryService
{
    Task<Response<CategoryDto>> AddCategory(CategoryDto category);
    Task<CategoryDto> UpdateCategory(CategoryDto category);
    Task<string> DeleteCategory(int categoryId);
    Task<CategoryDto> GetCategory(int categoryId);
    Task<List<CategoryDto>> GetCategories();
}