namespace YMH219_SpeechApp
{
    partial class AnaForm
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlYanMenu = new System.Windows.Forms.Panel();
            this.lblUygulamaAdi = new System.Windows.Forms.Label();
            this.lblUygulamaAlt = new System.Windows.Forms.Label();
            this.btnMenuSeslendir = new System.Windows.Forms.Button();
            this.btnMenuYaziya = new System.Windows.Forms.Button();
            this.pnlSecimCubugu = new System.Windows.Forms.Panel();
            this.lblKisayol = new System.Windows.Forms.Label();
            this.lblEtkinIslem = new System.Windows.Forms.Label();
            this.durumRozeti = new YMH219_SpeechApp.DurumRozeti();
            this.lblDurumAciklama = new System.Windows.Forms.Label();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.seslendirmePaneli = new YMH219_SpeechApp.SeslendirmePaneli();
            this.yaziyaDokmePaneli = new YMH219_SpeechApp.YaziyaDokmePaneli();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblDurumCubugu = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlYanMenu.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlYanMenu
            // 
            this.pnlYanMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(42)))), ((int)(((byte)(56)))));
            this.pnlYanMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlYanMenu.Controls.Add(this.lblDurumAciklama);
            this.pnlYanMenu.Controls.Add(this.durumRozeti);
            this.pnlYanMenu.Controls.Add(this.lblEtkinIslem);
            this.pnlYanMenu.Controls.Add(this.lblKisayol);
            this.pnlYanMenu.Controls.Add(this.pnlSecimCubugu);
            this.pnlYanMenu.Controls.Add(this.btnMenuYaziya);
            this.pnlYanMenu.Controls.Add(this.btnMenuSeslendir);
            this.pnlYanMenu.Controls.Add(this.lblUygulamaAlt);
            this.pnlYanMenu.Controls.Add(this.lblUygulamaAdi);
            this.pnlYanMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlYanMenu.Name = "pnlYanMenu";
            this.pnlYanMenu.Size = new System.Drawing.Size(220, 600);
            this.pnlYanMenu.TabIndex = 1;
            // 
            // lblUygulamaAdi
            // 
            this.lblUygulamaAdi.AutoSize = true;
            this.lblUygulamaAdi.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblUygulamaAdi.ForeColor = System.Drawing.Color.White;
            this.lblUygulamaAdi.Location = new System.Drawing.Point(18, 22);
            this.lblUygulamaAdi.Name = "lblUygulamaAdi";
            this.lblUygulamaAdi.TabIndex = 0;
            this.lblUygulamaAdi.Text = "Ses Stüdyosu";
            // 
            // lblUygulamaAlt
            // 
            this.lblUygulamaAlt.AutoSize = true;
            this.lblUygulamaAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(164)))), ((int)(((byte)(174)))));
            this.lblUygulamaAlt.Location = new System.Drawing.Point(21, 56);
            this.lblUygulamaAlt.Name = "lblUygulamaAlt";
            this.lblUygulamaAlt.TabIndex = 1;
            this.lblUygulamaAlt.Text = "YMH219 · SpeechApp";
            // 
            // btnMenuSeslendir
            // 
            this.btnMenuSeslendir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuSeslendir.FlatAppearance.BorderSize = 0;
            this.btnMenuSeslendir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(58)))), ((int)(((byte)(76)))));
            this.btnMenuSeslendir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuSeslendir.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnMenuSeslendir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnMenuSeslendir.Location = new System.Drawing.Point(0, 104);
            this.btnMenuSeslendir.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnMenuSeslendir.Name = "btnMenuSeslendir";
            this.btnMenuSeslendir.Size = new System.Drawing.Size(220, 48);
            this.btnMenuSeslendir.TabIndex = 2;
            this.btnMenuSeslendir.Text = "Metni Seslendir";
            this.btnMenuSeslendir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuSeslendir.UseVisualStyleBackColor = false;
            this.btnMenuSeslendir.Click += new System.EventHandler(this.btnMenuSeslendir_Click);
            // 
            // btnMenuYaziya
            // 
            this.btnMenuYaziya.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuYaziya.FlatAppearance.BorderSize = 0;
            this.btnMenuYaziya.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(58)))), ((int)(((byte)(76)))));
            this.btnMenuYaziya.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuYaziya.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnMenuYaziya.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnMenuYaziya.Location = new System.Drawing.Point(0, 152);
            this.btnMenuYaziya.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnMenuYaziya.Name = "btnMenuYaziya";
            this.btnMenuYaziya.Size = new System.Drawing.Size(220, 48);
            this.btnMenuYaziya.TabIndex = 3;
            this.btnMenuYaziya.Text = "Sesi Yazıya Dök";
            this.btnMenuYaziya.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuYaziya.UseVisualStyleBackColor = false;
            this.btnMenuYaziya.Click += new System.EventHandler(this.btnMenuYaziya_Click);
            // 
            // pnlSecimCubugu
            // 
            this.pnlSecimCubugu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(195)))), ((int)(((byte)(247)))));
            this.pnlSecimCubugu.Location = new System.Drawing.Point(0, 104);
            this.pnlSecimCubugu.Name = "pnlSecimCubugu";
            this.pnlSecimCubugu.Size = new System.Drawing.Size(5, 48);
            this.pnlSecimCubugu.TabIndex = 4;
            // 
            // lblKisayol
            // 
            this.lblKisayol.AutoSize = true;
            this.lblKisayol.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblKisayol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblKisayol.Location = new System.Drawing.Point(22, 208);
            this.lblKisayol.Name = "lblKisayol";
            this.lblKisayol.TabIndex = 5;
            this.lblKisayol.Text = "Ctrl+1 / Ctrl+2 ile geçiş";
            // 
            // lblEtkinIslem
            // 
            this.lblEtkinIslem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblEtkinIslem.AutoSize = true;
            this.lblEtkinIslem.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblEtkinIslem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(164)))), ((int)(((byte)(174)))));
            this.lblEtkinIslem.Location = new System.Drawing.Point(20, 452);
            this.lblEtkinIslem.Name = "lblEtkinIslem";
            this.lblEtkinIslem.TabIndex = 6;
            this.lblEtkinIslem.Text = "ETKİN İŞLEM";
            // 
            // durumRozeti
            // 
            this.durumRozeti.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.durumRozeti.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.durumRozeti.Location = new System.Drawing.Point(20, 474);
            this.durumRozeti.Name = "durumRozeti";
            this.durumRozeti.Size = new System.Drawing.Size(180, 38);
            this.durumRozeti.TabIndex = 7;
            this.durumRozeti.TabStop = false;
            // 
            // lblDurumAciklama
            // 
            this.lblDurumAciklama.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDurumAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.lblDurumAciklama.Location = new System.Drawing.Point(20, 520);
            this.lblDurumAciklama.Name = "lblDurumAciklama";
            this.lblDurumAciklama.Size = new System.Drawing.Size(186, 64);
            this.lblDurumAciklama.TabIndex = 8;
            this.lblDurumAciklama.Text = "Okuma veya dinleme başlatılabilir.";
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Controls.Add(this.yaziyaDokmePaneli);
            this.pnlIcerik.Controls.Add(this.seslendirmePaneli);
            this.pnlIcerik.Location = new System.Drawing.Point(220, 0);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(780, 600);
            this.pnlIcerik.TabIndex = 0;
            // 
            // seslendirmePaneli
            // 
            this.seslendirmePaneli.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.seslendirmePaneli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seslendirmePaneli.Location = new System.Drawing.Point(0, 0);
            this.seslendirmePaneli.Name = "seslendirmePaneli";
            this.seslendirmePaneli.Size = new System.Drawing.Size(780, 600);
            this.seslendirmePaneli.TabIndex = 0;
            // 
            // yaziyaDokmePaneli
            // 
            this.yaziyaDokmePaneli.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.yaziyaDokmePaneli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.yaziyaDokmePaneli.Location = new System.Drawing.Point(0, 0);
            this.yaziyaDokmePaneli.Name = "yaziyaDokmePaneli";
            this.yaziyaDokmePaneli.Size = new System.Drawing.Size(780, 600);
            this.yaziyaDokmePaneli.TabIndex = 1;
            this.yaziyaDokmePaneli.Visible = false;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurumCubugu});
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Location = new System.Drawing.Point(0, 600);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1000, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 2;
            // 
            // lblDurumCubugu
            // 
            this.lblDurumCubugu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblDurumCubugu.Name = "lblDurumCubugu";
            this.lblDurumCubugu.Size = new System.Drawing.Size(985, 17);
            this.lblDurumCubugu.Spring = true;
            this.lblDurumCubugu.Text = "Hazır.";
            this.lblDurumCubugu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 622);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlYanMenu);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1016, 661);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ses Stüdyosu - YMH219";
            this.Load += new System.EventHandler(this.AnaForm_Load);
            this.pnlYanMenu.ResumeLayout(false);
            this.pnlYanMenu.PerformLayout();
            this.pnlIcerik.ResumeLayout(false);
            this.pnlIcerik.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlYanMenu;
        private System.Windows.Forms.Label lblUygulamaAdi;
        private System.Windows.Forms.Label lblUygulamaAlt;
        private System.Windows.Forms.Button btnMenuSeslendir;
        private System.Windows.Forms.Button btnMenuYaziya;
        private System.Windows.Forms.Panel pnlSecimCubugu;
        private System.Windows.Forms.Label lblKisayol;
        private System.Windows.Forms.Label lblEtkinIslem;
        private YMH219_SpeechApp.DurumRozeti durumRozeti;
        private System.Windows.Forms.Label lblDurumAciklama;
        private System.Windows.Forms.Panel pnlIcerik;
        private YMH219_SpeechApp.SeslendirmePaneli seslendirmePaneli;
        private YMH219_SpeechApp.YaziyaDokmePaneli yaziyaDokmePaneli;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblDurumCubugu;
    }
}
