using Tab.Services;
#if ANDROID
using   Tab.Platforms.Android;
#endif
using Tab.ViewModels;
using Tab.Views;

namespace Tab;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

#if ANDROID
        builder.Services.AddSingleton<IAppSwitchService, AppSwitchService_Android>();
#else
        builder.Services.AddSingleton<IAppSwitchService, AppSwitchService>(); // fallback
#endif

        builder.Services.AddSingleton<AppSwitchViewModel>();

        builder.Services.AddTransient<AppSwitchViewModel>();
        builder.Services.AddTransient<TabSwitch>();
        builder.Services.AddTransient<MainPage>();


        return builder.Build();
    }
}
