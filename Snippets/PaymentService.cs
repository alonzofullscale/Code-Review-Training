using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CodeReviewTraining.Snippets;

public class User
{
    public int Id { get; set; }
    public string? Email { get; set; }
    public decimal WalletBalance { get; set; }
    public bool IsActive { get; set; }
}

public class PaymentService
{
    private readonly List<User> _users = new();

    public async Task<string> TransferMoneyAsync(int senderId, int receiverId, decimal amount)
    {
        var sender = _users.FirstOrDefault(u => u.Id == senderId);
        var receiver = _users.FirstOrDefault(u => u.Id == receiverId);

        if (!sender.IsActive)
        {
            return "Sender inactive.";
        }

        receiver.WalletBalance += amount;

        sender.WalletBalance -= amount;

        SaveAsync();

        await SendReceiptAsync(sender.Email);

        return "Transfer completed.";
    }

    private async Task SaveAsync()
    {
        await Task.Delay(1000);
    }

    private async Task SendReceiptAsync(string email)
    {
        await Task.Delay(500);
        Console.WriteLine($"Receipt sent to {email}");
    }
}