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

        private List<Expense> RecentExpenses = new();

        [Inject]
        private ExpenseService ExpenseService { get; set; } = default!;

        [Inject]
        private NavigationManager NavigationManager { get; set; }


        protected override void OnInitialized()
        {
            ReadExpenses();
            RecentExpensesFilter();

            base.OnInitialized();
        }


        private void ReadExpenses()
        {
            expenses = ExpenseService.ReadData();
            filteredExpenses = expenses;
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
                },
                Paid = true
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

        private void RecentExpensesFilter()
        {
            RecentExpenses = expenses.OrderByDescending(x => x.Date).Take(3).ToList();
        }

        private void RemoveFilter() => filteredExpenses = expenses;


        /// <summary>
        /// Returns the total amount of all the expenses objects
        /// </summary>
        /// <returns></returns>
        private decimal TotalAmount()
        {
            decimal total=0;
            expenses = ExpenseService.ReadData();
            foreach(var expense in expenses)
            {
                total += expense.Amount;
            }
            return total;
        }

        /// <summary>
        /// Returns the string Paid or Unpaid based on if the expense's Paid variable is True or False
        /// </summary>
        /// <param name="expense"></param>
        /// <returns></returns>
        

        private void ViewExpense(Expense expense)
        {
            NavigationManager.NavigateTo($"Description/{expense.Id}");
        }
    }
}
