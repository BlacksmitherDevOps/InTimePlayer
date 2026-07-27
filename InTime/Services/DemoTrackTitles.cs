using System;
using System.Collections.Generic;

namespace InTime.Services
{
    /// <summary>
    /// Builds track listings for demo albums that do not spell theirs out.
    /// Titles are drawn from genre-tinted word pools with a deterministic RNG, so
    /// an album's track list is identical on every run - saved favourites and
    /// playlists keep pointing at the same songs.
    /// </summary>
    public static class DemoTrackTitles
    {
        private static readonly string[] Adjectives =
        {
            "Quiet", "Golden", "Hollow", "Slow", "Bright", "Distant", "Northern", "Southern",
            "Endless", "Broken", "Silent", "Restless", "Faded", "Crooked", "Gentle", "Heavy",
            "Patient", "Reckless", "Ordinary", "Familiar", "Stubborn", "Tender", "Bitter",
            "Honest", "Careless", "Wandering", "Sleeping", "Burning", "Rising", "Narrow",
            "Empty", "Late", "Early", "Pale", "Deep", "Soft", "Sharp", "Warm", "Grey",
            "Amber", "Crimson", "Velvet", "Paper", "Glass", "Iron", "Copper", "Borrowed",
            "Unfinished", "Second", "Last", "Half", "Open", "Wide", "Small", "Vast"
        };

        private static readonly string[] Nouns =
        {
            "Hour", "Season", "Weather", "Harbour", "Window", "Letter", "Machine", "Signal",
            "Circle", "Mountain", "River", "Garden", "Bridge", "Lantern", "Mirror", "Shadow",
            "Echo", "Anchor", "Compass", "Engine", "Postcard", "Telephone", "Kitchen",
            "Ceiling", "Corridor", "Balcony", "Highway", "Platform", "Station", "Orchard",
            "Chorus", "Silence", "Distance", "Promise", "Argument", "Apology", "Answer",
            "Memory", "Photograph", "Suitcase", "Doorway", "Staircase", "Rooftop", "Basement",
            "Fever", "Pulse", "Daylight", "Midnight", "Morning", "Evening", "Weekend",
            "Ocean", "Coastline", "Forest", "Valley", "Skyline", "Country", "Cathedral"
        };

        private static readonly string[] Verbs =
        {
            "Hold", "Keep", "Leave", "Follow", "Break", "Carry", "Remember", "Forget",
            "Wake", "Chase", "Answer", "Count", "Burn", "Turn", "Cross", "Waste", "Save",
            "Outrun", "Undo", "Rewrite", "Reset", "Bury", "Trade", "Miss"
        };

        private static readonly string[] Places =
        {
            "the Quiet Part", "the Long Way", "the Back Room", "Small Hours", "the Blue Hour",
            "the Coast", "the Border", "the Rooftop", "the Platform", "the Rain", "the Dark",
            "the Morning", "the Old Town", "the Shallow End", "the Wrong Side", "the Meantime"
        };

        private static readonly string[] Prepositions =
        {
            "Under", "Over", "After", "Before", "Between", "Beyond", "Across", "Without",
            "Inside", "Beneath", "Along", "Toward"
        };

        private static readonly Dictionary<string, string[]> GenreNouns =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                ["House"] = new[] { "Frequency", "Bassline", "Warehouse", "Circuit", "Sequence", "Sunrise", "Strobe", "Afterhours", "Loop", "Transmission" },
                ["Rock"] = new[] { "Amplifier", "Gasoline", "Thunder", "Riot", "Nerve", "Wreck", "Garage", "Static", "Fistfight", "Encore" },
                ["Pop"] = new[] { "Sugar", "Honey", "Diamond", "Confetti", "Lipstick", "Heartbreak", "Firework", "Crush", "Spotlight", "Afterparty" },
                ["Jazz"] = new[] { "Nocturne", "Ballad", "Session", "Standard", "Smoke", "Brushes", "Uptown", "Lounge", "Interlude", "Encore" },
                ["Hip-Hop"] = new[] { "Concrete", "Corner", "Ledger", "Blueprint", "Cypher", "Boulevard", "Hustle", "Verse", "Block", "Marble" },
                ["R&B"] = new[] { "Velvet", "Silk", "Candle", "Bedroom", "Whisper", "Satin", "Slow Jam", "Perfume", "Champagne", "Afterglow" },
                ["Indie"] = new[] { "Bicycle", "Cardigan", "Polaroid", "Cassette", "Suburb", "Thrift Store", "Fire Escape", "Bedsit", "Allotment", "Bus Stop" },
                ["Metal"] = new[] { "Ash", "Wrath", "Bone", "Forge", "Abyss", "Rite", "Chasm", "Reckoning", "Pyre", "Sepulchre" },
                ["Folk"] = new[] { "Barley", "Ridge", "Wagon", "Fiddle", "Harvest", "Willow", "Creek", "Homestead", "Furrow", "Hearth" },
                ["Ambient"] = new[] { "Drift", "Field", "Tone", "Expanse", "Aperture", "Halo", "Sediment", "Glacier", "Threshold", "Room Tone" }
            };

