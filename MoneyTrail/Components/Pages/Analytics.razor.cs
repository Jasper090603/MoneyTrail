using System.Globalization;
using Blazorise.Charts;
using MoneyTrail.Services;
using Microsoft.AspNetCore.Components;
using MoneyTrail.Models;

namespace MoneyTrail.Components.Pages
{
    public partial class Analytics
    {
        [Inject]
        ExpenseService ExpenseService { get; set; }

        private Chart<double> doughnutChart;
        private Chart<double> barChart;

        private List<double> expenseData;
        private List<string> categories = new() { "Entertainment", "Food", "Travel", "Shopping", "Bills", "Education", "Groceries" };

        private List<string> backgroundColors = new()
        {
            "rgba(75, 192, 192, 0.8)",
            "rgba(54, 162, 235, 0.8)",
            "rgba(255, 99, 132, 0.8)",
            "rgba(255, 159, 64, 0.8)",
            "rgba(153, 102, 255, 0.8)",
            "rgba(255, 206, 86, 0.8)",
            "rgba(75, 192, 75, 0.8)"
        };

        private bool showMonthly = false; // toggle for daily/monthly
        private List<Expense> allExpenses;

        protected override async Task OnInitializedAsync()
        {
            allExpenses = ExpenseService.ReadData();
            expenseData = ExpenseService.GetExpenseCountsByCategory();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await RenderChart();
                await RenderBarChart();
            }
        }

        private async Task RenderChart()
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

        private async Task RenderBarChart()
        {
            if (barChart == null)
                return;

            // Grouping logic
            Dictionary<string, double> groupedData;

            if (showMonthly)
            {
                groupedData = allExpenses
                    .GroupBy(e => e.Date.ToString("yyyy-MM"))  // e.g., "2025-05"
                    .OrderBy(g => g.Key)
                    .ToDictionary(g => DateTime.ParseExact(g.Key, "yyyy-MM", CultureInfo.InvariantCulture).ToString("MMM yyyy"), g => g.Sum(e => (double)e.Amount));
            }
            else
            {
                groupedData = allExpenses
                    .GroupBy(e => e.Date.ToString("yyyy-MM-dd"))
                    .OrderBy(g => g.Key)
                    .ToDictionary(g => DateTime.Parse(g.Key).ToString("dd MMM"), g => g.Sum(e => (double)e.Amount));
            }

            var dataset = new BarChartDataset<double>
            {
                Data = groupedData.Values.ToList(),
                Label = showMonthly ? "Monthly Expense" : "Daily Expense",
                BackgroundColor = "rgba(54, 162, 235, 0.6)",
                BorderColor = "rgba(54, 162, 235, 1)",
                BorderWidth = 1
            };

            await barChart.Clear();
            await barChart.AddLabelsDatasetsAndUpdate(groupedData.Keys.ToList(), dataset);
        }

        private async Task ToggleView()
        {
            showMonthly = !showMonthly;
            await RenderBarChart();
        }
    }
}
