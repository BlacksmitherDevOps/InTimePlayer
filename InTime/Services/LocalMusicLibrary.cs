using InTime.ServiceReference1;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Media.Imaging;

namespace InTime.Services
{
    public class LocalMusicLibrary
    {
        private static readonly Lazy<LocalMusicLibrary> _instance = new Lazy<LocalMusicLibrary>(() => new LocalMusicLibrary());
        public static LocalMusicLibrary Instance => _instance.Value;

        private static readonly string[] AudioExtensions = { ".mp3" };
        private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png" };

        private static readonly Regex YearPrefix = new Regex(@"^\s*\(?\d{4}\)?\s*[-_.]?\s*", RegexOptions.Compiled);
        private static readonly Regex TrackNumberPrefix = new Regex(@"^\s*\d{1,3}\s*[\.\-_]?\s*", RegexOptions.Compiled);
        private static readonly Regex ArtistAlbumSplit = new Regex(@"\s+-\s+", RegexOptions.Compiled);

        private static readonly Dictionary<string, string> ArtistGenre = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Avicii",              "House" },
            { "Hardwell",            "House" },
            { "Armin van Buuren",    "House" },
            { "Timo Maas",           "House" },
            { "Dual Sessions",       "House" },
            { "Sum41",               "Rock"  },
            { "Sum 41",              "Rock"  },
            { "Green Day",           "Rock"  },
            { "Bring Me The Horizon","Rock"  },
            { "OOMPH!",              "Rock"  },
            { "Кино",                "Rock"  },
            { "Transcendence",       "Rock"  },
            { "Ariana Grande",       "Pop"   },
            { "Dua Lipa",            "Pop"   },
            { "Taylor Swift",        "Pop"   },
            { "Arash",               "Pop"   },
            { "Louis Armstrong",     "Jazz"  }
        };

        private readonly Dictionary<int, Song> _songsById = new Dictionary<int, Song>();
        private readonly Dictionary<int, string> _songPaths = new Dictionary<int, string>();
        private readonly Dictionary<int, Singer_Album> _albumsById = new Dictionary<int, Singer_Album>();
        private readonly Dictionary<int, Song_Singer> _singersById = new Dictionary<int, Song_Singer>();
        private readonly Dictionary<int, Song_Playlist> _systemPlaylistsById = new Dictionary<int, Song_Playlist>();

        private byte[] _defaultCover;

        public IReadOnlyDictionary<int, Song> Songs => _songsById;
        public IReadOnlyDictionary<int, Singer_Album> Albums => _albumsById;
        public IReadOnlyDictionary<int, Song_Singer> Singers => _singersById;
        public IReadOnlyDictionary<int, Song_Playlist> SystemPlaylists => _systemPlaylistsById;

        private LocalMusicLibrary()
        {
            Scan();
            PrefetchDurationsAsync();
        }

        public string GetSongPath(int songId)
        {
            return _songPaths.TryGetValue(songId, out string path) ? path : null;
        }

        public byte[] DefaultCover => _defaultCover ?? (_defaultCover = LoadDefaultCover());

        private void Scan()
        {
            string root = AppPaths.MusicRoot;
            _defaultCover = LoadDefaultCover();

            if (Directory.Exists(root))
            {
                foreach (string dir in Directory.EnumerateDirectories(root))
                {
                    ProcessTopLevelDirectory(dir);
                }
            }
            else
            {
                Console.WriteLine("No music folder at " + root + " - starting with an empty library.");
            }

            foreach (Song_Singer singer in _singersById.Values)
            {
                singer.Albums = singer.Albums?.OrderBy(a => a.Title, StringComparer.OrdinalIgnoreCase).ToArray()
                                ?? Array.Empty<Singer_Album>();
            }

            // A folder holding only cover images yields an artist with nothing to play.
            foreach (int emptyId in _singersById.Where(kv => kv.Value.Albums.Length == 0)
                                                .Select(kv => kv.Key)
                                                .ToList())
            {
                _singersById.Remove(emptyId);
            }

            // After the real scan, so demo tracks have real audio to borrow, and
            // before the genre playlists so they can include it.
            if (UserStateStore.Instance.State.ShowDemoContent) AddDemoContent();

            BuildSystemPlaylists();
        }

