using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KütüphaneTakipProgramı.Entity;

namespace KütüphaneTakipProgramı.Business
{
    public class OgrenciBusiness : IOgrenci
    {
        public bool GirisYap(Ogrenci ogr)
        {
            if (ogr == null ||
                    String.IsNullOrEmpty(ogr.Email) || String.IsNullOrEmpty(ogr.Password))
            {
                return false;
            }
            else 
            {
                return true;
            }
            
           
        }
    }
}
