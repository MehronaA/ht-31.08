using System;
using Domain.DTO;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IUserService
{
    List<User> GetUsers();
    int CreateUser(User user);
    int UpdateUser(User user);
    int DeleteUser(int id);
    User FindUserByNameOrEmail(string find);
    List<UserMArketCount> UserMarket();
}
