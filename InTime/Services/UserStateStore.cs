using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace InTime.Services
{
    [DataContract]
    public class UserStateSnapshot
    {
        [DataMember] public string NickName { get; set; }
        [DataMember] public List<int> FavoriteSongIds { get; set; } = new List<int>();
        [DataMember] public List<int> FavoritePlaylistIds { get; set; } = new List<int>();
        [DataMember] public List<CustomPlaylistSnapshot> CustomPlaylists { get; set; } = new List<CustomPlaylistSnapshot>();
        [DataMember] public List<int> RecentlyPlayedIds { get; set; } = new List<int>();
        [DataMember] public int NextCustomPlaylistId { get; set; } = 1_000_000;
        // Set to false to hide the invented artists in DemoCatalog.
        [DataMember] public bool ShowDemoContent { get; set; } = true;

        // The serializer bypasses constructors and property initialisers, so state
        // files written before this member existed would come back as false.
        [OnDeserializing]
        private void SetDefaults(StreamingContext context)
        {
            ShowDemoContent = true;
        }
    }

    [DataContract]
    public class CustomPlaylistSnapshot
    {
        [DataMember] public int Id { get; set; }
        [DataMember] public string Title { get; set; }
        [DataMember] public List<int> SongIds { get; set; } = new List<int>();
        [DataMember] public DateTime CreationDate { get; set; }
    }

    public class UserStateStore
    {
        private const int RecentlyPlayedCap = 30;
        private static readonly Lazy<UserStateStore> _instance = new Lazy<UserStateStore>(() => new UserStateStore());
        private readonly object _lock = new object();

        public static UserStateStore Instance => _instance.Value;

        public UserStateSnapshot State { get; private set; }

        private UserStateStore()
        {
            State = Load() ?? new UserStateSnapshot { NickName = "Listener" };
        }

        public void SetNickName(string nickName)
        {
            if (string.IsNullOrWhiteSpace(nickName)) return;
            lock (_lock)
            {
                State.NickName = nickName;
                Save();
            }
        }

        public bool IsSongFavorite(int songId)
        {
            lock (_lock) return State.FavoriteSongIds.Contains(songId);
        }

        public void AddFavoriteSong(int songId)
        {
            lock (_lock)
            {
                if (State.FavoriteSongIds.Contains(songId)) return;
                State.FavoriteSongIds.Add(songId);
                Save();
            }
        }

        public void RemoveFavoriteSong(int songId)
        {
            lock (_lock)
            {
                if (State.FavoriteSongIds.Remove(songId)) Save();
            }
        }

        public bool IsPlaylistFavorite(int playlistId)
        {
            lock (_lock) return State.FavoritePlaylistIds.Contains(playlistId);
        }

        public void AddFavoritePlaylist(int playlistId)
        {
            lock (_lock)
            {
                if (State.FavoritePlaylistIds.Contains(playlistId)) return;
                State.FavoritePlaylistIds.Add(playlistId);
                Save();
            }
        }

        public void RemoveFavoritePlaylist(int playlistId)
        {
            lock (_lock)
            {
                if (State.FavoritePlaylistIds.Remove(playlistId)) Save();
            }
        }

        public CustomPlaylistSnapshot CreateCustomPlaylist(string title)
        {
            lock (_lock)
            {
                CustomPlaylistSnapshot snapshot = new CustomPlaylistSnapshot
                {
                    Id = State.NextCustomPlaylistId++,
                    Title = title ?? "Untitled",
                    CreationDate = DateTime.Now
                };
                State.CustomPlaylists.Add(snapshot);
                Save();
                return snapshot;
            }
        }

        public CustomPlaylistSnapshot UpdateCustomPlaylist(int id, string title)
        {
            lock (_lock)
            {
                CustomPlaylistSnapshot existing = State.CustomPlaylists.Find(p => p.Id == id);
                if (existing == null) return null;
                if (!string.IsNullOrWhiteSpace(title)) existing.Title = title;
                Save();
                return existing;
            }
        }

        public bool DeleteCustomPlaylist(int id)
        {
            lock (_lock)
            {
                int removed = State.CustomPlaylists.RemoveAll(p => p.Id == id);
                if (removed > 0) Save();
                if (removed > 0) DeleteCustomPlaylistCover(id);
                return removed > 0;
            }
        }

        public bool AddSongToCustomPlaylist(int playlistId, int songId)
        {
            lock (_lock)
            {
                CustomPlaylistSnapshot playlist = State.CustomPlaylists.Find(p => p.Id == playlistId);
                if (playlist == null) return false;
                if (playlist.SongIds.Contains(songId)) return true;
                playlist.SongIds.Add(songId);
                Save();
                return true;
            }
        }

        public bool RemoveSongFromCustomPlaylist(int playlistId, int songId)
        {
            lock (_lock)
            {
                CustomPlaylistSnapshot playlist = State.CustomPlaylists.Find(p => p.Id == playlistId);
                if (playlist == null) return false;
                if (!playlist.SongIds.Remove(songId)) return false;
                Save();
                return true;
            }
        }

        // --- Custom playlist covers (stored as files, not in the state JSON) ---

        public void SaveCustomPlaylistCover(int playlistId, byte[] image)
        {
            if (image == null || image.Length == 0) return;
            try { File.WriteAllBytes(CoverPath(playlistId), image); }
            catch (Exception ex) { Console.WriteLine("Failed to save playlist cover: " + ex.Message); }
        }

        public byte[] LoadCustomPlaylistCover(int playlistId)
        {
            try
            {
                string path = CoverPath(playlistId);
                return File.Exists(path) ? File.ReadAllBytes(path) : null;
            }
            catch { return null; }
        }

        private static void DeleteCustomPlaylistCover(int playlistId)
        {
            try
            {
                string path = CoverPath(playlistId);
                if (File.Exists(path)) File.Delete(path);
            }
            catch { /* best-effort */ }
        }

        private static string CoverPath(int playlistId)
        {
            return Path.Combine(AppPaths.PlaylistCoversDir, playlistId + ".img");
        }

        public void AddRecentlyPlayed(int songId)
        {
            lock (_lock)
            {
                State.RecentlyPlayedIds.Remove(songId);
                State.RecentlyPlayedIds.Insert(0, songId);
                if (State.RecentlyPlayedIds.Count > RecentlyPlayedCap)
                {
                    State.RecentlyPlayedIds.RemoveRange(RecentlyPlayedCap, State.RecentlyPlayedIds.Count - RecentlyPlayedCap);
                }
                Save();
            }
        }

        public List<int> GetRecentlyPlayedIds()
        {
            lock (_lock) return new List<int>(State.RecentlyPlayedIds);
        }

        public List<int> GetFavoriteSongIds()
        {
            lock (_lock) return new List<int>(State.FavoriteSongIds);
        }

        public List<int> GetFavoritePlaylistIds()
        {
            lock (_lock) return new List<int>(State.FavoritePlaylistIds);
        }

        public List<CustomPlaylistSnapshot> GetCustomPlaylists()
        {
            lock (_lock)
            {
                List<CustomPlaylistSnapshot> copy = new List<CustomPlaylistSnapshot>(State.CustomPlaylists.Count);
                foreach (CustomPlaylistSnapshot p in State.CustomPlaylists)
                {
                    copy.Add(new CustomPlaylistSnapshot
                    {
                        Id = p.Id,
                        Title = p.Title,
                        CreationDate = p.CreationDate,
                        SongIds = new List<int>(p.SongIds)
                    });
                }
                return copy;
            }
        }

        private void Save()
        {
            try
            {
                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(UserStateSnapshot));
                using (FileStream stream = File.Create(AppPaths.UserStatePath))
                {
                    serializer.WriteObject(stream, State);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to save user state: " + ex.Message);
            }
        }

        private static UserStateSnapshot Load()
        {
            try
            {
                if (!File.Exists(AppPaths.UserStatePath)) return null;
                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(UserStateSnapshot));
                using (FileStream stream = File.OpenRead(AppPaths.UserStatePath))
                {
                    UserStateSnapshot snapshot = (UserStateSnapshot)serializer.ReadObject(stream);
                    if (snapshot.FavoriteSongIds == null) snapshot.FavoriteSongIds = new List<int>();
                    if (snapshot.FavoritePlaylistIds == null) snapshot.FavoritePlaylistIds = new List<int>();
                    if (snapshot.CustomPlaylists == null) snapshot.CustomPlaylists = new List<CustomPlaylistSnapshot>();
                    if (snapshot.RecentlyPlayedIds == null) snapshot.RecentlyPlayedIds = new List<int>();
                    if (snapshot.NextCustomPlaylistId < 1_000_000) snapshot.NextCustomPlaylistId = 1_000_000;
                    foreach (CustomPlaylistSnapshot p in snapshot.CustomPlaylists)
                    {
                        if (p.SongIds == null) p.SongIds = new List<int>();
                    }
                    return snapshot;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to load user state, starting fresh: " + ex.Message);
                return null;
            }
        }
    }
}
