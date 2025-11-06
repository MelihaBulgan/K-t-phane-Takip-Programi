using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KütüphaneTakipProgramı.Entity
{
    public class Stok : BaseClass
    {
        private Kitap _kitapId;
        private int _adet;

        public Kitap KitapId
        {
            get { return _kitapId; }
            set { _kitapId = value; }
        }
        public int Adet 
        {
            get { return _adet; }
            set { _adet = value; }
        }
    }
}
