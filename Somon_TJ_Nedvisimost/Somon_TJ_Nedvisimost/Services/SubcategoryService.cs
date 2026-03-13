using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Models;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

public class SubcategoryService(ApplicationDbContext context, IMapper mapper, IMemoryCache memoryCache) : ISubcategoryService
{
    public async Task<Response<SubcategoryDto>> AddSubcategoryAsync(SubcategoryCreatDto subcategory)
    {
          /*try
        {*/
        var ad = mapper.Map<Subcategory>(subcategory);
        context.Subcategories.Add(ad);
        await context.SaveChangesAsync();
        var result = mapper.Map<SubcategoryDto>(ad);
        memoryCache.Remove("subcategory_list");
        return new Response<SubcategoryDto>(HttpStatusCode.Created, "Sub Category created successfully!", result);
        /*}*/
        /*catch (Exception ex)
        {
            return new Response<TodoItemDto>(HttpStatusCode.BadRequest, $"Error: {ex.Message}");
        }*/
    }

    public async Task<Response<string>> DeleteSubcategoryAsync(int id)
    {
        /*try
        {*/
        var subcategory = await context.Subcategories.FindAsync(id);
        if (subcategory == null)
            return new Response<string>(HttpStatusCode.NotFound, "Sub Category not found");

        context.Subcategories.Remove(subcategory);
        await context.SaveChangesAsync();
        
        memoryCache.Remove($"subcategory_{id}");
        memoryCache.Remove("subcategory_list");
        
        return new Response<string>(HttpStatusCode.OK, "Sub Category deleted successfully!");

        /*catch (Exception ex)
            {
                return new Response<string>(HttpStatusCode.BadRequest, $"Error: {ex.Message}");
            }*/ 
    }

    public async Task<Response<List<SubcategoryDto>>> GetSubcategoryAsync(SubcategoryFilter filter)
    {
          /*try
        {*/
        const string cacheKey = "subcategory_list";
        
        if (memoryCache.TryGetValue(cacheKey, out Response<List<SubcategoryDto>>? cachedResponse))
        {
            return cachedResponse!;
        }
        
        var query = context.Subcategories
            .AsQueryable();
            
        if (filter.Id.HasValue)
        {
            query = query.Where(x => x.Id == filter.Id.Value);
        }
        if (!string.IsNullOrEmpty(filter.Title))
        {
            query = query.Where(x => x.Title.Contains(filter.Title));
        }
         if (filter.MainCategoryId.HasValue)
        {
            query = query.Where(x => x.MainCategoryId == filter.MainCategoryId);
        }
         if (filter.Category.HasValue)
        {
            query = query.Where(x => x.Category == filter.Category);
        }
         if (filter.Section.HasValue)
        {
            query = query.Where(x => x.Section == filter.Section);
        }

        var subcategory = await query.ToListAsync();
        var result = mapper.Map<List<SubcategoryDto>>(subcategory);
        var response = new Response<List<SubcategoryDto>>
        {
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Sub Category retrieved successfully!",         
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

    public async Task<Response<SubcategoryDto>> GetSubcategoryByIdAsync(int id)
    {
        /*try
        {*/
        string cacheKey = $"subcategory_{id}";
        
        if (memoryCache.TryGetValue(cacheKey, out Response<SubcategoryDto>? cachedResponse))
        {
            return cachedResponse!;
        }
        
        var subcategory = await context.MainCategories.FirstOrDefaultAsync(a => a.Id == id);
        if (subcategory == null)
            return new Response<SubcategoryDto>(HttpStatusCode.NotFound, "Sub Category not found");
            
        var result = mapper.Map<SubcategoryDto>(subcategory);
        var response = new Response<SubcategoryDto>(HttpStatusCode.OK, "Sub Category retrieved successfully!", result);
        
        var cacheEntryOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
        memoryCache.Set(cacheKey, response, cacheEntryOptions);
        
        return response;
        
        /*catch (Exception ex)
        {
            return new Response<TodoItemDto>(HttpStatusCode.BadRequest, $"Error: {ex.Message}");
        }*/
    }

    public async Task<Response<SubcategoryDto>> UpdateSubcategoryAsync(SubcategoryDto subcategory)
    {
         /*try
       {*/
          var check = await context.Subcategories.FindAsync(subcategory.Id);
        if (check == null)
            return new Response<SubcategoryDto>(HttpStatusCode.NotFound, "Sub Categpry not found");
            
        check.Title = subcategory.Title;
        check.MainCategoryId = subcategory.MainCategoryId;
        check.Category = subcategory.Category;
        check.Section = subcategory.Section;
        await context.SaveChangesAsync();
        var result = mapper.Map<SubcategoryDto>(check);
        
        
        memoryCache.Remove($"subcategory_{subcategory.Id}");
        memoryCache.Remove("subcategory_list");
        
        return new Response<SubcategoryDto>(HttpStatusCode.OK, "Sub Category updated successfully!", result);
        /*}*/
        /*catch (Exception ex)
        {
            return new Response<TodoItemDto>(HttpStatusCode.BadRequest, $"Error: {ex.Message}");
        }*/
    }
}