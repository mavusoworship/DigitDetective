using Microsoft.Extensions.Logging;

namespace DigitDetective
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
                    fonts.AddFont("HappyFestive-MAYVn.ttf", "HappyFestive");
                    fonts.AddFont("Vademecu.ttf", "Vademecu");
                    fonts.AddFont("Dripper.ttf", "Dripper");
                    fonts.AddFont("Branda.ttf", "Branda");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
