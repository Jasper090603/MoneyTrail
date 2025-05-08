using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MoneyTrail.Components.Pages;

namespace MoneyTrail.Components.Layout
{
    public partial class MainLayout
    {
        [Inject]
        NavigationManager NavigationManager { get; set; }

        private bool isExpanded = false;

        private void ToggleFab()
        {
            isExpanded = !isExpanded;
        }


        

        private bool AddExpenseBySpeechIsPopupVisible;

        private void AddExpenseBySpeechShowPopup()
        {
            AddExpenseBySpeechIsPopupVisible = true;
        }

        private void AddExpenseBySpeechClosePopup()
        {
            AddExpenseBySpeechIsPopupVisible = false;
        }



        private bool AddExpenseIsPopupVisible = false;

        private void AddExpenseShowPopup()
        {
            AddExpenseIsPopupVisible = true;
        }

        private void AddExpenseClosePopup()
        {
            AddExpenseIsPopupVisible = false;
        }



        private bool AddExpenseByScanIsVisible = false;

        private void AddExpenseByScanShowPopup()
        {
            AddExpenseByScanIsVisible = true;
        }

        private void AddExpenseByScanClosePopup()
        {
            AddExpenseByScanIsVisible = false;
        }




        private void NavigateToHome()
        {
            NavigationManager.NavigateTo("/");
        }

        private void NavigateToAnalytics()
        {
            NavigationManager.NavigateTo("/Analytics");
        }

        private void NavigateToHistory()
        {
            NavigationManager.NavigateTo("/History");
        }

        private void NavigateToAddBySpeech()
        {
            NavigationManager.NavigateTo("/ExpenseBySpeech");
        }
    }
}
