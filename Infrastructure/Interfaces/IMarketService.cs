using System;
using Domain.DTO;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IMarketService
{
    List<Market> GetMarkets();
    int CreateMarket(Market market);
    int UpdateMarket(Market market);
    int DeleteMarket(int id);
    List<GetMarketsTotalCostDto> GetMarketsTotalCost();
    Market? GetMarketWithMinTotalCost();
}
