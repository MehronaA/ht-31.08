using System;
using Infrastructure.Data;
using Domain.Entities;
using Dapper;
using Infrastructure.Interfaces;
using Domain.DTO;

namespace Infrastructure.Services;

public class MarketService : IMarketService
{
    private readonly DataContext _context = new();
    public List<Market> GetMarkets()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from markets";
        List<Market> markets = connection.Query<Market>(cmd).ToList();
        return markets;
    }
    public int CreateMarket(Market market)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into markets(name,address,dateCreated) values(@name,@address,@dateCreated)";
        var result = connection.Execute(cmd, market);
        return result;
    }
    public int UpdateMarket(Market market)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update markets set name=@name, address=@address,dateCreated=@dateCreated  where id=@id";
        var result = connection.Execute(cmd, market);
        return result;
    }
    public int DeleteMarket(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete markets where id=@id";
        var result = connection.Execute(cmd, new { id });
        return result;
    }
    public List<MarketQuantitySumDto> marketSum()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"SELECT m.id AS market_id,
                m.name AS market_name,
                SUM(p.price * p.quantity) AS total_value
                FROM markets m
                JOIN products p ON m.id = p.marketId
                GROUP BY m.id, m.name
                ORDER BY total_value DESC;";
        List<MarketQuantitySumDto> market = connection.Query<MarketQuantitySumDto>(cmd).ToList();
        return market;
    }
    public List<Market> MarketWithMinPrice()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"SELECT m.id, m.name, SUM(p.price * p.quantity) AS total_value
FROM markets m
JOIN products p ON m.id = p.marketId
GROUP BY m.id, m.name
ORDER BY total_value ASC
LIMIT 1;";
        List<Market> markets = connection.Query<Market>(cmd).ToList();
        return markets;
    }
    
    
    
}