        private static readonly Dictionary<string, string[]> GenreSuffixes =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                ["House"] = new[] { " (Extended Mix)", " (Club Edit)", " (Dub)" },
                ["Rock"] = new[] { " (Live)", " (Reprise)" },
                ["Pop"] = new[] { " (Radio Edit)", " (Acoustic)" },
                ["Jazz"] = new[] { " (Take 2)", " (Live at the Regent)" },
                ["Hip-Hop"] = new[] { " (Interlude)", " (Skit)" },
                ["R&B"] = new[] { " (Slowed)", " (Interlude)" },
                ["Indie"] = new[] { " (Demo)", " (Acoustic)" },
                ["Metal"] = new[] { " (Instrumental)" },
                ["Folk"] = new[] { " (Live)", " (Traditional)" },
                ["Ambient"] = new[] { " (Reprise)", " (Long Form)" }
            };

        public static string[] Generate(string seed, int count, string genre)
        {
            uint rng = (uint)StableHash(seed ?? "");
            if (rng == 0) rng = 0x9E3779B9;

            string[] genreNouns = GenreNouns.TryGetValue(genre ?? "", out string[] gn) ? gn : new string[0];
            string[] suffixes = GenreSuffixes.TryGetValue(genre ?? "", out string[] gs) ? gs : new string[0];

            HashSet<string> used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> titles = new List<string>(count);

            while (titles.Count < count)
            {
                string title = Compose(ref rng, genreNouns);

                // One track per album may pick up a genre-appropriate suffix.
                if (suffixes.Length > 0 && titles.Count > 0 && Next(ref rng, 12) == 0)
                {
                    title += suffixes[Next(ref rng, suffixes.Length)];
                }

                if (used.Add(title)) titles.Add(title);
            }
            return titles.ToArray();
        }

        private static string Compose(ref uint rng, string[] genreNouns)
        {
            string noun = PickNoun(ref rng, genreNouns);
            switch (Next(ref rng, 9))
            {
                case 0: return Pick(ref rng, Adjectives) + " " + noun;
                case 1: return "The " + Pick(ref rng, Adjectives) + " " + noun;
                case 2: return noun + " in " + Pick(ref rng, Places);
                case 3: return Pick(ref rng, Verbs) + " the " + noun;
                case 4: return Pick(ref rng, Prepositions) + " " + Pick(ref rng, Places);
                case 5: return noun + " and " + PickNoun(ref rng, genreNouns);
                case 6: return "No " + noun + " at All";
                case 7: return Pick(ref rng, Adjectives) + " " + noun + ", " + Pick(ref rng, Adjectives) + " " + PickNoun(ref rng, genreNouns);
                default: return "The " + noun;
            }
        }

        private static string PickNoun(ref uint rng, string[] genreNouns)
        {
            // Lean on the shared pool so genre words stay a flavour, not a tic.
            if (genreNouns.Length > 0 && Next(ref rng, 3) == 0) return Pick(ref rng, genreNouns);
            return Pick(ref rng, Nouns);
        }

        private static string Pick(ref uint rng, string[] pool)
        {
            return pool[Next(ref rng, pool.Length)];
        }

        private static int Next(ref uint rng, int exclusiveMax)
        {
            // xorshift32 - small, deterministic, and independent of the CLR.
            rng ^= rng << 13;
            rng ^= rng >> 17;
            rng ^= rng << 5;
            return (int)(rng % (uint)exclusiveMax);
        }

        private static int StableHash(string text)
        {
            unchecked
            {
                int hash = (int)2166136261;
                foreach (char c in text) hash = (hash ^ c) * 16777619;
                return hash & 0x7FFFFFFF;
            }
        }
    }
}
