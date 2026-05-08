using Core.Entites;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class MormorsContext(DbContextOptions options): DbContext(options)
{
    public DbSet <Product> Products { get; set; }
    public DbSet <Order> Orders { get; set; }
    public DbSet <Customer> Customers { get; set; }
    public DbSet <OrderItems> OrderItems { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
