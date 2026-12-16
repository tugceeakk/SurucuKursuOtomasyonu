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
    public partial class Egitmenler : Form
    {
        String connectionstring;
        public Egitmenler()
        {
            InitializeComponent();
             connectionstring = System.Configuration.ConfigurationManager.ConnectionStrings["SurucuKursuDBConnectionString"].ConnectionString;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string c_uzmanlikAlani = txt_uzmanlik.Text.ToString();
            string c_ustaogrbelno = txt_ustabelno.Text.ToString();
            string c_adsoyad = txt_adsoyad.Text.ToString();
            string c_tel= masked_tel.Text.ToString();
            c_tel = c_tel.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
            c_tel = 0 + c_tel;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    using(SqlCommand cmd = new SqlCommand("sp_Egitmenler_insert_into", connection))
                    {
                        cmd.CommandType=CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Uzmanlik_alani", c_uzmanlikAlani);
                        cmd.Parameters.AddWithValue("@Usta_ögretici_belge_no", c_ustaogrbelno);
                        cmd.Parameters.AddWithValue("@Ad_soyad", c_adsoyad);
                        cmd.Parameters.AddWithValue("@Telefon_no", c_tel);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Eğitmen başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
