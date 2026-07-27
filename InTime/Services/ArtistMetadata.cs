using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace InTime.Services
{
    public static class ArtistMetadata
    {
        public class Entry
        {
            public string Bio { get; set; }
            public string WikipediaTitle { get; set; }
        }

        private static readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase)
        {
            ["Avicii"] = new Entry
            {
                Bio = "Tim Bergling (1989–2018), known as Avicii, was a Swedish DJ and producer who shaped the 2010s EDM era with crossover anthems like \"Wake Me Up\" and \"Levels.\" His blend of folk and house brought electronic music to a mainstream audience worldwide.",
                WikipediaTitle = "Avicii"
            },
            ["Hardwell"] = new Entry
            {
                Bio = "Robbert van de Corput, performing as Hardwell, is a Dutch DJ and big-room house producer. Twice voted #1 by DJ Mag (2013, 2014), he founded the Revealed Recordings label and is known for festival anthems like \"Spaceman\" and \"Apollo.\"",
                WikipediaTitle = "Hardwell"
            },
            ["Armin van Buuren"] = new Entry
            {
                Bio = "Armin van Buuren is a Dutch trance DJ and producer, host of the long-running radio show \"A State of Trance.\" Five-time DJ Mag #1, he has headlined nearly every major electronic festival and is widely credited with keeping trance music in the global spotlight.",
                WikipediaTitle = "Armin van Buuren"
            },
            ["Timo Maas"] = new Entry
            {
                Bio = "Timo Maas is a German DJ and producer who came up through the late-90s tech-house and progressive scene. His remix of Azzido Da Bass's \"Doom's Night\" became a global club staple, and he continues to release on labels like Rekids and Cocoon.",
                WikipediaTitle = "Timo Maas"
            },
            ["Dual Sessions"] = new Entry
            {
                Bio = "Dual Sessions is an Italian downtempo and lounge project led by producer Marco P. Their work covers chill-out classics with sultry vocal arrangements, regularly featured on Buddha Bar and Café del Mar compilations.",
                WikipediaTitle = null
            },
            ["Sum 41"] = new Entry
            {
                Bio = "Sum 41 is a Canadian rock band formed in 1996 in Ajax, Ontario. Mixing pop-punk, skate-punk, and later metal influences, they broke through with \"All Killer No Filler\" (2001) and the single \"Fat Lip.\" Their catalog ranges from anthemic choruses to politically charged albums like \"Chuck.\"",
                WikipediaTitle = "Sum 41"
            },
            ["Sum41"] = new Entry
            {
                Bio = "Sum 41 is a Canadian rock band formed in 1996 in Ajax, Ontario. Mixing pop-punk, skate-punk, and later metal influences, they broke through with \"All Killer No Filler\" (2001) and the single \"Fat Lip.\" Their catalog ranges from anthemic choruses to politically charged albums like \"Chuck.\"",
                WikipediaTitle = "Sum 41"
            },
            ["Green Day"] = new Entry
            {
                Bio = "Green Day is an American punk rock trio from the East Bay scene, formed in 1987. \"Dookie\" (1994) made them mainstream icons; the rock opera \"American Idiot\" (2004) reinvented them as politically engaged stadium artists. Inducted into the Rock and Roll Hall of Fame in 2015.",
                WikipediaTitle = "Green Day"
            },
            ["Bring Me The Horizon"] = new Entry
            {
                Bio = "Bring Me The Horizon (BMTH) is a British rock band from Sheffield, formed in 2004. They began in deathcore, evolved through metalcore, and now blend electronic, pop, and alternative influences. Albums like \"Sempiternal\" and \"amo\" mark their genre-bending arc.",
                WikipediaTitle = "Bring Me the Horizon"
            },
            ["OOMPH!"] = new Entry
            {
                Bio = "OOMPH! is a German industrial rock band formed in 1989, widely credited as pioneers of the Neue Deutsche Härte sound that influenced Rammstein and others. Their lyrics range from German to English, blending dark electronics with heavy guitars.",
                WikipediaTitle = "Oomph!"
            },
            ["Кино"] = new Entry
            {
                Bio = "Кино (Kino) was a legendary Soviet rock band led by Viktor Tsoi (1962–1990). With minimalist post-punk arrangements and poetic, defiant lyrics, they became the voice of perestroika-era youth. Songs like \"Группа крови\" and \"Звезда по имени Солнце\" remain cultural touchstones across the post-Soviet world.",
                WikipediaTitle = "Viktor Tsoi"
            },
            ["Transcendence"] = new Entry
            {
                Bio = "Transcendence is a project of layered post-rock and ambient soundscapes — long-form instrumental compositions designed for headphone listening, drawing from drone, shoegaze, and electronic textures.",
                WikipediaTitle = null
            },
            ["Ariana Grande"] = new Entry
            {
                Bio = "Ariana Grande is an American singer and actress whose four-octave vocal range and pop-R&B sensibility have powered chart-topping albums like \"Dangerous Woman,\" \"Sweetener,\" \"Thank U, Next,\" and \"Positions.\" She holds multiple Grammy and Billboard records and is one of the most-streamed artists of her generation.",
                WikipediaTitle = "Ariana Grande"
            },
            ["Dua Lipa"] = new Entry
            {
                Bio = "Dua Lipa is an English-Albanian singer who broke through with the global hit \"New Rules\" (2017). Her 2020 album \"Future Nostalgia\" defined the disco-pop revival of the early 2020s and won the Grammy for Best Pop Vocal Album.",
                WikipediaTitle = "Dua Lipa"
            },
            ["Taylor Swift"] = new Entry
            {
                Bio = "Taylor Swift is an American singer-songwriter whose career has spanned country, synth-pop, indie folk, and arena rock. From \"Fearless\" through \"1989,\" \"Lover,\" \"folklore,\" and \"Midnights,\" she has rewritten the playbook for artist-fan relationships and ownership of her masters.",
                WikipediaTitle = "Taylor Swift"
            },
            ["Arash"] = new Entry
            {
                Bio = "Arash Labaf is an Iranian-Swedish singer who blends Persian melodies with Eurodance and pop. His 2005 hit \"Boro Boro\" topped European charts, and \"Pure Love\" (with Helena) became a streaming staple across the Middle East and Eastern Europe.",
                WikipediaTitle = "Arash (singer)"
            },
            ["Louis Armstrong"] = new Entry
            {
                Bio = "Louis Armstrong (1901–1971), \"Satchmo,\" was an American trumpeter and vocalist who reshaped jazz from a collective ensemble form into a soloist's art. His charisma and unmistakable gravel voice — heard in \"What a Wonderful World\" — made him jazz's first global ambassador.",
                WikipediaTitle = "Louis Armstrong"
            }
        };

        public static Entry Get(string artistName)
        {
            if (string.IsNullOrWhiteSpace(artistName)) return null;
            return _entries.TryGetValue(artistName, out Entry e) ? e : null;
        }

        private static string CacheDir
        {
            get
            {
                string dir = Path.Combine(AppPaths.LocalAppDataRoot, "artist-images");
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        public static byte[] LoadCachedImage(string artistName)
        {
            if (string.IsNullOrWhiteSpace(artistName)) return null;
            string cachedPath = CachedImagePath(artistName);
            if (!File.Exists(cachedPath)) return null;
            try { return File.ReadAllBytes(cachedPath); } catch { return null; }
        }

        public static byte[] DownloadAndCacheImage(string artistName, string wikipediaTitle)
        {
            if (string.IsNullOrWhiteSpace(artistName) || string.IsNullOrWhiteSpace(wikipediaTitle)) return null;

            string cachedPath = CachedImagePath(artistName);
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                ServicePointManager.DefaultConnectionLimit = 8;

                string summaryUrl = "https://en.wikipedia.org/api/rest_v1/page/summary/" + Uri.EscapeUriString(wikipediaTitle);
                string imageUrl = ResolveThumbnailUrl(summaryUrl);
                if (imageUrl == null) return null;

                using (WebClient imgClient = new WebClient())
                {
                    imgClient.Headers.Add("User-Agent", "InTimePlayer/1.0 (https://github.com/local; offline-revival)");
                    byte[] bytes = imgClient.DownloadData(imageUrl);
                    if (bytes == null || bytes.Length == 0) return null;
                    try { File.WriteAllBytes(cachedPath, bytes); } catch { /* best-effort */ }
                    return bytes;
                }
            }
            catch
            {
                return null;
            }
        }

        private static string ResolveThumbnailUrl(string summaryApiUrl)
        {
            try
            {
                using (WebClient apiClient = new WebClient())
                {
                    apiClient.Encoding = System.Text.Encoding.UTF8;
                    apiClient.Headers.Add("User-Agent", "InTimePlayer/1.0 (https://github.com/local; offline-revival)");
                    apiClient.Headers.Add("Accept", "application/json");
                    string json = apiClient.DownloadString(summaryApiUrl);
                    Match m = Regex.Match(json, "\"originalimage\"\\s*:\\s*\\{\\s*\"source\"\\s*:\\s*\"([^\"]+)\"");
                    if (m.Success) return UnescapeJsonString(m.Groups[1].Value);
                    m = Regex.Match(json, "\"thumbnail\"\\s*:\\s*\\{\\s*\"source\"\\s*:\\s*\"([^\"]+)\"");
                    if (m.Success) return UnescapeJsonString(m.Groups[1].Value);
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }

        private static string UnescapeJsonString(string s)
        {
            return s.Replace("\\/", "/").Replace("\\\"", "\"");
        }

        private static string CachedImagePath(string artistName)
        {
            return Path.Combine(CacheDir, MakeSafeFileName(artistName) + ".img");
        }

        private static string MakeSafeFileName(string name)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            char[] chars = name.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (Array.IndexOf(invalid, chars[i]) >= 0) chars[i] = '_';
            }
            return new string(chars);
        }
    }
}
