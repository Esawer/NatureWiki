using NatureWiki.Services;
using Microsoft.Extensions.Logging;
using NatureWiki.ViewModels;

namespace NatureWiki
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
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<ArticleViewModel>();
            builder.Services.AddTransient<CategoryPage>();
            builder.Services.AddTransient<CategoryPageViewModel>();
            builder.Services.AddSingleton<ArticleDatabase>();
            builder.Services.AddTransient<ArticlePage>();
            builder.Services.AddTransient<ArticlePageViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
