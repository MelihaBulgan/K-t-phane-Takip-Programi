using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KütüphaneTakipProgramı.Entity;

namespace KütüphaneTakipProgramı.Business
{
    public interface IKitap
    {
        public List<Kitap> KitapAra(string kitap_adi, string yazar_adi, string yayin_evi, short yil)
        {
            throw new NotImplementedException();
        }
        public List<Kitap> KitapAra(string kitap_adi, string yazar_adi, string yayin_evi)
        {
            throw new NotImplementedException();
        }
        public List<Kitap> KitapAra(string kitap_adi, string yazar_adi)
        {
            throw new NotImplementedException();
        }
        public List<Kitap> KitapAra(string kitap_adi)
        {
            throw new NotImplementedException();
        }
    }
}
