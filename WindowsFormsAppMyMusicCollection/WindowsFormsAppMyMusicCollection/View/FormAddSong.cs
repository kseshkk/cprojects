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

namespace WindowsFormsAppMyMusicCollection.View
{
    public partial class FormAddSong : Form
    {
        private FormAddSongPresenter _presenter;

        public FormAddSong()
        {
            InitializeComponent();
        }

        private void FormAddSong_Load(object sender, EventArgs e)
        {
            _presenter = new FormAddSongPresenter(
                this,
                Db.GetInstance()
            );

            _presenter.FillComboBoxes();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            
            if (_presenter.AddSong())
            {
                DialogResult = DialogResult.OK;

                Close();
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
