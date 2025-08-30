using System;
using Domain.Entities;
using Dapper;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Domain.DTO;
using System.Runtime.InteropServices;

namespace Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly DataContext _context = new();
    public List<Product> GetProducts()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from products";
        List<Product> products = connection.Query<Product>(cmd).ToList();
        return products;
    }
    public int CreateProduct(Product product)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into products(name,price,categoryId,marketID,quantity,dateCreated) values(@name,@price,@categoryId,@marketID,@quantity,@dateCreated)";
        var result = connection.Execute(cmd, product);
        return result;
    }
    public int UpdateProduct(Product product)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update products set name=@name,price=@price,categoryId=@categoryId,marketID=@marketID,quantity=@quantity, dateCreated=@dateCreated where id=@id";
        var result = connection.Execute(cmd, product);
        return result;
    }
    public int DeleteProduct(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete products where id=@id";
        var result = connection.Execute(cmd, new { id });
        return result;
    }
    public List<ProductCategoryMarketDto> ProductCategoryMarkets()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select p.name,c.name, m.name 
                from categories c
                join products as p on p.categoryId=c.id
                join markets as m on m.id=p.marketId";
        List<ProductCategoryMarketDto> products = connection.Query<ProductCategoryMarketDto>(cmd).ToList();
        return products;
    }
    public List<Product> ProductsOverMin()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"SELECT * FROM products
                    WHERE quantity > (SELECT MIN(quantity) FROM products);";
        List<Product> products = connection.Query<Product>(cmd).ToList();
        return products;
    }
    


}
