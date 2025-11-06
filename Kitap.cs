using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KütüphaneTakipProgramı.Entity
{
    public class Kitap : BaseClass
    {
        private string _ad;
        private string _kapaksayfasi;
        private string _ozet;
        private short _yili;
        private List<Yazar> yazarlar;
        private Yayinevi yayinEvi;
        private List<Yazar> Cevirmenler;
        private string _dili;
        private string _turu;
        private string _sayfasayisi;

        public string Ad
        {
            get { return _ad; }
            set { _ad = value; }
        }
        public string Kapaksayfasi
        {
            get { return _kapaksayfasi; }
            set { _kapaksayfasi = value; }
        }
        public string Ozet
        {
            get { return _ozet; }
            set { _ozet = value; }
        }
        public short Yili
        {
            get { return _yili; }
            set { _yili = value; }
        }
        public List<Yazar> Yazarlar
        {
            get { return yazarlar; }
            set { yazarlar = value; }
        }
        public Yayinevi Yayinevi 
        {
            get { return yayinEvi; }
            set { yayinEvi = value; }
        }
        public List<Yazar> cevirmenler 
        {
            get { return Cevirmenler; }
            set {  Cevirmenler = value; }
        }
        public string Dili 
        {
            get { return _dili; }
            set { _dili = value; }
        }
        public string Turu 
        {
            get { return _turu; }
            set { _turu = value; }
        }
        public string SayfaSayisi 
        {
            get { return _sayfasayisi; }
            set { _sayfasayisi = value; }
        }
    }
}
