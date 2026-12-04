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
    internal class FormMainPresenter
    {
        private FormMain _formMain;
        private Db _db;

        public FormMainPresenter(FormMain formMain, Db db)
        {
            _formMain = formMain;
            _db = db;
        }

        // Заново выводит все песни из Model в таблицу "Коллекция"
        public void RefreshSongsDataGrid()
        {
            _formMain.dataGridViewCollection.Rows.Clear();

            foreach (Song song in _db.GetRepositorySongs().GetAllSongs())
            {
                _formMain.dataGridViewCollection.Rows.Add(
                    song.Id,
                    song.Artist,
                    song.Title,
                    song.Album,
                    song.Genre,
                    song.Note
                );
            }
        }

        // Фильтрует песни по тексту запроса и выбранному параметру поиска
        // и выводит результаты в таблицу на вкладке "Поиск".
        // Вызывается при каждом изменении текста или параметра - результаты в реальном времени.
        public void SearchSongs()
        {
            string text = _formMain.textBoxEnterRequest.Text;
            int searchBy = _formMain.comboBoxSearchBy.SelectedIndex;

            List<Song> songs = _db.GetRepositorySongs().SearchSongs(text, searchBy);

            _formMain.dataGridViewSearch.Rows.Clear();

            foreach (Song song in songs)
            {
                _formMain.dataGridViewSearch.Rows.Add(
                    song.Id,
                    song.Artist,
                    song.Title,
                    song.Album,
                    song.Genre,
                    song.Note
                );
            }

            // Если ничего не нашлось - показываем сообщение рядом с заголовком
            _formMain.labelSearchNoResults.Visible = (songs.Count == 0);
        }

        // Открывает форму добавления как модальное окно
        public DialogResult ShowDialogFormAddSong()
        {
            FormAddSong formAddSong = new FormAddSong();

            return formAddSong.ShowDialog();
        }


        public DialogResult ShowDialogFormEditSong()
        {
            FormEditSong formEditSong = new FormEditSong();

            return formEditSong.ShowDialog();
        }


        public void SaveDataBeforeClose()
        {
            _db.SaveData();
        }
    }
}
