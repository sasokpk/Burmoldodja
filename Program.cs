using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using C3.Game;

/// <summary>
/// Точка входа в приложение
/// </summary>
class Program
{
    static void Main()
    {
        using var game = new GameManager(
            GameWindowSettings.Default,
            new NativeWindowSettings
            {
                ClientSize = new Vector2i(800, 600),
                Title = "Rhythm Game",
                Flags = ContextFlags.ForwardCompatible
            });

        game.Run();
    }
}
