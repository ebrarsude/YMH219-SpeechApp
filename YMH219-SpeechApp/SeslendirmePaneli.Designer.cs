namespace YMH219_SpeechApp
{
    partial class SeslendirmePaneli
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.pnlAyarlar = new System.Windows.Forms.Panel();
            this.lblSes = new System.Windows.Forms.Label();
            this.cmbSes = new System.Windows.Forms.ComboBox();
            this.lblHiz = new System.Windows.Forms.Label();
            this.tbHiz = new System.Windows.Forms.TrackBar();
            this.lblSesDuzeyi = new System.Windows.Forms.Label();
            this.tbSesDuzeyi = new System.Windows.Forms.TrackBar();
            this.lblUyari = new System.Windows.Forms.Label();
            this.pnlMetin = new System.Windows.Forms.Panel();
            this.rtbMetin = new System.Windows.Forms.RichTextBox();
            this.pbIlerleme = new System.Windows.Forms.ProgressBar();
            this.lblIlerleme = new System.Windows.Forms.Label();
            this.btnOku = new System.Windows.Forms.Button();
            this.btnDuraklat = new System.Windows.Forms.Button();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnAc = new System.Windows.Forms.Button();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.pnlAyarlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbHiz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbSesDuzeyi)).BeginInit();
            this.pnlMetin.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblBaslik.Location = new System.Drawing.Point(22, 16);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Metni Seslendir";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(25, 52);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Yazdığınız ya da dosyadan açtığınız metni seçtiğiniz sesle okutun. Okunan kelime metinde işaretlenir.";
            // 
            // pnlAyarlar
            // 
            this.pnlAyarlar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAyarlar.BackColor = System.Drawing.Color.White;
            this.pnlAyarlar.Controls.Add(this.tbSesDuzeyi);
            this.pnlAyarlar.Controls.Add(this.lblSesDuzeyi);
            this.pnlAyarlar.Controls.Add(this.tbHiz);
            this.pnlAyarlar.Controls.Add(this.lblHiz);
            this.pnlAyarlar.Controls.Add(this.cmbSes);
            this.pnlAyarlar.Controls.Add(this.lblSes);
            this.pnlAyarlar.Location = new System.Drawing.Point(24, 84);
            this.pnlAyarlar.Name = "pnlAyarlar";
            this.pnlAyarlar.Size = new System.Drawing.Size(732, 78);
            this.pnlAyarlar.TabIndex = 2;
            // 
            // lblSes
            // 
            this.lblSes.AutoSize = true;
            this.lblSes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblSes.Location = new System.Drawing.Point(12, 9);
            this.lblSes.Name = "lblSes";
            this.lblSes.TabIndex = 0;
            this.lblSes.Text = "Ses";
            // 
            // cmbSes
            // 
            this.cmbSes.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cmbSes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSes.FormattingEnabled = true;
            this.cmbSes.Location = new System.Drawing.Point(14, 34);
            this.cmbSes.Name = "cmbSes";
            this.cmbSes.Size = new System.Drawing.Size(330, 25);
            this.cmbSes.TabIndex = 1;
            this.cmbSes.SelectedIndexChanged += new System.EventHandler(this.cmbSes_SelectedIndexChanged);
            // 
            // lblHiz
            // 
            this.lblHiz.AutoSize = true;
            this.lblHiz.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHiz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblHiz.Location = new System.Drawing.Point(368, 9);
            this.lblHiz.Name = "lblHiz";
            this.lblHiz.TabIndex = 2;
            this.lblHiz.Text = "Hız: normal";
            // 
            // tbHiz
            // 
            this.tbHiz.LargeChange = 2;
            this.tbHiz.Location = new System.Drawing.Point(362, 30);
            this.tbHiz.Maximum = 10;
            this.tbHiz.Minimum = -10;
            this.tbHiz.Name = "tbHiz";
            this.tbHiz.Size = new System.Drawing.Size(170, 45);
            this.tbHiz.TabIndex = 3;
            this.tbHiz.TickFrequency = 2;
            this.tbHiz.ValueChanged += new System.EventHandler(this.tbHiz_ValueChanged);
            // 
            // lblSesDuzeyi
            // 
            this.lblSesDuzeyi.AutoSize = true;
            this.lblSesDuzeyi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSesDuzeyi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblSesDuzeyi.Location = new System.Drawing.Point(552, 9);
            this.lblSesDuzeyi.Name = "lblSesDuzeyi";
            this.lblSesDuzeyi.TabIndex = 4;
            this.lblSesDuzeyi.Text = "Ses düzeyi: %100";
            // 
            // tbSesDuzeyi
            // 
            this.tbSesDuzeyi.LargeChange = 10;
            this.tbSesDuzeyi.Location = new System.Drawing.Point(546, 30);
            this.tbSesDuzeyi.Maximum = 100;
            this.tbSesDuzeyi.Name = "tbSesDuzeyi";
            this.tbSesDuzeyi.Size = new System.Drawing.Size(170, 45);
            this.tbSesDuzeyi.SmallChange = 5;
            this.tbSesDuzeyi.TabIndex = 5;
            this.tbSesDuzeyi.TickFrequency = 10;
            this.tbSesDuzeyi.Value = 100;
            this.tbSesDuzeyi.ValueChanged += new System.EventHandler(this.tbSesDuzeyi_ValueChanged);
            // 
            // lblUyari
            // 
            this.lblUyari.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUyari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.lblUyari.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUyari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblUyari.Location = new System.Drawing.Point(24, 84);
            this.lblUyari.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblUyari.Name = "lblUyari";
            this.lblUyari.Size = new System.Drawing.Size(732, 78);
            this.lblUyari.TabIndex = 3;
            this.lblUyari.Text = "";
            this.lblUyari.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUyari.Visible = false;
            // 
            // pnlMetin
            // 
            this.pnlMetin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMetin.BackColor = System.Drawing.Color.White;
            this.pnlMetin.Controls.Add(this.rtbMetin);
            this.pnlMetin.Location = new System.Drawing.Point(24, 174);
            this.pnlMetin.Padding = new System.Windows.Forms.Padding(14, 12, 6, 8);
            this.pnlMetin.Name = "pnlMetin";
            this.pnlMetin.Size = new System.Drawing.Size(732, 304);
            this.pnlMetin.TabIndex = 4;
            // 
            // rtbMetin
            // 
            this.rtbMetin.BackColor = System.Drawing.Color.White;
            this.rtbMetin.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbMetin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbMetin.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.rtbMetin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.rtbMetin.DetectUrls = false;
            this.rtbMetin.HideSelection = false;
            this.rtbMetin.Location = new System.Drawing.Point(14, 12);
            this.rtbMetin.Name = "rtbMetin";
            this.rtbMetin.Size = new System.Drawing.Size(712, 284);
            this.rtbMetin.TabIndex = 0;
            this.rtbMetin.Text = "Merhaba! Bu uygulama yazdığınız metni sesli okur ve mikrofona söylediklerinizi yazıya döker. Okuma sırasında o anda okunan kelime sarı renkle işaretlenir. Hızı ve ses düzeyini yukarıdaki çubuklarla ayarlayabilirsiniz.";
            this.rtbMetin.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rtbMetin_KeyDown);
            this.rtbMetin.TextChanged += new System.EventHandler(this.rtbMetin_TextChanged);
            // 
            // pbIlerleme
            // 
            this.pbIlerleme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pbIlerleme.Location = new System.Drawing.Point(24, 494);
            this.pbIlerleme.Name = "pbIlerleme";
            this.pbIlerleme.Size = new System.Drawing.Size(580, 8);
            this.pbIlerleme.TabIndex = 5;
            // 
            // lblIlerleme
            // 
            this.lblIlerleme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIlerleme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.lblIlerleme.Location = new System.Drawing.Point(612, 488);
            this.lblIlerleme.Name = "lblIlerleme";
            this.lblIlerleme.Size = new System.Drawing.Size(144, 20);
            this.lblIlerleme.TabIndex = 6;
            this.lblIlerleme.Text = "Okunmadı";
            this.lblIlerleme.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnOku
            // 
            this.btnOku.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOku.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnOku.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOku.FlatAppearance.BorderSize = 0;
            this.btnOku.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOku.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnOku.ForeColor = System.Drawing.Color.White;
            this.btnOku.Location = new System.Drawing.Point(24, 518);
            this.btnOku.Name = "btnOku";
            this.btnOku.Size = new System.Drawing.Size(120, 40);
            this.btnOku.TabIndex = 7;
            this.btnOku.Text = "▶  Oku";
            this.btnOku.UseVisualStyleBackColor = false;
            this.btnOku.Click += new System.EventHandler(this.btnOku_Click);
            // 
            // btnDuraklat
            // 
            this.btnDuraklat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDuraklat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(168)))), ((int)(((byte)(37)))));
            this.btnDuraklat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDuraklat.FlatAppearance.BorderSize = 0;
            this.btnDuraklat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuraklat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnDuraklat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.btnDuraklat.Location = new System.Drawing.Point(152, 518);
            this.btnDuraklat.Name = "btnDuraklat";
            this.btnDuraklat.Size = new System.Drawing.Size(140, 40);
            this.btnDuraklat.TabIndex = 8;
            this.btnDuraklat.Text = "❚❚  Duraklat";
            this.btnDuraklat.UseVisualStyleBackColor = false;
            this.btnDuraklat.Click += new System.EventHandler(this.btnDuraklat_Click);
            // 
            // btnDurdur
            // 
            this.btnDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDurdur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnDurdur.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDurdur.FlatAppearance.BorderSize = 0;
            this.btnDurdur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurdur.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnDurdur.ForeColor = System.Drawing.Color.White;
            this.btnDurdur.Location = new System.Drawing.Point(300, 518);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(120, 40);
            this.btnDurdur.TabIndex = 9;
            this.btnDurdur.Text = "■  Durdur";
            this.btnDurdur.UseVisualStyleBackColor = false;
            this.btnDurdur.Click += new System.EventHandler(this.btnDurdur_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTemizle.BackColor = System.Drawing.Color.White;
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnTemizle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.btnTemizle.Location = new System.Drawing.Point(428, 518);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(104, 40);
            this.btnTemizle.TabIndex = 10;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnAc
            // 
            this.btnAc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAc.BackColor = System.Drawing.Color.White;
            this.btnAc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnAc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAc.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnAc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.btnAc.Location = new System.Drawing.Point(636, 518);
            this.btnAc.Name = "btnAc";
            this.btnAc.Size = new System.Drawing.Size(120, 40);
            this.btnAc.TabIndex = 11;
            this.btnAc.Text = "Dosyadan Aç…";
            this.btnAc.UseVisualStyleBackColor = false;
            this.btnAc.Click += new System.EventHandler(this.btnAc_Click);
            // 
            // lblIpucu
            // 
            this.lblIpucu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIpucu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblIpucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(110)))), ((int)(((byte)(99)))));
            this.lblIpucu.Location = new System.Drawing.Point(24, 568);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Size = new System.Drawing.Size(732, 20);
            this.lblIpucu.TabIndex = 12;
            this.lblIpucu.Text = "Kısayollar: Ctrl+Enter okumaya başlar, Esc okumayı durdurur.";
            // 
            // SeslendirmePaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.lblIpucu);
            this.Controls.Add(this.btnAc);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnDurdur);
            this.Controls.Add(this.btnDuraklat);
            this.Controls.Add(this.btnOku);
            this.Controls.Add(this.lblIlerleme);
            this.Controls.Add(this.pbIlerleme);
            this.Controls.Add(this.pnlMetin);
            this.Controls.Add(this.lblUyari);
            this.Controls.Add(this.pnlAyarlar);
            this.Controls.Add(this.lblAltBaslik);
            this.Controls.Add(this.lblBaslik);
            this.Name = "SeslendirmePaneli";
            this.Size = new System.Drawing.Size(780, 600);
            ((System.ComponentModel.ISupportInitialize)(this.tbSesDuzeyi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbHiz)).EndInit();
            this.pnlAyarlar.ResumeLayout(false);
            this.pnlAyarlar.PerformLayout();
            this.pnlMetin.ResumeLayout(false);
            this.pnlMetin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlAyarlar;
        private System.Windows.Forms.Label lblSes;
        private System.Windows.Forms.ComboBox cmbSes;
        private System.Windows.Forms.Label lblHiz;
        private System.Windows.Forms.TrackBar tbHiz;
        private System.Windows.Forms.Label lblSesDuzeyi;
        private System.Windows.Forms.TrackBar tbSesDuzeyi;
        private System.Windows.Forms.Label lblUyari;
        private System.Windows.Forms.Panel pnlMetin;
        private System.Windows.Forms.RichTextBox rtbMetin;
        private System.Windows.Forms.ProgressBar pbIlerleme;
        private System.Windows.Forms.Label lblIlerleme;
        private System.Windows.Forms.Button btnOku;
        private System.Windows.Forms.Button btnDuraklat;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnAc;
        private System.Windows.Forms.Label lblIpucu;
    }
}
