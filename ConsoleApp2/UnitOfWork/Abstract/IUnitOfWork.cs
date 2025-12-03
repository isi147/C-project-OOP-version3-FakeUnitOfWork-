using ConsoleApp2.Services.Abstract;

namespace ConsoleApp2.UnitOfWork.Abstract;

public interface IUnitOfWork
{
    ICategoryService CategoryService { get; }
    IProductService ProductService { get; }
    IOrderService OrderService { get; }

}
