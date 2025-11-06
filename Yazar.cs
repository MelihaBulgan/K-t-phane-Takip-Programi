using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KütüphaneTakipProgramı.Entity
{
    public class Yazar : BaseClass
    {
        private string _ad;
        private string _soyad;
        private string _biyografi;
        private string _profil_resmi;

        public string Ad
        {
            get { return _ad; }
            set { _ad = value; }
        }
        public string Soyad 
        {
            get { return _soyad; }
            set { _soyad = value; }
        }
        public string Biyografi 
        {
            get { return _biyografi; }
            set { _biyografi = value; }
        }
        public string ProfilResmi 
        {
            get { return _profil_resmi; }
            set { _profil_resmi = value; }
        }
    }
}
