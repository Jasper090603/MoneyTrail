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
        [Inject]
        ExpenseExtractorService ExpenseExtractorService { get; set; }

        [Inject]
        IAudioService AudioService { get; set; }

        [Inject]
        ExpenseService ExpenseService { get; set; }

        // Local variables
        private Stream recordedAudioStream;
        private string AudioSource { get; set; }

        private byte[] AudioBytes;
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

            StateHasChanged();

            string errorText = ExpenseService.Create(ExtractedExpense);

            string Result;


            if (String.IsNullOrWhiteSpace(errorText))
            {
                Result = "Expense Added Successfully!";
                ShowAlert(Result);
            }
            else
            {
                Result = errorText;
                ShowAlert(Result);
            }

        }



        private async Task ShowAlert(string Result)
        {
            await Application.Current.MainPage.DisplayAlert("Alert", Result, "OK");
        }





        /// <summary>
        /// Starts recording
        /// </summary>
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






        /// <summary>
        /// Stop recording
        /// </summary>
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
        //Ends Here


    }
}
