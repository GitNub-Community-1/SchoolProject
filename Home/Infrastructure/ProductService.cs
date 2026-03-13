using System;
using Dapper;
using Domain;

namespace Infrastructure;

public class ProductService : IProductService
{
    private readonly DbContext _context;
    public ProductService()
    {
        _context = new DbContext();
    }
    public void AddProduct(Product product)
    {
        using var conn = _context.GetConnection();
        conn.Open();

        string query = "insert into products(categoryid, name, description, price) values(@categoryid, @name, @description, @price)";
        conn.Execute(query, new { product.CategoryId, product.Name, product.Description, product.Price });
    }

    public void DeleteProduct(int id)
    {
        throw new NotImplementedException();
    }

    public void GetByCategory(string categoryName)
    {
        throw new NotImplementedException();
    }

    public void GetById(int id)
    {
        throw new NotImplementedException();
    }

    public void ShowProducts()
    {
        using var conn = _context.GetConnection();
        conn.Open();
        string query = "select p.name pr, c.name cr from products p join categories c on p.categoryid=c.id";
        var list = conn.Query(query).ToList();
        foreach (var item in list)
        {
            System.Console.WriteLine($"{item.pr}-{item.cr}");
        }
    }

    public void UpdateProduct(int id)
    {
        throw new NotImplementedException();
    }
}


