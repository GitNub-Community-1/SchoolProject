using System;
using Domain;

namespace Infrastructure;

public interface ICategoryService
{
    public string AddCategory(Category category);
    public List<Category> ShowCategories();
    public string UpdateCategory(Category category);
    public string DeleteCategory(int id);
}
