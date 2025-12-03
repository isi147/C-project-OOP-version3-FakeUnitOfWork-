using ConsoleApp2.Database;
using ConsoleApp2.Services;
using ConsoleApp2.Services.Abstract;
using ConsoleApp2.UnitOfWork.Abstract;

namespace ConsoleApp2.UnitOfWork.Concrets;

public class UnitOfWork : IUnitOfWork
{
    private readonly ShopDb _shopDb;

    public UnitOfWork(ShopDb shopDb)
    {
        _shopDb = shopDb;
    }

    public ICategoryService CategoryService => new CategoryService(_shopDb);

    public IProductService ProductService => new ProductService(_shopDb);

    public IOrderService OrderService => new OrderService(_shopDb);
}
