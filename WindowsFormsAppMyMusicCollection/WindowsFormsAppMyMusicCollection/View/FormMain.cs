using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppMyMusicCollection.Model;
using WindowsFormsAppMyMusicCollection.Presenter;

namespace WindowsFormsAppMyMusicCollection
{
    public partial class FormMain : Form
    {
        private FormMainPresenter _presenter;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            _presenter = new FormMainPresenter(
                this,
                Db.GetInstance()
            );

            _presenter.RefreshSongsDataGrid();

            // По умолчанию ищем по всем полям (последний пункт списка).
            // Выбор пункта вызывает SearchSongs() и показывает все песни.
            comboBoxSearchBy.SelectedIndex = 4;
        }

        private void textBoxEnterRequest_TextChanged(object sender, EventArgs e)
        {
            _presenter.SearchSongs();
        }

        private void comboBoxSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            _presenter.SearchSongs();
        }

        private void buttonAddNewSong_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormAddSong() == DialogResult.OK)
            {
                _presenter.RefreshSongsDataGrid();
                _presenter.SearchSongs();
            }
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            _presenter.SaveDataBeforeClose();
        }

        private void buttonEditSong_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormEditSong() == DialogResult.OK)
            {
                _presenter.RefreshSongsDataGrid();
                _presenter.SearchSongs();
            }
        }

        private void buttonSearchInternet_Click(object sender, EventArgs e)
        {
            _presenter.SearchInternet();
        }
    }
}
