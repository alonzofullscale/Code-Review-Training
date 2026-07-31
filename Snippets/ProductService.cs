using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CodeReviewTraining.Snippets;

public class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

public class ProductService
{
    private readonly List<Product> _products = new();

    public async Task<string> PurchaseProductAsync(int productId, int quantity)
    {
        var product = _products.FirstOrDefault(p => p.Id == productId);

        if (product.Stock < quantity)
        {
            return "Insufficient stock.";
        }

        product.Stock -= quantity;

        SaveChangesAsync();

        if (quantity > 10)
        {
            await SendBulkPurchaseEmail(product.Name);
        }

        return $"Purchased {quantity} x {product.Name}";
    }

    private async Task SaveChangesAsync()
    {
        await Task.Delay(500);
    }

    private async Task SendBulkPurchaseEmail(string productName)
    {
        await Task.Delay(500);
        Console.WriteLine($"Bulk purchase: {productName}");
    }
}