namespace MoneyTrail.Models;

public class Expense:Transaction
{
    public Category Category { get; set; }
    public bool Paid { get; set; }
    public string imagePath { get; set; }
}
