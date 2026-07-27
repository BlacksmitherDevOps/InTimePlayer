namespace InTime.Services
{
    /// <summary>
    /// Invented artists, albums and tracks used to make the library feel full.
    /// None of this exists on disk - playing one of these tracks falls back to a
    /// real MP3 from the local library (see LocalMusicLibrary.AddDemoContent).
    ///
    /// Everything here is fictional on purpose: no real artist is given an album
    /// or a track they did not record.
    ///
    /// Turn the whole thing off by setting "ShowDemoContent": false in
    /// %LOCALAPPDATA%\InTime\user-state.json.
    /// </summary>
    public static class DemoCatalog
    {
        public class DemoAlbum
        {
            public string Title;
            public string[] Tracks;
        }

        public class DemoArtist
        {
            public string Name;
            public string Genre;
            public string Bio;
            public DemoAlbum[] Albums;
        }

        public static readonly DemoArtist[] Artists =
        {
            new DemoArtist
            {
                Name = "Neon Meridian",
                Genre = "House",
                Bio = "Neon Meridian is a duo built around late-night analogue synths and patient, "
                    + "slow-building arrangements. Their sets are known for stretching a single "
                    + "chord progression across ten minutes without ever losing the room.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Afterglow Protocol",
                        Tracks = new[]
                        {
                            "Arrivals Hall", "Afterglow Protocol", "Low Beam", "Cassette Sunrise",
                            "Terminal Blue", "Half Light District", "Reset the Hour", "Long Way Down",
                            "Closing Credits"
                        }
                    },
                    new DemoAlbum
                    {
                        Title = "Signal Drift",
                        Tracks = new[]
                        {
                            "Signal Drift", "Paper Radio", "Nightports", "Coastal Static",
                            "Slow Ascent", "Empty Frequencies", "Hold This Line", "Second Sunrise"
                        }
                    }
                }
            },
            new DemoArtist
            {
                Name = "Violet Static",
                Genre = "House",
                Bio = "Violet Static makes dance music for the walk home rather than the dance floor - "
                    + "blown-out drum machines, buried vocals and a lot of tape hiss left exactly "
                    + "where it landed.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Midnight Cartography",
                        Tracks = new[]
                        {
                            "Map of the Quiet Part", "Midnight Cartography", "Streetlight Theory",
                            "Everything Is Fine Downstairs", "Ultraviolet", "Bus Window Blur",
                            "Two Stops Early", "Dial Tone Lullaby", "Last Train Anywhere", "Fade Marker"
                        }
                    }
                }
            },
            new DemoArtist
            {
                Name = "Kilometre Zero",
                Genre = "House",
                Bio = "A rotating collective with no fixed line-up, Kilometre Zero release everything "
                    + "anonymously and let the tracks find their own audience. The result is a "
                    + "catalogue that jumps from ambient to peak-time with no warning.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Departures",
                        Tracks = new[]
                        {
                            "Zero Kilometre", "Border Town", "Departures", "Weather Front",
                            "Nothing to Declare", "Transit Lounge", "Return Leg", "Home Straight"
                        }
                    }
                }
            },
            new DemoArtist
            {
                Name = "The Paper Cranes",
                Genre = "Rock",
                Bio = "Four friends who started in a garage and never really left it. The Paper Cranes "
                    + "trade in loud choruses, quiet verses and lyrics about leaving small towns "
                    + "that they clearly still miss.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Hollow Season",
                        Tracks = new[]
                        {
                            "Hollow Season", "Bad Weather Friends", "The Long Version", "Split the Difference",
                            "Anywhere But Here", "Static in the Kitchen", "Every Other Sunday",
                            "Nothing Rhymes With You", "Last One Out", "Hollow Season (Reprise)"
                        }
                    },
                    new DemoAlbum
                    {
                        Title = "Salt and Static",
                        Tracks = new[]
                        {
                            "Salt", "Undertow", "Coastal Road", "Static",
                            "Something Louder", "Grey Weather", "Driftwood", "Back to the Water"
                        }
                    }
                }
            },
            new DemoArtist
            {
                Name = "Northern Reply",
                Genre = "Rock",
                Bio = "Northern Reply built a following entirely through live shows before releasing "
                    + "anything at all. Their records still sound like a room full of people rather "
                    + "than a studio.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Quiet Machines",
                        Tracks = new[]
                        {
                            "Quiet Machines", "Answer Me Slowly", "Iron and Argument", "Small Hours",
                            "The Better Half of Nothing", "Wire and Bone", "Slow Applause", "Curtain Call"
                        }
                    }
                }
            },
            new DemoArtist
            {
                Name = "Ashgrove",
                Genre = "Rock",
                Bio = "Ashgrove write long songs that take their time getting anywhere, which is "
                    + "entirely the point. Guitars stack up slowly until there is nowhere left to go.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Long Exposure",
                        Tracks = new[]
                        {
                            "Long Exposure", "Ash and Grove", "Held Note", "Winter Count",
                            "The Shape of the Room", "Overgrown", "Nine Minutes Home"
                        }
                    }
                }
            },
            new DemoArtist
            {
                Name = "Saint Almond",
                Genre = "Pop",
                Bio = "Saint Almond makes maximalist pop with a stubbornly odd streak - hooks that "
                    + "arrive two bars late, choruses that refuse to repeat, and production that "
                    + "throws in everything at once.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Sugar Architecture",
                        Tracks = new[]
                        {
                            "Sugar Architecture", "Talk Me Into It", "Sweet Tooth", "Second Guess",
                            "Chandelier Weather", "Hold the Line, Honey", "Overexposed",
                            "Bad Idea, Great Night", "Come Down Slowly", "Afterparty"
                        }
                    }
                }
            },
            new DemoArtist
            {
                Name = "Lila Marchetti",
                Genre = "Pop",
                Bio = "A songwriter first and a performer second, Lila Marchetti writes the kind of "
                    + "plain-spoken pop songs that sound obvious only after somebody has written them.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Paper Hearts Club",
                        Tracks = new[]
                        {
                            "Paper Hearts Club", "Tell Me Twice", "Blue Hour", "Not That Kind of Sorry",
                            "Postcards From Nowhere", "Slow Dance, Fast Car", "Keep the Receipt",
                            "Something Like Enough", "Goodnight, Whoever You Are"
                        }
                    }
                }
            },
            new DemoArtist
            {
                Name = "The Boulevard Quartet",
                Genre = "Jazz",
                Bio = "A standing Thursday-night residency that turned into a band. The Boulevard "
                    + "Quartet play standards loosely and originals even more loosely, and record "
                    + "almost everything in one take.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Late Set at the Regent",
                        Tracks = new[]
                        {
                            "Opening Number", "Late Set at the Regent", "Blue Awning", "Coffee at Two",
                            "Slow Walk Uptown", "The Regular", "One For the Road", "Lights Up"
                        }
                    }
                }
            },
            new DemoArtist
            {
                Name = "Halcyon Field",
                Genre = "Jazz",
                Bio = "Halcyon Field sit somewhere between late-night jazz and ambient music, built "
                    + "around brushed drums, upright bass and a great deal of empty space.",
                Albums = new[]
                {
                    new DemoAlbum
                    {
                        Title = "Room Tone",
                        Tracks = new[]
                        {
                            "Room Tone", "Wide Open", "Field Notes", "Six in the Morning",
                            "Unhurried", "The Space Between Takes", "Last Light"
                        }
                    }
                }
            }
        };
    }
}
