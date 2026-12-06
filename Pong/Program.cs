using MoonWorks;

namespace Pong;

internal class Program
{
    static void Main()
    {
        var windowCreateInfo = new WindowCreateInfo("Pong", 1920, 1080, ScreenMode.Windowed);
        var framePacingSettings = FramePacingSettings.CreateLatencyOptimized(60, 60);

        var game = new PongGame(
            new AppInfo("Pong", "Pong"),
            windowCreateInfo,
            framePacingSettings);

        game.Run();
    }
}