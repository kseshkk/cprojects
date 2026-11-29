using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppMyMusicCollection.View;

namespace WindowsFormsAppMyMusicCollection
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            LoadTestSongs();
        }


        private void LoadTestSongs()
        {
            dataGridViewCollection.Rows.Clear();

            dataGridViewCollection.Rows.Add(
                1,
                "Queen",
                "Bohemian Rhapsody",
                "A Night at the Opera",
                "Rock",
                "Любимая композиция"
            );

            dataGridViewCollection.Rows.Add(
                2,
                "The Weeknd",
                "Blinding Lights",
                "After Hours",
                "Synth-pop",
                "Отличный ритм"
            );

            dataGridViewCollection.Rows.Add(
                3,
                "Arctic Monkeys",
                "Do I Wanna Know?",
                "AM",
                "Indie Rock",
                "Послушать ещё раз"
            );
        }

        private void buttonAddNewSong_Click(object sender, EventArgs e)
        {
            FormAddSong form = new FormAddSong();

            form.ShowDialog();
        }
    }
}
