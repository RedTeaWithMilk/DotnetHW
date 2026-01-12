using System.Collections.Generic;

namespace ECommerceApp.Data.Entities;

public class Order : BaseEntity
{
    public string OrderCode { get; set; } = string.Empty;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public decimal TotalPrice { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
