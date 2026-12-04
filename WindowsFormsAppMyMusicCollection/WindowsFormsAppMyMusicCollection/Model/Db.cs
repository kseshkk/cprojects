using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMyMusicCollection.Model.Repository;

namespace WindowsFormsAppMyMusicCollection.Model
{
    internal class Db
    {
        private RepositorySongs _repositorySongs;

        // Единственный экземпляр создаётся при первом обращении к хранилищу.
        private static Db _instance = null;

        private Db()
        {
            _repositorySongs = new RepositorySongs();

            LoadData();
        }

        // Возвращает общий экземпляр, чтобы обе формы работали с одними данными.
        public static Db GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Db();
            }
            return _instance;
        }

        public RepositorySongs GetRepositorySongs()
        {
            return _repositorySongs;
        }

        // Db решает, в каком файле хранятся данные
        private void LoadData()
        {
            _repositorySongs.LoadData("songs.txt");
        }

        public void SaveData()
        {
            _repositorySongs.SaveData("songs.txt");
        }
    }
}
