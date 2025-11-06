using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KütüphaneTakipProgramı.Entity;

namespace KütüphaneTakipProgramı.Business
{
    public class KitapBusiness:IKitap
    {
        public List<Kitap> KitapAra(string kitap_adi, string yazar_adi, string yayin_evi, short yil)
        {
            if (kitap_adi != "")
            {
                return new List<Kitap>();
            }
            else if(yazar_adi != "")
            {
                return new List<Kitap>();
            }
            else if (yayin_evi != "")
            {
                return new List<Kitap>();
            }
            else if (yil != 0)
            {
                return new List<Kitap>();
            }
            List<Kitap> liste= new List<Kitap>();

            for(int i = 0; i < 3; i++)
            {
                Kitap kitap = new Kitap();
                kitap.Ad = "kitap" + i;
                kitap.Turu = "şiir";
                liste.Add(kitap);
            }
            throw new NotImplementedException();

        }
    }
}
