using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KütüphaneTakipProgramı.Entity;

namespace KütüphaneTakipProgramı.Business
{
    public interface IOgrenci
    {
        public bool GirisYap(Ogrenci ogr);
    }
}
