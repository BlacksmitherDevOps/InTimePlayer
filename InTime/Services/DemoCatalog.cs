namespace InTime.Services
{
    /// <summary>
    /// Invented artists, albums and tracks used to make the library feel full.
    /// None of this exists on disk - playing one of these tracks falls back to a
    /// real MP3 from the local library (see LocalMusicLibrary.AddDemoContent).
    ///
    /// Everything here is fictional on purpose: no real artist is given an album
    /// or a track they did not record. Keep it that way when adding entries.
    ///
    /// Albums declared with a track count get their listing from DemoTrackTitles;
    /// albums declared with explicit titles keep them verbatim.
    ///
    /// Turn the whole thing off by setting "ShowDemoContent": false in
    /// %LOCALAPPDATA%\InTime\user-state.json.
    /// </summary>
    public static class DemoCatalog
    {
        public class DemoAlbum
        {
            public string Title;
            public string[] Tracks;     // null when the listing should be generated
            public int TrackCount;
        }

        public class DemoArtist
        {
            public string Name;
            public string Genre;
            public string Bio;
            public DemoAlbum[] Albums;
        }

        public static string[] TracksFor(DemoArtist artist, DemoAlbum album)
        {
            if (album.Tracks != null) return album.Tracks;
            return DemoTrackTitles.Generate(artist.Name + "/" + album.Title, album.TrackCount, artist.Genre);
        }

        private static DemoArtist A(string name, string genre, string bio, params DemoAlbum[] albums)
        {
            return new DemoArtist { Name = name, Genre = genre, Bio = bio, Albums = albums };
        }

        private static DemoAlbum Al(string title, int trackCount)
        {
            return new DemoAlbum { Title = title, TrackCount = trackCount };
        }

        private static DemoAlbum Al(string title, params string[] tracks)
        {
            return new DemoAlbum { Title = title, Tracks = tracks };
        }

        public static readonly DemoArtist[] Artists =
        {
            // ---------------------------------------------------------------- House
            A("Neon Meridian", "House",
                "Neon Meridian is a duo built around late-night analogue synths and patient, slow-building arrangements. Their sets are known for stretching a single chord progression across ten minutes without ever losing the room.",
                Al("Afterglow Protocol",
                    "Arrivals Hall", "Afterglow Protocol", "Low Beam", "Cassette Sunrise",
                    "Terminal Blue", "Half Light District", "Reset the Hour", "Long Way Down",
                    "Closing Credits"),
                Al("Signal Drift",
                    "Signal Drift", "Paper Radio", "Nightports", "Coastal Static",
                    "Slow Ascent", "Empty Frequencies", "Hold This Line", "Second Sunrise")),

            A("Violet Static", "House",
                "Violet Static makes dance music for the walk home rather than the dance floor - blown-out drum machines, buried vocals and a lot of tape hiss left exactly where it landed.",
                Al("Midnight Cartography",
                    "Map of the Quiet Part", "Midnight Cartography", "Streetlight Theory",
                    "Everything Is Fine Downstairs", "Ultraviolet", "Bus Window Blur",
                    "Two Stops Early", "Dial Tone Lullaby", "Last Train Anywhere", "Fade Marker"),
                Al("Second Language", 9)),

            A("Kilometre Zero", "House",
                "A rotating collective with no fixed line-up, Kilometre Zero release everything anonymously and let the tracks find their own audience.",
                Al("Departures",
                    "Zero Kilometre", "Border Town", "Departures", "Weather Front",
                    "Nothing to Declare", "Transit Lounge", "Return Leg", "Home Straight"),
                Al("Customs", 10)),

            A("Sable Arcade", "House",
                "Sable Arcade builds tracks the way arcades were built - bright on the surface, complicated underneath, and best experienced somewhere slightly too loud.",
                Al("Console Romance", 11), Al("Afterhours Cartography", 9)),

            A("Marlowe Dunes", "House",
                "A producer who records almost everything on a single battered sampler and refuses on principle to explain why.",
                Al("Dust Sequence", 10), Al("Third Coast", 8)),

            A("Cassette Republic", "House",
                "Cassette Republic started as a tape label and became a band when nobody else would record what they wanted to hear.",
                Al("Side B Country", 12)),

            A("Hex Harbour", "House",
                "Hex Harbour pair brittle percussion with warm, oversized pads, and have never once released a track under four minutes.",
                Al("Tide Machine", 9), Al("Harbourlight", 10)),

            A("Lantern Method", "House",
                "Lantern Method treat a set like a slow argument - a proposition, a long disagreement, and eventually something everyone can live with.",
                Al("Slow Argument", 10)),

            A("Polar Tram", "House",
                "Cold, precise and unexpectedly warm at the edges, Polar Tram write dance music that sounds like public transport at four in the morning.",
                Al("Night Service", 11), Al("Last Departure", 8)),

            A("Slow Capital", "House",
                "Slow Capital make deliberately unhurried house records for people who have stopped trying to be first anywhere.",
                Al("Compound Interest", 9), Al("Long Position", 10)),

            // ----------------------------------------------------------------- Rock
            A("The Paper Cranes", "Rock",
                "Four friends who started in a garage and never really left it. The Paper Cranes trade in loud choruses, quiet verses and lyrics about leaving small towns they clearly still miss.",
                Al("Hollow Season",
                    "Hollow Season", "Bad Weather Friends", "The Long Version", "Split the Difference",
                    "Anywhere But Here", "Static in the Kitchen", "Every Other Sunday",
                    "Nothing Rhymes With You", "Last One Out", "Hollow Season (Reprise)"),
                Al("Salt and Static",
                    "Salt", "Undertow", "Coastal Road", "Static", "Something Louder",
                    "Grey Weather", "Driftwood", "Back to the Water")),

            A("Northern Reply", "Rock",
                "Northern Reply built a following entirely through live shows before releasing anything at all. Their records still sound like a room full of people rather than a studio.",
                Al("Quiet Machines",
                    "Quiet Machines", "Answer Me Slowly", "Iron and Argument", "Small Hours",
                    "The Better Half of Nothing", "Wire and Bone", "Slow Applause", "Curtain Call"),
                Al("Second Answer", 10)),

            A("Ashgrove", "Rock",
                "Ashgrove write long songs that take their time getting anywhere, which is entirely the point. Guitars stack up slowly until there is nowhere left to go.",
                Al("Long Exposure",
                    "Long Exposure", "Ash and Grove", "Held Note", "Winter Count",
                    "The Shape of the Room", "Overgrown", "Nine Minutes Home"),
                Al("Understory", 9)),

            A("Barrow & Vine", "Rock",
                "A songwriting partnership that has survived three break-ups, two labels and one extremely public argument about a drum sound.",
                Al("Common Ground", 11), Al("The Argument Years", 9)),

            A("The Tin Ceiling", "Rock",
                "The Tin Ceiling record in old halls and civic buildings, chasing the specific reverb of rooms that were never meant for music.",
                Al("Civic Hall", 10), Al("Rooms We Borrowed", 12)),

            A("Gallowglass", "Rock",
                "Gallowglass came out of the pub circuit with a reputation for playing far too loudly for the venue, which they have never corrected.",
                Al("Hired Swords", 10)),

            A("Redshift Motel", "Rock",
                "Named after a roadside sign that no longer exists, Redshift Motel write songs about driving away and the specific cowardice of it.",
                Al("Vacancy", 11), Al("Highway Mathematics", 9)),

            A("Foxglove Union", "Rock",
                "Foxglove Union balance three songwriters who disagree about almost everything, which is why the records are good.",
                Al("Three Opinions", 12), Al("Poison Garden", 8)),

            A("Marrowline", "Rock",
                "Marrowline strip arrangements to the bone and then keep going, leaving songs that are mostly rhythm section and nerve.",
                Al("Down to the Bone", 10)),

            A("The Quiet Riotous", "Rock",
                "A band whose name is an argument with itself, and whose records alternate between whispered verses and choruses you can hear two streets away.",
                Al("Indoor Voices", 11), Al("Volume Control", 9)),

            // ------------------------------------------------------------------ Pop
            A("Saint Almond", "Pop",
                "Saint Almond makes maximalist pop with a stubbornly odd streak - hooks that arrive two bars late, choruses that refuse to repeat, and production that throws in everything at once.",
                Al("Sugar Architecture",
                    "Sugar Architecture", "Talk Me Into It", "Sweet Tooth", "Second Guess",
                    "Chandelier Weather", "Hold the Line, Honey", "Overexposed",
                    "Bad Idea, Great Night", "Come Down Slowly", "Afterparty"),
                Al("Blueprints", 10)),

            A("Lila Marchetti", "Pop",
                "A songwriter first and a performer second, Lila Marchetti writes the kind of plain-spoken pop songs that sound obvious only after somebody has written them.",
                Al("Paper Hearts Club",
                    "Paper Hearts Club", "Tell Me Twice", "Blue Hour", "Not That Kind of Sorry",
                    "Postcards From Nowhere", "Slow Dance, Fast Car", "Keep the Receipt",
                    "Something Like Enough", "Goodnight, Whoever You Are"),
                Al("Plain Speaking", 11)),

            A("Corinne Vale", "Pop",
                "Corinne Vale spent a decade writing hits for other people before deciding she would rather sing them herself.",
                Al("Ghostwriter", 12), Al("Under My Own Name", 10)),

            A("Tomo Ashworth", "Pop",
                "Tomo Ashworth writes deceptively cheerful songs about difficult weeks, and has never fully explained the cover art on any of them.",
                Al("Good on Paper", 11), Al("Fine, Thanks", 9)),

            A("Bright Museum", "Pop",
                "Bright Museum treat each album as an exhibition, complete with a theme nobody asked for and sleeve notes far too long to read.",
                Al("Permanent Collection", 12), Al("Temporary Exhibition", 8)),

            A("Junie Falls", "Pop",
                "Junie Falls built an audience posting demos recorded on a phone, and has kept the same slightly-too-close vocal sound ever since.",
                Al("Voice Memo", 10), Al("Loud Enough", 11)),

            A("The Sundial Club", "Pop",
                "A group organised entirely around the idea that every song should sound like late afternoon, which they have stuck to with alarming discipline.",
                Al("Four O'Clock Somewhere", 11)),

            A("Perfect Stranger Co.", "Pop",
                "Perfect Stranger Co. write songs about near-misses and almost-relationships, which is a narrower subject than it sounds.",
                Al("Near Miss", 10), Al("Almost Anyone", 9)),

            A("Mira Solstice", "Pop",
                "Mira Solstice makes wide-screen pop with an unusual amount of low end, and performs almost entirely in silhouette.",
                Al("Longest Day", 12), Al("Shortest Night", 8)),

            A("Hollywood Bakery", "Pop",
                "Three producers and a rotating cast of singers, Hollywood Bakery turn out impeccably constructed pop songs and refuse to take any of it seriously.",
                Al("Everything Rises", 11)),

            // ----------------------------------------------------------------- Jazz
            A("The Boulevard Quartet", "Jazz",
                "A standing Thursday-night residency that turned into a band. The Boulevard Quartet play standards loosely and originals even more loosely, and record almost everything in one take.",
                Al("Late Set at the Regent",
                    "Opening Number", "Late Set at the Regent", "Blue Awning", "Coffee at Two",
                    "Slow Walk Uptown", "The Regular", "One For the Road", "Lights Up"),
                Al("Second Set", 9)),

            A("Halcyon Field", "Jazz",
                "Halcyon Field sit somewhere between late-night jazz and ambient music, built around brushed drums, upright bass and a great deal of empty space.",
                Al("Room Tone",
                    "Room Tone", "Wide Open", "Field Notes", "Six in the Morning",
                    "Unhurried", "The Space Between Takes", "Last Light"),
                Al("Quiet Company", 8)),

            A("Ezra Ferrand Trio", "Jazz",
                "A piano trio that has played together long enough to argue without speaking, which is audible on every record.",
                Al("Three Ways About It", 10), Al("Nightwork", 9)),

            A("The Blue Awning Society", "Jazz",
                "Named for the cafe where they first played, The Blue Awning Society still open every set with the tune they wrote there.",
                Al("Corner Table", 11)),

            A("Cormac Vale Sextet", "Jazz",
                "A large band with a small sound, the Cormac Vale Sextet arrange everything as though there were only three of them.",
                Al("Six Against One", 10), Al("Understatement", 8)),

            A("Nightbus Standards", "Jazz",
                "Nightbus Standards rework familiar tunes at unfamiliar tempos, usually far slower than anyone expects.",
                Al("Last Bus Home", 12)),

            A("The Regent Session", "Jazz",
                "A one-off recording date that went so well the players kept the name and have reconvened every year since.",
                Al("First Date", 9), Al("Annual Return", 10)),

            A("Odette Rue", "Jazz",
                "A vocalist who treats lyrics as suggestions and phrasing as the actual instrument.",
                Al("Take It Slower", 11), Al("Behind the Beat", 9)),

            // -------------------------------------------------------------- Hip-Hop
            A("Bishop Ferry", "Hip-Hop",
                "Bishop Ferry writes dense, unhurried verses about a city he has never named, over beats built almost entirely from old library records.",
                Al("Crossing Fare", 12), Al("The Long Way Round", 10)),

            A("The Cartography Crew", "Hip-Hop",
                "Four MCs and a producer who map out each record street by street before writing a single bar.",
                Al("Street Level", 13), Al("Elevation", 9)),

            A("Lowercase Prophet", "Hip-Hop",
                "Quiet delivery, enormous claims. Lowercase Prophet has never raised his voice on record and has never needed to.",
                Al("Small Type", 11)),

            A("Marble Arch Collective", "Hip-Hop",
                "A loose collective that treats every album as a compilation, with a different line-up on nearly every track.",
                Al("Open Invitation", 14), Al("Second Invitation", 10)),

            A("Static Deacon", "Hip-Hop",
                "Static Deacon builds beats from broken equipment on purpose, and mixes the flaws louder than the drums.",
                Al("Broken Sermon", 11), Al("Congregation", 9)),

            A("Nine Volt Neighbourhood", "Hip-Hop",
                "Recorded almost entirely in one block of flats, using whatever gear the neighbours would lend out.",
                Al("Block Party", 12)),

            A("Perennial", "Hip-Hop",
                "Perennial releases one record a year, every year, and has never missed or explained the schedule.",
                Al("Year One", 10), Al("Year Two", 10)),

            A("Coldbrew Cartel", "Hip-Hop",
                "A production duo whose beats are built for the specific hour when the coffee has stopped working.",
                Al("Second Cup", 12), Al("Diminishing Returns", 9)),

            // ------------------------------------------------------------------ R&B
            A("Amara Wilde", "R&B",
                "Amara Wilde sings quietly over arrangements that leave far too much room, and fills it anyway.",
                Al("Close Enough to Hear", 11), Al("Room to Breathe", 9)),

            A("Velvet Meridian", "R&B",
                "A studio project turned live band, Velvet Meridian specialise in slow songs that take their time arriving at the chorus.",
                Al("Slow Arrival", 10), Al("Meridian Hours", 11)),

            A("Soledad Grey", "R&B",
                "Soledad Grey writes about solitude without ever sounding lonely, which is a harder trick than it looks.",
                Al("Alone, Not Lonely", 12)),

            A("The Honeycomb Room", "R&B",
                "Named after the studio's disastrous acoustic treatment, which they eventually decided was the sound.",
                Al("Acoustic Accident", 10), Al("Treatment", 8)),

            A("Juno Aster", "R&B",
                "Juno Aster layers vocals until the lead is impossible to find, then mixes the lead up anyway.",
                Al("Stacked", 11)),

            A("Lateral Blue", "R&B",
                "Lateral Blue approach every song sideways, arriving at the hook from a direction nobody was watching.",
                Al("Oblique", 10), Al("Straight Answer", 9)),

            A("Cassia Moon", "R&B",
                "A songwriter with a background in gospel choirs, audible in every stacked harmony she refuses to simplify.",
                Al("Choir Practice", 12), Al("Solo Voice", 8)),

            // ---------------------------------------------------------------- Indie
            A("Weathervane Boys", "Indie",
                "Cheerfully directionless guitar music from a band who admit they change their mind every record.",
                Al("Which Way", 11), Al("Turned Again", 9)),

            A("Small Hours Club", "Indie",
                "Small Hours Club only ever record between midnight and dawn, and it shows in the best way.",
                Al("Between Midnight and Dawn", 12), Al("Sleep Debt", 8)),

            A("Postcard Machine", "Indie",
                "Short songs, long titles, and album art that always looks like it was found rather than made.",
                Al("Wish You Were Here, Roughly", 13)),

            A("The Lamplighters Union", "Indie",
                "A seven-piece that somehow fits on small stages, with more instruments than members at any given moment.",
                Al("Seven of Us", 11), Al("Overhead", 10)),

            A("Bicycle Thief Society", "Indie",
                "Jangling guitars, deadpan vocals and a suspicious number of songs about being late.",
                Al("Running Behind", 12)),

            A("Harlow & the Hush", "Indie",
                "Harlow writes them quietly and the Hush make them enormous, which is the whole arrangement.",
                Al("Quiet Part Loud", 10), Al("Hush Money", 9)),

            A("Paper Museum", "Indie",
                "Every Paper Museum record is built around field recordings from a single building, none of which they will identify.",
                Al("Exhibit A", 11), Al("Exhibit B", 9)),

            A("Tender Static", "Indie",
                "Fuzzed-out guitars over unexpectedly gentle songwriting, recorded deliberately slightly too hot.",
                Al("Warm Distortion", 12)),

            // ---------------------------------------------------------------- Metal
            A("Ironwake", "Metal",
                "Ironwake write in slow, deliberate movements, with riffs that arrive roughly once a minute and stay for a while.",
                Al("The Long Vigil", 9), Al("Waking Iron", 8)),

            A("Vessel of Ash", "Metal",
                "Relentlessly heavy and unexpectedly melodic, Vessel of Ash have never released a song under six minutes.",
                Al("Cinder Rites", 8), Al("Ashfall", 9)),

            A("Sundering", "Metal",
                "A three-piece that sounds like considerably more than three people, largely through sheer stubbornness.",
                Al("Fracture Point", 10)),

            A("Black Cartography", "Metal",
                "Concept records about places that do not exist, delivered with total conviction.",
                Al("Maps of Nowhere", 9), Al("Uncharted Waters", 8)),

            A("The Iron Liturgy", "Metal",
                "Choral arrangements welded to enormous riffs, performed with the seriousness of an actual service.",
                Al("First Rite", 10), Al("Second Rite", 8)),

            A("Wormlight", "Metal",
                "Wormlight favour the slow, crawling end of heavy music, and have a stated preference for playing in the dark.",
                Al("Beneath the Floor", 9)),

            // ----------------------------------------------------------------- Folk
            A("Hollow Ash Trio", "Folk",
                "Three voices, two guitars and a fiddle, recorded around a single microphone in a kitchen.",
                Al("Around One Microphone", 11), Al("Kitchen Sessions", 9)),

            A("Maren Kessler", "Folk",
                "Maren Kessler writes long narrative songs about people she insists are entirely made up.",
                Al("Tall Tales", 10), Al("Nobody Real", 12)),

            A("The Turning Year", "Folk",
                "A band organised around the seasons, releasing four short records a year and touring only in autumn.",
                Al("Spring Count", 8), Al("Autumn Count", 9)),

            A("Owl & Anchor", "Folk",
                "Sea songs from a band who have collectively spent about a week on boats, and are entirely unbothered by that.",
                Al("Landlocked", 11)),

            A("Bramblewood", "Folk",
                "Bramblewood play old tunes badly on purpose and new tunes as though they were old ones.",
                Al("Thicket", 10), Al("Undergrowth", 9)),

            A("Silas Deane", "Folk",
                "A fingerpicked guitar, a low voice, and an apparently endless supply of songs about walking away from things.",
                Al("Walking Songs", 12)),

            A("The Wandering Sort", "Folk",
                "A group with no permanent members, only people who happen to be around when a record is due.",
                Al("Whoever Turns Up", 11), Al("Passing Through", 8)),

            // -------------------------------------------------------------- Ambient
            A("Aperture Field", "Ambient",
                "Long, patient pieces built from processed field recordings, designed to be played quietly and mostly ignored.",
                Al("Wide Open Slowly", 7), Al("Depth of Field", 6)),

            A("Slowlight", "Ambient",
                "Slowlight compose in hours rather than minutes, and consider a four-minute piece a single.",
                Al("Hour One", 6), Al("Hour Two", 7)),

            A("Room 704", "Ambient",
                "Recorded entirely in one hotel room over one very long winter, and named after it.",
                Al("Extended Stay", 8)),

            A("Glacier Post", "Ambient",
                "Cold, wide and extremely slow, Glacier Post make music that seems to move only when you look away.",
                Al("Ice Mail", 7), Al("Meltwater", 6)),

            A("Continental Drift Co.", "Ambient",
                "A project about geological time, delivered at approximately geological speed.",
                Al("Ten Thousand Years", 6)),

            A("Sferics", "Ambient",
                "Built from recordings of radio interference and weather, Sferics records sound like listening to the sky.",
                Al("Atmospherics", 8), Al("Static Weather", 6))
        };
    }
}
