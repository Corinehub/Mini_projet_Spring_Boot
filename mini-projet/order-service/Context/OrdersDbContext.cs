using Microsoft.EntityFrameworkCore;
using restapi_test.Models;

namespace restapi_test.Context
{
    public class OrdersDbContext : DbContext
    {
        public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options) { }
        public DbSet<Order> Orders { get; set; }
    }
}
