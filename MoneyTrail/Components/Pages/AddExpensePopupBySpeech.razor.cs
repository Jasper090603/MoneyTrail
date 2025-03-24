using MoneyTrail.Services;
using MoneyTrail.Models;
using Microsoft.AspNetCore.Components;
using System.Xml.Linq;


namespace MoneyTrail.Components.Pages
{
    public partial class AddExpensePopupBySpeech
    {
        [Inject]
        ExpenseService ExpenseService { get; set; }

        [Inject]
        NavigationManager NavigationManager { get; set; }

        // Parameter: the expense to edit
        [Parameter] public Expense ExpenseToAdd{ get; set; }
        [Parameter] public EventCallback OnClose { get; set; }


        private bool IsPopupVisible { get; set; } = false;

        private async void ClosePopup()
        {
            IsPopupVisible = false;
            await OnClose.InvokeAsync();
        }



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
            }
        };

        private string PaidString
        {
            get => ExpenseToAdd.Paid ? "true" : "false";
            set => ExpenseToAdd.Paid = value == "true";
        }

        private void OnSelectCategory(int categoryId)
        {
            ExpenseToAdd.Category.Id = categoryId;
            ExpenseToAdd.Category.Name = Categories.First(x => x.Id == categoryId).Name;
        }

        private void OnSelectPaymentMethod(int paymentMethodId)
        {
            ExpenseToAdd.PaymentMethod.Id = paymentMethodId;
            ExpenseToAdd.PaymentMethod.Name = PaymentMethods.First(x => x.Id == paymentMethodId).Name;
        }




        private void AppendValue(char value)
        {
            // For simplicity, we treat Amount as a string during editing.
            // Prevent adding a second dot.
            var amtStr = ExpenseToAdd.Amount.ToString();
            if (value == '.' && amtStr.Contains('.'))
            {
                return;
            }
            amtStr += value;
            // Parse back to decimal. In production, add error handling.
            ExpenseToAdd.Amount = Convert.ToDecimal(amtStr);
        }

        private void DeleteValue()
        {
            var amtStr = ExpenseToAdd.Amount.ToString();
            if (!string.IsNullOrEmpty(amtStr))
            {
                amtStr = amtStr.Substring(0, amtStr.Length - 1);
                if (string.IsNullOrEmpty(amtStr))
                    ExpenseToAdd.Amount = 0;
                else
                    ExpenseToAdd.Amount = Convert.ToDecimal(amtStr);
            }
        }





        private void Create()
        {
            string errorText = ExpenseService.Create(ExpenseToAdd);

            if (String.IsNullOrWhiteSpace(errorText))
            {
                string Result = "Expense Added Successfully!";
                ShowAlert(Result);

                ClosePopup();
                NavigationManager.NavigateTo("History/");
            }
            else
            {
                string Result = errorText;
                ShowAlert(Result);
            }
        }

        private async Task ShowAlert(string Result)
        {
            if(Result.Equals("Expense Added Successfully"))
            {
                await Application.Current.MainPage.DisplayAlert("Success", Result, "OK");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Alert", Result, "OK");
            }
        }
    }
}
