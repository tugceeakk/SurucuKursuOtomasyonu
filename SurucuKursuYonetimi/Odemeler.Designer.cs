namespace SurucuKursuYonetimi
{
    partial class Odemeler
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
            this.button1 = new System.Windows.Forms.Button();
            this.combo_kayıt = new System.Windows.Forms.ComboBox();
            this.txt_tutar = new System.Windows.Forms.TextBox();
            this.txt_odemetarih = new System.Windows.Forms.TextBox();
            this.combo_odemetur = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(-2, 300);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(790, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(188, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kayıt Seç";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(191, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tutar";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(191, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Ödeme Tarihi";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(194, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Ödeme Türü";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(283, 215);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Ekle";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // combo_kayıt
            // 
            this.combo_kayıt.FormattingEnabled = true;
            this.combo_kayıt.Location = new System.Drawing.Point(395, 37);
            this.combo_kayıt.Name = "combo_kayıt";
            this.combo_kayıt.Size = new System.Drawing.Size(121, 24);
            this.combo_kayıt.TabIndex = 6;
            // 
            // txt_tutar
            // 
            this.txt_tutar.Location = new System.Drawing.Point(395, 85);
            this.txt_tutar.Name = "txt_tutar";
            this.txt_tutar.Size = new System.Drawing.Size(100, 22);
            this.txt_tutar.TabIndex = 7;
            // 
            // txt_odemetarih
            // 
            this.txt_odemetarih.Location = new System.Drawing.Point(395, 125);
            this.txt_odemetarih.Name = "txt_odemetarih";
            this.txt_odemetarih.Size = new System.Drawing.Size(100, 22);
            this.txt_odemetarih.TabIndex = 8;
            // 
            // combo_odemetur
            // 
            this.combo_odemetur.FormattingEnabled = true;
            this.combo_odemetur.Location = new System.Drawing.Point(395, 169);
            this.combo_odemetur.Name = "combo_odemetur";
            this.combo_odemetur.Size = new System.Drawing.Size(121, 24);
            this.combo_odemetur.TabIndex = 9;
            // 
            // Odemeler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.combo_odemetur);
            this.Controls.Add(this.txt_odemetarih);
            this.Controls.Add(this.txt_tutar);
            this.Controls.Add(this.combo_kayıt);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Odemeler";
            this.Text = "Odemeler";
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
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox combo_kayıt;
        private System.Windows.Forms.TextBox txt_tutar;
        private System.Windows.Forms.TextBox txt_odemetarih;
        private System.Windows.Forms.ComboBox combo_odemetur;
    }
}