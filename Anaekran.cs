using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KütüphaneTakipProgramı.Business;
using KütüphaneTakipProgramı.Entity;

namespace KütüphaneTakipProgramı.Business
{
    public partial class Anaekran : Form
    {
        public Anaekran()
        {
            InitializeComponent();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            KitapBusiness kitapBusiness = new KitapBusiness();
            List<Kitap> aramasonucu = new List<Kitap>();
            if(txtKitapadi.Text != "" && txtYayınevi.Text !="" && txtYazaradi.Text !="" && txtYil.Text != "")
            {
                aramasonucu = kitapBusiness.KitapAra(txtKitapadi.Text, txtYayınevi.Text, txtYazaradi.Text, short.Parse(txtYil.Text));
            }
            else if(txtKitapadi.Text != "" && txtYayınevi.Text == "" && txtYazaradi.Text == "" && txtYil.Text != "")
            {
                aramasonucu = kitapBusiness.KitapAra(txtKitapadi.Text, txtYayınevi.Text, txtYazaradi.Text, short.Parse(txtYil.Text));
            }
            else
            {
                aramasonucu = kitapBusiness.KitapAra(txtKitapadi.Text, txtYayınevi.Text, txtYazaradi.Text, short.Parse(txtYil.Text));
            }

            dgListe.DataSource= aramasonucu;
        }
    }
}
