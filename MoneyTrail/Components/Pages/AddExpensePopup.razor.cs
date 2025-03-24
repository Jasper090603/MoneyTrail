
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MoneyTrail.Models;
using MoneyTrail.Services;

namespace MoneyTrail.Components.Pages
{
    public partial class AddExpensePopup
    {
        [Inject]
        ExpenseService ExpenseService { get; set; }

        [Inject]
        NavigationManager NavigationManager { get; set; }

        private string Amount { get; set; }

        private string errorText;

        private string Result;

        private Expense NewExpense = new Expense() { Category = new Category(), PaymentMethod = new PaymentMethod() };

        protected override void OnInitialized()
        {
            NewExpense.Date = DateTime.Now;
        }


        /// <summary>
        /// Defining a list of Category and Assigning id and name to Category for the selected input from the DropDown menu
        /// </summary>
        /// <param name="categoryId"></param>
        private List<Category> categories = new()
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

        private void OnSelectCategory(int categoryId)
        {
            NewExpense.Category.Id = categoryId;
            NewExpense.Category.Name = categories.First(x => x.Id == categoryId).Name;
        }



        /// <summary>
        /// Defining a list of Payment Methods and assigning id and name for the selected payment method from dropdown menu
        /// </summary>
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

        private void OnSelectPaymentMethod(int paymentMethodId)
        {
            NewExpense.PaymentMethod.Id = paymentMethodId;
            NewExpense.PaymentMethod.Name = PaymentMethods.First(x => x.Id == paymentMethodId).Name;
        }


        private string PaidString
        {
            get => NewExpense.Paid ? "true" : "false";
            set => NewExpense.Paid = value == "true";
        }

        private void Create()
        {
            NewExpense.Amount = Convert.ToDecimal(Amount);
            NewExpense.Id = Guid.NewGuid();

            errorText = ExpenseService.Create(NewExpense);

            if (String.IsNullOrWhiteSpace(errorText))
            {
                Result = "Expense Added Successfully!";
                ShowAlert(Result);

                ClosePopup();
                NavigationManager.NavigateTo("History/");
            }
            else
            {
                Result = errorText;
                ShowAlert(Result);
            }
        }

        private async Task ShowAlert(string Result)
        {
            await Application.Current.MainPage.DisplayAlert("Alert", Result, "OK");
        }


        /// <summary>
        /// Keypad logic for entering Amount
        /// </summary>
        /// <param name="value"></param>
        private void AppendValue(char value)
        {
            if (value == '.' && Amount.Contains('.'))
            {
                // Already contains a dot, so do nothing
                return;
            }
            Amount += value;
        }

        private void DeleteValue()
        {
            if (!string.IsNullOrEmpty(Amount))
                Amount = Amount.Substring(0, Amount.Length - 1);
        }

        /// <summary>
        /// For Popup of AddExpense Page
        /// </summary>
        private bool IsPopupVisible { get; set; } = false;

        public void ShowPopup()
        {
            IsPopupVisible = true;
        }

        private void ClosePopup()
        {
            IsPopupVisible = false;
            OnClose.InvokeAsync();
        }

        [Parameter] public EventCallback OnClose { get; set; }
    }
}
