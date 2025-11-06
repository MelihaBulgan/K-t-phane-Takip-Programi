using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KütüphaneTakipProgramı.Entity
{
    public class Ogrenci : BaseKisi
    {
        private string _bolum;
        private string _fakulte;
        private string _adres;
        private string _password;

        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        public string Bolum 
        {
            get { return _bolum; }
            set { _bolum = value; }
        }

        public string Fakulte 
        {
            get { return _fakulte; }
            set { _fakulte = value; }
        }

        public string Adres 
        {
            get { return _adres; }
            set { _adres = value; }
        }
    }
}
