using Microsoft.Extensions.Logging;
using RecipePlanner_Basis.Services;
using RecipePlanner_Basis.ViewModels;
using RecipePlanner_Basis.Views;

namespace RecipePlanner_Basis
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Services
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<N8NChefService>();

            // ViewModels
            builder.Services.AddTransient<ReceptenViewModel>();
            builder.Services.AddTransient<ReceptDetailViewModel>();
            builder.Services.AddTransient<ReceptToevoegenViewModel>();
            builder.Services.AddSingleton<BoodschappenlijstViewModel>();
            builder.Services.AddTransient<AiChefViewModel>();

            // Views
            builder.Services.AddTransient<ReceptenPage>();
            builder.Services.AddTransient<ReceptDetailPage>();
            builder.Services.AddTransient<ReceptToevoegenPage>();
            builder.Services.AddSingleton<BoodschappenlijstPage>();
            builder.Services.AddTransient<AiChefPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
