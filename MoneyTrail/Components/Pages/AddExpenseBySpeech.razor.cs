using System.Text.Json;
using ExpenseExtraction;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MoneyTrail.Models;
using MoneyTrail.Services;


namespace MoneyTrail.Components.Pages
{
    public partial class AddExpenseBySpeech
    {
        /// <summary>
        /// Services Injected
        /// </summary>
        [Inject]
        ExpenseExtractorService ExpenseExtractorService { get; set; }

        [Inject]
        IAudioService AudioService { get; set; }

        [Inject]
        ExpenseService ExpenseService { get; set; }
        ///Ends Here


        
        
        /// <summary>
        /// Processing Expense Logic to Extract expense
        /// </summary>
        private string transcribedText;
        private Expense ExtractedExpense;

        private bool IsRecording = false;
        private bool IsLoading = false;

        private async Task ProcessExpense()
        {
            if (AudioBytes == null || AudioBytes.Length == 0)
            {
                transcribedText = "No audio recorded.";
                StateHasChanged();
                return;
            }
            IsLoading = true;     // Show loading spinner (processing speech)
            StateHasChanged();

            ExtractedExpense = await ExpenseExtractorService.CreatingExpenseFromSpeech(transcribedText);
            IsLoading = false;  // Hide loading spinner
            StateHasChanged();


            OpenAddPopup();

            StateHasChanged();

        }
        ///Ends here


        ///<summary>
        ///Opening AddExpensePopupBySpeech window
        /// </summary>
        //Local Variables 
        private bool IsAddPopupVisible { get; set; } = false;

        private void OpenAddPopup()
        {
            IsAddPopupVisible = true;
        }

        private void CloseAddPopup()
        {
            IsAddPopupVisible = false;

        }



        /// <summary>
        /// Starts Stop recording Logic
        /// </summary>


        // Local variables
        private Stream recordedAudioStream;
        private string AudioSource { get; set; }
        private byte[] AudioBytes;

       

        public async Task StartRecording()
        {
            var permissionStatus = await Permissions.RequestAsync<Permissions.Microphone>();
            if (permissionStatus != PermissionStatus.Granted)
            {
                return; // Exit if permission is denied
            }

            // Simulate recording for a few seconds
            //await Task.Delay(3000);  // Replace with actual speech recording logic

            IsRecording = true;   // Start the pulsating ring animation
            StateHasChanged();


            await AudioService.StartRecordingAsync();
            
        }


        public async Task StopRecording()
        {
            
            StateHasChanged();

            recordedAudioStream = await AudioService.StopRecordingAsync();

            IsRecording = false;  // Stop the pulsating animation

            StateHasChanged();



            if (recordedAudioStream == null || recordedAudioStream.Length == 0)
            {
                transcribedText = "Recording failed. Please try again.";
                StateHasChanged();
                return;
            }

            AudioBytes = new byte[recordedAudioStream.Length];
            await recordedAudioStream.ReadAsync(AudioBytes, 0, (int)recordedAudioStream.Length);

            AudioSource = $"data:audio/mpeg;base64,{Convert.ToBase64String(AudioBytes)}";

            IsLoading = true;
            StateHasChanged();
            
            
            // Convert audio to text
            transcribedText = await ExpenseExtractorService.ConvertAudioToTextAsync(AudioBytes);

            IsLoading = false;
            StateHasChanged();
        }
        ///Ends Here





        /// <summary>
        /// Popup Logic
        /// </summary>
        public bool IsPopupVisible { get; set; } = false;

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
        
        ///Ends Here
        ///

    }
}
