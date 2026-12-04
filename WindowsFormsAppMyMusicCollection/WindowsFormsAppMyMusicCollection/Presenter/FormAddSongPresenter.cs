using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppMyMusicCollection.Model;
using WindowsFormsAppMyMusicCollection.Model.Entity;
using WindowsFormsAppMyMusicCollection.View;

namespace WindowsFormsAppMyMusicCollection.Presenter
{
    internal class FormAddSongPresenter
    {
        private FormAddSong _formAddSong;
        private Db _db;

        public FormAddSongPresenter(FormAddSong formAddSong, Db db)
        {
            _formAddSong = formAddSong;
            _db = db;
        }

        // Заполняем выпадающие списки значениями из уже сохранённых песен.
        // Пользователь может выбрать значение из списка или ввести своё.
        public void FillComboBoxes()
        {
            _formAddSong.comboBoxAddArtist.Items.Clear();
            _formAddSong.comboBoxAddAlbum.Items.Clear();
            _formAddSong.comboBoxAddGenre.Items.Clear();

            foreach (string artist in _db.GetRepositorySongs().GetAllArtists())
            {
                _formAddSong.comboBoxAddArtist.Items.Add(artist);
            }

            foreach (string album in _db.GetRepositorySongs().GetAllAlbums())
            {
                _formAddSong.comboBoxAddAlbum.Items.Add(album);
            }

            foreach (string genre in _db.GetRepositorySongs().GetAllGenres())
            {
                _formAddSong.comboBoxAddGenre.Items.Add(genre);
            }
        }

        // Возвращает true, если песня добавлена.
        // Если данные неверные - показывает сообщение и возвращает false,
        // тогда форма остаётся открытой.
        public bool AddSong()
        {
            string artist = _formAddSong.comboBoxAddArtist.Text.Trim();
            string title = _formAddSong.textBoxAddTitle.Text.Trim();
            string album = _formAddSong.comboBoxAddAlbum.Text.Trim();
            string genre = _formAddSong.comboBoxAddGenre.Text.Trim();
            string note = _formAddSong.textBoxAddNote.Text;

            if (artist == "")
            {
                MessageBox.Show("Введите исполнителя / группу");
                return false;
            }

            if (title == "")
            {
                MessageBox.Show("Введите название песни");
                return false;
            }

            if (_db.GetRepositorySongs().IsDuplicate(artist, title))
            {
                MessageBox.Show("Такая песня уже есть в коллекции");
                return false;
            }

            _db.GetRepositorySongs().AddSong(
                new Song
                {
                    Artist = artist,
                    Title = title,
                    Album = album,
                    Genre = genre,
                    Note = note
                }
            );

            return true;
        }
    }
}
