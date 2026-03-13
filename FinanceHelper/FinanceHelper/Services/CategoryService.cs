using System.Net;
using AutoMapper;
using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

namespace Infrastructure.Services;

public class CategoryService(ApplicationDbContext context, IMapper mapper, IMemoryCache memoryCache) : ICategoryService
{
    public async Task<Response<List<CategoryDto>>> GetCategoryAsync(int userId)
    {
        string cacheKey = $"category_list_user_{userId}";

        if (memoryCache.TryGetValue(cacheKey, out Response<List<CategoryDto>>? cachedResponse))
            return cachedResponse!;

        // ЛОГИКА: Берем системные (UserId == null) ИЛИ те, что принадлежат юзеру
        var categories = await context.Categories
            .Where(c => c.IsSystem || c.UserId == userId) 
            .ToListAsync();

        var result = mapper.Map<List<CategoryDto>>(categories);
        var response = new Response<List<CategoryDto>>(HttpStatusCode.OK, "Success", result);

        memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(10));
        return response;
    }

    public async Task<Response<CategoryDto>> AddCategoryAsync(CreatCategoryDto categoryDto, int userId)
    {
        var category = mapper.Map<Category>(categoryDto);
        
        // ЧИКИ-БРИКИ: 
        category.Id = 0;              // База сама назначит ID (21, 22...)
        category.UserId = userId;     // Привязываем к юзеру
        category.IsSystem = false;    // Пользовательская категория не может быть системной

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var result = mapper.Map<CategoryDto>(category);
        memoryCache.Remove($"category_list_user_{userId}");

        return new Response<CategoryDto>(HttpStatusCode.Created, "Created successfully", result);
    }

    public async Task<Response<CategoryDto>> UpdateCategoryAsync(CategoryDto categoryDto, int userId)
    {
        var category = await context.Categories.FindAsync(categoryDto.Id);
        
        if (category == null) return new Response<CategoryDto>(HttpStatusCode.NotFound, "Not found");
        
        // Защита: нельзя менять чужую категорию или системную
        if (category.IsSystem || category.UserId != userId)
            return new Response<CategoryDto>(HttpStatusCode.Forbidden, "Access denied");

        category.Name = categoryDto.Name;
        category.Icon = categoryDto.Icon;
        category.Type = categoryDto.Type;
        category.ColorHex = categoryDto.ColorHex;

        await context.SaveChangesAsync();
        memoryCache.Remove($"category_list_user_{userId}");

        return new Response<CategoryDto>(HttpStatusCode.OK, "Updated", mapper.Map<CategoryDto>(category));
    }

    public async Task<Response<string>> DeleteCategoryAsync(int id, int userId)
    {
        var category = await context.Categories.FindAsync(id);
        
        if (category == null) return new Response<string>(HttpStatusCode.NotFound, "Not found");
        
        // Защита: нельзя удалять чужую или системную
        if (category.IsSystem || category.UserId != userId)
            return new Response<string>(HttpStatusCode.Forbidden, "Access denied");

        context.Categories.Remove(category);
        await context.SaveChangesAsync();

        memoryCache.Remove($"category_list_user_{userId}");
        return new Response<string>(HttpStatusCode.OK, "Deleted successfully");
    }
    public async Task<Response<CategoryDto>> GetCategoryByIdAsync(int id, int userId)
    {
        string cacheKey = $"category_{id}";
    
        if (memoryCache.TryGetValue(cacheKey, out Response<CategoryDto>? cachedResponse))
        {
            return cachedResponse!;
        }
    
        var category = await context.Categories.FindAsync(id);
        if (category == null)
            return new Response<CategoryDto>(HttpStatusCode.NotFound, "Not found");
    
        var result = mapper.Map<CategoryDto>(category);
        var response = new Response<CategoryDto>(HttpStatusCode.OK, "Success", result);
    
        memoryCache.Set(cacheKey, response, TimeSpan.FromMinutes(5));
        return response;
    }
}
