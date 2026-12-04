using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppMyMusicCollection.View
{
    public partial class FormEditSong : Form
    {
        public FormEditSong()
        {
            InitializeComponent();
        }

        private void buttonExitEditedSong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
