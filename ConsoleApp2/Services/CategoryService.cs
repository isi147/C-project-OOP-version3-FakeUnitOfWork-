using ConsoleApp2.Database;
using ConsoleApp2.Exceptions;
using ConsoleApp2.Models;
using ConsoleApp2.Services.Abstract;

namespace ConsoleApp2.Services;

public class CategoryService : BaseService, ICategoryService
{
    public CategoryService(ShopDb shopDb) : base(shopDb)
    {
    }

    public void Add(Category item)
    {
        _shopDb.categories.Add(item);
    }

    public void Delete(int id)
    {
        var category = _shopDb.categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
        {
            throw new NotFoundException("Category not found");
        }
        _shopDb.categories.Remove(category);
    }

    public List<Category> GetAll()
    {
        return _shopDb.categories;
    }

    public Category GetById(int id)
    {
        var category = _shopDb.categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
        {
            throw new NotFoundException("Category not found");
        }
        return category;
    }

    public Category GetByName(string name)
    {
        var category = _shopDb.categories.FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
        if (category == null)
        {
            throw new NotFoundException("Category not found");
        }
        return category;
    }

    public Category Update(Category item)
    {
        var category = _shopDb.categories.FirstOrDefault(c => c.Id == item.Id);
        if (category == null)
        {
            throw new NotFoundException("Category not found");
        }
        category.Name = item.Name;
        category.Description = item.Description;
        return category;
    }
}
