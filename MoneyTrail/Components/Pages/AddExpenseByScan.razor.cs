using System.Diagnostics;
using System.Threading.Tasks;
using ExpenseExtraction;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Microsoft.Maui.Controls;
using MoneyTrail.Models;
using MoneyTrail.Services;



namespace MoneyTrail.Components.Pages
{
    public partial class AddExpenseByScan
    {
        
        private string imagePath;      // Actual file path on the device
        private string base64Image;    // For displaying the image in the Blazor WebView

        private Expense ExtractedExpense;

        private bool IsLoading = false;

        private bool ShowEnlargedPreview { get; set; } = false;


        [Inject]
        OCRExpenseExtractorService OCRExpenseExtractorService { get; set; }

        [Inject]
        ExpenseExtractorService ExpenseExtractorService { get; set; }




        private async Task OpenCamera()
        {
            try
            {
                if (MediaPicker.Default.IsCaptureSupported)
                {
                    var photo = await MediaPicker.Default.CapturePhotoAsync();
                    if (photo != null)
                    {
                        // Save the photo to the device
                        var localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
                        using (var sourceStream = await photo.OpenReadAsync())
                        using (var destinationStream = File.OpenWrite(localFilePath))
                        {
                            await sourceStream.CopyToAsync(destinationStream);
                        }

                        // Store the path for later use (OCR, etc.)
                        imagePath = localFilePath;

                        // Read the file into memory to create a Base64 string
                        using var fileStream = File.OpenRead(localFilePath);
                        using var ms = new MemoryStream();
                        await fileStream.CopyToAsync(ms);
                        var bytes = ms.ToArray();
                        var base64 = Convert.ToBase64String(bytes);

                        // Use a data URL for the <img> src
                        // If your images can be JPG, PNG, etc., you might detect content type. 
                        // Here we assume PNG for demonstration.
                        base64Image = $"data:image/png;base64,{base64}";
                    }
                }
                else
                {
                    await ShowAlert("Camera not supported on this device.");
                }
            }
            catch (Exception ex)
            {
                await ShowAlert($"Error capturing image: {ex.Message}");
            }
        }



        private async Task UploadFromGallery()
        {
            try
            {
                // Check if MediaPicker is available (no separate IsPickSupported in MAUI)
                if (MediaPicker.Default != null)
                {
                    var photo = await MediaPicker.Default.PickPhotoAsync();

                    if (photo != null)
                    {
                        // Save to cache directory
                        var localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
                        using (var sourceStream = await photo.OpenReadAsync())
                        using (var destinationStream = File.OpenWrite(localFilePath))
                        {
                            await sourceStream.CopyToAsync(destinationStream);
                        }

                        imagePath = localFilePath;

                        // Convert to base64 for display
                        using var fileStream = File.OpenRead(localFilePath);
                        using var ms = new MemoryStream();
                        await fileStream.CopyToAsync(ms);
                        var bytes = ms.ToArray();
                        var base64 = Convert.ToBase64String(bytes);
                        base64Image = $"data:image/{GetImageFormat(photo.FileName)};base64,{base64}";
                    }
                }
                else
                {
                    await ShowAlert("Gallery access not available on this device.");
                }
            }
            catch (Exception ex)
            {
                await ShowAlert($"Error selecting image: {ex.Message}");
            }
        }

        // Helper method to get correct image format for data URL
        private string GetImageFormat(string fileName)
        {
            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "jpeg",
                ".png" => "png",
                ".gif" => "gif",
                _ => "png" // default
            };
        }



        private async Task AcceptImage()
        {
            IsLoading = true;
            // The user has confirmed they want to use this image.
            // imagePath holds the actual file path for OCR or other processing.
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                
               
                //IsLoading = false;

                string cleanbase64Image = OCRExpenseExtractorService.CleanBase64String(base64Image);
                OCRExpenseExtractorService.ExtractedText = await OCRExpenseExtractorService.ExtractTextFromImageAsync(cleanbase64Image);

                //string Result = await OCRExpenseExtractorService.GeminiStructuredText(ExtractedText);

                ExtractedExpense = await OCRExpenseExtractorService.CreatingExpenseFromScan();
                ExtractedExpense.imagePath = imagePath;
                IsLoading = false;
                OpenAddPopupByScan();
            }
            else
            {
                Debug.WriteLine("No image found");
                IsLoading = false;
            }
            
        }

        private async Task RetakeImage()
        {
            DeleteCurrentImageFile();
            base64Image = null;
            imagePath = null;
            await OpenCamera();
        }

        private void DeleteImage()
        {
            DeleteCurrentImageFile();
            base64Image = null;
            imagePath = null;
        }

        private void DeleteCurrentImageFile()
        {
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                File.Delete(imagePath);
            }
        }

        private async Task ShowAlert(string message)
        {
            // Simple console alert, or replace with platform-specific UI.
            await Task.Run(() => Console.WriteLine(message));
        }




        /// <summary>
        /// For Popup of AddExpenseByScan Page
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

        







        ///<summary>
        ///Opening AddExpensePopupByScan window
        /// </summary>
        //Local Variables 
        private bool IsAddPopupVisible { get; set; } = false;

        private void OpenAddPopupByScan()
        {
            IsAddPopupVisible = true;
        }

        private void CloseAddPopupByScan()
        {
            IsAddPopupVisible = false;

        }

        [Parameter] public EventCallback OnClose { get; set; }
    }
}
