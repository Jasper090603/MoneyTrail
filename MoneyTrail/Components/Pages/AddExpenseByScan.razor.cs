using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace MoneyTrail.Components.Pages
{
    public partial class AddExpenseByScan
    {
        private string statusMessage = string.Empty;
        private List<string> savedFiles = new();

        // Upload file and save to local storage
        private async Task UploadFile(InputFileChangeEventArgs e)
        {
            var file = e.File;

            if (file != null)
            {
                var fileName = file.Name;
                var filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);

                using var stream = file.OpenReadStream(5 * 1024 * 1024); // 5 MB max file size
                using var fileStream = File.Create(filePath);
                await stream.CopyToAsync(fileStream);

                statusMessage = $"File saved: {filePath}";
            }
            else
            {
                statusMessage = "No file selected.";
            }
        }

        // List saved files
        private void ListFiles()
        {
            savedFiles.Clear();
            var files = Directory.GetFiles(FileSystem.AppDataDirectory);

            foreach (var file in files)
            {
                savedFiles.Add(Path.GetFileName(file));
            }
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

        [Parameter] public EventCallback OnClose { get; set; }
    }
}
