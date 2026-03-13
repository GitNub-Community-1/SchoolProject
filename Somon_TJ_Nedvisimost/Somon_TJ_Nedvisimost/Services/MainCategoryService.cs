using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Models;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

public class MainCategoryService(ApplicationDbContext context, IMapper mapper, IMemoryCache memoryCache) : IMainCategoryService
{
    public async Task<Response<MainCategoryDto>> AddMainCategoryAsync(MainCategoryCreatDto mainCategory)
    {
         /*try
        {*/
        var ad = mapper.Map<MainCategory>(mainCategory);
        context.MainCategories.Add(ad);
        await context.SaveChangesAsync();
        var result = mapper.Map<MainCategoryDto>(ad);
        
        // Инвалидируем кеш списка объявлений
        memoryCache.Remove("maincategory_list");
        
        return new Response<MainCategoryDto>(HttpStatusCode.Created, "Main Category created successfully!", result);
        /*}*/
        /*catch (Exception ex)
        {
            return new Response<TodoItemDto>(HttpStatusCode.BadRequest, $"Error: {ex.Message}");
        }*/
    }

    public async Task<Response<string>> DeleteMainCategoryAsync(int id)
    {
        /*try
        {*/
        var mainCategory = await context.MainCategories.FindAsync(id);
        if (mainCategory == null)
            return new Response<string>(HttpStatusCode.NotFound, "Main Category not found");

        context.MainCategories.Remove(mainCategory);
        await context.SaveChangesAsync();
        
        memoryCache.Remove($"maincategory_{id}");
        memoryCache.Remove("maincategory_list");
        
        return new Response<string>(HttpStatusCode.OK, "Main Category deleted successfully!");

        /*catch (Exception ex)
            {
                return new Response<string>(HttpStatusCode.BadRequest, $"Error: {ex.Message}");
            }*/ 
    }

    public async Task<Response<List<MainCategoryDto>>> GetMainCategoryAsync(MainCategoryFilter filter)
    {
         /*try
        {*/
        const string cacheKey = "maincategory_list";
        
        if (memoryCache.TryGetValue(cacheKey, out Response<List<MainCategoryDto>>? cachedResponse))
        {
            return cachedResponse!;
        }
        
        var query = context.MainCategories
            .AsQueryable();
            
        if (filter.Id.HasValue)
        {
            query = query.Where(x => x.Id == filter.Id.Value);
        }
        if (!string.IsNullOrEmpty(filter.Name))
        {
            query = query.Where(x => x.Name.Contains(filter.Name));
        }

        var maincategory = await query.ToListAsync();
        var result = mapper.Map<List<MainCategoryDto>>(maincategory);
        var response = new Response<List<MainCategoryDto>>
        {
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Main Category retrieved successfully!",         
            Data = result
        };
        
        var cacheEntryOptions = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(10));
        memoryCache.Set(cacheKey, response, cacheEntryOptions);
        
        return response;
        /*}*/
        /*catch (Exception ex)
        {
            return new Response<List<TodoItemDto>>(HttpStatusCode.BadRequest, $"Error: {ex.Message}");
        }*/
    }

    public async Task<Response<MainCategoryDto>> GetMainCategoryByIdAsync(int id)
    {
        /*try
        {*/
        string cacheKey = $"maincategory_{id}";
        
        if (memoryCache.TryGetValue(cacheKey, out Response<MainCategoryDto>? cachedResponse))
        {
            return cachedResponse!;
        }
        
        var mainCategory = await context.MainCategories.FirstOrDefaultAsync(a => a.Id == id);
        if (mainCategory == null)
            return new Response<MainCategoryDto>(HttpStatusCode.NotFound, "Main Category not found");
            
        var result = mapper.Map<MainCategoryDto>(mainCategory);
        var response = new Response<MainCategoryDto>(HttpStatusCode.OK, "Main Category retrieved successfully!", result);
        
        var cacheEntryOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
        memoryCache.Set(cacheKey, response, cacheEntryOptions);
        
        return response;
        
        /*catch (Exception ex)
        {
            return new Response<TodoItemDto>(HttpStatusCode.BadRequest, $"Error: {ex.Message}");
        }*/
    }

    public async Task<Response<MainCategoryDto>> UpdateAdvertisementAsync(MainCategoryDto mainCategory)
    {
        /*try
       {*/
          var check = await context.MainCategories.FindAsync(mainCategory.Id);
        if (check == null)
            return new Response<MainCategoryDto>(HttpStatusCode.NotFound, "Main Categpry not found");
            
        check.Name = mainCategory.Name;
        await context.SaveChangesAsync();
        var result = mapper.Map<MainCategoryDto>(check);
        
        // Инвалидируем кеш
        memoryCache.Remove($"maincategory_{mainCategory.Id}");
        memoryCache.Remove("maincategory_list");
        
        return new Response<MainCategoryDto>(HttpStatusCode.OK, "Main Category updated successfully!", result);
        /*}*/
        /*catch (Exception ex)
        {
            return new Response<TodoItemDto>(HttpStatusCode.BadRequest, $"Error: {ex.Message}");
        }*/
    }
}