namespace SurucuKursuYonetimi
{
    partial class Dersler
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_tarih = new System.Windows.Forms.TextBox();
            this.txt_bassaat = new System.Windows.Forms.TextBox();
            this.combo_kayit = new System.Windows.Forms.ComboBox();
            this.combo_egitmen = new System.Windows.Forms.ComboBox();
            this.combo_arac = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_bitsaaat = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(-2, 299);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(805, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(223, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kayıt Seç";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(223, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Eğitmen Seç";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(223, 90);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Araç Seç";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(223, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Tarih";
            // 
            // txt_tarih
            // 
            this.txt_tarih.Location = new System.Drawing.Point(339, 124);
            this.txt_tarih.Name = "txt_tarih";
            this.txt_tarih.Size = new System.Drawing.Size(100, 22);
            this.txt_tarih.TabIndex = 7;
            this.txt_tarih.TextChanged += new System.EventHandler(this.txt_tarih_TextChanged);
            // 
            // txt_bassaat
            // 
            this.txt_bassaat.Location = new System.Drawing.Point(339, 168);
            this.txt_bassaat.Name = "txt_bassaat";
            this.txt_bassaat.Size = new System.Drawing.Size(100, 22);
            this.txt_bassaat.TabIndex = 8;
            // 
            // combo_kayit
            // 
            this.combo_kayit.FormattingEnabled = true;
            this.combo_kayit.Location = new System.Drawing.Point(339, 12);
            this.combo_kayit.Name = "combo_kayit";
            this.combo_kayit.Size = new System.Drawing.Size(121, 24);
            this.combo_kayit.TabIndex = 9;
            this.combo_kayit.SelectedIndexChanged += new System.EventHandler(this.combo_kayit_SelectedIndexChanged);
            // 
            // combo_egitmen
            // 
            this.combo_egitmen.FormattingEnabled = true;
            this.combo_egitmen.Location = new System.Drawing.Point(339, 42);
            this.combo_egitmen.Name = "combo_egitmen";
            this.combo_egitmen.Size = new System.Drawing.Size(121, 24);
            this.combo_egitmen.TabIndex = 10;
            this.combo_egitmen.SelectedIndexChanged += new System.EventHandler(this.combo_egitmen_SelectedIndexChanged);
            // 
            // combo_arac
            // 
            this.combo_arac.FormattingEnabled = true;
            this.combo_arac.Location = new System.Drawing.Point(339, 87);
            this.combo_arac.Name = "combo_arac";
            this.combo_arac.Size = new System.Drawing.Size(121, 24);
            this.combo_arac.TabIndex = 11;
            this.combo_arac.SelectedIndexChanged += new System.EventHandler(this.combo_arac_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(222, 173);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 16);
            this.label5.TabIndex = 12;
            this.label5.Text = "Başlangıç Saati";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(222, 209);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 16);
            this.label6.TabIndex = 13;
            this.label6.Text = "Bitiş Saati";
            // 
            // txt_bitsaaat
            // 
            this.txt_bitsaaat.Location = new System.Drawing.Point(339, 209);
            this.txt_bitsaaat.Name = "txt_bitsaaat";
            this.txt_bitsaaat.Size = new System.Drawing.Size(100, 22);
            this.txt_bitsaaat.TabIndex = 15;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(285, 253);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 17;
            this.button1.Text = "Ekle";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Dersler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txt_bitsaaat);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.combo_arac);
            this.Controls.Add(this.combo_egitmen);
            this.Controls.Add(this.combo_kayit);
            this.Controls.Add(this.txt_bassaat);
            this.Controls.Add(this.txt_tarih);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Dersler";
            this.Text = "Dersler";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_tarih;
        private System.Windows.Forms.TextBox txt_bassaat;
        private System.Windows.Forms.ComboBox combo_kayit;
        private System.Windows.Forms.ComboBox combo_egitmen;
        private System.Windows.Forms.ComboBox combo_arac;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_bitsaaat;
        private System.Windows.Forms.Button button1;
    }
}