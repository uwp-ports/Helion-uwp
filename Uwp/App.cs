using Helion.Client;
using SDL2;
using System;

/*
 * A no frills mini wrapper to kick off helion
 * 
 * Unfortunately I don't know of another way to cap into client
 * without making it a library which makes upstreaming messy :/
 */
namespace HelionUwpWrapper
{
    class Wrapper
    {
        public static int Main(string[] args)
        {
            // This handles all the ugly UWP wrapping and gamepad event init
            return SDL.SDL_WinRTRunApp(Bootstrap, IntPtr.Zero);
        }

        private static int Bootstrap(int count, IntPtr[] args)
        {
            // Paths manager doesn't have access to winrt namespaces, could maybe do sdl prefpath but this works too
            // See the app cfg dir in an env var for the app to read later
            Environment.SetEnvironmentVariable("HELION_CFG_DIR", Windows.Storage.ApplicationData.Current.LocalFolder.Path);

            // UWP is now initialized, ready to launch main app code
            // todo: mod select menu
            Client.Main(["helion.exe",
                "-iwad", "E:/zandronum/doom2.wad",
                "-file", "E:/zandronum/id1.wad",
                //"-warp", "32"
            ]);

            return 0;
        }
    }

}
