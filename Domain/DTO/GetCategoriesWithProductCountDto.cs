using System;

namespace Domain.DTO;

public class GetCategoriesWithProductCountDto
{
    public string CategoryName { get; set; }
    public int Count { get; set; }
}
