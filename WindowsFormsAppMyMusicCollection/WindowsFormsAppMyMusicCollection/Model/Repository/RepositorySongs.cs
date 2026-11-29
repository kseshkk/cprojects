using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMyMusicCollection.Model.Entity;

namespace WindowsFormsAppMyMusicCollection.Model.Repository
{
    internal class RepositorySongs
    {

        private List<Song> _songs;
        private int _currentId;

        
        public RepositorySongs()
        {
            _songs = new List<Song>();
            _currentId = 0;
        }
        public void AddSong(Song song)
        {
            _currentId++;
            song.Id = _currentId;

            _songs.Add(song);
        }

        
        public List<Song> GetAllSongs()
        {
            return _songs;
        }

    }
}
