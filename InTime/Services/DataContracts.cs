using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace InTime.ServiceReference1
{
    public abstract class NotifyBase : INotifyPropertyChanged, IExtensibleDataObject
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public ExtensionDataObject ExtensionData { get; set; }

        protected void Set<T>(ref T field, T value, [CallerMemberName] string name = null)
        {
            if (Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class Song_Singer : NotifyBase
    {
        private Singer_Album[] _albums;
        private string _description;
        private int _id;
        private byte[] _image;
        private string _imagePath;
        private string _name;

        public Singer_Album[] Albums { get => _albums; set => Set(ref _albums, value); }
        public string Description { get => _description; set => Set(ref _description, value); }
        public int ID { get => _id; set => Set(ref _id, value); }
        public byte[] Image { get => _image; set => Set(ref _image, value); }
        public string ImagePath { get => _imagePath; set => Set(ref _imagePath, value); }
        public string Name { get => _name; set => Set(ref _name, value); }
    }

    public class Singer_Album : NotifyBase
    {
        private int _id;
        private byte[] _image;
        private string _imagePath;
        private Song_Singer _singer;
        private Song[] _songs;
        private string _title;

        public int ID { get => _id; set => Set(ref _id, value); }
        public byte[] Image { get => _image; set => Set(ref _image, value); }
        public string ImagePath { get => _imagePath; set => Set(ref _imagePath, value); }
        public Song_Singer Singer { get => _singer; set => Set(ref _singer, value); }
        public Song[] Songs { get => _songs; set => Set(ref _songs, value); }
        public string Title { get => _title; set => Set(ref _title, value); }
    }

    public class Song : NotifyBase
    {
        private Singer_Album _album;
        private TimeSpan _duration;
        private string _genre;
        private int _id;
        private byte[] _image;
        private byte[] _music;
        private int _path;
        private Song_Singer[] _singers;
        private Song[] _songs;
        private string _title;
        private int _totalListens;
        private bool _verification;

        public Singer_Album Album { get => _album; set => Set(ref _album, value); }
        public TimeSpan Duration { get => _duration; set => Set(ref _duration, value); }
        public string Genre { get => _genre; set => Set(ref _genre, value); }
        public int ID { get => _id; set => Set(ref _id, value); }
        public byte[] Image { get => _image; set => Set(ref _image, value); }
        public byte[] Music { get => _music; set => Set(ref _music, value); }
        public int Path { get => _path; set => Set(ref _path, value); }
        public Song_Singer[] Singers { get => _singers; set => Set(ref _singers, value); }
        public Song[] Songs { get => _songs; set => Set(ref _songs, value); }
        public string Title { get => _title; set => Set(ref _title, value); }
        public int TotalListens { get => _totalListens; set => Set(ref _totalListens, value); }
        public bool Verification { get => _verification; set => Set(ref _verification, value); }
    }

    public class Client_User : NotifyBase
    {
        private Client_User[] _contacts;
        private string _email;
        private Song_Playlist[] _favoritePlaylists;
        private int _id;
        private byte[] _image;
        private string _imagePath;
        private string _nickName;
        private string _password;
        private Song_Playlist[] _playlists;

        public Client_User[] Contacts { get => _contacts; set => Set(ref _contacts, value); }
        public string Email { get => _email; set => Set(ref _email, value); }
        public Song_Playlist[] FavoritePlaylists { get => _favoritePlaylists; set => Set(ref _favoritePlaylists, value); }
        public int ID { get => _id; set => Set(ref _id, value); }
        public byte[] Image { get => _image; set => Set(ref _image, value); }
        public string ImagePath { get => _imagePath; set => Set(ref _imagePath, value); }
        public string NickName { get => _nickName; set => Set(ref _nickName, value); }
        public string Password { get => _password; set => Set(ref _password, value); }
        public Song_Playlist[] Playlists { get => _playlists; set => Set(ref _playlists, value); }
    }

    public class Song_Playlist : NotifyBase
    {
        private DateTime _creationDate;
        private Client_User _creator;
        private bool _custom;
        private int _id;
        private byte[] _image;
        private string _imagePath;
        private bool _preLoaded;
        private Song_Singer[] _singers;
        private Song[] _songs;
        private string _title;

        public DateTime CreationDate { get => _creationDate; set => Set(ref _creationDate, value); }
        public Client_User Creator { get => _creator; set => Set(ref _creator, value); }
        public bool Custom { get => _custom; set => Set(ref _custom, value); }
        public int ID { get => _id; set => Set(ref _id, value); }
        public byte[] Image { get => _image; set => Set(ref _image, value); }
        public string ImagePath { get => _imagePath; set => Set(ref _imagePath, value); }
        public bool PreLoaded { get => _preLoaded; set => Set(ref _preLoaded, value); }
        public Song_Singer[] Singers { get => _singers; set => Set(ref _singers, value); }
        public Song[] Songs { get => _songs; set => Set(ref _songs, value); }
        public string Title { get => _title; set => Set(ref _title, value); }
    }

    public class Login_User : NotifyBase
    {
        private string _email;
        private byte[] _image;
        private string _login;
        private string _password;

        public string Email { get => _email; set => Set(ref _email, value); }
        public byte[] Image { get => _image; set => Set(ref _image, value); }
        public string Login { get => _login; set => Set(ref _login, value); }
        public string Password { get => _password; set => Set(ref _password, value); }
    }

    public class SearchResult : NotifyBase
    {
        private Singer_Album[] _albums;
        private Song_Playlist[] _playlists;
        private string _searchStr;
        private Song_Singer[] _singers;
        private Song[] _songs;

        public Singer_Album[] Albums { get => _albums; set => Set(ref _albums, value); }
        public Song_Playlist[] Playlists { get => _playlists; set => Set(ref _playlists, value); }
        public string Search_Str { get => _searchStr; set => Set(ref _searchStr, value); }
        public Song_Singer[] Singers { get => _singers; set => Set(ref _singers, value); }
        public Song[] Songs { get => _songs; set => Set(ref _songs, value); }
    }

    public class FaultMessage : NotifyBase
    {
        private string _message;
        public string Message { get => _message; set => Set(ref _message, value); }
    }

    public class LoginFailed : FaultMessage { }
    public class RegFailed : FaultMessage { }
    public class RecoverFailed : FaultMessage { }
    public class EditFailed : FaultMessage { }
    public class LoadPlaylistFailed : FaultMessage { }
    public class DeleteFailed : FaultMessage { }
    public class AddPlaylistFailed : FaultMessage { }
}
