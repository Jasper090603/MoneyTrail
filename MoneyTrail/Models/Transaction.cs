using System;
namespace MoneyTrail.Models;

public class Transaction
{
    public Guid Id { get; set; }

    public DateTime Date { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public PaymentMethod? PaymentMethod { get; set; }
}
