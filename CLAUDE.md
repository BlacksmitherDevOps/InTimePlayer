# InTime Player

WPF desktop music player. Originally a student project (~2021): a "cloud player" with a WPF
client talking to a WCF service over the network. **The server is gone and is never coming back.**

The project is being revived as a **fully offline local-folder player**. The WCF service reference
has been deleted and replaced by a local in-process shim, so the original UI works unchanged
against MP3 files on disk. Nothing hits the network except one optional artist-image fetch.

This is a nostalgia/restoration project. Most of the UI code is original student-era code and is
messy on purpose — the goal is to make it *work*, not to rewrite it. Keep changes surgical.

---

## Stack

| | |
|---|---|
| Language | C# 7.3, .NET Framework **4.8** (not .NET Core / .NET 5+) |
| UI | WPF, old-style (non-SDK) `.csproj`, `packages.config` NuGet |
| UI toolkit | MaterialDesignThemes 4.0.0 / MaterialDesignColors 2.0.0 |
| Audio playback | `System.Windows.Media.MediaPlayer` (WPF) |
| Audio metadata | NAudio 2.0.0 — used **only** for `Mp3FileReader.TotalTime` to read durations |
| Persistence | `DataContractJsonSerializer` → JSON in `%LOCALAPPDATA%\InTime\` |
| Solution | [InTime.sln](InTime.sln), single project [InTime/InTime.csproj](InTime/InTime.csproj) |

`System.ServiceModel` is still referenced — the shim reuses `FaultException<T>` so the original
UI's `catch (FaultException<LoginFailed>)` blocks still compile. No actual WCF channel is opened.

## Build & run

There is no `dotnet build` path — this is an old-style WPF project. Use MSBuild from Visual Studio:

```bash
MSBUILD="/c/Program Files/Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe"

# restore (packages.config style)
"$MSBUILD" InTime.sln -t:Restore -p:RestorePackagesConfig=true -v:m

# build
"$MSBUILD" InTime/InTime.csproj -t:Build -p:Configuration=Debug -nologo -verbosity:minimal
```

Output: `InTime/bin/Debug/InTime.exe`. Current build is **clean** (2 benign `CS0067` unused-event
warnings).

It's a `WinExe`, so there's no console. To see `Console.WriteLine` output when running headlessly,
launch with redirected streams:

```powershell
$p = Start-Process -FilePath "c:\test\InTimePlayer\InTime\bin\Debug\InTime.exe" -PassThru `
     -RedirectStandardOutput "c:\test\InTimePlayer\stdout.log" `
     -RedirectStandardError  "c:\test\InTimePlayer\stderr.log"
```

**Login:** any non-empty login + password is accepted (see [Service1Client.cs](InTime/Services/Service1Client.cs)).
Auto-login is written to `%LOCALAPPDATA%\InTime\auto.log`; delete that file to get the login screen back.

## Music library

Music lives in [InTime/Music/](InTime/Music/) — **~3.2 GB, 369 MP3s, untracked and NOT in
.gitignore.** Never `git add` it. Adding `InTime/Music/` to `.gitignore` is a pending chore.

Layout is scanned by convention ([LocalMusicLibrary.ProcessTopLevelDirectory](InTime/Services/LocalMusicLibrary.cs#L90)):

```
Music/
  <Artist> - <Album>/          → one artist, one album (flat folder, no subdirs)
      *.mp3, cover.jpg
  <Artist>/                    → artist folder
      *.mp3                    → become an album called "Singles"
      <YYYY - >?<Album>/       → year prefix and "Artist - " prefix are stripped
          *.mp3, cover.jpg
