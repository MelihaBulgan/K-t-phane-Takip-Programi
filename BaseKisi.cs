using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KütüphaneTakipProgramı.Entity
{
    public abstract class BaseKisi : BaseClass
    {
        private int _id;
        private string _adi;
        private string _soyadi;
        private string _email;
        private string _telefon;


        public string Adi 
        {
            get {return _adi;}
            set { _adi = value;}
        }

        public string Soyadi 
        {
            get {return _soyadi;}
            set { _soyadi = value;}
        }

        public string Email 
        {
            get {return _email;}
            set { _email = value;}
        }

        public string Telefon 
        {
            get {return _telefon;}
            set { _telefon = value;}
        }
    }
}
