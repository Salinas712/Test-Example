using MAUI_Test.Services;
using MAUI_Test.ViewModels;
using Microsoft.Extensions.Logging;

namespace MAUI_Test;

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
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<APiConnection>();
        
        //ViewModels
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<DetailsViewModel>();
        
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}