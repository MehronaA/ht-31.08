using System;

namespace Domain.DTO;

public class GetMarketsTotalCostDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal TotalCost { get; set; }        
}
