using Microsoft.AspNetCore.Components;
using MoneyTrail.Models;
using MoneyTrail.Services;

namespace MoneyTrail.Components.Pages
{
    public partial class Desc
    {
        [Parameter]
        public string Id { get; set; }

        [Inject]
        ExpenseService ExpenseService { get; set; }

        [Inject]
        NavigationManager NavigationManager { get; set; }

        Expense expense { get; set; }

        private List<Expense> expenses = new();

        private string errorText;


        private void ReadExpenses()
        {
            expenses = ExpenseService.ReadData();
            //filteredExpenses = expenses;
        }

        protected override void OnInitialized()
        {
            expense = ExpenseService.GetExpensebyId(Id);
        }

        private void DeleteExpense(Expense expense)
        {
            errorText = ExpenseService.Delete(expense);
            NavigationManager.NavigateTo("/History");
        }
    }
}
