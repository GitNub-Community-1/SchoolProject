using System.ComponentModel;
using System.Data.Common;
using Domain;
using Infrastructure;
using Microsoft.VisualBasic;

var categoryService = new CategoryService();
var productService = new ProductService();

while (true)
{
    System.Console.WriteLine("Choose operation: ");
    System.Console.WriteLine("1 - Add category");
    System.Console.WriteLine("2 - Add product");
    var a = Console.ReadLine();
    switch (a)
    {
        case "1":
            Category category = new Category();
            System.Console.WriteLine("Enter category name: ");
            var categoryName = Console.ReadLine();
            category.Name = categoryName;
            System.Console.WriteLine("Enter category description: ");
            var categoryDescription = Console.ReadLine();
            category.Description = categoryDescription;
            categoryService.AddCategory(category);
            break;
        case "2":
            Product product = new Product();
            System.Console.WriteLine("Enter category id of product: ");
            var categroyId = int.Parse(Console.ReadLine());
            product.CategoryId = categroyId;

            System.Console.WriteLine("Enter name of product: ");
            var productName = Console.ReadLine();
            product.Name = productName;

            System.Console.WriteLine("Enter description of product: ");
            var productDescription = Console.ReadLine();
            product.Description = productDescription;

            System.Console.WriteLine("Enter price of product: ");
            var productPrice = int.Parse(Console.ReadLine());
            product.Price = productPrice;
            productService.AddProduct(product);
            break;
        case "3":
            productService.ShowProducts();
            break;
        default:
            return;
    }
}
