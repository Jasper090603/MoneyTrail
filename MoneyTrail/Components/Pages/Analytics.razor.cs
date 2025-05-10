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
            "rgba(185, 183, 222, 0.8)",
            "rgba(220, 231, 248, 0.8)",
            "rgba(247, 223, 223, 0.8)",
            "rgba(228, 190, 189, 0.8)",
            "rgba(186, 197, 141, 0.8)",
            "rgba(240, 235, 193, 0.8)",
            "rgba(116, 144, 191, 0.8)"
        };

        private List<string> barChartColors = new()
        {
            "#B9B7DE",  // rgba(185, 183, 222, 1)
            "#DCE7F8",  // rgba(220, 231, 248, 1)
            "#F7DFDF",  // rgba(247, 223, 223, 1)
            "#E4BEBD",  // rgba(228, 190, 189, 1)
            "#BAC58D",  // rgba(186, 197, 141, 1)
            "#F0EBC1",  // rgba(240, 235, 193, 1)
            "#7490BF"   // rgba(116, 144, 191, 1)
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
        private async Task SetTimeView(bool monthly)
        {
            if (showMonthly != monthly)
            {
                showMonthly = monthly;
                await RenderBarChart();
            }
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
                    .GroupBy(e => e.Date.ToString("yyyy-MM"))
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

            // Create a color list that cycles through the available colors
            var backgroundColors = new List<string>();
            var borderColors = new List<string>();

            for (int i = 0; i < groupedData.Count; i++)
            {
                backgroundColors.Add(barChartColors[i % barChartColors.Count]);
                borderColors.Add(barChartColors[i % barChartColors.Count]);
            }

            var dataset = new BarChartDataset<double>
            {
                Data = groupedData.Values.ToList(),
                Label = showMonthly ? "Monthly Expense" : "Daily Expense",
                BackgroundColor = backgroundColors,
                BorderColor = borderColors,
                BorderWidth = 1
            };

            await barChart.Clear();
            await barChart.AddLabelsDatasetsAndUpdate(groupedData.Keys.ToList(), dataset);
        }
    }
}
