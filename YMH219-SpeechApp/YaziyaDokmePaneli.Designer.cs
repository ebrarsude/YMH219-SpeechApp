namespace YMH219_SpeechApp
{
    partial class YaziyaDokmePaneli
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
            this.pnlKontrol = new System.Windows.Forms.Panel();
            this.lblDil = new System.Windows.Forms.Label();
            this.cmbDil = new System.Windows.Forms.ComboBox();
            this.btnDinle = new System.Windows.Forms.Button();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.lblMikrofon = new System.Windows.Forms.Label();
            this.sesDuzeyiGostergesi = new YMH219_SpeechApp.SesDuzeyiGostergesi();
            this.lblTahmin = new System.Windows.Forms.Label();
            this.lblUyari = new System.Windows.Forms.Label();
            this.lblDilNotu = new System.Windows.Forms.Label();
            this.scIcerik = new System.Windows.Forms.SplitContainer();
            this.lblYaziBaslik = new System.Windows.Forms.Label();
            this.rtbYazi = new System.Windows.Forms.RichTextBox();
            this.lblKayitBaslik = new System.Windows.Forms.Label();
            this.lvKayitlar = new System.Windows.Forms.ListView();
            this.chSaat = new System.Windows.Forms.ColumnHeader();
            this.chIfade = new System.Windows.Forms.ColumnHeader();
            this.chGuven = new System.Windows.Forms.ColumnHeader();
            this.chkZamanDamgasi = new System.Windows.Forms.CheckBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnAktar = new System.Windows.Forms.Button();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.pnlKontrol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.scIcerik)).BeginInit();
            this.scIcerik.Panel1.SuspendLayout();
            this.scIcerik.Panel2.SuspendLayout();
            this.scIcerik.SuspendLayout();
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
            this.lblBaslik.Text = "Sesi Yazıya Dök";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(25, 52);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Mikrofona konuşun; tanınan cümleler metne eklenir ve zaman damgasıyla listelenir.";
            // 
            // pnlKontrol
            // 
            this.pnlKontrol.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlKontrol.BackColor = System.Drawing.Color.White;
            this.pnlKontrol.Controls.Add(this.lblTahmin);
            this.pnlKontrol.Controls.Add(this.sesDuzeyiGostergesi);
            this.pnlKontrol.Controls.Add(this.lblMikrofon);
            this.pnlKontrol.Controls.Add(this.btnDurdur);
            this.pnlKontrol.Controls.Add(this.btnDinle);
            this.pnlKontrol.Controls.Add(this.cmbDil);
            this.pnlKontrol.Controls.Add(this.lblDil);
            this.pnlKontrol.Location = new System.Drawing.Point(24, 84);
            this.pnlKontrol.Name = "pnlKontrol";
            this.pnlKontrol.Size = new System.Drawing.Size(732, 104);
            this.pnlKontrol.TabIndex = 2;
            // 
            // lblDil
            // 
            this.lblDil.AutoSize = true;
            this.lblDil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblDil.Location = new System.Drawing.Point(12, 9);
            this.lblDil.Name = "lblDil";
            this.lblDil.TabIndex = 0;
            this.lblDil.Text = "Tanıma dili";
            // 
            // cmbDil
            // 
            this.cmbDil.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cmbDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDil.FormattingEnabled = true;
            this.cmbDil.Location = new System.Drawing.Point(14, 34);
            this.cmbDil.Name = "cmbDil";
            this.cmbDil.Size = new System.Drawing.Size(300, 25);
            this.cmbDil.TabIndex = 1;
            this.cmbDil.SelectedIndexChanged += new System.EventHandler(this.cmbDil_SelectedIndexChanged);
            // 
            // btnDinle
            // 
            this.btnDinle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDinle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnDinle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDinle.FlatAppearance.BorderSize = 0;
            this.btnDinle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDinle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnDinle.ForeColor = System.Drawing.Color.White;
            this.btnDinle.Location = new System.Drawing.Point(332, 26);
            this.btnDinle.Name = "btnDinle";
            this.btnDinle.Size = new System.Drawing.Size(184, 38);
            this.btnDinle.TabIndex = 2;
            this.btnDinle.Text = "●  Dinlemeyi Başlat";
            this.btnDinle.UseVisualStyleBackColor = false;
            this.btnDinle.Click += new System.EventHandler(this.btnDinle_Click);
            // 
            // btnDurdur
            // 
            this.btnDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDurdur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.btnDurdur.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDurdur.FlatAppearance.BorderSize = 0;
            this.btnDurdur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurdur.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnDurdur.ForeColor = System.Drawing.Color.White;
            this.btnDurdur.Location = new System.Drawing.Point(524, 26);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(120, 38);
            this.btnDurdur.TabIndex = 3;
            this.btnDurdur.Text = "■  Durdur";
            this.btnDurdur.UseVisualStyleBackColor = false;
            this.btnDurdur.Click += new System.EventHandler(this.btnDurdur_Click);
            // 
            // lblMikrofon
            // 
            this.lblMikrofon.AutoSize = true;
            this.lblMikrofon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMikrofon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblMikrofon.Location = new System.Drawing.Point(12, 76);
            this.lblMikrofon.Name = "lblMikrofon";
            this.lblMikrofon.TabIndex = 4;
            this.lblMikrofon.Text = "Mikrofon";
            // 
            // sesDuzeyiGostergesi
            // 
            this.sesDuzeyiGostergesi.BackColor = System.Drawing.Color.White;
            this.sesDuzeyiGostergesi.Location = new System.Drawing.Point(84, 79);
            this.sesDuzeyiGostergesi.Name = "sesDuzeyiGostergesi";
            this.sesDuzeyiGostergesi.Size = new System.Drawing.Size(200, 14);
            this.sesDuzeyiGostergesi.TabIndex = 5;
            this.sesDuzeyiGostergesi.TabStop = false;
            // 
            // lblTahmin
            // 
            this.lblTahmin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblTahmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.lblTahmin.AutoEllipsis = true;
            this.lblTahmin.Location = new System.Drawing.Point(300, 75);
            this.lblTahmin.Name = "lblTahmin";
            this.lblTahmin.Size = new System.Drawing.Size(420, 22);
            this.lblTahmin.TabIndex = 6;
            this.lblTahmin.Text = "Algılanan: —";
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
            this.lblUyari.Size = new System.Drawing.Size(732, 104);
            this.lblUyari.TabIndex = 3;
            this.lblUyari.Text = "";
            this.lblUyari.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUyari.Visible = false;
            // 
            // lblDilNotu
            // 
            this.lblDilNotu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDilNotu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDilNotu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(76)))), ((int)(((byte)(65)))));
            this.lblDilNotu.Location = new System.Drawing.Point(24, 194);
            this.lblDilNotu.Name = "lblDilNotu";
            this.lblDilNotu.Size = new System.Drawing.Size(732, 34);
            this.lblDilNotu.TabIndex = 4;
            this.lblDilNotu.Text = "";
            // 
            // scIcerik
            // 
            this.scIcerik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.scIcerik.Location = new System.Drawing.Point(24, 232);
            this.scIcerik.SplitterWidth = 8;
            this.scIcerik.Name = "scIcerik";
            // 
            // scIcerik.Panel1
            // 
            this.scIcerik.Panel1.Controls.Add(this.rtbYazi);
            this.scIcerik.Panel1.Controls.Add(this.lblYaziBaslik);
            // 
            // scIcerik.Panel2
            // 
            this.scIcerik.Panel2.Controls.Add(this.lvKayitlar);
            this.scIcerik.Panel2.Controls.Add(this.lblKayitBaslik);
            this.scIcerik.Size = new System.Drawing.Size(732, 274);
            this.scIcerik.SplitterDistance = 404;
            this.scIcerik.TabIndex = 5;
            // 
            // lblYaziBaslik
            // 
            this.lblYaziBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblYaziBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYaziBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblYaziBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblYaziBaslik.Name = "lblYaziBaslik";
            this.lblYaziBaslik.Size = new System.Drawing.Size(404, 24);
            this.lblYaziBaslik.TabIndex = 0;
            this.lblYaziBaslik.Text = "Yazıya dökülen metin (düzenlenebilir)";
            // 
            // rtbYazi
            // 
            this.rtbYazi.BackColor = System.Drawing.Color.White;
            this.rtbYazi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbYazi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbYazi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rtbYazi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.rtbYazi.DetectUrls = false;
            this.rtbYazi.Location = new System.Drawing.Point(0, 24);
            this.rtbYazi.Name = "rtbYazi";
            this.rtbYazi.Size = new System.Drawing.Size(404, 250);
            this.rtbYazi.TabIndex = 1;
            this.rtbYazi.Text = "";
            this.rtbYazi.TextChanged += new System.EventHandler(this.rtbYazi_TextChanged);
            // 
            // lblKayitBaslik
            // 
            this.lblKayitBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKayitBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKayitBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblKayitBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblKayitBaslik.Name = "lblKayitBaslik";
            this.lblKayitBaslik.Size = new System.Drawing.Size(320, 24);
            this.lblKayitBaslik.TabIndex = 0;
            this.lblKayitBaslik.Text = "Tanıma kayıtları";
            // 
            // lvKayitlar
            // 
            this.lvKayitlar.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chSaat,
            this.chIfade,
            this.chGuven});
            this.lvKayitlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvKayitlar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lvKayitlar.FullRowSelect = true;
            this.lvKayitlar.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvKayitlar.Location = new System.Drawing.Point(0, 24);
            this.lvKayitlar.MultiSelect = false;
            this.lvKayitlar.Name = "lvKayitlar";
            this.lvKayitlar.Size = new System.Drawing.Size(320, 250);
            this.lvKayitlar.TabIndex = 1;
            this.lvKayitlar.UseCompatibleStateImageBehavior = false;
            this.lvKayitlar.View = System.Windows.Forms.View.Details;
            this.lvKayitlar.Resize += new System.EventHandler(this.lvKayitlar_Resize);
            // 
            // chSaat
            // 
            this.chSaat.Text = "Saat";
            this.chSaat.Width = 70;
            // 
            // chIfade
            // 
            this.chIfade.Text = "Tanınan ifade";
            this.chIfade.Width = 180;
            // 
            // chGuven
            // 
            this.chGuven.Text = "Güven";
            this.chGuven.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.chGuven.Width = 56;
            // 
            // chkZamanDamgasi
            // 
            this.chkZamanDamgasi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkZamanDamgasi.AutoSize = true;
            this.chkZamanDamgasi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.chkZamanDamgasi.Location = new System.Drawing.Point(26, 528);
            this.chkZamanDamgasi.Name = "chkZamanDamgasi";
            this.chkZamanDamgasi.TabIndex = 6;
            this.chkZamanDamgasi.Text = "Zaman damgalarıyla kaydet";
            this.chkZamanDamgasi.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKaydet.BackColor = System.Drawing.Color.White;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnKaydet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.btnKaydet.Location = new System.Drawing.Point(228, 518);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(130, 40);
            this.btnKaydet.TabIndex = 7;
            this.btnKaydet.Text = "Kaydet (.txt)…";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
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
            this.btnTemizle.Location = new System.Drawing.Point(366, 518);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(104, 40);
            this.btnTemizle.TabIndex = 8;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnAktar
            // 
            this.btnAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnAktar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAktar.FlatAppearance.BorderSize = 0;
            this.btnAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAktar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAktar.ForeColor = System.Drawing.Color.White;
            this.btnAktar.Location = new System.Drawing.Point(576, 518);
            this.btnAktar.Name = "btnAktar";
            this.btnAktar.Size = new System.Drawing.Size(180, 40);
            this.btnAktar.TabIndex = 9;
            this.btnAktar.Text = "Seslendirmeye Aktar  →";
            this.btnAktar.UseVisualStyleBackColor = false;
            this.btnAktar.Click += new System.EventHandler(this.btnAktar_Click);
            // 
            // lblIpucu
            // 
            this.lblIpucu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIpucu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblIpucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(110)))), ((int)(((byte)(99)))));
            this.lblIpucu.Location = new System.Drawing.Point(24, 568);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Size = new System.Drawing.Size(732, 20);
            this.lblIpucu.TabIndex = 10;
            this.lblIpucu.Text = "";
            // 
            // YaziyaDokmePaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.lblIpucu);
            this.Controls.Add(this.btnAktar);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.chkZamanDamgasi);
            this.Controls.Add(this.scIcerik);
            this.Controls.Add(this.lblDilNotu);
            this.Controls.Add(this.lblUyari);
            this.Controls.Add(this.pnlKontrol);
            this.Controls.Add(this.lblAltBaslik);
            this.Controls.Add(this.lblBaslik);
            this.Name = "YaziyaDokmePaneli";
            this.Size = new System.Drawing.Size(780, 600);
            this.pnlKontrol.ResumeLayout(false);
            this.pnlKontrol.PerformLayout();
            this.scIcerik.Panel1.ResumeLayout(false);
            this.scIcerik.Panel1.PerformLayout();
            this.scIcerik.Panel2.ResumeLayout(false);
            this.scIcerik.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.scIcerik)).EndInit();
            this.scIcerik.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlKontrol;
        private System.Windows.Forms.Label lblDil;
        private System.Windows.Forms.ComboBox cmbDil;
        private System.Windows.Forms.Button btnDinle;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Label lblMikrofon;
        private YMH219_SpeechApp.SesDuzeyiGostergesi sesDuzeyiGostergesi;
        private System.Windows.Forms.Label lblTahmin;
        private System.Windows.Forms.Label lblUyari;
        private System.Windows.Forms.Label lblDilNotu;
        private System.Windows.Forms.SplitContainer scIcerik;
        private System.Windows.Forms.Label lblYaziBaslik;
        private System.Windows.Forms.RichTextBox rtbYazi;
        private System.Windows.Forms.Label lblKayitBaslik;
        private System.Windows.Forms.ListView lvKayitlar;
        private System.Windows.Forms.ColumnHeader chSaat;
        private System.Windows.Forms.ColumnHeader chIfade;
        private System.Windows.Forms.ColumnHeader chGuven;
        private System.Windows.Forms.CheckBox chkZamanDamgasi;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnAktar;
        private System.Windows.Forms.Label lblIpucu;
    }
}
