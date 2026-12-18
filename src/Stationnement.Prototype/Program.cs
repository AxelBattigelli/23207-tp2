using Avalonia;

namespace Stationnement.Prototype;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        ApplicationServices.Installer();
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
