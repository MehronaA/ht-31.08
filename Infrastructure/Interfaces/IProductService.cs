using System;
using Domain.DTO;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IProductService
{
    List<Product> GetProducts();
    int CreateProduct(Product product);
    int UpdateProduct(Product product);
    int DeleteProduct(int id);
    List<ProductCategoryMarketDto> ProductCategoryMarkets();
    List<Product> ProductsOverMin();

}
