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

        /// <summary>
        /// Full path to an asset, or null when it is not on disk. Assets are compiled
        /// into the exe as WPF resources and never copied to the output folder, so a
        /// build running away from the source tree has none of them.
        /// </summary>
        public static string AssetFile(string fileName)
        {
            try
            {
                string path = Path.Combine(AssetsRoot, fileName);
                return File.Exists(path) ? path : null;
            }
            catch
            {
                return null;
            }
        }

        // Neither resolver throws. A missing folder has to degrade into an empty
        // library rather than an exception: LocalMusicLibrary.Instance is a Lazy<T>,
        // which caches a constructor exception and rethrows it on every later access,
        // so one throw here takes down every call site that touches the library.
        private static string ResolveMusicRoot()
        {
            string found = FindUpwards("Music");
            if (found != null) return found;

            // Give the user an obvious place to drop files in.
            string fallback = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Music");
            try { Directory.CreateDirectory(fallback); }
            catch (Exception ex) { Console.WriteLine("Could not create a Music folder: " + ex.Message); }
            return fallback;
        }

        private static string ResolveAssetsRoot()
        {
            return FindUpwards("Assets")
                   ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
        }

        private static string FindUpwards(string folderName)
        {
            DirectoryInfo dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "InTime", folderName);
                if (Directory.Exists(candidate)) return candidate;

                candidate = Path.Combine(dir.FullName, folderName);
                if (Directory.Exists(candidate)) return candidate;

                dir = dir.Parent;
            }
            return null;
        }
    }
}
