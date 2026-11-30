namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            picGoruntu = new System.Windows.Forms.PictureBox();
            btnBaslat = new System.Windows.Forms.Button();
            btnDurdur = new System.Windows.Forms.Button();
            btnGoruntuSec = new System.Windows.Forms.Button();
            lblAd = new System.Windows.Forms.Label();
            txtAd = new System.Windows.Forms.TextBox();
            chkOnay = new System.Windows.Forms.CheckBox();
            btnOrnekEkle = new System.Windows.Forms.Button();
            lblKisiler = new System.Windows.Forms.Label();
            lstKisiler = new System.Windows.Forms.ListBox();
            btnKisiSil = new System.Windows.Forms.Button();
            lblEsik = new System.Windows.Forms.Label();
            numEsik = new System.Windows.Forms.NumericUpDown();
            btnKlasor = new System.Windows.Forms.Button();
            lblSonuc = new System.Windows.Forms.Label();
            lblDurum = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)numEsik).BeginInit();
            SuspendLayout();
            // picGoruntu
            picGoruntu.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            picGoruntu.Location = new System.Drawing.Point(12, 12);
            picGoruntu.Name = "picGoruntu";
            picGoruntu.BackColor = System.Drawing.Color.Black;
            picGoruntu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picGoruntu.TabStop = false;
            picGoruntu.Size = new System.Drawing.Size(640, 480);
            picGoruntu.TabIndex = 0;
            // btnBaslat
            btnBaslat.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnBaslat.Location = new System.Drawing.Point(664, 12);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Text = "Kamerayı Başlat";
            btnBaslat.Size = new System.Drawing.Size(224, 32);
            btnBaslat.TabIndex = 1;
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            // btnDurdur
            btnDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnDurdur.Location = new System.Drawing.Point(664, 48);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Text = "Kamerayı Durdur";
            btnDurdur.Size = new System.Drawing.Size(224, 32);
            btnDurdur.TabIndex = 2;
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            // btnGoruntuSec
            btnGoruntuSec.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnGoruntuSec.Location = new System.Drawing.Point(664, 84);
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Text = "Görüntü Seç";
            btnGoruntuSec.Size = new System.Drawing.Size(224, 32);
            btnGoruntuSec.TabIndex = 3;
            btnGoruntuSec.UseVisualStyleBackColor = true;
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            // lblAd
            lblAd.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblAd.AutoSize = false;
            lblAd.Location = new System.Drawing.Point(664, 128);
            lblAd.Name = "lblAd";
            lblAd.Text = "Kişi adı:";
            lblAd.Size = new System.Drawing.Size(224, 20);
            lblAd.TabIndex = 4;
            // txtAd
            txtAd.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            txtAd.Location = new System.Drawing.Point(664, 150);
            txtAd.Name = "txtAd";
            txtAd.Size = new System.Drawing.Size(224, 23);
            txtAd.TabIndex = 5;
            txtAd.TextChanged += txtAd_TextChanged;
            // chkOnay
            chkOnay.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            chkOnay.Location = new System.Drawing.Point(664, 178);
            chkOnay.Name = "chkOnay";
            chkOnay.Text = "Kişi gönüllü ve örneklerinin bu bilgisayarda saklanmasına izin verdi";
            chkOnay.Size = new System.Drawing.Size(224, 58);
            chkOnay.TabIndex = 6;
            // btnOrnekEkle
            btnOrnekEkle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnOrnekEkle.Location = new System.Drawing.Point(664, 240);
            btnOrnekEkle.Name = "btnOrnekEkle";
            btnOrnekEkle.Text = "Örnek Ekle";
            btnOrnekEkle.Size = new System.Drawing.Size(224, 32);
            btnOrnekEkle.TabIndex = 7;
            btnOrnekEkle.UseVisualStyleBackColor = true;
            btnOrnekEkle.Click += btnOrnekEkle_Click;
            // lblKisiler
            lblKisiler.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblKisiler.AutoSize = false;
            lblKisiler.Location = new System.Drawing.Point(664, 280);
            lblKisiler.Name = "lblKisiler";
            lblKisiler.Text = "Kayıtlı kişiler:";
            lblKisiler.Size = new System.Drawing.Size(224, 20);
            lblKisiler.TabIndex = 8;
            // lstKisiler
            lstKisiler.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lstKisiler.Location = new System.Drawing.Point(664, 302);
            lstKisiler.Name = "lstKisiler";
            lstKisiler.IntegralHeight = false;
            lstKisiler.Size = new System.Drawing.Size(224, 88);
            lstKisiler.TabIndex = 9;
            lstKisiler.SelectedIndexChanged += lstKisiler_SelectedIndexChanged;
            // btnKisiSil
            btnKisiSil.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnKisiSil.Location = new System.Drawing.Point(664, 394);
            btnKisiSil.Name = "btnKisiSil";
            btnKisiSil.Text = "Seçili Kişiyi Sil";
            btnKisiSil.Size = new System.Drawing.Size(224, 32);
            btnKisiSil.TabIndex = 10;
            btnKisiSil.UseVisualStyleBackColor = true;
            btnKisiSil.Click += btnKisiSil_Click;
            // lblEsik
            lblEsik.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblEsik.AutoSize = false;
            lblEsik.Location = new System.Drawing.Point(664, 436);
            lblEsik.Name = "lblEsik";
            lblEsik.Text = "Tanıma eşiği:";
            lblEsik.Size = new System.Drawing.Size(148, 20);
            lblEsik.TabIndex = 11;
            // numEsik
            numEsik.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            numEsik.Location = new System.Drawing.Point(818, 434);
            numEsik.Name = "numEsik";
            numEsik.Maximum = new decimal(new int[] { 150, 0, 0, 0 });
            numEsik.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            numEsik.Value = new decimal(new int[] { 70, 0, 0, 0 });
            numEsik.Size = new System.Drawing.Size(70, 23);
            numEsik.TabIndex = 12;
            numEsik.ValueChanged += numEsik_ValueChanged;
            // btnKlasor
            btnKlasor.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            btnKlasor.Location = new System.Drawing.Point(664, 462);
            btnKlasor.Name = "btnKlasor";
            btnKlasor.Text = "Örnek Klasörünü Aç";
            btnKlasor.Size = new System.Drawing.Size(224, 30);
            btnKlasor.TabIndex = 13;
            btnKlasor.UseVisualStyleBackColor = true;
            btnKlasor.Click += btnKlasor_Click;
            // lblSonuc
            lblSonuc.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblSonuc.AutoSize = false;
            lblSonuc.Location = new System.Drawing.Point(12, 500);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new System.Drawing.Size(876, 42);
            lblSonuc.TabIndex = 14;
            // lblDurum
            lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            lblDurum.AutoSize = false;
            lblDurum.Location = new System.Drawing.Point(12, 548);
            lblDurum.Name = "lblDurum";
            lblDurum.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblDurum.Size = new System.Drawing.Size(876, 26);
            lblDurum.TabIndex = 15;
            // Form1
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 584);
            Controls.Add(picGoruntu);
            Controls.Add(btnBaslat);
            Controls.Add(btnDurdur);
            Controls.Add(btnGoruntuSec);
            Controls.Add(lblAd);
            Controls.Add(txtAd);
            Controls.Add(chkOnay);
            Controls.Add(btnOrnekEkle);
            Controls.Add(lblKisiler);
            Controls.Add(lstKisiler);
            Controls.Add(btnKisiSil);
            Controls.Add(lblEsik);
            Controls.Add(numEsik);
            Controls.Add(btnKlasor);
            Controls.Add(lblSonuc);
            Controls.Add(lblDurum);
            MinimumSize = new System.Drawing.Size(916, 623);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Yüz Tanıma";
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)numEsik).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picGoruntu;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Button btnGoruntuSec;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.CheckBox chkOnay;
        private System.Windows.Forms.Button btnOrnekEkle;
        private System.Windows.Forms.Label lblKisiler;
        private System.Windows.Forms.ListBox lstKisiler;
        private System.Windows.Forms.Button btnKisiSil;
        private System.Windows.Forms.Label lblEsik;
        private System.Windows.Forms.NumericUpDown numEsik;
        private System.Windows.Forms.Button btnKlasor;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.Label lblDurum;
    }
}
