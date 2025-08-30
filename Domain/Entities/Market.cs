using System;

namespace Domain.Entities;

public class Market
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public DateTime DateCreated { get; set; }

}
