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
    public partial class FormEditSong : Form
    {
        private FormEditSongPresenter _presenter;

        // Id песни, которую редактируем
        private int _songId;

        public FormEditSong(int songId)
        {
            InitializeComponent();

            _songId = songId;
        }

        private void FormEditSong_Load(object sender, EventArgs e)
        {
            _presenter = new FormEditSongPresenter(
                this,
                Db.GetInstance(),
                _songId
            );

            _presenter.FillComboBoxes();
            _presenter.FillFields();
        }

        private void buttonSaveEditedSong_Click(object sender, EventArgs e)
        {
            // Закрываемся с OK только если изменения сохранены
            if (_presenter.SaveSong())
            {
                DialogResult = DialogResult.OK;

                Close();
            }
        }

        private void buttonDeleteSong_Click(object sender, EventArgs e)
        {
            // Закрываемся с OK только если пользователь подтвердил удаление
            if (_presenter.DeleteSong())
            {
                DialogResult = DialogResult.OK;

                Close();
            }
        }

        private void buttonExitEditedSong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
