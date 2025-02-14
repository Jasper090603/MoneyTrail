using System.Diagnostics;
using Microsoft.AspNetCore.Components;
using MoneyTrail.Models;
using MoneyTrail.Services;
namespace MoneyTrail.Components.Pages
{
    public partial class Home
    {
        private string errorText;
        private List<Expense> expenses = new();

        private List<Expense> filteredExpenses = new();

        [Inject]
        private ExpenseService ExpenseService { get; set; } = default!;


        protected override void OnInitialized()
        {
            ReadExpenses();

            base.OnInitialized();
        }


        private void ReadExpenses()
        {
            expenses = ExpenseService.ReadData();
            filteredExpenses = expenses;
        }

        public void CreateExpense()
        {
            Expense expense = new Expense
            {
                Id = Guid.NewGuid(),
                Date = DateTime.Now,
                Amount = 200,
                Description = "This is another expense",
                PaymentMethod = new PaymentMethod
                {
                    Id = 1,
                    Name = "Cash",
                },
                Category = new Category
                {
                    Id = 1,
                    Name = "Food"
                }
            };

            errorText = ExpenseService.Create(expense);
            ReadExpenses();
        }


        public void UpdateExpense()
        {
            Expense expense = new Expense
            {
                Id = new Guid("2d9774d3-b37f-435c-86bd-338af62d4e79"),
                Date = DateTime.Now.AddDays(-30),
                Amount = 6000,
                Description = "Again updated expense",
                PaymentMethod = new PaymentMethod
                {
                    Id = 1,
                    Name = "payTM",
                },
                Category = new Category
                {
                    Id = 1,
                    Name = "Education"
                }
            };

            errorText = ExpenseService.Update(expense);
        }


        private void DeleteExpense(Expense expense)
        {
            errorText = ExpenseService.Delete(expense);
            ReadExpenses();
        }


        private void FilterExpenses()
        {
            filteredExpenses = expenses.Where(x => x.Amount <= 1000).ToList();
        }


        private void RemoveFilter() => filteredExpenses = expenses;
    }
}
