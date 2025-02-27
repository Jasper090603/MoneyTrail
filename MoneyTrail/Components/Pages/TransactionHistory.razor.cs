using Microsoft.AspNetCore.Components;
using MoneyTrail.Models;
using MoneyTrail.Services;

namespace MoneyTrail.Components.Pages
{
    public partial class TransactionHistory
    {
        [Inject]
        ExpenseService ExpenseService { get; set; }

        [Inject]
        NavigationManager NavigationManager { get; set; }

        private string errorText;

        private string selectedCategory = "expenses";

        private List<Expense> expenses = new();

        private void ToggleCategory(string category)
        {
            selectedCategory = category;
        }

        private Guid? openMenuExpenseId = null;

        private void ToggleMenu(Guid expenseId)
        {
            if (openMenuExpenseId == expenseId)
            {
                // If the same expense's menu is already open, close it.
                openMenuExpenseId = null;
            }
            else
            {
                // Open this expense's menu.
                openMenuExpenseId = expenseId;
            }
        }

        private void CloseMenu()
        {
            openMenuExpenseId = null;
        }

        protected override void OnInitialized()
        {
            ReadExpenses();

            base.OnInitialized();
        }


        private void ReadExpenses()
        {
            expenses = ExpenseService.ReadData();
        }

        private async Task DeleteExpense(Expense expense)
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Confirm Delete",
                "Are you sure you want to delete the expense?",
                "Yes", "No");

            if (confirm)
            {
                errorText = ExpenseService.Delete(expense);
                ReadExpenses();
                NavigationManager.NavigateTo("/History");
            }
        }

        private void ViewExpense(Expense expense)
        {
            NavigationManager.NavigateTo($"Description/{expense.Id}");
        }


        private Expense editExpense;

        private bool IsEditPopupVisible = false;

        private void OpenEditPopup(Expense expense)
        {
            // Optionally make a copy of the expense if you want to cancel edits.
            editExpense = expense;
            IsEditPopupVisible = true;
            // Also close any open menus.
            CloseMenu();
        }

        private void CloseEditPopup()
        {
            IsEditPopupVisible = false;
            // Refresh the list after editing if needed.
            ReadExpenses();
        }
    }
}
