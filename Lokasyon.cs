using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KütüphaneTakipProgramı.Entity
{
    public class Lokasyon:BaseClass
    {
        private Kitap _kitapId;
        private string _konum;

        public Kitap KitapId 
        {
            get { return _kitapId; }
            set { _kitapId = value; }
        }
        public string Konum 
        {
            get { return _konum; }
            set { _konum = value; }
        }
    }
}
