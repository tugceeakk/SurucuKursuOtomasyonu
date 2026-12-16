using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SurucuKursuYonetimi
{
    public partial class GirisFormu : Form
    {
        private String connectionString;
        public GirisFormu()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["SurucuKursuDBConnectionString"].ConnectionString;

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM Kullanicilar WHERE Kullanici_Adi = @kadi AND Sifre = @sifre";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text);
                        cmd.Parameters.AddWithValue("@sifre", txtSifre.Text);

                        int result = (int)cmd.ExecuteScalar();

                        if (result <= 0)
                        {
                            MessageBox.Show("1 saniye sonra yönlendirileceksiniz", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);


                            Thread.Sleep(1000);

                            AnaMenu anamenuFrm = new AnaMenu();
                            anamenuFrm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                        }
                    }
                }

            }
            catch (Exception ex)    
            { 
             MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void GirisFormu_Load(object sender, EventArgs e)
        {

        }

        private void txtKullaniciAdi_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