        private void ProcessTopLevelDirectory(string dir)
        {
            string folderName = new DirectoryInfo(dir).Name;
            string artistName;
            string albumName = null;

            Match m = ArtistAlbumSplit.Match(folderName);
            if (m.Success)
            {
                artistName = folderName.Substring(0, m.Index).Trim();
                albumName = StripYearPrefix(folderName.Substring(m.Index + m.Length).Trim());
            }
            else
            {
                artistName = folderName.Trim();
            }

            if (string.IsNullOrWhiteSpace(artistName)) return;

            Song_Singer singer = GetOrCreateSinger(artistName, dir);

            // Loose tracks in an "Artist - Album" folder are that album; in a plain
            // artist folder they are singles. Either way subfolders are albums.
            List<string> directTracks = EnumerateAudio(dir).ToList();
            if (directTracks.Count > 0)
            {
                IngestAlbum(singer, albumName ?? "Singles", dir, dir, directTracks);
            }
            foreach (string subDir in Directory.EnumerateDirectories(dir))
            {
                IngestAlbumTree(singer, subDir, dir);
            }
        }

        // Albums are not always exactly one level down - "Artist/Album/Album (2013)/*.mp3"
        // happens too - so keep descending until tracks turn up.
        private void IngestAlbumTree(Song_Singer singer, string dir, string artistFolder)
        {
            List<string> tracks = EnumerateAudio(dir).ToList();
            if (tracks.Count > 0)
            {
                IngestAlbum(singer, AlbumTitleFromFolder(dir), dir, artistFolder, tracks);
            }
            foreach (string subDir in Directory.EnumerateDirectories(dir))
            {
                IngestAlbumTree(singer, subDir, artistFolder);
            }
        }

        private static string AlbumTitleFromFolder(string dir)
        {
            string name = StripYearPrefix(new DirectoryInfo(dir).Name);
            Match m = ArtistAlbumSplit.Match(name);
            if (m.Success) name = name.Substring(m.Index + m.Length).Trim();
            return name;
        }

        // Builds the invented artists in DemoCatalog. They get generated cover art and
        // each track borrows a real MP3 from the scan above, so the app looks and sounds
        // full even though none of these files exist.
        private void AddDemoContent()
        {
            // With no real music to borrow the demo catalogue still populates the UI,
            // its tracks just have no audio behind them and silently do nothing on play.
            List<string> realTracks = _songPaths.Values.ToList();
            realTracks.Sort(StringComparer.OrdinalIgnoreCase);

            foreach (DemoCatalog.DemoArtist demoArtist in DemoCatalog.Artists)
            {
                // Never shadow something the user actually owns.
                if (_singersById.Values.Any(s => string.Equals(s.Name, demoArtist.Name, StringComparison.OrdinalIgnoreCase)))
                    continue;

                int singerId = StableId("demo:singer:" + demoArtist.Name.ToLowerInvariant(), _singersById.ContainsKey);
                Song_Singer singer = new Song_Singer
                {
                    ID = singerId,
                    Name = demoArtist.Name,
                    Description = demoArtist.Bio,
                    Image = PlaceholderArt.CreateCover("artist:" + demoArtist.Name),
                    Albums = Array.Empty<Singer_Album>()
                };
                _singersById[singerId] = singer;

                List<Singer_Album> albums = new List<Singer_Album>(demoArtist.Albums.Length);
                foreach (DemoCatalog.DemoAlbum demoAlbum in demoArtist.Albums)
                {
                    string albumSeed = demoArtist.Name + "/" + demoAlbum.Title;
                    int albumId = StableId("demo:album:" + albumSeed.ToLowerInvariant(), _albumsById.ContainsKey);

                    Singer_Album album = new Singer_Album
                    {
                        ID = albumId,
                        Title = demoAlbum.Title,
                        Singer = singer,
                        Image = PlaceholderArt.CreateCover("album:" + albumSeed)
                    };

                    string[] trackTitles = DemoCatalog.TracksFor(demoArtist, demoAlbum);
                    List<Song> songs = new List<Song>(trackTitles.Length);
                    foreach (string title in trackTitles)
                    {
                        string songSeed = albumSeed + "/" + title;
                        int songId = StableId("demo:song:" + songSeed.ToLowerInvariant(), _songsById.ContainsKey);

                        Song song = new Song
                        {
                            ID = songId,
                            Title = title,
                            Album = album,
                            Singers = new[] { singer },
                            Genre = demoArtist.Genre,
                            Image = album.Image,
                            Duration = TimeSpan.Zero,
                            TotalListens = 0,
                            Verification = false,
                            Songs = Array.Empty<Song>()
                        };

                        _songsById[songId] = song;
                        // Stand-in audio, picked by the track's own id so the same demo
                        // track always plays the same real file.
                        if (realTracks.Count > 0)
                        {
                            _songPaths[songId] = realTracks[StableHash(songSeed) % realTracks.Count];
                        }
                        songs.Add(song);
                    }

                    album.Songs = songs.ToArray();
                    _albumsById[albumId] = album;
                    albums.Add(album);
                }

                singer.Albums = albums.OrderBy(a => a.Title, StringComparer.OrdinalIgnoreCase).ToArray();
            }
        }

