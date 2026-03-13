using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController
{
    private readonly CategoryService _categoryService;
    public CategoriesController()
    {
        _categoryService = new();
    }

    [HttpPost]
    public string CreateCategory(Category category)
    {
        var result = _categoryService.AddCategory(category);

        return result;
    }
    [HttpGet]
    public string ShowCategory()
    {
        var result = _categoryService.ShowCategories();
        foreach (var item in result)
        {
            return $"ID: {item.Id}\nName: {item.Name}\nDescription: {item.Description}";
        }
        return "You don't have any categories";

    }
    [HttpPut]
    public string UpdateCategory(Category category)
    {
        var result = _categoryService.UpdateCategory(category);
        return result;
    }
    [HttpDelete]
    public string DeleteCategory(int id)
    {
        var result = _categoryService.DeleteCategory(id);
        return result;
    }
}