```

- Cover art: first decodable `.jpg/.jpeg/.png` in the folder, ranked by filename similarity to the
  album/artist name. Falls back to artist image → `Assets/song.jpg`.
- Track titles: leading track numbers (`01. `, `3-`) and a leading `<Artist> - ` are stripped.
- Only `.mp3` is recognized.

## Architecture

```
MainWindow (chromeless Window, WindowStyle=None + WindowChrome)
 └─ LoginScreen (modal ShowDialog) ──returns Client_User──┐
 └─ MainPlayerPage_Control  ← the real app shell ─────────┘
      ├─ left panel: radio buttons + PlaylistBox (user playlists)
      ├─ tape_panel (center, swapped content host):
      │    Recommendations_Control → Playlist_Scroller → Playlist_Item_Control
      │    PlaylistGrid            (playlist with cover art)
      │    NoImageList_Control     (favorites / recently played / "view all songs")
      │    SingerPage_Control      → N × AlbumGrid
      │    SearchPanel             → Search_Items/*, then SearchResult_*_Panel for "view all"
      │    AlbumGrid               (single album)
      │    ProgressBar             (LoadingScreen() placeholder)
      ├─ AddPlaylist / ProfileEdit (overlay UserControls, toggled via Visibility + ZIndex)
      └─ bottom bar: seek slider, volume, prev/next/repeat, MediaPlayer wiring
```

Navigation is **event-delegate based**, not MVVM. Delegates are declared globally in
[MainWindow.xaml.cs:23-44](InTime/MainWindow.xaml.cs#L23-L44) (`OpenPlaylist`, `PlaySongFromPlaylist`,
`ScrollCall`, …) and every control exposes matching `public event` fields that
`MainPlayerPage_Control` subscribes to when it constructs them. To add navigation, follow that
pattern — don't introduce a router.

Playback state lives in [AppState.cs](InTime/AppState.cs), a plain field-bag held by
`MainPlayerPage_Control`. `state.player` is the single `MediaPlayer`; `state.playTimer` is a 1 s
`DispatcherTimer` driving the seek slider.

### The shim boundary — this is the important part

Everything under [InTime/Services/](InTime/Services/) is **new** (offline revival). Everything else
is original student code.

| File | Role |
|---|---|
| [Services/DataContracts.cs](InTime/Services/DataContracts.cs) | Hand-written replacements for the deleted WCF-generated types. Namespace is deliberately `InTime.ServiceReference1` so ~30 `using InTime.ServiceReference1;` lines in the UI keep working. `Song`, `Singer_Album`, `Song_Singer`, `Client_User`, `Song_Playlist`, `Login_User`, `SearchResult`, plus the `FaultMessage` hierarchy. |
| [Services/Service1Client.cs](InTime/Services/Service1Client.cs) | Drop-in replacement for the generated WCF proxy, same class name in the same namespace. Every method returns `Task.FromResult(...)` synchronously off the local library. `Close()`/`Abort()` are no-ops. **The UI still does `new Service1Client()` everywhere — that's cheap now, don't bother refactoring it.** |
| [Services/LocalMusicLibrary.cs](InTime/Services/LocalMusicLibrary.cs) | Singleton. Scans `Music/` once at first access, builds the whole in-memory catalog, generates genre playlists. |
| [Services/UserStateStore.cs](InTime/Services/UserStateStore.cs) | Singleton. Favorites, custom playlists, recently played, nickname → `user-state.json`. Saves on every mutation, `lock`-guarded. |
| [Services/ArtistMetadata.cs](InTime/Services/ArtistMetadata.cs) | Hard-coded artist bios + optional Wikipedia REST thumbnail download, cached to disk. |
| [Services/AppPaths.cs](InTime/Services/AppPaths.cs) | Walks up from `AppDomain.BaseDirectory` looking for `Music/` and `Assets/`, so the app finds them from `bin/Debug`. |

The library is warmed on a background thread in the `MainWindow` constructor
([MainWindow.xaml.cs:54](InTime/MainWindow.xaml.cs#L54)) so the ~3 GB scan overlaps with the login screen.

### Runtime state (outside the repo)

```
%LOCALAPPDATA%\InTime\
  user-state.json      favorites, custom playlists, recently played, nickname
  auto.log             single line: last login name → triggers auto-login
  artist-images\*.img  Wikipedia thumbnails, one per artist, raw bytes
```

Delete these to reset the app to a clean state.

### ⚠ ID scheme — read before touching persistence

IDs are **not stored**. They're derived at scan time via
[`StableId(seed, isTaken)`](InTime/Services/LocalMusicLibrary.cs#L428) = `seed.GetHashCode() & 0x7FFFFFFF`,
with linear probing on collision. Seeds:

- song → `"song:" + lowercased full file path`
- album → `"album:" + artist + "/" + album title`
- singer → `"singer:" + artist name`
- genre playlist → `"genre:" + genre`

Custom playlists are the exception: sequential IDs from `1_000_000` up, persisted in the state file.
Reserved: `-1` = Favorites, `-2` = Recently Played, `0` = the system "InTime" user.

Consequences, all real:
- **Moving or renaming an MP3 orphans every favorite / playlist entry pointing at it.**
- `String.GetHashCode()` differs between 32-bit and 64-bit CLR. The project is `AnyCPU`; changing
  `PlatformTarget`, or enabling `UseRandomizedStringHashAlgorithm`, silently invalidates all saved state.
- Collision probing depends on scan order, so adding files can in principle shift a probed ID.

If persistence ever needs to be robust, the fix is to store the relative path in the state file and
resolve to IDs at load time — not to change the hash.

### Hard-coded data

Two lookup tables must be edited by hand when new artists are added to `Music/`:

- `LocalMusicLibrary.ArtistGenre` — artist → `House`/`Rock`/`Pop`/`Jazz`. Unlisted artists get
  `"Other"` and are then invisible to the three genre playlists (`House Vibes`, `Rock Forever`,
  `Pop Hits`, capped at 20 tracks each) that feed the Recommendations page.
- `ArtistMetadata._entries` — bio text + Wikipedia page title. Missing entry ⇒ generic placeholder
  bio and no web image.

Artist images are downloaded once on the background prefetch pass
([`PrefetchDurationsAsync`](InTime/Services/LocalMusicLibrary.cs#L222), which despite its name does
images *then* durations) and cached forever.

## Conventions in the original code

Expect and match, don't "fix":

- Everything is code-behind. No MVVM, no ViewModels, no bindings to a VM — `ItemsSource` is
  assigned imperatively in `Init()` methods.
- `DependencyProperty` used as a plain property store on `UserControl`s, usually with no binding.
- `async void` event handlers throughout; exceptions surface via `MessageBox.Show`.
- Styling done in C#: `new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFF0051"))`.
  Palette: `#FFFF0051` (accent/hover), `#8d0d26` (button), `#FF784242` (idle icon), `#FF272626` (bg).
- Mixed English/Russian XML doc comments (`Логика взаимодействия для …`) — leave them.
- Typos are load-bearing filenames: `SingleSearcItem.xaml`, `ShowRecomendsBord`, `Bord` = "border".
- Visual-tree spelunking helpers (`FindParent<T>`, `FindVisualChild<T>`, `GetPlayBorder`) are
  copy-pasted into five controls. Fine.

## Known gaps (offline revival, incomplete)

Playback of a selected song from a playlist/album works. These do not:

**Player controls**
- The bottom **play/pause button** ([`Play_btn_MouseDown`](InTime/Controls/MainPlayerPage_Control.xaml.cs#L948))
  only restarts the selected `PlaylistGrid` track; for `NoImageList_Control` and `SingerPage_Control`
  it just `Console.WriteLine`s. There is no working global play/pause.
- **Repeat** toggles only `NoRepeat ↔ RepeatSong`; `RepeatState.RepeatPlaylist` is defined but
  unreachable, and the icon colour is never reset when switching off.
- No shuffle. No queue UI (`QueueUpdate` delegate is declared but unused).
- Total playlist duration shows `00:00:00` if a playlist is opened before the background duration
  prefetch reaches those files.

**Navigation**
- Left-panel **"Albums"** button actually calls `ShowfavoritePlaylistsBord()` — mislabeled.
- `ShowAlbumsControl()` and `ShowRecentlyPlayedControl()` are empty stubs.
- `AlbumGrid` play builds a throwaway `Song_Playlist`, so next/prev inside an album works but the
  album isn't the "current playlist" in any persistent sense.

**Editing**
- Cannot remove a song from a playlist or from favorites — `RemoveSongClick`
  ([PlaylistGrid](InTime/Controls/PlaylistGrid.xaml.cs#L338)) and `RemoveSongFromFavorites`
  ([NoImageList_Control](InTime/Controls/NoImageList_Control.xaml.cs#L245)) are empty.
- Custom-playlist cover images picked in `AddPlaylist` are **not persisted** —
  `CustomPlaylistSnapshot` has no image field, so the cover is re-derived from the first track.
- Profile avatar is likewise not persisted; only the nickname reaches `UserStateStore`.
- `AddPlaylistItemOnChangesAccepted` casts `state.Current_Tab as PlaylistGrid` without a null check
  → NRE if a playlist is edited while a different tab is open.

**Auth (intentionally fake, but visibly so)**
- Login accepts anything non-empty. Registration, password recovery and "send code" all return
  success unconditionally; the recovery UI is fully wired to no-ops.
- `LoginScreen.admin_Click` is a leftover hidden admin button that logs in as `BogdanLysenkoLox`.

**Search**
- `Search_GetAllSongsAsync` matches on song **title only** — searching an artist name returns no
  songs (artists and albums do match separately).
- `GetSpecialForYouAsync` is implemented but its call site in `Recommendations_Control.Init` is
  commented out.

**Latent bugs**
- `NoImageList_Control`'s `CurrentUser1Property` and `CurrentPlaylistProperty` are registered with
  `ownerType: typeof(PlaylistGrid)` ([lines 54, 61](InTime/Controls/NoImageList_Control.xaml.cs#L54)).
  Works by accident; will bite anyone adding XAML bindings there.

## Repo state

**The entire offline revival is currently uncommitted.** `git status` shows the deleted
`Connected Services/ServiceReference1/`, deleted `tempSong.cs`/`tempPlaylist.cs`, modified controls,
and untracked `InTime/Services/` + `InTime/Music/`. Committing this (minus `Music/`) is the first
housekeeping task.

Stray files that can be deleted: `d:test.txt`, `stdout.log`, `stderr.log` in the repo root.
