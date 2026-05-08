using System.Text.Json;
using Core.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data;

public class SeedDb
{
     private static readonly JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task InitDb(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MormorsContext>();

        context.Database.Migrate();

        await SeedCustomers(context);
        await SeedProducts(context);
        await SeedOrders(context);
    }

    private async Task SeedCustomers(MormorsContext context)
    {
        if (context.Customers.Any()) return;

        var json = File.ReadAllText("../Infrastructure/Data/Json/customers.json");
        var customers = JsonSerializer.Deserialize<List<Customer>>(json, options);

        if (customers is not null && customers.Count > 0)
        {
            await context.Customers.AddRangeAsync(customers);
            await context.SaveChangesAsync();
        }
    }

    private async Task SeedProducts(MormorsContext context)
    {
        if (context.Products.Any()) return;

        var json = File.ReadAllText("../Infrastructure/Data/Json/products.json");
        var products = JsonSerializer.Deserialize<List<Product>>(json, options);

        if (products is not null && products.Count > 0)
        {
            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }

    private async Task SeedOrders(MormorsContext context)
    {
        if (context.Orders.Any()) return;

        var json = File.ReadAllText("../Infrastructure/Data/Json/orders.json");
        var orders = JsonSerializer.Deserialize<List<Order>>(json, options);

        if (orders is not null && orders.Count > 0)
        {
            await context.Orders.AddRangeAsync(orders);
            await context.SaveChangesAsync();
        }
    }
}
