using System;
using Domain.DTO;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICategoryService
{
    List<Category> GetCategories();
    int CreateCategory(Category category);
    int UpdateCategory(Category category);
    int DeleteCategory(int id);
    List<GetCategoriesWithProductCountDto> GetCategoriesWithProductCount();
    int ChangePriceByCategory(int categoryId);
}
