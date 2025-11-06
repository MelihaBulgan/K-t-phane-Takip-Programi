using KütüphaneTakipProgramı.Business;
using KütüphaneTakipProgramı.Entity;

namespace KütüphaneTakipProgramı
{
    public partial class OgrenciGiris : Form
    {
        public OgrenciGiris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string email = txtemail.Text.Trim();
            string sifre = txtsifre.Text.Trim();

            OgrenciBusiness ogrenciBusiness = new OgrenciBusiness();
            Ogrenci ogrenci = new Ogrenci();
            ogrenci.Email = email;
            ogrenci.Password = sifre;

            bool girisdurumu = ogrenciBusiness.GirisYap(ogrenci);
            if (!girisdurumu) 
            {
                MessageBox.Show("Giriş Hatalı");
            }
            else 
            {
                MessageBox.Show("Giriş Başarılı");
                Anaekran anaekran = new Anaekran();
                anaekran.Show();
            }
        }
    }
}
