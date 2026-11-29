using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppMyMusicCollection.Model
{
    internal class Db
    {

        // Единственный экземпляр создаётся при первом обращении к хранилищу.
        private static Db _instance = null;

        // Возвращает общий экземпляр, чтобы обе формы работали с одними данными.
        public static Db GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Db();
            }
            return _instance;
        }


    }
}
