using System.Diagnostics;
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

        Expense expense { get; set; }

        protected override void OnInitialized()
        {
            expense = ExpenseService.GetExpensebyId(Id);
        }
    }
}
