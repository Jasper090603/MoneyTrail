using System;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using MoneyTrail.Models;
using System.Diagnostics;
using Newtonsoft.Json.Linq;
using Google.Cloud.Vision.V1;
using GcvImage = Google.Cloud.Vision.V1.Image;
using Google.Apis.Auth.OAuth2;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using System.Net.Http;


namespace MoneyTrail.Services
{


    public class OCRExpenseExtractorService
    {

        public string ExtractedText;
        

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


        public OCRExpenseExtractorService(HttpClient httpClient)
        {
            //    _httpClient = httpClient;
            //    //    // Set the Authorization header for the Hugging Face API
            //    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", API_KEY);
        }


        public class StructuredExpense
        {
            public decimal amount { get; set; }
            public DateTime datetime { get; set; }
            public string payment_method { get; set; }
            public string category { get; set; }
            public bool paid { get; set; }
            public string description { get; set; }
        }

        // Hardcoded API key (replace with your actual API key)
        private const string ApiKey = "AIzaSyC_YNFAV2nT8zKZyeJuWWIraUsHcN7PIQY";
        private const string VisionApiUrl = "https://vision.googleapis.com/v1/images:annotate?key=" + ApiKey;

  

        /// <summary>
        /// Extracts text from an image provided as a Base64-encoded string using Google OCR.
        /// </summary>
        /// <param name="base64Image">The Base64 encoded image string.</param>
        /// <returns>The detected text from the image.</returns>
        public async Task<string> ExtractTextFromImageAsync(string base64Image)
        {
            using (var httpClient = new HttpClient())
            {
                // Create the request payload according to the Cloud Vision API spec.
                var requestPayload = new
                {
                    requests = new[]
                    {
                        new
                        {
                            image = new { content = base64Image },
                            features = new[]
                            {
                                new { type = "TEXT_DETECTION" }
                            }
                        }
                    }
                };

                // Serialize the payload to JSON.
                var jsonPayload = JsonConvert.SerializeObject(requestPayload);
                var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                // Send the POST request to the Google Vision API.
                var response = await httpClient.PostAsync(VisionApiUrl, httpContent);

                if (!response.IsSuccessStatusCode)
                {
                    // Optionally log the error or throw an exception.
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Google Vision API error: {response.StatusCode}: {errorContent}");
                }

                // Read and parse the response.
                var jsonResponse = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(jsonResponse);

                // Extract the text from the fullTextAnnotation object.
                if (result.responses.Count > 0 && result.responses[0].fullTextAnnotation != null)
                {
                    return result.responses[0].fullTextAnnotation.text;
                }
                else
                {
                    return string.Empty;
                }
            }
        }


        public async Task<string> GeminiStructuredText(string receiptText)
        {
            string apiKey = "AIzaSyAMXpjR0ZPBCyDoraLmg7R6gLiANMusIeM";
            string endpoint = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key=AIzaSyAMXpjR0ZPBCyDoraLmg7R6gLiANMusIeM";
            string structuredText = string.Empty;
            try
            {
                var promptText = $@"
                Extract the following from this receipt text and format it as JSON with:
                - amount
                - datetime
                - payment method(options: Cash, UPI, Card, if not mentioned then Cash by default)
                - category (out of these options which best suits: Entertainment, Food, Travel, Shopping, Bills, Education, Groceries)
                - description (give a short description for this expense)

                Receipt Text:
                ""{receiptText}""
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

                var expense = System.Text.Json.JsonSerializer.Deserialize<StructuredExpense>(jsonText, options);
                return expense;
            }
            catch
            {
                return null;
            }
        }


        public async Task<Expense> CreatingExpenseFromScan()
        {
            var httpclient = new HttpClient();
            var service = new OCRExpenseExtractorService(httpclient);
            string Result = await service.GeminiStructuredText(ExtractedText);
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
        }



       

        public string CleanBase64String(string base64String)
        {
            // Check if the string contains a comma, which separates the metadata from the data.
            var commaIndex = base64String.IndexOf(',');
            if (commaIndex != -1)
            {
                // Extract only the part after the comma
                return base64String.Substring(commaIndex + 1);
            }
            return base64String;
        }


    }
}
