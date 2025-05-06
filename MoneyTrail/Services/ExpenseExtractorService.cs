using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using MoneyTrail.Models;
using Microsoft.Recognizers.Text;
using Microsoft.Recognizers.Text.DateTime;
using System.Diagnostics;


namespace ExpenseExtraction
{

    public class ExpenseExtractorService
    {
        private readonly HttpClient _httpClient;
        private const string API_URL = "https://api-inference.huggingface.co/models/facebook/bart-large-mnli";
        private const string SPEECH2TEXT_API_URL = "https://api-inference.huggingface.co/models/openai/whisper-large-v3-turbo";
        private const string API_KEY = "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";
        private string ExceptionString;

        // Mapping dictionaries for categories and payment methods
        private readonly Dictionary<string, int> CATEGORY_MAPPING = new()
        {
            {"Entertainment", 1},
            {"Food", 2},
            {"Travel", 3},
            {"Shopping", 4},
            {"Bills", 5},
            {"Education", 6},
            {"Groceries", 7}
        };

        private readonly Dictionary<string, int> PAYMENT_METHOD_MAPPING = new()
        {
            {"Cash", 1},
            {"UPI", 2},
            {"Card", 3}
        };


        public class StructuredExpense
        {
            public decimal amount { get; set; }
            public DateTime datetime { get; set; }
            public string payment_method { get; set; }
            public string category { get; set; }
            public bool paid { get; set; }
            public string description { get; set; }
        }

        public ExpenseExtractorService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            // Set the Authorization header for the Hugging Face API
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", API_KEY);
        }



