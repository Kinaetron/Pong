using MoonWorks;

namespace Pong;

internal class Program
{
    static void Main()
    {
        var windowCreateInfo = new WindowCreateInfo("Pong", Dimensions.GAME_WIDTH, Dimensions.GAME_HEIGHT, ScreenMode.Windowed);
        var framePacingSettings = FramePacingSettings.CreateLatencyOptimized(60, 60);

        var game = new PongGame(
            new AppInfo("Pong", "Pong"),
            windowCreateInfo,
            framePacingSettings);

        game.Run();
    }
}