using System;
using Domain.Entities;
using Dapper;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using System.Data;
using Domain.DTO;

namespace Infrastructure.Services;


public class UserService : IUserService
{
    private readonly DataContext _context = new();
    public List<User> GetUsers()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from users";
        List<User> users = connection.Query<User>(cmd).ToList();
        return users;
    }
    public int CreateUser(User user)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into users(fullname,email,phone,dateCreated) values(@fullname,@email,@phone,@dateCreated)";
        var result = connection.Execute(cmd, user);
        return result;
    }
    public int UpdateUser(User user)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update products set fullname=@fullname,email=@email,phone=@phone,dateCreated=@dateCreated where id=@id";
        var result = connection.Execute(cmd, user);
        return result;
    }
    public int DeleteUser(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete users where id=@id";
        var result = connection.Execute(cmd, new { id });
        return result;
    }
    public User FindUserByNameOrEmail(string find)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from users where fullname like '%@find%' or email like '%@find%'";
        User user = connection.QueryFirstOrDefault<User>(cmd, new { find });
        return user;
    }
    public List<UserMArketCount> UserMarket()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"SELECT u.id, u.fullName,
                    COUNT(m.id) AS market_count
                    FROM users u
                    LEFT JOIN markets m ON u.id = m.userId
                    GROUP BY u.id, u.fullName
                    ORDER BY market_count DESC;";
        List<UserMArketCount> usmarket = connection.Query<UserMArketCount>(cmd).ToList();
        return usmarket;
    }
    


    
}
