using Microsoft.EntityFrameworkCore;
using OrderServicegRPC.Models;

namespace OrderServicegRPC.Data
{
    public class OrderDbContext :  DbContext
    {
        public OrderDbContext( DbContextOptions<OrderDbContext> options ) : base(options){}
        public DbSet<Order> Orders { get; set; } = null;
        public DbSet<OrderItem> OrderItems { get; set; } = null;
    }
}
