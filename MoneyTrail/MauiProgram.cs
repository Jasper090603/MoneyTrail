using ExpenseExtraction;
using Microsoft.Extensions.Logging;
using MoneyTrail.Services;
using Plugin.Maui.Audio;
using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.AspNetCore.Components.WebView.Maui;
using Blazorise;
using Blazorise.Material;
using Blazorise.Icons.Material;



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

            // Add Blazorise services
            builder.Services
                .AddBlazorise()
                .AddMaterialProviders()
                .AddMaterialIcons();

            builder.Services.AddSingleton<ExpenseService>();
            builder.Services.AddHttpClient<ExpenseExtractorService>();
            builder.Services.AddHttpClient<OCRExpenseExtractorService>();

            builder.Services.AddSingleton(AudioManager.Current);
            builder.Services.AddSingleton<IAudioService, AudioService>();

            builder.Services.AddScoped<IdatabaseService, SqlServerService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
