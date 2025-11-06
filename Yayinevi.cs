using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KütüphaneTakipProgramı.Entity
{
    public class Yayinevi : BaseClass
    {
        private string _ad;
        private string _profil_resmi;
        private string _kisaaciklama;

        public string Ad 
        {
            get { return _ad; }
            set { _ad = value; }
        }
        public string ProfilResmi 
        {
            get { return _profil_resmi; }
            set { _profil_resmi = value; }
        }
        public string Kisaaciklama 
        {
            get { return _kisaaciklama;}
            set {  _kisaaciklama = value;}
        }
    }
}
