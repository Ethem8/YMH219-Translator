namespace Translator
{
    partial class MainForm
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
            lblKaynakDil = new System.Windows.Forms.Label();
            cmbKaynak = new System.Windows.Forms.ComboBox();
            btnDegistir = new System.Windows.Forms.Button();
            lblHedefDil = new System.Windows.Forms.Label();
            cmbHedef = new System.Windows.Forms.ComboBox();
            txtKaynak = new System.Windows.Forms.TextBox();
            txtHedef = new System.Windows.Forms.TextBox();
            lblKarakter = new System.Windows.Forms.Label();
            btnTemizle = new System.Windows.Forms.Button();
            btnIptal = new System.Windows.Forms.Button();
            btnCevir = new System.Windows.Forms.Button();
            btnKopyala = new System.Windows.Forms.Button();
            prgIstek = new System.Windows.Forms.ProgressBar();
            grpGecmis = new System.Windows.Forms.GroupBox();
            lvGecmis = new System.Windows.Forms.ListView();
            colZaman = new System.Windows.Forms.ColumnHeader();
            colYon = new System.Windows.Forms.ColumnHeader();
            colKaynak = new System.Windows.Forms.ColumnHeader();
            colCeviri = new System.Windows.Forms.ColumnHeader();
            btnGecmisiKaydet = new System.Windows.Forms.Button();
            btnGecmisiTemizle = new System.Windows.Forms.Button();
            statusStrip = new System.Windows.Forms.StatusStrip();
            lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            grpGecmis.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // lblKaynakDil
            //
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Location = new System.Drawing.Point(12, 16);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Text = "Kaynak dil:";
            //
            // cmbKaynak
            //
            cmbKaynak.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbKaynak.Location = new System.Drawing.Point(90, 12);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new System.Drawing.Size(170, 23);
            cmbKaynak.TabIndex = 0;
            //
            // btnDegistir
            //
            btnDegistir.Location = new System.Drawing.Point(270, 11);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new System.Drawing.Size(44, 25);
            btnDegistir.TabIndex = 1;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = true;
            btnDegistir.Click += btnDegistir_Click;
            //
            // lblHedefDil
            //
            lblHedefDil.AutoSize = true;
            lblHedefDil.Location = new System.Drawing.Point(458, 16);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Text = "Hedef dil:";
            //
            // cmbHedef
            //
            cmbHedef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbHedef.Location = new System.Drawing.Point(530, 12);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new System.Drawing.Size(170, 23);
            cmbHedef.TabIndex = 2;
            //
            // txtKaynak
            //
            txtKaynak.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtKaynak.Location = new System.Drawing.Point(12, 46);
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.PlaceholderText = "Çevrilecek metni yazın...";
            txtKaynak.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtKaynak.Size = new System.Drawing.Size(430, 220);
            txtKaynak.TabIndex = 3;
            txtKaynak.TextChanged += txtKaynak_TextChanged;
            txtKaynak.KeyDown += txtKaynak_KeyDown;
            //
            // txtHedef
            //
            txtHedef.BackColor = System.Drawing.SystemColors.Window;
            txtHedef.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtHedef.Location = new System.Drawing.Point(458, 46);
            txtHedef.Multiline = true;
            txtHedef.Name = "txtHedef";
            txtHedef.PlaceholderText = "Çeviri burada görünecek";
            txtHedef.ReadOnly = true;
            txtHedef.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtHedef.Size = new System.Drawing.Size(430, 220);
            txtHedef.TabIndex = 8;
            //
            // lblKarakter
            //
            lblKarakter.AutoSize = true;
            lblKarakter.ForeColor = System.Drawing.SystemColors.GrayText;
            lblKarakter.Location = new System.Drawing.Point(12, 281);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Text = "0 / 500 karakter";
            //
            // btnTemizle
            //
            btnTemizle.Location = new System.Drawing.Point(150, 274);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new System.Drawing.Size(80, 30);
            btnTemizle.TabIndex = 6;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnIptal
            //
            btnIptal.Location = new System.Drawing.Point(236, 274);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new System.Drawing.Size(70, 30);
            btnIptal.TabIndex = 5;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += btnIptal_Click;
            //
            // btnCevir
            //
            btnCevir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnCevir.Location = new System.Drawing.Point(312, 274);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new System.Drawing.Size(130, 30);
            btnCevir.TabIndex = 4;
            btnCevir.Text = "Çevir (Ctrl+Enter)";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            //
            // btnKopyala
            //
            btnKopyala.Location = new System.Drawing.Point(458, 274);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new System.Drawing.Size(110, 30);
            btnKopyala.TabIndex = 7;
            btnKopyala.Text = "Çeviriyi Kopyala";
            btnKopyala.UseVisualStyleBackColor = true;
            btnKopyala.Click += btnKopyala_Click;
            //
            // prgIstek
            //
            prgIstek.Location = new System.Drawing.Point(738, 281);
            prgIstek.MarqueeAnimationSpeed = 30;
            prgIstek.Name = "prgIstek";
            prgIstek.Size = new System.Drawing.Size(150, 16);
            prgIstek.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            prgIstek.Visible = false;
            //
            // grpGecmis
            //
            grpGecmis.Controls.Add(lvGecmis);
            grpGecmis.Controls.Add(btnGecmisiKaydet);
            grpGecmis.Controls.Add(btnGecmisiTemizle);
            grpGecmis.Location = new System.Drawing.Point(12, 316);
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Size = new System.Drawing.Size(876, 232);
            grpGecmis.TabIndex = 9;
            grpGecmis.TabStop = false;
            grpGecmis.Text = "Çeviri Geçmişi (0)";
            //
            // lvGecmis
            //
            lvGecmis.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { colZaman, colYon, colKaynak, colCeviri });
            lvGecmis.FullRowSelect = true;
            lvGecmis.GridLines = true;
            lvGecmis.Location = new System.Drawing.Point(10, 22);
            lvGecmis.MultiSelect = false;
            lvGecmis.Name = "lvGecmis";
            lvGecmis.ShowItemToolTips = true;
            lvGecmis.Size = new System.Drawing.Size(856, 166);
            lvGecmis.TabIndex = 0;
            lvGecmis.View = System.Windows.Forms.View.Details;
            lvGecmis.DoubleClick += lvGecmis_DoubleClick;
            //
            // colZaman, colYon, colKaynak, colCeviri
            //
            colZaman.Text = "Saat";
            colZaman.Width = 70;
            colYon.Text = "Diller";
            colYon.Width = 160;
            colKaynak.Text = "Kaynak metin";
            colKaynak.Width = 300;
            colCeviri.Text = "Çeviri";
            colCeviri.Width = 300;
            //
            // btnGecmisiKaydet
            //
            btnGecmisiKaydet.Location = new System.Drawing.Point(10, 194);
            btnGecmisiKaydet.Name = "btnGecmisiKaydet";
            btnGecmisiKaydet.Size = new System.Drawing.Size(150, 28);
            btnGecmisiKaydet.TabIndex = 1;
            btnGecmisiKaydet.Text = "Geçmişi Dosyaya Kaydet";
            btnGecmisiKaydet.UseVisualStyleBackColor = true;
            btnGecmisiKaydet.Click += btnGecmisiKaydet_Click;
            //
            // btnGecmisiTemizle
            //
            btnGecmisiTemizle.Location = new System.Drawing.Point(166, 194);
            btnGecmisiTemizle.Name = "btnGecmisiTemizle";
            btnGecmisiTemizle.Size = new System.Drawing.Size(120, 28);
            btnGecmisiTemizle.TabIndex = 2;
            btnGecmisiTemizle.Text = "Geçmişi Temizle";
            btnGecmisiTemizle.UseVisualStyleBackColor = true;
            btnGecmisiTemizle.Click += btnGecmisiTemizle_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { lblDurum });
            statusStrip.Name = "statusStrip";
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            //
            // MainForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 582);
            Controls.Add(lblKaynakDil);
            Controls.Add(cmbKaynak);
            Controls.Add(btnDegistir);
            Controls.Add(lblHedefDil);
            Controls.Add(cmbHedef);
            Controls.Add(txtKaynak);
            Controls.Add(txtHedef);
            Controls.Add(lblKarakter);
            Controls.Add(btnTemizle);
            Controls.Add(btnIptal);
            Controls.Add(btnCevir);
            Controls.Add(btnKopyala);
            Controls.Add(prgIstek);
            Controls.Add(grpGecmis);
            Controls.Add(statusStrip);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 Translator - Çok Dilli Sözlük ve Çeviri";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            grpGecmis.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblKaynakDil;
        private System.Windows.Forms.ComboBox cmbKaynak;
        private System.Windows.Forms.Button btnDegistir;
        private System.Windows.Forms.Label lblHedefDil;
        private System.Windows.Forms.ComboBox cmbHedef;
        private System.Windows.Forms.TextBox txtKaynak;
        private System.Windows.Forms.TextBox txtHedef;
        private System.Windows.Forms.Label lblKarakter;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnIptal;
        private System.Windows.Forms.Button btnCevir;
        private System.Windows.Forms.Button btnKopyala;
        private System.Windows.Forms.ProgressBar prgIstek;
        private System.Windows.Forms.GroupBox grpGecmis;
        private System.Windows.Forms.ListView lvGecmis;
        private System.Windows.Forms.ColumnHeader colZaman;
        private System.Windows.Forms.ColumnHeader colYon;
        private System.Windows.Forms.ColumnHeader colKaynak;
        private System.Windows.Forms.ColumnHeader colCeviri;
        private System.Windows.Forms.Button btnGecmisiKaydet;
        private System.Windows.Forms.Button btnGecmisiTemizle;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
    }
}
