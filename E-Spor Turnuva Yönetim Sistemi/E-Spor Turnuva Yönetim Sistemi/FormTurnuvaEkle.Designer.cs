namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class FormTurnuvaEkle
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
            lblBaslik = new Label();
            lblTurnuvaAdi = new Label();
            txtTurnuvaAdi = new TextBox();
            lblBaslangic = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBitis = new Label();
            dtpBitis = new DateTimePicker();
            lblMaxTakim = new Label();
            numMaxTakim = new NumericUpDown();
            lblOdul = new Label();
            numOdul = new NumericUpDown();
            lblEslesmeTuru = new Label();
            cmbEslesmeTuru = new ComboBox();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            chkAktif = new CheckBox();
            btnKaydet = new Button();
            btnIptal = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)numMaxTakim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numOdul).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(258, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Yeni Turnuva Ekle";
            // 
            // lblTurnuvaAdi
            // 
            lblTurnuvaAdi.AutoSize = true;
            lblTurnuvaAdi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTurnuvaAdi.ForeColor = Color.White;
            lblTurnuvaAdi.Location = new Point(30, 90);
            lblTurnuvaAdi.Name = "lblTurnuvaAdi";
            lblTurnuvaAdi.Size = new Size(127, 25);
            lblTurnuvaAdi.TabIndex = 1;
            lblTurnuvaAdi.Text = "Turnuva Adı:";
            // 
            // txtTurnuvaAdi
            // 
            txtTurnuvaAdi.Font = new Font("Segoe UI", 11F);
            txtTurnuvaAdi.Location = new Point(220, 87);
            txtTurnuvaAdi.MaxLength = 100;
            txtTurnuvaAdi.Name = "txtTurnuvaAdi";
            txtTurnuvaAdi.Size = new Size(400, 32);
            txtTurnuvaAdi.TabIndex = 2;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBaslangic.ForeColor = Color.White;
            lblBaslangic.Location = new Point(30, 140);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(166, 25);
            lblBaslangic.TabIndex = 3;
            lblBaslangic.Text = "Başlangıç Tarihi:";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Font = new Font("Segoe UI", 11F);
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(220, 137);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(180, 32);
            dtpBaslangic.TabIndex = 4;
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBitis.ForeColor = Color.White;
            lblBitis.Location = new Point(420, 140);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(113, 25);
            lblBitis.TabIndex = 5;
            lblBitis.Text = "Bitiş Tarihi:";
            // 
            // dtpBitis
            // 
            dtpBitis.Font = new Font("Segoe UI", 11F);
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(540, 137);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(180, 32);
            dtpBitis.TabIndex = 6;
            // 
            // lblMaxTakim
            // 
            lblMaxTakim.AutoSize = true;
            lblMaxTakim.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMaxTakim.ForeColor = Color.White;
            lblMaxTakim.Location = new Point(30, 190);
            lblMaxTakim.Name = "lblMaxTakim";
            lblMaxTakim.Size = new Size(165, 25);
            lblMaxTakim.TabIndex = 7;
            lblMaxTakim.Text = "Max Takım Sayısı:";
            // 
            // numMaxTakim
            // 
            numMaxTakim.Font = new Font("Segoe UI", 11F);
            numMaxTakim.Location = new Point(220, 188);
            numMaxTakim.Maximum = new decimal(new int[] { 256, 0, 0, 0 });
            numMaxTakim.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numMaxTakim.Name = "numMaxTakim";
            numMaxTakim.Size = new Size(120, 32);
            numMaxTakim.TabIndex = 8;
            numMaxTakim.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // lblOdul
            // 
            lblOdul.AutoSize = true;
            lblOdul.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOdul.ForeColor = Color.White;
            lblOdul.Location = new Point(360, 190);
            lblOdul.Name = "lblOdul";
            lblOdul.Size = new Size(99, 25);
            lblOdul.TabIndex = 9;
            lblOdul.Text = "Ödül (TL):";
            // 
            // numOdul
            // 
            numOdul.DecimalPlaces = 2;
            numOdul.Font = new Font("Segoe UI", 11F);
            numOdul.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numOdul.Location = new Point(465, 188);
            numOdul.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numOdul.Name = "numOdul";
            numOdul.Size = new Size(155, 32);
            numOdul.TabIndex = 10;
            numOdul.ThousandsSeparator = true;
            // 
            // lblEslesmeTuru
            // 
            lblEslesmeTuru.AutoSize = true;
            lblEslesmeTuru.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEslesmeTuru.ForeColor = Color.White;
            lblEslesmeTuru.Location = new Point(30, 240);
            lblEslesmeTuru.Name = "lblEslesmeTuru";
            lblEslesmeTuru.Size = new Size(140, 25);
            lblEslesmeTuru.TabIndex = 11;
            lblEslesmeTuru.Text = "Eşleşme Türü:";
            // 
            // cmbEslesmeTuru
            // 
            cmbEslesmeTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEslesmeTuru.Font = new Font("Segoe UI", 11F);
            cmbEslesmeTuru.FormattingEnabled = true;
            cmbEslesmeTuru.Items.AddRange(new object[] { "Otomatik", "Manuel" });
            cmbEslesmeTuru.Location = new Point(220, 237);
            cmbEslesmeTuru.Name = "cmbEslesmeTuru";
            cmbEslesmeTuru.Size = new Size(200, 33);
            cmbEslesmeTuru.TabIndex = 12;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAciklama.ForeColor = Color.White;
            lblAciklama.Location = new Point(30, 290);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(100, 25);
            lblAciklama.TabIndex = 13;
            lblAciklama.Text = "Açıklama:";
            // 
            // txtAciklama
            // 
            txtAciklama.Font = new Font("Segoe UI", 10F);
            txtAciklama.Location = new Point(30, 320);
            txtAciklama.MaxLength = 300;
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.PlaceholderText = "Turnuva hakkında açıklama yazın...";
            txtAciklama.ScrollBars = ScrollBars.Vertical;
            txtAciklama.Size = new Size(590, 100);
            txtAciklama.TabIndex = 14;
            // 
            // chkAktif
            // 
            chkAktif.AutoSize = true;
            chkAktif.Checked = true;
            chkAktif.CheckState = CheckState.Checked;
            chkAktif.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            chkAktif.ForeColor = Color.White;
            chkAktif.Location = new Point(30, 440);
            chkAktif.Name = "chkAktif";
            chkAktif.Size = new Size(214, 29);
            chkAktif.TabIndex = 15;
            chkAktif.Text = "Turnuva Aktif Mi?";
            chkAktif.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(46, 204, 113);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(15, 15);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(150, 50);
            btnKaydet.TabIndex = 16;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.BackColor = Color.FromArgb(231, 76, 60);
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnIptal.ForeColor = Color.White;
            btnIptal.Location = new Point(185, 15);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(150, 50);
            btnIptal.TabIndex = 17;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(45, 45, 45);
            panel1.Controls.Add(btnKaydet);
            panel1.Controls.Add(btnIptal);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 500);
            panel1.Name = "panel1";
            panel1.Size = new Size(664, 81);
            panel1.TabIndex = 18;
            // 
            // FormTurnuvaEkle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(29, 29, 29);
            ClientSize = new Size(664, 581);
            Controls.Add(panel1);
            Controls.Add(chkAktif);
            Controls.Add(txtAciklama);
            Controls.Add(lblAciklama);
            Controls.Add(cmbEslesmeTuru);
            Controls.Add(lblEslesmeTuru);
            Controls.Add(numOdul);
            Controls.Add(lblOdul);
            Controls.Add(numMaxTakim);
            Controls.Add(lblMaxTakim);
            Controls.Add(dtpBitis);
            Controls.Add(lblBitis);
            Controls.Add(dtpBaslangic);
            Controls.Add(lblBaslangic);
            Controls.Add(txtTurnuvaAdi);
            Controls.Add(lblTurnuvaAdi);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormTurnuvaEkle";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Turnuva Ekle/Düzenle";
            Load += FormTurnuvaEkle_Load;
            ((System.ComponentModel.ISupportInitialize)numMaxTakim).EndInit();
            ((System.ComponentModel.ISupportInitialize)numOdul).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblTurnuvaAdi;
        private TextBox txtTurnuvaAdi;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Label lblMaxTakim;
        private NumericUpDown numMaxTakim;
        private Label lblOdul;
        private NumericUpDown numOdul;
        private Label lblEslesmeTuru;
        private ComboBox cmbEslesmeTuru;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private CheckBox chkAktif;
        private Button btnKaydet;
        private Button btnIptal;
        private Panel panel1;
    }
}