        private Song_Singer GetOrCreateSinger(string name, string artistFolder)
        {
            Song_Singer existing = _singersById.Values.FirstOrDefault(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
            if (existing != null) return existing;

            int id = StableId("singer:" + name.ToLowerInvariant(), _singersById.ContainsKey);
            ArtistMetadata.Entry meta = ArtistMetadata.Get(name);

            // Prefer cached web image if we already downloaded it; otherwise fall back to folder cover.
            // First-run web download happens later in the background prefetch task.
            byte[] image = ArtistMetadata.LoadCachedImage(name)
                           ?? LoadCover(artistFolder, name)
                           ?? DefaultCover;

            Song_Singer singer = new Song_Singer
            {
                ID = id,
                Name = name,
                Description = meta?.Bio ?? $"{name} — local library artist. No bio available offline.",
                Image = image,
                Albums = Array.Empty<Singer_Album>()
            };
            _singersById[id] = singer;
            return singer;
        }

        private void IngestAlbum(Song_Singer singer, string albumTitle, string albumFolder, string artistFolder, List<string> trackPaths = null)
        {
            List<string> tracks = trackPaths ?? EnumerateAudio(albumFolder).ToList();
            if (tracks.Count == 0) return;

            int albumId = StableId("album:" + singer.Name.ToLowerInvariant() + "/" + albumTitle.ToLowerInvariant(), _albumsById.ContainsKey);
            byte[] cover = LoadCover(albumFolder, albumTitle) ?? LoadCover(artistFolder, albumTitle) ?? singer.Image ?? DefaultCover;

            Singer_Album album = new Singer_Album
            {
                ID = albumId,
                Title = albumTitle,
                Singer = singer,
                Image = cover
            };

            string genre = ArtistGenre.TryGetValue(singer.Name, out string g) ? g : "Other";
            List<Song> songs = new List<Song>(tracks.Count);
            foreach (string trackPath in tracks.OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
            {
                Song song = BuildSong(trackPath, singer, album, genre);
                songs.Add(song);
            }

            album.Songs = songs.ToArray();
            _albumsById[albumId] = album;

            singer.Albums = (singer.Albums ?? Array.Empty<Singer_Album>()).Concat(new[] { album }).ToArray();
        }

        private Song BuildSong(string path, Song_Singer singer, Singer_Album album, string genre)
        {
            int id = StableId("song:" + path.ToLowerInvariant(), _songsById.ContainsKey);
            string title = CleanSongTitle(Path.GetFileNameWithoutExtension(path), singer.Name);

            Song song = new Song
            {
                ID = id,
                Title = title,
                Album = album,
                Singers = new[] { singer },
                Genre = genre,
                Image = album.Image,
                Duration = TimeSpan.Zero,
                TotalListens = 0,
                Verification = true,
                Songs = Array.Empty<Song>()
            };
            _songsById[id] = song;
            _songPaths[id] = path;
            return song;
        }

        public TimeSpan EnsureDuration(int songId)
        {
            if (!_songsById.TryGetValue(songId, out Song song)) return TimeSpan.Zero;
            if (song.Duration > TimeSpan.Zero) return song.Duration;
            string path = _songPaths.TryGetValue(songId, out string p) ? p : null;
            if (path == null) return TimeSpan.Zero;
            song.Duration = ReadDurationSafe(path);
            return song.Duration;
        }

        public void PrefetchDurationsAsync()
        {
            System.Threading.Tasks.Task.Run(() =>
            {
                foreach (Song_Singer singer in _singersById.Values)
                {
                    if (ArtistMetadata.LoadCachedImage(singer.Name) != null) continue;
                    ArtistMetadata.Entry meta = ArtistMetadata.Get(singer.Name);
                    if (meta?.WikipediaTitle == null) continue;
                    byte[] downloaded = ArtistMetadata.DownloadAndCacheImage(singer.Name, meta.WikipediaTitle);
                    if (downloaded != null && TryDecode(downloaded) != null)
                    {
                        singer.Image = downloaded;
                    }
                }

                foreach (KeyValuePair<int, string> entry in _songPaths)
                {
                    if (_songsById.TryGetValue(entry.Key, out Song s) && s.Duration == TimeSpan.Zero)
                    {
                        s.Duration = ReadDurationSafe(entry.Value);
                    }
                }
            });
        }

        private static BitmapSource TryDecode(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            try
            {
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    BitmapDecoder decoder = BitmapDecoder.Create(ms, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                    return decoder.Frames[0];
                }
            }
            catch { return null; }
        }

        private void BuildSystemPlaylists()
        {
            Client_User systemCreator = new Client_User { ID = 0, NickName = "InTime" };

            foreach (string genre in GenreTitles.Keys)
            {
                List<Song> picks = _songsById.Values
                    .Where(s => string.Equals(s.Genre, genre, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(s => s.Singers != null && s.Singers.Length > 0 ? s.Singers[0].Name : "", StringComparer.OrdinalIgnoreCase)
                    .ThenBy(s => s.Album?.Title ?? "", StringComparer.OrdinalIgnoreCase)
                    .ThenBy(s => s.Title, StringComparer.OrdinalIgnoreCase)
                    .Take(20)
                    .ToList();
                if (picks.Count == 0) continue;

                int id = StableId("genre:" + genre, _systemPlaylistsById.ContainsKey);
                Song_Playlist playlist = new Song_Playlist
                {
                    ID = id,
                    Title = GenreDisplayTitle(genre),
                    Songs = picks.ToArray(),
                    Image = picks[0].Album?.Image ?? DefaultCover,
                    Creator = systemCreator,
                    CreationDate = new DateTime(2021, 1, 1),
                    PreLoaded = true,
                    Custom = false,
                    Singers = picks.Where(s => s.Singers != null && s.Singers.Length > 0)
                                   .Select(s => s.Singers[0])
                                   .Distinct()
                                   .ToArray()
                };
                _systemPlaylistsById[id] = playlist;
            }
        }

        // The genres that get an auto-generated playlist, and what that playlist is called.
        // Real artists are mapped to a genre by ArtistGenre above; demo artists carry
        // their own genre in DemoCatalog.
        public static readonly Dictionary<string, string> GenreTitles =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "House",   "House Vibes"        },
                { "Rock",    "Rock Forever"       },
                { "Pop",     "Pop Hits"           },
                { "Jazz",    "Jazz Corner"        },
                { "Hip-Hop", "Hip-Hop Heat"       },
                { "R&B",     "Smooth R&B"         },
                { "Indie",   "Indie Discoveries"  },
                { "Metal",   "Metal Works"        },
                { "Folk",    "Folk & Acoustic"    },
                { "Ambient", "Ambient Focus"      }
            };

        public static string GenreDisplayTitle(string genre)
        {
            return GenreTitles.TryGetValue(genre ?? "", out string title) ? title : genre;
        }

        public Song_Playlist BuildSpecialForYouPlaylist()
        {
            Random rng = new Random(DateTime.Today.GetHashCode());
            List<Song> picks = _songsById.Values
                .OrderBy(_ => rng.Next())
                .Take(15)
                .ToList();
            return new Song_Playlist
            {
                ID = StableId("special-for-you", _ => false),
                Title = "Special For You",
                Songs = picks.ToArray(),
                Image = picks.FirstOrDefault()?.Album?.Image ?? DefaultCover,
                Creator = new Client_User { ID = 0, NickName = "InTime" },
                CreationDate = DateTime.Today,
                PreLoaded = true,
                Singers = picks.Where(s => s.Singers != null && s.Singers.Length > 0)
                               .Select(s => s.Singers[0])
                               .Distinct()
                               .ToArray()
            };
        }

        private static IEnumerable<string> EnumerateAudio(string dir)
        {
            return Directory.EnumerateFiles(dir)
                .Where(f => AudioExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase));
        }

        private static byte[] LoadCover(string folder, string preferredNameHint)
        {
            if (!Directory.Exists(folder)) return null;

            List<string> candidates = Directory.EnumerateFiles(folder)
                .Where(f => ImageExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                .OrderByDescending(c => ScoreNameMatch(Path.GetFileNameWithoutExtension(c), preferredNameHint))
                .ToList();

            foreach (string candidate in candidates)
            {
                byte[] bytes = TryReadAndValidateImage(candidate);
                if (bytes != null) return bytes;
            }
            return null;
        }

        private static byte[] TryReadAndValidateImage(string path)
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    BitmapDecoder.Create(ms, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                }
                return bytes;
            }
            catch
            {
                return null;
            }
        }

