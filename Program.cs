using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;

namespace CubeExplorer
{
    public static class Program
    {
        public static void Main()
        {
            var gws = GameWindowSettings.Default;
            gws.UpdateFrequency = 0.0;

            var nws = new NativeWindowSettings()
            {
                ClientSize = new Vector2i(1280, 720),
                Title = "Floating Island",
                Flags = OpenTK.Windowing.Common.ContextFlags.ForwardCompatible
            };

            using var game = new Game(gws, nws);
            game.Run();
        }
    }
}
