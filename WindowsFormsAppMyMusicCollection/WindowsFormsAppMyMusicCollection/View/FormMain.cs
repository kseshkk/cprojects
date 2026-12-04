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
        }

        private void buttonAddNewSong_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormAddSong() == DialogResult.OK)
            {
                _presenter.RefreshSongsDataGrid();
            }
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            _presenter.SaveDataBeforeClose();
        }

        private void buttonEditSong_Click(object sender, EventArgs e)
        {
            _presenter.ShowDialogFormEditSong();
        }
    }
}
