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


namespace MoneyTrail.Services
{


    public class OCRExpenseExtractorService
    {
        


        public OCRExpenseExtractorService(HttpClient httpClient)
        {
            //    _httpClient = httpClient;
            //    //    // Set the Authorization header for the Hugging Face API
            //    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", API_KEY);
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


        public async Task<string> ExtractExpenseDetails(string base64Content)
        {
            //string accessToken = "AIzaSyC_YNFAV2nT8zKZyeJuWWIraUsHcN7PIQY";
            string accessToken = await GetGoogleAccessTokenAsync();
            var apiUrl = "https://us-documentai.googleapis.com/v1/projects/418538579748/locations/us/processors/2a62f4b907130db5:process";


            var jsonRequest = new
            {
                rawDocument = new
                {
                    content = base64Content,
                    mimeType = "application/pdf" // or image/jpeg, image/png
                }
            };

            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(jsonRequest));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiUrl, content);
            string responseString = await response.Content.ReadAsStringAsync();

            Console.WriteLine("Response:");
            Console.WriteLine(responseString);
            return responseString;
        }


        public async Task<string> GetGoogleAccessTokenAsync()
        {
            // OAuth 2.0 endpoints and parameters
            var authUrl = new Uri("https://accounts.google.com/o/oauth2/v2/auth");
            var clientId = "418538579748-dmbgm0645u6g653ougcnvlti3oig3m7m.apps.googleusercontent.com";
            var redirectUrl = new Uri("com.googleusercontent.apps.418538579748-dmbgm0645u6g653ougcnvlti3oig3m7m:/oauth2redirect");

            // Construct the authorization URL with necessary parameters
            var authRequestUrl = new Uri($"{authUrl}?client_id={clientId}" +
                                         $"&redirect_uri={Uri.EscapeDataString(redirectUrl.ToString())}" +
                                         $"&response_type=token" +
                                         $"&scope=https://www.googleapis.com/auth/cloud-platform" +
                                         $"&access_type=offline" +
                                         $"&include_granted_scopes=true");

            try
            {
                // Initiate OAuth 2.0 authentication flow
                var result = await WebAuthenticator.Default.AuthenticateAsync(new WebAuthenticatorOptions
                {
                    Url = authRequestUrl,
                    CallbackUrl = redirectUrl
                });

                // Get the access token from the authentication result
                var accessToken = result?.AccessToken;
                return accessToken;
            }
            catch (Exception ex)
            {
                // Handle any errors during the authentication process
                Console.WriteLine($"Error during authentication: {ex.Message}");
                return null;
            }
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
