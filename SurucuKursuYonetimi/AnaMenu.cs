using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;

namespace SurucuKursuYonetimi
{
    public partial class AnaMenu : Form
    {
        private string connectionString;
        public AnaMenu()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["SurucuKursuDBConnectionString"].ConnectionString;
            formGetir(new AnaSayfa());
            button4.Select();
        }
        private void ComboLoadData()
        {
            try
            {

            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            formGetir(new Belgeler());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            GirisFormu form1 = new GirisFormu();
            form1.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            formGetir(new AnaSayfa());
        }
        private void formGetir(Form form)
        {
            pnlContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            pnlContent.Tag = form;
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            formGetir(new Egitmenler());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            formGetir(new Araclar());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            formGetir(new Dersler());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            formGetir(new Odemeler());
        }

        private void button7_Click(object sender, EventArgs e)
        {
            formGetir(new Kursiyerler());
        }

        private void button9_Click(object sender, EventArgs e)
        {
            formGetir(new Sonuclar());
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            formGetir(new Kayıitlar());
        }

        private void button11_Click(object sender, EventArgs e)
        {
            formGetir(new Siniflar());
        }

        private void button12_Click(object sender, EventArgs e)
        {
            formGetir(new KullaniciYonetimi());
        }
    }
}
