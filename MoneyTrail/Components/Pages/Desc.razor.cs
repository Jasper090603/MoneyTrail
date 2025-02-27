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

        private bool IsEditPopupVisible { get; set; } = false;

        private void ReadExpenses()
        {
            expenses = ExpenseService.ReadData();
        }

        protected override void OnInitialized()
        {
            expense = ExpenseService.GetExpensebyId(Id);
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
                NavigationManager.NavigateTo("/History");
            }
        }

        private void OpenEditPopup()
        {
            IsEditPopupVisible = true;
        }

        // Closes the edit popup and refreshes the expense details if necessary.
        private void CloseEditPopup()
        {
            IsEditPopupVisible = false;
            // Optionally re-read the expense to get updated values after editing
            expense = ExpenseService.GetExpensebyId(Id);
            StateHasChanged();
        }
    }
}
