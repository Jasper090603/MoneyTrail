
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using MoneyTrail.Models;

namespace MoneyTrail.Services
{
    public class ExpenseService
    {

        /// <summary>
        /// This provides a platform-specific path to the app's data directory.
        /// </summary>
        public string FilePath = Path.Combine(FileSystem.AppDataDirectory, "Expense.json");


        /// <summary>
        /// Creating and Saving the expense object if the Validation string is empty else displaying the string ValidationResult
        /// </summary>
        /// <param name="expense"></param>
        /// <returns></returns>
        public string Create(Expense expense)
        {
            // Validate expense
            var ValidationResult = Validate(expense);

            if (!String.IsNullOrEmpty(ValidationResult))
                return ValidationResult;

            try
            {
                // Read data
                var data = ReadData();

                // Add expense
                data.Add(expense);

                // Write data
                var result = WriteData(data);

                // Return
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }



        public string Update(Expense expense)
        {
            // Validate expense
            var ValidationResult = Validate(expense);

            if (!String.IsNullOrEmpty(ValidationResult))
                return ValidationResult;

            try
            {
                // Read data
                var data = ReadData();

                // Read expense
                var change = data.FirstOrDefault(x => x.Id == expense.Id);

                change.Date = expense.Date;
                change.Amount = expense.Amount;
                change.Description = expense.Description;
                change.Paid = expense.Paid;
                change.PaymentMethod = expense.PaymentMethod;
                change.Category = expense.Category;

                // Write data
                var result = WriteData(data);

                // Return
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public string Delete(Expense expense)
        {
            try
            {
                // Read data
                var data = ReadData();

                // Read expense
                var del = data.FirstOrDefault(x => x.Id == expense.Id);

                // Remove
                if (del is not null)
                    data.Remove(del);

                // Write data
                var result = WriteData(data);

                // Return
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        /// <summary>
        /// Validating the Expense Object for DateTime, Amount and Description
        /// </summary>
        /// <param name="expense"></param>
        /// <returns></returns>
        public string Validate(Expense expense)
        {
            //Validate
            if (expense.Date > DateTime.Now)
            {
                return "Entered Date is not Valid";
            }
            else if (expense.Amount == 0)
            {
                return "Amount Cannot be zero";
            }
            else if (string.IsNullOrWhiteSpace(expense.Description))
            {
                return "Description cannot be null";
            }
            else
            {
                return String.Empty;
            }
        }


        /// <summary>
        /// Read data from file
        /// Added a check if the File exists or not, if not then creates the File
        /// </summary>
        /// <returns></returns>
        public List<Expense> ReadData()
        {
            if (!File.Exists(FilePath))
            {
                using (FileStream fs = File.Create(FilePath));
            }
            // Read json file
            string jsonExpenses = File.ReadAllText(FilePath);

            List<Expense> expenseList;

            if (String.IsNullOrEmpty(jsonExpenses))
                expenseList = new();
            else
                expenseList = JsonSerializer.Deserialize<List<Expense>>(jsonExpenses);

            // Add expense
            return expenseList;
        }


        /// <summary>
        /// Write data to file
        /// </summary>
        /// <param name="expenseList"></param>
        /// <returns></returns>
        private bool WriteData(List<Expense> expenseList)
        {
            var jsonExpenses = JsonSerializer.Serialize(expenseList);
            File.WriteAllText(FilePath, jsonExpenses);

            return true;
        }

        public Expense GetExpensebyId(string Id)
        {
            var data = ReadData();
            Expense expense = new Expense();

            if (Guid.TryParse(Id, out Guid expenseId))
            {
                expense = data.Find(x => x.Id == expenseId);
            }

            return expense;
        }

        public Expense GetExpensebyId(Guid Id)
        {
            var data = ReadData();
            Expense expense = new Expense();

            if (data != null && data.Any(x => x.Id == Id))
            {
                expense = data.Find(x => x.Id == Id);
            }

            return expense;
        }

        public string ExpensePaid(Expense expense)
        {
            if (expense.Paid)
            {
                return "Paid";
            }
            else return "Pending";
        }



        /// <summary>
        /// For Analytics Page
        /// </summary>
        /// <returns></returns>
        public List<double> GetExpenseCountsByCategory()
        {
            // Initialize the counts for each category

            List<double> categoryCounts = new List<double>(new double[7]);

            List<Expense> expenses = ReadData();

            foreach (var expense in expenses)
            {
                switch (expense.Category.Name.ToLower())
                {
                    case "entertainment":
                        categoryCounts[0]++;
                        break;
                    case "food":
                        categoryCounts[1]++;
                        break;
                    case "travel":
                        categoryCounts[2]++;
                        break;
                    case "shopping":
                        categoryCounts[3]++;
                        break;
                    case "bills":
                        categoryCounts[4]++;
                        break;
                    case "education":
                        categoryCounts[5]++;
                        break;
                    case "groceries":
                        categoryCounts[6]++;
                        break;
                }
            }

            return categoryCounts;
        }

    }
}
