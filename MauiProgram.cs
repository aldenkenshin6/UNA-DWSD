using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using UNA1.Services;

namespace UNA1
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

            // Initiate Roles
            //builder.Services.Configure<Roles>(
            //    config.GetSection("Roles"));

// Maximize the screen
#if WINDOWS
builder.ConfigureLifecycleEvents(events => {

    events.AddWindows(windows => {
        windows.OnWindowCreated(window => {

            var nativeWindow = (Microsoft.UI.Xaml.Window)window;

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
            var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);

            if (appWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
            {
                presenter.Maximize();
            }
        });
    });
});
#endif

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
