using System;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Domain.Entities;
using Dapper;
using Domain.DTO;

namespace Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly DataContext _context = new();
    public List<Category> GetCategories()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from categories";
        List<Category> categories = connection.Query<Category>(cmd).ToList();
        return categories;
    }
    public int CreateCategory(Category category)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into categories(name,dateCreated) values(@name,@dateCreated)";
        var result = connection.Execute(cmd, category);
        return result;
    }
    public int UpdateCategory(Category category)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update categories set name=@name, dateCreated=@dateCreated where id=@id";
        var result = connection.Execute(cmd, category);
        return result;
    }
    public int DeleteCategory(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete categories where id=@id";
        var result = connection.Execute(cmd, new { id });
        return result;
    }
    public List<CategoryNameAndCoutnDto> categoryAndCount()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @$"select c.name, count(p.id) from categories c 
                    join products as p on p.categoryId=c.id
                    group by c.name";
        List<CategoryNameAndCoutnDto> categoryCount = connection.Query<CategoryNameAndCoutnDto>(cmd).ToList();
        return categoryCount;
    }
    public List<Category> ChangePriceByCategory(string category)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"UPDATE products
                    SET price = price * 1.10
                    WHERE categoryId = (
                    select id from categories
                    where name=@category)";
        List<Category> priceChange = connection.Query<Category>(cmd, new { category }).ToList();
        return priceChange;
    }
    


}
