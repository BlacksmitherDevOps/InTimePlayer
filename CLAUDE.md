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

Music lives in [InTime/Music/](InTime/Music/) — ~3.2 GB, 369 MP3s, gitignored. Never `git add` it.

Layout is scanned by convention ([LocalMusicLibrary.ProcessTopLevelDirectory](InTime/Services/LocalMusicLibrary.cs#L90)):

```
Music/
  <Artist> - <Album>/          → artist + album; loose tracks are that album
      *.mp3, cover.jpg
      <Album>/                 → nested album folders also work
          *.mp3
  <Artist>/                    → artist folder
      *.mp3                    → become an album called "Singles"
      <YYYY - >?<Album>/       → year prefix and "Artist - " prefix are stripped
          *.mp3, cover.jpg
```

- The scan **recurses** until it finds tracks, so `Artist/Album/Album (2013)/*.mp3` is picked up.
- Everything before the first ` - ` is the artist, so `Taylor Swift`, `Taylor Swift - 1989` and
  `Taylor Swift - Lover` all merge into one artist with three albums.
- Cover art: first decodable `.jpg/.jpeg/.png` in the folder, ranked by filename similarity to the
  album/artist name. Falls back to artist image → `Assets/song.jpg`.
- Track titles: leading track numbers (`01. `, `3-`) and a leading `<Artist> - ` are stripped.
- Only `.mp3` is recognized.
- Artists whose folder contains no playable tracks (only cover images) are dropped from the library.

Album and track names come straight from folder/file names, so sloppily named folders show up
verbatim in the UI — the current library has albums called `asd`, `1`, `2`, `gk`, `zv`, and an
artist called `ram` (Rammstein). Rename the folders to fix those; nothing in the code needs to change.

## Demo content

[Services/DemoCatalog.cs](InTime/Services/DemoCatalog.cs) holds **invented** artists, albums and
track titles — currently **80 artists / 139 albums / 1345 tracks** across 10 genres — that exist only
to make the library look full. They are merged into the same dictionaries as the real scan by
[`LocalMusicLibrary.AddDemoContent`](InTime/Services/LocalMusicLibrary.cs), so search, artist pages,
the albums grid and the genre playlists pick them up with no special-casing anywhere else. Total
library is ~1700 songs / 167 albums / 96 artists.

- **Everything in the catalog is fictional.** No real artist is credited with an album or track they
  did not record. Keep it that way when adding entries.
- **Audio:** a demo track has no file, so `_songPaths` maps its id to a real MP3 chosen by hashing
  the track's own seed. The same fake track therefore always plays the same real song, rather than
  a different one each press. 1345 demo tracks currently spread over 360 distinct real files.
- **Track listings:** an album declared with explicit titles keeps them; one declared with just a
  count gets its listing from [DemoTrackTitles.cs](InTime/Services/DemoTrackTitles.cs), which
  composes titles from genre-tinted word pools using a seeded xorshift RNG. Deterministic, so saved
  favourites keep resolving. Duplicate titles within an album are re-rolled.
- **Cover art** is generated at scan time by [PlaceholderArt.cs](InTime/Services/PlaceholderArt.cs) —
  a hand-written PNG encoder (deflate via `DeflateStream`, plus zlib wrapper, CRC32 and Adler32)
  producing a colour-per-name gradient. It avoids `RenderTargetBitmap` (needs a Dispatcher, and the
  scan runs on a background thread) and `System.Drawing` (not referenced). PNG rather than raw BMP
  because 219 covers come to ~2.8 MB compressed versus ~37 MB raw.
- Demo songs carry `Verification = false`; real ones are `true`. That is the only marker
  distinguishing them.
- A demo artist is skipped if the real library already has an artist of that name, so demo content
  can never shadow something you actually own.
- **Turn it off** by setting `"ShowDemoContent": false` in `%LOCALAPPDATA%\InTime\user-state.json`.
  `UserStateSnapshot` uses an `[OnDeserializing]` callback for the default, because
  `DataContractJsonSerializer` bypasses property initialisers — a plain `= true` would come back as
  `false` for state files written before the field existed.

Genres live in one place now: `LocalMusicLibrary.GenreTitles` maps genre → playlist name and drives
both the generated playlists and `Service1Client`'s per-genre endpoints. Adding a genre there is
enough; real artists are assigned via `ArtistGenre`, demo artists carry their own.

### Cost

The scan takes **~3.4 s** (real folder walk + 219 generated PNGs), covered by a spinner at startup.
Opening the **Albums** page builds 167 `Album_Item_Control`s into a non-virtualizing `WrapPanel`,
which costs **~0.6 s** on the UI thread — that is WPF `UserControl` instantiation, not image
decoding, so there is no cheap fix short of converting the panel to a virtualizing `ItemsControl`.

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

## Known gaps

**Auth is deliberately fake, and skipped.** `MainWindow.SkipLogin` (default `true`) bypasses the
login screen at startup and signs in silently under the stored nickname. Flip it to `false` to get
the old flow back; **Log out** still opens the login screen either way, so that code stays reachable.

It has to be `static readonly` rather than `const` — a `const` lets the compiler drop the other
branch and warn about unreachable code.

Behind it, login accepts anything non-empty, and registration, password recovery and "send code"
return success unconditionally. There is no server to authenticate against and no plan to add one —
this is by design, not a bug to fix. `LoginScreen.admin_Click` is a leftover hidden admin button.

Note that skipping login removed the window that used to cover the library scan, so `MainWindow`
now shows a spinner and awaits the warm-up before building the player page. Anything that touches
`LocalMusicLibrary.Instance` on the UI thread before that completes will freeze for the whole scan.

**Still missing / known rough edges:**
- Profile avatar is not persisted; only the nickname reaches `UserStateStore`. (Custom-playlist
  covers *are* persisted, to `%LOCALAPPDATA%\InTime\playlist-covers\`.)
- Total playlist duration shows `00:00:00` if a playlist is opened before the background duration
  prefetch reaches those files.
- No queue UI — the `QueueUpdate` delegate is declared but never used.
- `AlbumGrid` play builds a throwaway `Song_Playlist`, so next/prev works inside an album but the
  album never becomes the persisted "current playlist".
- `GetSpecialForYouAsync` is implemented but its call site in `Recommendations_Control.Init` is
  commented out.
- Genre assignment for *real* artists is a hard-coded artist→genre table
  (`LocalMusicLibrary.ArtistGenre`); unlisted artists default to `"Other"` and are invisible to the
  four genre playlists. Demo artists carry their genre in the catalog instead.

## Repo state

Work happens on branch `offline-revival`, which carries the whole revival on top of `master`.
Merge it into `master` with a fast-forward when you're happy with it.
