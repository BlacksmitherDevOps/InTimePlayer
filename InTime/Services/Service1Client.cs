using InTime.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;

namespace InTime.ServiceReference1
{
    public class Service1Client
    {
        private const int MockUserId = 1;
        public const int FavoritesPlaylistId = -1;
        public const int RecentlyPlayedPlaylistId = -2;

        private static LocalMusicLibrary Library => LocalMusicLibrary.Instance;
        private static UserStateStore Store => UserStateStore.Instance;

        public Service1Client() { }
        public Service1Client(string endpointConfigurationName) { }
        public Service1Client(string endpointConfigurationName, string remoteAddress) { }

        public void Close() { }
        public void Abort() { }

        // --- Authentication ---

        public Task<Client_User> TryLoginAsync(Login_User login_User)
        {
            if (login_User == null
                || string.IsNullOrWhiteSpace(login_User.Login)
                || string.IsNullOrWhiteSpace(login_User.Password))
            {
                throw new FaultException<LoginFailed>(
                    new LoginFailed { Message = "One or more fields should be\nsigned. Please, try again." });
            }
            Store.SetNickName(login_User.Login);
            return Task.FromResult(BuildMockUser());
        }

        public Task<Client_User> RegNewUserAsync(Login_User login_User)
        {
            if (login_User == null || string.IsNullOrWhiteSpace(login_User.Login))
            {
                throw new FaultException<RegFailed>(new RegFailed { Message = "Login is required." });
            }
            Store.SetNickName(login_User.Login);
            return Task.FromResult(BuildMockUser());
        }

        public Task<bool> RecoverPassCodeRequestAsync(Login_User login_User) => Task.FromResult(true);

        public Task<bool> RecoverPassCodeCheckAsync(Login_User login_User, string code) => Task.FromResult(true);

        public Task<bool> ChangePasswordAsync(Login_User login_User) => Task.FromResult(true);

        public Task<bool> EditProfileAsync(Client_User profile)
        {
            if (profile != null && !string.IsNullOrWhiteSpace(profile.NickName))
                Store.SetNickName(profile.NickName);
            return Task.FromResult(true);
        }

        // --- Tracks ---

        public Task<Song_Playlist> Search_GetAllSongsAsync(string search_str)
        {
            string q = search_str ?? "";
            // Match the artist and album too - searching "Avicii" should find his tracks,
            // not just tracks with "Avicii" in the title.
            Song[] songs = Library.Songs.Values
                .Where(s => Matches(s.Title, q)
                            || Matches(s.Album?.Title, q)
                            || (s.Singers ?? Array.Empty<Song_Singer>()).Any(a => Matches(a.Name, q)))
                .OrderBy(s => s.Title, StringComparer.OrdinalIgnoreCase)
                .Take(50)
                .ToArray();
            return Task.FromResult(new Song_Playlist
            {
                ID = 0,
                Title = $"Songs matching \"{q}\"",
                Songs = songs,
                Creator = SystemUser(),
                CreationDate = DateTime.Today
            });
        }

        // --- Albums ---

        public Task<Singer_Album> GetAlbumAsync(int ID)
        {
            Library.Albums.TryGetValue(ID, out Singer_Album album);
            return Task.FromResult(album);
        }

        public Task<byte[]> GetAlbumImageAsync(int ID)
        {
            Library.Albums.TryGetValue(ID, out Singer_Album album);
            return Task.FromResult(album?.Image ?? Library.DefaultCover);
        }

        public Task<Singer_Album[]> Search_GetAllSingerAlbumsAsync(string search_str)
        {
            string q = search_str ?? "";
            Singer_Album[] albums = Library.Albums.Values
                .Where(a => Matches(a.Title, q) || Matches(a.Singer?.Name, q))
                .OrderBy(a => a.Title, StringComparer.OrdinalIgnoreCase)
                .Take(50)
                .ToArray();
            return Task.FromResult(albums);
        }

