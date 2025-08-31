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

    public List<GetMarketsTotalCostDto> GetMarketsTotalCost()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"SELECT m.id, m.name,
                SUM(p.price * p.quantity) AS totalcost
                FROM markets m
                JOIN products p ON m.id = p.marketId
                GROUP BY m.id, m.name
                ORDER BY totalcost DESC;";
        return connection.Query<GetMarketsTotalCostDto>(cmd).ToList();
    }

    public Market? GetMarketWithMinTotalCost()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"SELECT m.id, m.name, m.address, m.datecreated, SUM(p.price * p.quantity) AS total_value
                    FROM markets m
                    JOIN products p ON m.id = p.marketId
                    GROUP BY m.id, m.name, m.address, m.datecreated
                    ORDER BY total_value ASC
                    LIMIT 1;";
        
        var market = connection.QueryFirstOrDefault<Market>(cmd);
        return market;
    }
}
