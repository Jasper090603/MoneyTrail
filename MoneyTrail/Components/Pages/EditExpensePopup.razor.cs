using Microsoft.AspNetCore.Components;
using MoneyTrail.Models;
using MoneyTrail.Services;

namespace MoneyTrail.Components.Pages
{
    public partial class EditExpensePopup
    {
        [Inject]
        ExpenseService ExpenseService { get; set; }

        [Inject]
        NavigationManager NavigationManager { get; set; }

        // Parameter: the expense to edit
        [Parameter] public Expense ExpenseToEdit { get; set; }
        [Parameter] public EventCallback OnClose { get; set; }

        private bool IsPopupVisible { get; set; } = true;

        private string Result;

        // A copy of PaymentMethods and Categories (you can also centralize these in a service)
        private List<PaymentMethod> PaymentMethods = new()
        {
            new()
            {
                Id=1,
                Name="Cash"
            },
            new()
            {
                Id=2,
                Name="UPI"
            },
            new()
            {
                Id=3,
                Name="Card"
            },
        };

        private List<Category> Categories = new()
        {
            new()
            {
                Id=1,
                Name="Entertainment"
            },
              new()
            {
                Id=2,
                Name="Food"
            },
                new()
            {
                Id=3,
                Name="Travel"
            },
                new()
            {
                Id=4,
                Name="Shopping"
            },
                new()
            {
                Id=5,
                Name="Bills"
            },
                new()
            {
                Id=6,
                Name="Education"
            },
                new()
            {
                Id=7,
                Name="Groceries"
            },
        };

        private string PaidString
        {
            get => ExpenseToEdit.Paid ? "true" : "false";
            set => ExpenseToEdit.Paid = value == "true";
        }

        private void OnSelectCategory(int categoryId)
        {
            ExpenseToEdit.Category.Id = categoryId;
            ExpenseToEdit.Category.Name = Categories.First(x => x.Id == categoryId).Name;
        }

        private void OnSelectPaymentMethod(int paymentMethodId)
        {
            ExpenseToEdit.PaymentMethod.Id = paymentMethodId;
            ExpenseToEdit.PaymentMethod.Name = PaymentMethods.First(x => x.Id == paymentMethodId).Name;
        }

        private void AppendValue(char value)
        {
            // For simplicity, we treat Amount as a string during editing.
            // Prevent adding a second dot.
            var amtStr = ExpenseToEdit.Amount.ToString();
            if (value == '.' && amtStr.Contains('.'))
            {
                return;
            }
            amtStr += value;
            // Parse back to decimal. In production, add error handling.
            ExpenseToEdit.Amount = Convert.ToDecimal(amtStr);
        }

        private void DeleteValue()
        {
            var amtStr = ExpenseToEdit.Amount.ToString();
            if (!string.IsNullOrEmpty(amtStr))
            {
                amtStr = amtStr.Substring(0, amtStr.Length - 1);
                if (string.IsNullOrEmpty(amtStr))
                    ExpenseToEdit.Amount = 0;
                else
                    ExpenseToEdit.Amount = Convert.ToDecimal(amtStr);
            }
        }

        private void Update()
        {
            // Call your ExpenseService update method
            var errorText = ExpenseService.Update(ExpenseToEdit);
            // Optionally, show an alert (for example, via a JS interop or native MAUI alert)
            if (string.IsNullOrWhiteSpace(errorText))
            {
                // Success – close the popup and navigate back to history or refresh list.
                ClosePopup();
                Result = "Expense Updated Successfully";
                ShowAlert(Result);
                NavigationManager.NavigateTo("/History", forceLoad: true);
            }
            else
            {
                // Handle error (e.g., show error message)
                Result = errorText;
                ShowAlert(Result);
            }
        }

        private async Task ShowAlert(string Result)
        {
            await Application.Current.MainPage.DisplayAlert("Alert", Result, "OK");
        }

        private async void ClosePopup()
        {
            IsPopupVisible = false;
            await OnClose.InvokeAsync();
        }
    }
}
