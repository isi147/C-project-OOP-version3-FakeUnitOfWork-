using ConsoleApp2.Database;
using ConsoleApp2.Models;
using ConsoleApp2.Services.Abstract;

namespace ConsoleApp2.Services;

public class ProductService : BaseService,IProductService
{
    public ProductService(ShopDb shopDb) : base(shopDb)
    {
    }

    public void Add(Product item)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public List<Product> GetAll()
    {
        throw new NotImplementedException();
    }

    public Product GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Product Update(Product item)
    {
        throw new NotImplementedException();
    }
}
