using ConsoleApp2.Database;
using ConsoleApp2.Exceptions;
using ConsoleApp2.Models;
using ConsoleApp2.Services;
using ConsoleApp2.UnitOfWork.Concrets;

class Program
{


    static void Main(string[] args)
    {
        try
        {
            UnitOfWork unitOfWork = new UnitOfWork(new ShopDb());

            Category category1 = new Category { Id = 1, Name = "Electronics" };
            unitOfWork.CategoryService.Add(category1);
            Product product1 = new Product { Id = 1, Name = "Laptop", Price = 1200.00m, Category = category1 };
            unitOfWork.ProductService.Add(product1);

        }
        catch (NotFoundException ex)
        {
            Console.WriteLine(ex);
        }
        catch (IdCheckException ex)
        {
            Console.WriteLine(ex);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }

    }
}