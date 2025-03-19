using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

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


        private bool IsPopupVisible = false;

        private void ShowPopup()
        {
            IsPopupVisible = true;
        }

        private void ClosePopup()
        {
            IsPopupVisible = false;
        }

        private void NavigateToHome()
        {
            NavigationManager.NavigateTo("/");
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
