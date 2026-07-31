using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CodeReviewTraining.Hardened;

public class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

public class ProductService
{
    private const int BulkPurchaseThreshold = 10;

    private readonly List<Product> _products;

    public ProductService(List<Product> products)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
    }

    public async Task<string> PurchaseProductAsync(int productId, int quantity)
    {
        if (productId <= 0)
        {
            return "Product ID must be greater than zero.";
        }

        if (quantity <= 0)
        {
            return "Quantity must be greater than zero.";
        }

        var product = _products.FirstOrDefault(p => p.Id == productId);

        if (product is null)
        {
            return "Product not found.";
        }

        if (string.IsNullOrWhiteSpace(product.Name))
        {
            return "Product name is missing.";
        }

        if (product.Stock < quantity)
        {
            return $"Insufficient stock. Available stock: {product.Stock}.";
        }

        product.Stock -= quantity;

        try
        {
            await SaveChangesAsync();
        }
        catch (Exception exception)
        {
            product.Stock += quantity;

            return $"Purchase could not be saved: {exception.Message}";
        }

        if (quantity > BulkPurchaseThreshold)
        {
            try
            {
                await SendBulkPurchaseEmailAsync(product.Name, quantity);
            }
            catch (Exception exception)
            {
                Console.WriteLine(
                    $"Purchase completed, but email failed: {exception.Message}");
            }
        }

        return $"Purchased {quantity} x {product.Name}.";
    }

    private static async Task SaveChangesAsync()
    {
        await Task.Delay(500);
    }

    private static async Task SendBulkPurchaseEmailAsync(
        string productName,
        int quantity)
    {
        await Task.Delay(500);

        Console.WriteLine(
            $"Bulk purchase: {quantity} x {productName}");
    }
}