using System.Net;
using System.Net.Cache;
using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responses;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class CategoryService(ApplicationDbContext dbContext, IMapper mapper): ICategoryService
{
    public async Task<Response<CategoryDto>> AddCategory(CategoryDto category)
    {
        var ob = mapper.Map<Category>(category);
        dbContext.Categories.Add(ob);
        await dbContext.SaveChangesAsync();
        var aa = mapper.Map<CategoryDto>(ob);
        return new Response<CategoryDto>(HttpStatusCode.OK, "The category has been added", aa);
    }

    public async Task<CategoryDto> UpdateCategory(CategoryDto category)
    {
        var categoryToUpdate = await dbContext.Categories.FindAsync(category.Id);
        categoryToUpdate.Name = category.Name;
        categoryToUpdate.Description = category.Description;
        await dbContext.SaveChangesAsync();
        return mapper.Map<CategoryDto>(categoryToUpdate);
    }

    public Task<string> DeleteCategory(int categoryId)
    {
        dbContext.Categories.RemoveRange(dbContext.Categories.Where(c => c.Id == categoryId));
        return Task.FromResult("Removed successfully!");
    }

    public async Task<CategoryDto> GetCategory(int categoryId)
    {
        var category  = dbContext.Categories.Where(c => c.Id == categoryId);
        return mapper.Map<CategoryDto>(await category.FirstAsync());
    }

    public async Task<List<CategoryDto>> GetCategories()
    {
        var categories = await dbContext.Categories.ToListAsync();
        var result = mapper.Map<List<CategoryDto>>(categories);
        return result;
    }
}