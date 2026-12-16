using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SurucuKursuYonetimi
{
    public partial class KullaniciYonetimi : Form
    {
        String connectionstring;
        public KullaniciYonetimi()
        {
            InitializeComponent();
            connectionstring = System.Configuration.ConfigurationManager.ConnectionStrings["SurucuKursuDBConnectionString"].ConnectionString;
        }

        private void KullaniciYonetimi_Load(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string c_adsoyad = txt_adsoyad.Text.ToString();
            string c_telefon = masked_tel.Text.ToString(); 
            c_telefon = c_telefon.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
            c_telefon = 0 + c_telefon;
            string c_sifre = txt_sifre.Text.ToString();
            string c_kullaniciadi = txt_kullad.Text.ToString();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_Kullanicilar_insert_into", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Ad_Soyad", c_adsoyad);
                        cmd.Parameters.AddWithValue("@Telefon", c_telefon);
                        cmd.Parameters.AddWithValue("@Sifre", c_sifre);
                        cmd.Parameters.AddWithValue("@Kullanici_Adi", c_kullaniciadi);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kullanıcı başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex);
            }


        }
}
}
