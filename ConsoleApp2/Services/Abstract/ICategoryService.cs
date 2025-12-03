using ConsoleApp2.Models;

namespace ConsoleApp2.Services.Abstract;

public interface ICategoryService : IService<Category>
{
    public Category GetByName(string name);
}
