using ConsoleApp2.Database;
using ConsoleApp2.Models;
using ConsoleApp2.Services.Abstract;

namespace ConsoleApp2.Services;

public class OrderService : BaseService, IOrderService
{
    public OrderService(ShopDb shopDb) : base(shopDb)
    {
    }

    public void Add(Order item)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public List<Order> GetAll()
    {
        throw new NotImplementedException();
    }

    public Order GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Order Update(Order item)
    {
        throw new NotImplementedException();
    }
}
