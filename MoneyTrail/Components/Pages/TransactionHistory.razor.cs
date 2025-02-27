using System;
using System.Collections.Generic;
using System.Linq;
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

        private string selectedCategory = "expenses";

        private List<Expense> expenses = new();

        private void ToggleCategory(string category)
        {
            selectedCategory = category;
        }

        private bool isMenuOpen = false;

        private void ToggleMenu()
        {
            isMenuOpen = !isMenuOpen;
        }

        private void CloseMenu()
        {
            isMenuOpen = false;
        }

        protected override void OnInitialized()
        {
            ReadExpenses();

            base.OnInitialized();
        }


        private void ReadExpenses()
        {
            expenses = ExpenseService.ReadData();
            //filteredExpenses = expenses;
        }

        private void ViewExpense(Expense expense)
        {
            NavigationManager.NavigateTo($"Description/{expense.Id}");
        }
    }
}
