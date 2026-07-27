using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using InTime.ServiceReference1;

namespace InTime
{
    public class AppState : INotifyPropertyChanged
    {
        public SoundState sound;
        public Client_User user;
        public ListBox current_ListBox;
        public ObservableCollection<Song_Playlist> playlists;
        public object Current_Tab;
        public Song_Playlist currentPlaylist;
        public bool IsPlaying;
        public DispatcherTimer playTimer;
        public MediaPlayer player;
        public Song currentSong;
        public bool dragStarted;
        public RepeatState repeat;
        public bool shuffle;

        public event PropertyChangedEventHandler PropertyChanged;

        public AppState() : this(null) { }

        public AppState(Client_User user)
        {
            player = new MediaPlayer { Volume = 0.7 };
            playTimer = new DispatcherTimer();
            currentPlaylist = new Song_Playlist();
            IsPlaying = false;
            repeat = RepeatState.NoRepeat;
            Current_Tab = null;
            this.user = user;
            Song_Playlist[] source = user?.Playlists ?? Array.Empty<Song_Playlist>();
            playlists = new ObservableCollection<Song_Playlist>(source);
        }

        public ObservableCollection<Song_Playlist> Playlists
        {
            get { return playlists; }
            set
            {
                playlists = value;
                OnPropertyChanged();
            }
        }

        public int DraggedIndex { get; set; }

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
