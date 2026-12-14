using Avalonia;
using Avalonia.Headless;

namespace Stationnement.Prototype;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var capturer = Array.IndexOf(args, "--capturer");
        if (capturer >= 0)
        {
            var dossier = capturer + 1 < args.Length ? args[capturer + 1] : "captures";
            BuildAvaloniaApp()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
            Capturer.Executer(dossier);
            return;
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
