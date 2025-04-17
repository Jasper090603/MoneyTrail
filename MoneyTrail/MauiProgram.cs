using ExpenseExtraction;
using Microsoft.Extensions.Logging;
using MoneyTrail.Services;
using Plugin.Maui.Audio;
using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.AspNetCore.Components.WebView.Maui;



namespace MoneyTrail
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddSingleton<ExpenseService>();
            builder.Services.AddHttpClient<ExpenseExtractorService>();
            builder.Services.AddHttpClient<OCRExpenseExtractorService>();

            builder.Services.AddSingleton(AudioManager.Current);
            builder.Services.AddSingleton<IAudioService, AudioService>();


#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
