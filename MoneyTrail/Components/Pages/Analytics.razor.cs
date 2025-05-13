using System.Globalization;
using Blazorise.Charts;
using MoneyTrail.Services;
using Microsoft.AspNetCore.Components;
using MoneyTrail.Models;
using System.Linq;

namespace MoneyTrail.Components.Pages
{
    public partial class Analytics
    {
        [Inject]
        ExpenseService ExpenseService { get; set; }

        private Chart<double> doughnutChart;
        private Chart<double> lineChart;

        private List<double> expenseData;
        private List<string> categories = new() { "Entertainment", "Food", "Travel", "Shopping", "Bills", "Education", "Groceries" };

        private List<string> backgroundColors = new()
        {
            "rgba(185, 183, 222, 0.8)",
            "rgba(220, 231, 248, 0.8)",
            "rgba(247, 223, 223, 0.8)",
            "rgba(228, 190, 189, 0.8)",
            "rgba(186, 197, 141, 0.8)",
            "rgba(240, 235, 193, 0.8)",
            "rgba(116, 144, 191, 0.8)"
        };

        private bool showMonthly = false;
        private List<Expense> allExpenses;
        private List<double> latestExpensesAmounts = new();
        private List<string> latestExpensesLabels = new();

        protected override async Task OnInitializedAsync()
        {
            allExpenses = ExpenseService.ReadData();
            expenseData = ExpenseService.GetExpenseAmountsByCategory()
                .Select(x => (double)x)
                .ToList();

            // Get latest 10 expenses
            var latestExpenses = allExpenses
                .OrderByDescending(e => e.Date)
                .Take(10)
                .OrderBy(e => e.Date)
                .ToList();

            latestExpensesAmounts = latestExpenses
                .Select(e => (double)e.Amount)
                .ToList();
            latestExpensesLabels = latestExpenses
                .Select(e => e.Date.ToString("MMM dd")) // Only show date now
                .ToList();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await RenderDoughnutChart();
                await RenderLineChart();
            }
        }

        private async Task RenderDoughnutChart()
        {
            if (doughnutChart == null)
                return;

            var dataset = new DoughnutChartDataset<double>
            {
                Data = expenseData,
                BackgroundColor = backgroundColors,
                BorderWidth = 1,
                HoverBackgroundColor = backgroundColors.Select(c => c.Replace("0.8", "1")).ToList(),
                HoverBorderWidth = 2
            };

            await doughnutChart.Clear();
            await doughnutChart.AddLabelsDatasetsAndUpdate(categories, dataset);
        }

        private async Task RenderLineChart()
        {
            if (lineChart == null)
                return;

            var dataset = new LineChartDataset<double>
            {
                Data = latestExpensesAmounts,
                BorderColor = "rgba(128, 0, 128, 1)",
                BackgroundColor = "rgba(128, 0, 128, 0.1)",
                BorderWidth = 2,
                PointBackgroundColor = "rgba(128, 0, 128, 1)",
                PointRadius = 3,
                Fill = true,
                Tension = 0.4f
            };

            await lineChart.Clear();
            await lineChart.AddLabelsDatasetsAndUpdate(latestExpensesLabels, dataset);
        }
    }
}