        // Helper method that sends a POST request to the Hugging Face API for zero-shot classification.
        private async Task<string> GetClassificationAsync(string text, IEnumerable<string> candidateLabels)
        {
            try
            {
                var requestBody = new
                {
                    inputs = text,
                    parameters = new { candidate_labels = candidateLabels }
                };

                var requestJson = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(requestJson, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(API_URL, content);
                response.EnsureSuccessStatusCode();
                var responseJson = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(responseJson);
                // Return the top label from the "labels" array
                return doc.RootElement.GetProperty("labels")[0].GetString();
            }
            catch (Exception ex)
            {
                ExceptionString = "Could not connect with the server Please try again later!";
                await Application.Current.MainPage.DisplayAlert("Alert", ExceptionString, "OK");
                return null;
            }
           
        }



        // Converts audio (provided as a byte array) to text using Hugging Face Speech-to-Text API.
        public async Task<string> ConvertAudioToTextAsync(byte[] audioData)
        {
            try
            {
                var content = new ByteArrayContent(audioData);
                // Set the appropriate content type (adjust if your audio format differs)
                content.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");

                var response = await _httpClient.PostAsync(SPEECH2TEXT_API_URL, content);
                response.EnsureSuccessStatusCode();
                var responseJson = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(responseJson);
                // Assumes that the response JSON contains a "text" property with the transcription.
                return doc.RootElement.GetProperty("text").GetString();
            }
            catch
            {
                ExceptionString = "Could not convert Audio to Text Please try again later!";
                await Application.Current.MainPage.DisplayAlert("Alert", ExceptionString, "OK");
                return null;
            }
        }



        private async Task<DateTime> ExtractDateFromTextAsync(string text)
        {
            try
            {
                // Use Microsoft Recognizers Text to extract date/time entities.
                var results = DateTimeRecognizer.RecognizeDateTime(text, Culture.English);
                if (results.Count > 0)
                {
                    var resolution = results[0].Resolution;
                    if (resolution != null && resolution.TryGetValue("values", out object valuesObj))
                    {
                        // The recognizer returns a list of resolution dictionaries.
                        if (valuesObj is IList<Dictionary<string, string>> values && values.Count > 0)
                        {
                            string valueStr = values[0]["value"];
                            if (DateTime.TryParse(valueStr, out DateTime recognizedDate))
                            {
                                return recognizedDate;
                            }
                        }
                    }
                }
            }
            catch
            {
                ExceptionString = "Could not analyze the Date, Please enter Manually!";
                await Application.Current.MainPage.DisplayAlert("Alert", ExceptionString, "OK");
                // If no date is recognized, default to the current date and time.
                return DateTime.Now;
            }
            return DateTime.Now;
        }



        // Extracts expense details from transcribed text using zero-shot classification.
        //public async Task<Expense> ExtractExpenseDetailsAsync(string text)
        //{
        //    try
        //    {
        //        // Create the initial expense with default values
        //        var expense = new Expense
        //        {
        //            // From Transaction base class
        //            Id = Guid.NewGuid(),
        //            Date = DateTime.Now,
        //            Amount = 0m,
        //            Description = text,
        //            PaymentMethod = new PaymentMethod { Id = 1, Name = "Cash" },

        //            // Expense-specific properties
        //            Category = new Category { Id = 0, Name = "" },
        //            Paid = true
        //        };

        //        // 1. Extract Category using zero-shot classification
        //        string bestCategory = await GetClassificationAsync(text, CATEGORY_MAPPING.Keys);
        //        expense.Category.Id = CATEGORY_MAPPING[bestCategory];
        //        expense.Category.Name = bestCategory;


        //        // 2. Extract Payment Method using zero-shot classification
        //        bool mentionsUPI = text.Contains("upi", StringComparison.OrdinalIgnoreCase);
        //        bool mentionsCard = text.Contains("card", StringComparison.OrdinalIgnoreCase);

        //        string bestPaymentMethod;

        //        if (!mentionsUPI && !mentionsCard)
        //        {
        //            // Don’t call zero-shot; default to Cash
        //            bestPaymentMethod = "Cash";
        //        }
        //        else
        //        {
        //            bestPaymentMethod = await GetClassificationAsync(text, PAYMENT_METHOD_MAPPING.Keys);
        //        }
        //        expense.PaymentMethod.Id = PAYMENT_METHOD_MAPPING[bestPaymentMethod];
        //        expense.PaymentMethod.Name = bestPaymentMethod;

        //        // 3. Extract Amount using regex (looks for number with optional decimal places)
        //        Match amountMatch = Regex.Match(ConvertSpelledAmountToStructured(text), @"^[0-9]{1,3}(,[0-9]{2})*(,[0-9]{3})?$");
        //        if (amountMatch.Success)
        //        {
        //            expense.Amount = decimal.Parse(amountMatch.Value);
        //        }

        //        // 4. Determine Payment Status using zero-shot classification
        //        string bestStatus = await GetClassificationAsync(text, new[] { "Paid", "Pending" });
        //        // If "Pending" is the best label, mark it as not paid
        //        expense.Paid = !bestStatus.Equals("Pending", StringComparison.OrdinalIgnoreCase);

        //        // 5. Determine Date using Microsoft DateTime Recognizer 
        //        expense.Date = await ExtractDateFromTextAsync(text);


        //        // 6. Return expense
        //        return expense;
        //    }
        //    catch
        //    {
        //        ExceptionString = "Could not create expense, Please try again later!";
        //        await Application.Current.MainPage.DisplayAlert("Alert", ExceptionString, "OK");
        //        return null;
        //    }

        //}

        public async Task<string> GeminiStructuredText(string SpeechText)
        {
            string apiKey = "AIzaSyAMXpjR0ZPBCyDoraLmg7R6gLiANMusIeM";
            string endpoint = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key=AIzaSyAMXpjR0ZPBCyDoraLmg7R6gLiANMusIeM";
            string structuredText = string.Empty;
            try
            {
                var promptText = $@"
                Extract the following from this text and format it as JSON with:
                - amount
                - datetime (if no datetime is mentioned then return the current datetime)
                - payment method(options: Cash, UPI, Card, if not mentioned then Cash by default)
                - category (out of these options which best suits: Entertainment, Food, Travel, Shopping, Bills, Education, Groceries)
                - description (give a short description for this expense)

                Receipt Text:
                ""{SpeechText}""
                ";

                var requestBody = new
                {
                    contents = new[]
                    {
            new {
                parts = new[] {
                    new { text = promptText }
                }
            }
        }
                };

                using var client = new HttpClient();
                var json = System.Text.Json.JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                //var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-pro:generateContent?key=YOUR_API_KEY";
                var response = await client.PostAsync(endpoint, content);
                var result = await response.Content.ReadAsStringAsync();

                return result;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public static StructuredExpense ParseGeminiExpense(string geminiResponse)
        {
            try
            {
                var jsonDoc = JsonDocument.Parse(geminiResponse);
                var text = jsonDoc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                // Match content inside ```json ... ```
                var match = Regex.Match(text, @"```json\s*(\{.*?\})\s*```", RegexOptions.Singleline);
                if (!match.Success) return null;

                string jsonText = match.Groups[1].Value;

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var expense = JsonSerializer.Deserialize<StructuredExpense>(jsonText, options);
                return expense;
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public async Task<Expense> CreatingExpenseFromSpeech(string transcribedText)
        {
            try
            {
                var httpclient = new HttpClient();
                var service = new ExpenseExtractorService(httpclient);
                string Result = await service.GeminiStructuredText(transcribedText);
                StructuredExpense structuredExpense = ParseGeminiExpense(Result);

                var expense = new Expense
                {
                    // From Transaction base class
                    Id = Guid.NewGuid(),
                    Date = structuredExpense.datetime,
                    Amount = structuredExpense.amount,
                    Description = structuredExpense.description,
                    PaymentMethod = new PaymentMethod { Id = PAYMENT_METHOD_MAPPING[structuredExpense.payment_method], Name = structuredExpense.payment_method },

                    // Expense-specific properties
                    Category = new Category { Id = CATEGORY_MAPPING[structuredExpense.category], Name = structuredExpense.category },
                    Paid = true
                };
                return expense;
            }catch(Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
           
        }


        // 1) Small dictionary for spelled-out numbers (expand as needed)
        private static readonly Dictionary<string, int> SpelledNumbers = new(StringComparer.OrdinalIgnoreCase)
    {
        { "zero", 0 },
        { "one", 1 },
        { "two", 2 },
        { "three", 3 },
        { "four", 4 },
        { "five", 5 },
        { "six", 6 },
        { "seven", 7 },
        { "eight", 8 },
        { "nine", 9 },
        { "ten", 10 },
        { "eleven", 11 },
        { "twelve", 12 },
        { "thirteen", 13 },
        { "fourteen", 14 },
        { "fifteen", 15 },
        { "sixteen", 16 },
        { "seventeen", 17 },
        { "eighteen", 18 },
        { "nineteen", 19 },
        { "twenty", 20 },
        { "twenty-one", 21 },
        { "twenty-two", 22 },
        { "twenty-three", 23 },
        { "twenty-four", 24 },
        { "twenty-five", 25 },
        { "twenty-six", 26 },
        { "twenty-seven", 27 },
        { "twenty-eight", 28 },
        { "twenty-nine", 29 },
        { "thirty", 30 },
        { "thirty-one", 31 },
        { "thirty-two", 32 },
        { "thirty-three", 33 },
        { "thirty-four", 34 },
        { "thirty-five", 35 },
        { "thirty-six", 36 },
        { "thirty-seven", 37 },
        { "thirty-eight", 38 },
        { "thirty-nine", 39 },
        { "forty", 40 },
        { "forty-one", 41 },
        { "forty-two", 42 },
        { "forty-three", 43 },
        { "forty-four", 44 },
        { "forty-five", 45 },
        { "forty-six", 46 },
        { "forty-seven", 47 },
        { "forty-eight", 48 },
        { "forty-nine", 49 },
        { "fifty", 50 },
        { "fifty-one", 51 },
        { "fifty-two", 52 },
        { "fifty-three", 53 },
        { "fifty-four", 54 },
        { "fifty-five", 55 },
        { "fifty-six", 56 },
        { "fifty-seven", 57 },
        { "fifty-eight", 58 },
        { "fifty-nine", 59 },
        { "sixty", 60 },
        { "sixty-one", 61 },
        { "sixty-two", 62 },
        { "sixty-three", 63 },
        { "sixty-four", 64 },
        { "sixty-five", 65 },
        { "sixty-six", 66 },
        { "sixty-seven", 67 },
        { "sixty-eight", 68 },
        { "sixty-nine", 69 },
        { "seventy", 70 },
        { "seventy-one", 71 },
        { "seventy-two", 72 },
        { "seventy-three", 73 },
        { "seventy-four", 74 },
        { "seventy-five", 75 },
        { "seventy-six", 76 },
        { "seventy-seven", 77 },
        { "seventy-eight", 78 },
        { "seventy-nine", 79 },
        { "eighty", 80 },
        { "eighty-one", 81 },
        { "eighty-two", 82 },
        { "eighty-three", 83 },
        { "eighty-four", 84 },
        { "eighty-five", 85 },
        { "eighty-six", 86 },
        { "eighty-seven", 87 },
        { "eighty-eight", 88 },
        { "eighty-nine", 89 },
        { "ninety", 90 },
        { "ninety-one", 91 },
        { "ninety-two", 92 },
        { "ninety-three", 93 },
        { "ninety-four", 94 },
        { "ninety-five", 95 },
        { "ninety-six", 96 },
        { "ninety-seven", 97 },
        { "ninety-eight", 98 },
        { "ninety-nine", 99 }

    };

        // 2) Dictionary for Indian numeric units
        private static readonly Dictionary<string, int> Units = new(StringComparer.OrdinalIgnoreCase)
    {
        { "thousand", 1000 },
        { "thousands", 1000 },
        { "lakh", 100000 },
        { "lakhs", 100000 },
        { "crore", 10000000 },
        { "crores", 10000000 }
    };

        /// <summary>
        /// Parses text like "2 lakh" or "two thousands" and returns
        /// a string in Indian numbering format, e.g. "2,00,000" or "2,000".
        /// </summary>
        public static string ConvertSpelledAmountToStructured(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Split by spaces
            var tokens = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int numericValue = 0;
            int multiplier = 1;

            foreach (var token in tokens)
            {
                // 1) Check if token is a spelled-out number
                if (SpelledNumbers.TryGetValue(token, out int spelledNum))
                {
                    numericValue = spelledNum;
                }
                // 2) Check if token is a numeric string
                else if (int.TryParse(token.Replace(",", ""), out int parsedNum))
                {
                    numericValue = parsedNum;
                }
                // 3) Check if token is a recognized unit
                else if (Units.TryGetValue(token, out int unitFactor))
                {
                    multiplier = unitFactor;
                }
            }

            // Final amount
            long finalAmount = (long)numericValue * multiplier;

            // Convert to Indian numbering format
            return ToIndianNumberFormat(finalAmount);
        }


        /// <summary>
        /// Converts a long integer to Indian numbering format.
        /// Example: 200000 => "2,00,000"
        /// </summary>
        private static string ToIndianNumberFormat(long number)
        {
            // Convert to string
            string s = number.ToString();
            int length = s.Length;

            // If length <= 3, just return
            if (length <= 3)
                return s;

            // Last 3 digits
            string last3 = s.Substring(length - 3);
            // The remaining digits before the last 3
            string rest = s.Substring(0, length - 3);

            // We'll insert commas every 2 digits in 'rest', from right to left
            var sb = new StringBuilder();
            while (rest.Length > 2)
            {
                // take last 2 digits from 'rest'
                string group = rest.Substring(rest.Length - 2);
                rest = rest.Substring(0, rest.Length - 2);
                sb.Insert(0, "," + group);
            }

            // Add whatever is left in 'rest'
            sb.Insert(0, rest);

            // Append the last 3 digits
            sb.Append("," + last3);

            return sb.ToString();
        }
    }
}
