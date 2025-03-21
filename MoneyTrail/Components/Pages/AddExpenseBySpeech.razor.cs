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

        private async Task ProcessExpense()
        {
            if (AudioBytes == null || AudioBytes.Length == 0)
            {
                transcribedText = "No audio recorded.";
                StateHasChanged();
                return;
            }

            ExtractedExpense = await ExpenseExtractorService.ExtractExpenseDetailsAsync(transcribedText);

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

        public async void StartRecording()
        {
            if (await Permissions.RequestAsync<Permissions.Microphone>() != PermissionStatus.Granted)
            {
                ;
            }
            else
            {
                await AudioService.StartRecordingAsync();
            }
        }


        public async void StopRecording()
        {
            recordedAudioStream = await AudioService.StopRecordingAsync();

            AudioBytes = new byte[recordedAudioStream.Length];

            await recordedAudioStream.ReadAsync(AudioBytes, 0, (int)recordedAudioStream.Length);
            var base64String = Convert.ToBase64String(AudioBytes);

            AudioSource = $"data:audio/mpeg;base64,{base64String}";

            // Converting audio to text
            transcribedText = await ExpenseExtractorService.ConvertAudioToTextAsync(AudioBytes);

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
    }
}
