using System;
using System.Reflection.Metadata.Ecma335;
using Dapper;
using Domain;
using Npgsql;

namespace Infrastructure;

public class CategoryService : ICategoryService
{
    private readonly DbContext _context;
    public CategoryService()
    {
        _context = new DbContext();
    }
    public string AddCategory(Category category)
    {
        using var conn = _context.GetConnection();
        conn.Open();
        string query = "insert into categories(name, description) values(@name, @description)";
        var result = conn.Execute(query, new { category.Name, category.Description });

        if (result == 0)
        {
            return "Something went wrong";
        }

        return "Created successfully";
    }

    public string DeleteCategory(int id)
    {
        using var conn = _context.GetConnection();
        conn.Open();
        string query = "delete from categories where id = @Id";
        var result = conn.Execute(query, new { id });
        if (result > 0)
        {
            return "Delete succefully!";
        }
        else
        {
            return "something went wrong";
        }
    }

    public List<Category> ShowCategories()
    {
        using var conn = _context.GetConnection();
        conn.Open();
        string query = "select * from categories;";
        var result = conn.Query<Category>(query).ToList();
        return result;
    }

    public string UpdateCategory(Category category)
    {
        using var conn = _context.GetConnection();
        conn.Open();
        string query = "update categories set name = @name,description = @description where id = @Id";
        var result = conn.Execute(query, new { category.Id,category.Name,category.Description });
        if (result > 0) 
        {
            return "Update succefully!";
        }
        else
        {
            return "something went wrong";
        }
    }
}