        private static int ScoreNameMatch(string fileName, string hint)
        {
            if (string.IsNullOrWhiteSpace(hint) || string.IsNullOrWhiteSpace(fileName)) return 0;
            string fn = fileName.ToLowerInvariant();
            string h = hint.ToLowerInvariant();
            if (fn.Contains(h)) return 100;
            int score = 0;
            foreach (string token in h.Split(' ', '-', '_'))
            {
                if (token.Length >= 3 && fn.Contains(token)) score += 10;
            }
            return score;
        }

        private static TimeSpan ReadDurationSafe(string path)
        {
            try
            {
                using (Mp3FileReader reader = new Mp3FileReader(path))
                {
                    return reader.TotalTime;
                }
            }
            catch
            {
                return TimeSpan.Zero;
            }
        }

        private static string CleanSongTitle(string raw, string artistName)
        {
            string title = raw ?? "";
            title = TrackNumberPrefix.Replace(title, "");
            string artistPrefix = artistName + " - ";
            if (title.StartsWith(artistPrefix, StringComparison.OrdinalIgnoreCase))
                title = title.Substring(artistPrefix.Length);
            return title.Trim();
        }

        private static string StripYearPrefix(string name)
        {
            string stripped = YearPrefix.Replace(name ?? "", "").Trim();
            // A folder called "1989" is an album named 1989, not a bare year prefix.
            return stripped.Length > 0 ? stripped : (name ?? "").Trim();
        }

        private byte[] LoadDefaultCover()
        {
            try
            {
                string path = AppPaths.AssetFile("song.jpg");
                return path != null ? File.ReadAllBytes(path) : null;
            }
            catch
            {
                return null;
            }
        }

        // Deterministic across processes and CPU architectures, unlike String.GetHashCode.
        private static int StableHash(string text)
        {
            unchecked
            {
                int hash = (int)2166136261;
                foreach (char c in text) hash = (hash ^ c) * 16777619;
                return hash & 0x7FFFFFFF;
            }
        }

        private static int StableId(string seed, Func<int, bool> isTaken)
        {
            int id = unchecked(seed.GetHashCode() & 0x7FFFFFFF);
            if (id == 0) id = 1;
            while (isTaken(id))
            {
                id = unchecked(id + 1) & 0x7FFFFFFF;
                if (id == 0) id = 1;
            }
            return id;
        }
    }
}