        public Task<Singer_Album[]> GetAllAlbumsAsync()
        {
            Singer_Album[] albums = Library.Albums.Values
                .OrderBy(a => a.Singer?.Name ?? "", StringComparer.OrdinalIgnoreCase)
                .ThenBy(a => a.Title, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            return Task.FromResult(albums);
        }

        // --- Singers ---

        public Task<Song_Singer[]> GetAllSingersAsync()
        {
            Song_Singer[] all = Library.Singers.Values
                .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            return Task.FromResult(all);
        }

        public Task<Song_Singer> GetSingerFullAsync(int ID)
        {
            Library.Singers.TryGetValue(ID, out Song_Singer singer);
            return Task.FromResult(singer);
        }

        public Task<Song_Singer[]> Search_GetAllSongSingersAsync(string search_str)
        {
            string q = search_str ?? "";
            Song_Singer[] singers = Library.Singers.Values
                .Where(s => (s.Name ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
                .Take(50)
                .ToArray();
            return Task.FromResult(singers);
        }

        // --- Playlists ---

        public Task<Song_Playlist> GetPlaylistByIDAsync(int ID)
        {
            return Task.FromResult(ResolvePlaylist(ID));
        }

        public Task<Song_Playlist> GetPlaylistInfoByIDAsync(int ID) => GetPlaylistByIDAsync(ID);

        public Task<Song_Playlist> GetFavoriteTracksPlaylistAsync(int userID)
        {
            return Task.FromResult(BuildFavoritesPlaylist());
        }

        public Task<Song_Playlist[]> GetFavoritePlaylistsAsync(int userID)
        {
            List<int> favIds = Store.GetFavoritePlaylistIds();
            List<Song_Playlist> resolved = favIds
                .Select(ResolvePlaylist)
                .Where(p => p != null)
                .ToList();
            return Task.FromResult(resolved.ToArray());
        }

        public Task<Song_Playlist[]> GetUserPlaylistsInfoAsync(int userID)
        {
            return Task.FromResult(BuildUserPlaylists());
        }

        public Task<Song_Playlist[]> GetUserFavoritePlaylistsInfoAsync(int userID)
        {
            return GetFavoritePlaylistsAsync(userID);
        }

        public Task<Song_Playlist> GetRecentlyPlayedAsync(int ID)
        {
            return Task.FromResult(BuildRecentlyPlayedPlaylist());
        }

        public Task<Song_Playlist[]> Search_GetAllPlaylistsAsync(string search_str)
        {
            string q = search_str ?? "";
            IEnumerable<Song_Playlist> all = Library.SystemPlaylists.Values.Concat(BuildUserPlaylists());
            Song_Playlist[] matches = all
                .Where(p => (p.Title ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                .Take(50)
                .ToArray();
            return Task.FromResult(matches);
        }

        public Task<Song_Playlist[]> GetAllGenresAsync()
        {
            Song_Playlist[] genres = Library.SystemPlaylists.Values
                .OrderBy(p => p.Title, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            return Task.FromResult(genres);
        }

        public Task<Song_Playlist[]> GetHouseTodayAsync() => Task.FromResult(BuildGenrePlaylists("House"));
        public Task<Song_Playlist[]> GetPopTodayAsync()   => Task.FromResult(BuildGenrePlaylists("Pop"));
        public Task<Song_Playlist[]> GetRockTodayAsync()  => Task.FromResult(BuildGenrePlaylists("Rock"));

        public Task<Song_Playlist[]> GetSpecialForYouAsync(int userID)
        {
            return Task.FromResult(new[] { Library.BuildSpecialForYouPlaylist() });
        }

        public Task<Song_Playlist> AddPlaylistAsync(Song_Playlist new_Playlist)
        {
            string title = new_Playlist?.Title ?? "Untitled";
            CustomPlaylistSnapshot snapshot = Store.CreateCustomPlaylist(title);
            Store.SaveCustomPlaylistCover(snapshot.Id, new_Playlist?.Image);
            Song_Playlist created = HydrateUserPlaylist(snapshot);
            return Task.FromResult(created);
        }

        public Task<Song_Playlist> EditPlaylistAsync(Song_Playlist new_Playlist)
        {
            if (new_Playlist == null) return Task.FromResult<Song_Playlist>(null);
            CustomPlaylistSnapshot snapshot = Store.UpdateCustomPlaylist(new_Playlist.ID, new_Playlist.Title);
            if (snapshot == null) return Task.FromResult<Song_Playlist>(null);
            Store.SaveCustomPlaylistCover(snapshot.Id, new_Playlist.Image);
            return Task.FromResult(HydrateUserPlaylist(snapshot));
        }

        public Task<bool> AddSongToPlaylistAsync(int songID, int playlistID)
        {
            return Task.FromResult(Store.AddSongToCustomPlaylist(playlistID, songID));
        }

        public Task<bool> RemoveSongFromPlaylistAsync(int songID, int playlistID)
        {
            if (playlistID == FavoritesPlaylistId)
            {
                Store.RemoveFavoriteSong(songID);
                return Task.FromResult(true);
            }
            // Genre and system playlists are generated from the library and are not editable.
            return Task.FromResult(Store.RemoveSongFromCustomPlaylist(playlistID, songID));
        }

        public Task<bool> DeletePlaylistAsync(int ID)
        {
            return Task.FromResult(Store.DeleteCustomPlaylist(ID));
        }

        public Task<bool> AddPlaylistToFavoriteAsync(int userID, int playlistID)
        {
            Store.AddFavoritePlaylist(playlistID);
            return Task.FromResult(true);
        }

        public Task<bool> ClonePlaylistToFavoritePlaylistAsync(int userID, int playlistID)
        {
            Store.AddFavoritePlaylist(playlistID);
            return Task.FromResult(true);
        }

        public Task<bool> CloneAlbumToFavoritePlaylistAsync(int userID, int albumID)
        {
            if (!Library.Albums.TryGetValue(albumID, out Singer_Album album)) return Task.FromResult(false);
            CustomPlaylistSnapshot snapshot = Store.CreateCustomPlaylist(album.Title);
            foreach (Song s in album.Songs ?? Array.Empty<Song>())
            {
                Store.AddSongToCustomPlaylist(snapshot.Id, s.ID);
            }
            return Task.FromResult(true);
        }

        public Task<bool> RemoveFromPlaylistFavoriteAsync(int userID, int playlistID)
        {
            Store.RemoveFavoritePlaylist(playlistID);
            return Task.FromResult(true);
        }

        // --- Favorites (tracks) ---

        public Task<bool> AddTrackToFavoriteAsync(int userID, int trackID)
        {
            Store.AddFavoriteSong(trackID);
            return Task.FromResult(true);
        }

        public Task<bool> RemoveFromTrackFavoriteAsync(int userID, int trackID)
        {
            Store.RemoveFavoriteSong(trackID);
            return Task.FromResult(true);
        }

        public Task<bool> AddAlbumToFavoriteAsync(int userID, int playlistID)
        {
            Store.AddFavoritePlaylist(playlistID);
            return Task.FromResult(true);
        }

        // --- Search ---

        public async Task<SearchResult> SearchAsync(string searchStr)
        {
            string q = searchStr ?? "";
            return new SearchResult
            {
                Search_Str = q,
                Songs = (await Search_GetAllSongsAsync(q)).Songs?.Take(8).ToArray() ?? Array.Empty<Song>(),
                Albums = (await Search_GetAllSingerAlbumsAsync(q)).Take(8).ToArray(),
                Singers = (await Search_GetAllSongSingersAsync(q)).Take(8).ToArray(),
                Playlists = (await Search_GetAllPlaylistsAsync(q)).Take(8).ToArray()
            };
        }

        // --- Synchronous overloads (called via PlaylistGrid/NoImageList AddSongToPlaylist) ---

        public bool AddSongToPlaylist(int songID, int playlistID)
        {
            return Store.AddSongToCustomPlaylist(playlistID, songID);
        }

        // --- Helpers ---

        private static bool Matches(string value, string query)
        {
            return (value ?? "").IndexOf(query ?? "", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static Client_User SystemUser() => new Client_User { ID = 0, NickName = "InTime" };

        private static Client_User BuildMockUser()
        {
            return new Client_User
            {
                ID = MockUserId,
                NickName = Store.State.NickName ?? "Listener",
                Email = "",
                Password = "",
                Image = null,
                Playlists = BuildUserPlaylists(),
                FavoritePlaylists = ResolveFavoritePlaylists(),
                Contacts = Array.Empty<Client_User>()
            };
        }

        private static Song_Playlist[] BuildUserPlaylists()
        {
            List<Song_Playlist> list = new List<Song_Playlist>();
            list.Add(BuildFavoritesPlaylist());
            list.Add(BuildRecentlyPlayedPlaylist());
            foreach (Song_Playlist sysPlaylist in Library.SystemPlaylists.Values)
            {
                list.Add(sysPlaylist);
            }
            foreach (CustomPlaylistSnapshot snapshot in Store.GetCustomPlaylists())
            {
                list.Add(HydrateUserPlaylist(snapshot));
            }
            return list.ToArray();
        }

        private static Song_Playlist[] ResolveFavoritePlaylists()
        {
            return Store.GetFavoritePlaylistIds()
                .Select(ResolvePlaylist)
                .Where(p => p != null)
                .ToArray();
        }

        private static Song_Playlist ResolvePlaylist(int id)
        {
            if (id == FavoritesPlaylistId) return BuildFavoritesPlaylist();
            if (id == RecentlyPlayedPlaylistId) return BuildRecentlyPlayedPlaylist();
            if (Library.SystemPlaylists.TryGetValue(id, out Song_Playlist sys)) return sys;
            CustomPlaylistSnapshot snapshot = Store.GetCustomPlaylists().FirstOrDefault(p => p.Id == id);
            return snapshot != null ? HydrateUserPlaylist(snapshot) : null;
        }

        private static Song_Playlist HydrateUserPlaylist(CustomPlaylistSnapshot snapshot)
        {
            Song[] songs = snapshot.SongIds
                .Select(id => Library.Songs.TryGetValue(id, out Song s) ? s : null)
                .Where(s => s != null)
                .ToArray();
            return new Song_Playlist
            {
                ID = snapshot.Id,
                Title = snapshot.Title,
                Songs = songs,
                Image = Store.LoadCustomPlaylistCover(snapshot.Id)
                        ?? songs.FirstOrDefault()?.Album?.Image
                        ?? Library.DefaultCover,
                Creator = SystemUser(),
                CreationDate = snapshot.CreationDate,
                Custom = true,
                PreLoaded = false
            };
        }

        private static Song_Playlist BuildFavoritesPlaylist()
        {
            Song[] songs = Store.GetFavoriteSongIds()
                .Select(id => Library.Songs.TryGetValue(id, out Song s) ? s : null)
                .Where(s => s != null)
                .ToArray();
            return new Song_Playlist
            {
                ID = FavoritesPlaylistId,
                Title = "Favorite tracks",
                Songs = songs,
                Image = songs.FirstOrDefault()?.Album?.Image ?? Library.DefaultCover,
                Creator = SystemUser(),
                CreationDate = DateTime.Today,
                PreLoaded = true
            };
        }

        private static Song_Playlist BuildRecentlyPlayedPlaylist()
        {
            Song[] songs = Store.GetRecentlyPlayedIds()
                .Select(id => Library.Songs.TryGetValue(id, out Song s) ? s : null)
                .Where(s => s != null)
                .ToArray();
            return new Song_Playlist
            {
                ID = RecentlyPlayedPlaylistId,
                Title = "Recently Played",
                Songs = songs,
                Image = songs.FirstOrDefault()?.Album?.Image ?? Library.DefaultCover,
                Creator = SystemUser(),
                CreationDate = DateTime.Today,
                PreLoaded = true
            };
        }

        private static Song_Playlist[] BuildGenrePlaylists(string genre)
        {
            return Library.SystemPlaylists.Values
                .Where(p => string.Equals(p.Title, GenreDisplayTitle(genre), StringComparison.OrdinalIgnoreCase))
                .ToArray();
        }

        private static string GenreDisplayTitle(string genre)
        {
            switch (genre)
            {
                case "House": return "House Vibes";
                case "Rock":  return "Rock Forever";
                case "Pop":   return "Pop Hits";
                case "Jazz":  return "Jazz Corner";
                default:      return genre;
            }
        }
    }
}
