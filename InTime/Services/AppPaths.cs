using System;
using System.IO;

namespace InTime.Services
{
    public static class AppPaths
    {
        private static readonly Lazy<string> _musicRoot = new Lazy<string>(ResolveMusicRoot);
        private static readonly Lazy<string> _assetsRoot = new Lazy<string>(ResolveAssetsRoot);

        public static string MusicRoot => _musicRoot.Value;
        public static string AssetsRoot => _assetsRoot.Value;

        public static string LocalAppDataRoot
        {
            get
            {
                string root = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "InTime");
                Directory.CreateDirectory(root);
                return root;
            }
        }

        public static string UserStatePath => Path.Combine(LocalAppDataRoot, "user-state.json");
        public static string AutoLoginPath => Path.Combine(LocalAppDataRoot, "auto.log");

        // Playlist covers live next to the state file rather than inside it, so
        // user-state.json stays small and readable.
        public static string PlaylistCoversDir
        {
            get
            {
                string dir = Path.Combine(LocalAppDataRoot, "playlist-covers");
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        private static string ResolveMusicRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "InTime", "Music");
                if (Directory.Exists(candidate)) return candidate;

                candidate = Path.Combine(dir.FullName, "Music");
                if (Directory.Exists(candidate)) return candidate;

                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException(
                "Could not locate the 'Music' folder. Expected to find InTime/Music/ above " +
                AppDomain.CurrentDomain.BaseDirectory);
        }

        private static string ResolveAssetsRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "InTime", "Assets");
                if (Directory.Exists(candidate)) return candidate;

                candidate = Path.Combine(dir.FullName, "Assets");
                if (Directory.Exists(candidate)) return candidate;

                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("Could not locate the 'Assets' folder.");
        }
    }
}
