namespace SurucuKursuYonetimi
{
    partial class Araclar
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
            this.txt_plaka = new System.Windows.Forms.TextBox();
            this.txt_marka = new System.Windows.Forms.TextBox();
            this.txt_muayene = new System.Windows.Forms.TextBox();
            this.combo_vites = new System.Windows.Forms.ComboBox();
            this.combo_sinif = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_plaka
            // 
            this.txt_plaka.Location = new System.Drawing.Point(316, 20);
            this.txt_plaka.Name = "txt_plaka";
            this.txt_plaka.Size = new System.Drawing.Size(100, 22);
            this.txt_plaka.TabIndex = 0;
            this.txt_plaka.TextChanged += new System.EventHandler(this.txt_plaka_TextChanged);
            // 
            // txt_marka
            // 
            this.txt_marka.Location = new System.Drawing.Point(316, 66);
            this.txt_marka.Name = "txt_marka";
            this.txt_marka.Size = new System.Drawing.Size(100, 22);
            this.txt_marka.TabIndex = 1;
            this.txt_marka.TextChanged += new System.EventHandler(this.txt_marka_TextChanged);
            // 
            // txt_muayene
            // 
            this.txt_muayene.Location = new System.Drawing.Point(316, 211);
            this.txt_muayene.Name = "txt_muayene";
            this.txt_muayene.Size = new System.Drawing.Size(100, 22);
            this.txt_muayene.TabIndex = 2;
            this.txt_muayene.TextChanged += new System.EventHandler(this.txt_muayene_TextChanged);
            // 
            // combo_vites
            // 
            this.combo_vites.FormattingEnabled = true;
            this.combo_vites.Items.AddRange(new object[] {
            "Otomatik",
            "Yarı otomatik",
            "Manuel"});
            this.combo_vites.Location = new System.Drawing.Point(316, 110);
            this.combo_vites.Name = "combo_vites";
            this.combo_vites.Size = new System.Drawing.Size(121, 24);
            this.combo_vites.TabIndex = 3;
            this.combo_vites.SelectedIndexChanged += new System.EventHandler(this.combo_vites_SelectedIndexChanged);
            // 
            // combo_sinif
            // 
            this.combo_sinif.FormattingEnabled = true;
            this.combo_sinif.Location = new System.Drawing.Point(316, 159);
            this.combo_sinif.Name = "combo_sinif";
            this.combo_sinif.Size = new System.Drawing.Size(121, 24);
            this.combo_sinif.TabIndex = 4;
            this.combo_sinif.SelectedIndexChanged += new System.EventHandler(this.combo_sinif_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(160, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Plaka";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(163, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Marka Model";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(163, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Vites Tipi";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(163, 167);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Sınıf Seç";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(163, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "Muayene Bitiş Tarihi";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(244, 259);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "Ekle";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(-7, 288);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(808, 163);
            this.dataGridView1.TabIndex = 11;
            // 
            // Araclar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.combo_sinif);
            this.Controls.Add(this.combo_vites);
            this.Controls.Add(this.txt_muayene);
            this.Controls.Add(this.txt_marka);
            this.Controls.Add(this.txt_plaka);
            this.Name = "Araclar";
            this.Text = "Araclar";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_plaka;
        private System.Windows.Forms.TextBox txt_marka;
        private System.Windows.Forms.TextBox txt_muayene;
        private System.Windows.Forms.ComboBox combo_vites;
        private System.Windows.Forms.ComboBox combo_sinif;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}