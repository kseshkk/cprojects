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
    internal class FormEditSongPresenter
    {
        private FormEditSong _formEditSong;
        private Db _db;

        // Редактируемая песня (объект из репозитория)
        private Song _song;

        public FormEditSongPresenter(FormEditSong formEditSong, Db db, int songId)
        {
            _formEditSong = formEditSong;
            _db = db;
            _song = _db.GetRepositorySongs().GetById(songId);
        }

        // Заполняем выпадающие списки значениями из уже сохранённых песен
        public void FillComboBoxes()
        {
            _formEditSong.comboBoxEditArtist.Items.Clear();
            _formEditSong.comboBoxEditAlbum.Items.Clear();
            _formEditSong.comboBoxEditGenre.Items.Clear();

            foreach (string artist in _db.GetRepositorySongs().GetAllArtists())
            {
                _formEditSong.comboBoxEditArtist.Items.Add(artist);
            }

            foreach (string album in _db.GetRepositorySongs().GetAllAlbums())
            {
                _formEditSong.comboBoxEditAlbum.Items.Add(album);
            }

            foreach (string genre in _db.GetRepositorySongs().GetAllGenres())
            {
                _formEditSong.comboBoxEditGenre.Items.Add(genre);
            }
        }

        // Показываем в полях формы прошлые данные песни
        public void FillFields()
        {
            _formEditSong.comboBoxEditArtist.Text = _song.Artist;
            _formEditSong.textBoxEditTitle.Text = _song.Title;
            _formEditSong.comboBoxEditAlbum.Text = _song.Album;
            _formEditSong.comboBoxEditGenre.Text = _song.Genre;
            _formEditSong.textBoxEditNote.Text = _song.Note;
        }

        // Возвращает true, если изменения сохранены.
        // При ошибке показывает сообщение и возвращает false - окно остаётся открытым,
        // введённые данные остаются в полях.
        public bool SaveSong()
        {
            string artist = _formEditSong.comboBoxEditArtist.Text.Trim();
            string title = _formEditSong.textBoxEditTitle.Text.Trim();
            string album = _formEditSong.comboBoxEditAlbum.Text.Trim();
            string genre = _formEditSong.comboBoxEditGenre.Text.Trim();
            string note = _formEditSong.textBoxEditNote.Text;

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

            // Саму редактируемую песню (по её Id) в проверке не учитываем
            if (_db.GetRepositorySongs().IsDuplicate(artist, title, _song.Id))
            {
                MessageBox.Show("Такая песня уже есть в коллекции");
                return false;
            }

            // Меняем поля существующего объекта, Id остаётся прежним
            _song.Artist = artist;
            _song.Title = title;
            _song.Album = album;
            _song.Genre = genre;
            _song.Note = note;

            _db.SaveData();

            return true;
        }

        // Возвращает true, если песня удалена.
        // Если пользователь отказался - ничего не удаляем, возвращаем false.
        public bool DeleteSong()
        {
            DialogResult answer = MessageBox.Show(
                "Удалить песню \"" + _song.Artist + " - " + _song.Title + "\"?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo
            );

            if (answer != DialogResult.Yes)
            {
                return false;
            }

            _db.GetRepositorySongs().DeleteSong(_song);

            _db.SaveData();

            return true;
        }
    }
}
