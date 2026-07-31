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


        if(sender == null || receiver == null)
        {
            return "Sender or receiver not found.";
        }
        if (!sender.IsActive)
        {
            return "Sender inactive.";
        }

        receiver.WalletBalance += amount;

        sender.WalletBalance -= amount;

        await SaveAsync();

        if(sender.Email == null || sender.Email.Trim() == "")
        {
            return "Sender email is invalid.";
        }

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

        if(email == null || email.Trim() == "")
        {
            throw new ArgumentException("Email cannot be null or empty.", nameof(email));
        }   
        Console.WriteLine($"Receipt sent to {email}");
    }
}