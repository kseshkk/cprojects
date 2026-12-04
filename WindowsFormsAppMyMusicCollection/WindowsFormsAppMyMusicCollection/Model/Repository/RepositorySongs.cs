using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMyMusicCollection.Model.Entity;

namespace WindowsFormsAppMyMusicCollection.Model.Repository
{
    internal class RepositorySongs
    {
        private List<Song> _songs;
        private int _currentId;

        public RepositorySongs()
        {
            _songs = new List<Song>();
            _currentId = 0;
        }

        public void AddSong(Song song)
        {
            _currentId++;
            song.Id = _currentId;

            _songs.Add(song);
        }

        public List<Song> GetAllSongs()
        {
            return _songs;
        }

        // Дубликат - это песня с таким же исполнителем И таким же названием.
        // Альбом, жанр и заметка не учитываются.
        public bool IsDuplicate(string artist, string title)
        {
            return IsDuplicate(artist, title, 0);
        }

        // То же самое, но песня с Id = ignoreId не проверяется.
        // Нужно при редактировании: песня не должна считаться дубликатом самой себя.
        public bool IsDuplicate(string artist, string title, int ignoreId)
        {
            foreach (Song song in _songs)
            {
                if (song.Id == ignoreId)
                {
                    continue;
                }

                if (song.Artist.ToLower() == artist.ToLower() &&
                    song.Title.ToLower() == title.ToLower())
                {
                    return true;
                }
            }

            return false;
        }

        // Возвращает песню с таким Id или null, если её нет
        public Song GetById(int id)
        {
            foreach (Song song in _songs)
            {
                if (song.Id == id)
                {
                    return song;
                }
            }

            return null;
        }

        public void DeleteSong(Song song)
        {
            _songs.Remove(song);
        }

        // Уникальные исполнители - для выпадающего списка
        public List<string> GetAllArtists()
        {
            List<string> artists = new List<string>();

            foreach (Song song in _songs)
            {
                if (artists.Contains(song.Artist) == false)
                {
                    artists.Add(song.Artist);
                }
            }

            return artists;
        }

        // Уникальные альбомы (пустые не берём)
        public List<string> GetAllAlbums()
        {
            List<string> albums = new List<string>();

            foreach (Song song in _songs)
            {
                if (song.Album != "" && albums.Contains(song.Album) == false)
                {
                    albums.Add(song.Album);
                }
            }

            return albums;
        }

        // Уникальные жанры (пустые не берём)
        public List<string> GetAllGenres()
        {
            List<string> genres = new List<string>();

            foreach (Song song in _songs)
            {
                if (song.Genre != "" && genres.Contains(song.Genre) == false)
                {
                    genres.Add(song.Genre);
                }
            }

            return genres;
        }

        // Поиск по подстроке (регистр не важен). Личная заметка в поиске не участвует.
        // searchBy: 0 - исполнитель, 1 - название, 2 - альбом, 3 - жанр, иначе - по всем полям.
        // Пустой запрос подходит всем песням.
        public List<Song> SearchSongs(string text, int searchBy)
        {
            List<Song> result = new List<Song>();

            text = text.Trim().ToLower();

            foreach (Song song in _songs)
            {
                bool found;

                if (searchBy == 0)
                {
                    found = song.Artist.ToLower().Contains(text);
                }
                else if (searchBy == 1)
                {
                    found = song.Title.ToLower().Contains(text);
                }
                else if (searchBy == 2)
                {
                    found = song.Album.ToLower().Contains(text);
                }
                else if (searchBy == 3)
                {
                    found = song.Genre.ToLower().Contains(text);
                }
                else
                {
                    found = song.Artist.ToLower().Contains(text) ||
                            song.Title.ToLower().Contains(text) ||
                            song.Album.ToLower().Contains(text) ||
                            song.Genre.ToLower().Contains(text);
                }

                if (found)
                {
                    result.Add(song);
                }
            }

            return result;
        }

        // Формат файла:
        //   количество песен
        //   последний выданный Id
        //   дальше для каждой песни по 6 строк:
        //   Id, Artist, Title, Album, Genre, Note
        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            writer.WriteLine(_songs.Count);
            writer.WriteLine(_currentId);

            foreach (Song song in _songs)
            {
                writer.WriteLine(song.Id);
                writer.WriteLine(song.Artist);
                writer.WriteLine(song.Title);
                writer.WriteLine(song.Album);
                writer.WriteLine(song.Genre);
                writer.WriteLine(NoteToLine(song.Note));
            }

            writer.Close();
        }

        public void LoadData(string fileName)
        {
            if (File.Exists(fileName) == false)
            {
                return;
            }

            StreamReader reader = new StreamReader(fileName);

            int count_elems = int.Parse(reader.ReadLine());

            _currentId = int.Parse(reader.ReadLine());

            _songs.Clear();

            for (int i = 0; i < count_elems; i++)
            {
                int id = int.Parse(reader.ReadLine());
                string artist = reader.ReadLine();
                string title = reader.ReadLine();
                string album = reader.ReadLine();
                string genre = reader.ReadLine();
                string note = LineToNote(reader.ReadLine());

                _songs.Add(new Song
                {
                    Id = id,
                    Artist = artist,
                    Title = title,
                    Album = album,
                    Genre = genre,
                    Note = note
                });
            }

            reader.Close();
        }

        // Заметка многострочная, а в файле одно свойство = одна строка.
        // Поэтому при записи заменяем перенос строки на два символа \n,
        // а при чтении возвращаем обратно.
        private string NoteToLine(string note)
        {
            note = note.Replace("\r\n", "\n");
            return note.Replace("\n", "\\n");
        }

        private string LineToNote(string line)
        {
            return line.Replace("\\n", Environment.NewLine);
        }
    }
}
