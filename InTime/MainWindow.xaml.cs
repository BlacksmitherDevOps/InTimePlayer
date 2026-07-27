using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using InTime.Controls;
using InTime.ServiceReference1;
using InTime.Services;


namespace InTime
{
    public delegate void ScrollCall(bool flag);

    public delegate void DragStarted(int id,int _idPlaylist);
    public delegate void PlaySong(Song song);
    public delegate void CurrentPlaylistUPD(ListBox listBox);
    public delegate void QueueUpdate(Queue<Song> list);
    public delegate void PauseSong();

    public delegate void ViewAllSongs(string search_str);
    public delegate void ViewAllSingers(string search_str);
    public delegate void ViewAllAlbums(string search_str);
    public delegate void ViewAllPlaylists(string search_str);

    public delegate void OpenPlaylist(int id);
    public delegate void OpenAlbum(int id);
    public delegate void OpenSingerPage(int id);
    public delegate void UserPlaylistChanged();

    public delegate void PlaySongFromPlaylist(Song_Playlist playlist, int songId,Song song);
    public delegate void PauseSongFromPlaylist();

    public delegate void LogOut();

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // There is no server to authenticate against, so the login screen is pure
        // nostalgia. Skip it on startup and go straight in; "Log out" still opens it
        // if you want to see it.
        // static readonly, not const: a const would let the compiler drop the login
        // path entirely and warn about unreachable code.
        static readonly bool SkipLogin = true;

        public MainWindow()
        {
            InitializeComponent();
            Start();
        }

        async void Start()
        {
            if (!SkipLogin)
            {
                // The login screen covers the library scan, so let it warm unawaited
                // while the user types.
                var warming = WarmLibraryAsync();
                SetLoginScreen();
                return;
            }

            // Nothing covers the scan now, so show a spinner and wait for it rather
            // than freezing on the first control that touches the library.
            ShowLoadingScreen();
            await WarmLibraryAsync();
            Tmp_OnWindowClosed(await SignInSilentlyAsync());
        }

        static async System.Threading.Tasks.Task WarmLibraryAsync()
        {
            await System.Threading.Tasks.Task.Run(() =>
            {
                try { var _ = LocalMusicLibrary.Instance; }
                catch (Exception ex) { Console.WriteLine("Music library init failed: " + ex.Message); }
            });
        }

        static async System.Threading.Tasks.Task<Client_User> SignInSilentlyAsync()
        {
            // Reuse the stored nickname so skipping the screen does not rename anyone.
            string nick = UserStateStore.Instance.State.NickName;
            if (string.IsNullOrWhiteSpace(nick)) nick = "admin";

            Service1Client client = new Service1Client();
            Client_User user = await client.TryLoginAsync(new Login_User { Login = nick, Password = "admin" });
            client.Close();
            return user;
        }

        void ShowLoadingScreen()
        {
            ProgressBar spinner = new ProgressBar
            {
                Style = FindResource("MaterialDesignCircularProgressBar") as Style,
                IsIndeterminate = true,
                Foreground = Brushes.White,
                Width = 60,
                Height = 60,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Control_Bord.Child = spinner;
        }

        void SetLoginScreen()
        {
            this.Visibility = Visibility.Hidden;
            LoginScreen tmp = new LoginScreen();
            tmp.OnWindowClosed += Tmp_OnWindowClosed;
            tmp.ShowDialog();
        }
        private void Tmp_OnWindowClosed(Client_User user)
        {
            this.Visibility = Visibility.Visible;
            MainPlayerPage_Control mainPlayerPage_Control = new MainPlayerPage_Control(this, user);
            mainPlayerPage_Control.LogOutCall += MainPlayerPage_Control_LogOutCall;
            Control_Bord.Child = mainPlayerPage_Control;
            Console.WriteLine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
        }

        private void MainPlayerPage_Control_LogOutCall()
        {
            if (File.Exists(AppPaths.AutoLoginPath))
                File.Delete(AppPaths.AutoLoginPath);
            SetLoginScreen();
        }

        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
                Control_Bord.Padding = new Thickness(10);
            if (this.WindowState == WindowState.Normal)
                Control_Bord.Padding = new Thickness(0);
        }
    }
}
