using System;
using Domain;

namespace Infrastructure;

public interface IProductService
{
    public void AddProduct(Product product);
    public void ShowProducts();
    public void UpdateProduct(int id);
    public void DeleteProduct(int id);
    public void GetByCategory(string categoryName);
    public void GetById(int id);
}
