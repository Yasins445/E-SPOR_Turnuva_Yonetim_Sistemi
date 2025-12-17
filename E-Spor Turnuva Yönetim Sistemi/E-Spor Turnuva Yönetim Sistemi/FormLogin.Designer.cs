namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class FormLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            GirisBaslik = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            KullaniciAdiTextBox = new TextBox();
            SifreTextBox = new TextBox();
            KullaniciAdiLabel = new Label();
            SifreLabel = new Label();
            GirisFormPanel = new Panel();
            GirisButon = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            GirisFormPanel.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // GirisBaslik
            // 
            GirisBaslik.AutoSize = true;
            GirisBaslik.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            GirisBaslik.ForeColor = SystemColors.ButtonHighlight;
            GirisBaslik.Location = new Point(122, 30);
            GirisBaslik.Name = "GirisBaslik";
            GirisBaslik.Size = new Size(689, 60);
            GirisBaslik.TabIndex = 0;
            GirisBaslik.Text = "E-Spor Turnuva Yönetim Sistemi";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(804, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(125, 125);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // KullaniciAdiTextBox
            // 
            KullaniciAdiTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            KullaniciAdiTextBox.Location = new Point(47, 73);
            KullaniciAdiTextBox.Name = "KullaniciAdiTextBox";
            KullaniciAdiTextBox.Size = new Size(243, 34);
            KullaniciAdiTextBox.TabIndex = 0;
            // 
            // SifreTextBox
            // 
            SifreTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            SifreTextBox.Location = new Point(47, 182);
            SifreTextBox.Name = "SifreTextBox";
            SifreTextBox.PasswordChar = '●';
            SifreTextBox.Size = new Size(243, 34);
            SifreTextBox.TabIndex = 1;
            // 
            // KullaniciAdiLabel
            // 
            KullaniciAdiLabel.AutoSize = true;
            KullaniciAdiLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            KullaniciAdiLabel.ForeColor = SystemColors.ButtonHighlight;
            KullaniciAdiLabel.Location = new Point(67, 22);
            KullaniciAdiLabel.Name = "KullaniciAdiLabel";
            KullaniciAdiLabel.Size = new Size(179, 31);
            KullaniciAdiLabel.TabIndex = 5;
            KullaniciAdiLabel.Text = "KULLANICI ADI";
            // 
            // SifreLabel
            // 
            SifreLabel.AutoSize = true;
            SifreLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            SifreLabel.ForeColor = SystemColors.ButtonHighlight;
            SifreLabel.Location = new Point(120, 138);
            SifreLabel.Name = "SifreLabel";
            SifreLabel.Size = new Size(73, 31);
            SifreLabel.TabIndex = 6;
            SifreLabel.Text = "ŞİFRE";
            // 
            // GirisFormPanel
            // 
            GirisFormPanel.Anchor = AnchorStyles.None;
            GirisFormPanel.BackColor = Color.FromArgb(64, 64, 64);
            GirisFormPanel.Controls.Add(GirisButon);
            GirisFormPanel.Controls.Add(KullaniciAdiLabel);
            GirisFormPanel.Controls.Add(SifreLabel);
            GirisFormPanel.Controls.Add(KullaniciAdiTextBox);
            GirisFormPanel.Controls.Add(SifreTextBox);
            GirisFormPanel.Location = new Point(292, 147);
            GirisFormPanel.Name = "GirisFormPanel";
            GirisFormPanel.Size = new Size(337, 346);
            GirisFormPanel.TabIndex = 7;
            // 
            // GirisButon
            // 
            GirisButon.BackColor = Color.Indigo;
            GirisButon.FlatAppearance.BorderSize = 0;
            GirisButon.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 64);
            GirisButon.FlatStyle = FlatStyle.Flat;
            GirisButon.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            GirisButon.ForeColor = SystemColors.ButtonHighlight;
            GirisButon.Location = new Point(94, 256);
            GirisButon.Name = "GirisButon";
            GirisButon.Size = new Size(152, 56);
            GirisButon.TabIndex = 2;
            GirisButon.Text = "GİRİŞ YAP";
            GirisButon.UseVisualStyleBackColor = false;
            GirisButon.Click += GirisButon_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(GirisBaslik);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(929, 125);
            panel1.TabIndex = 8;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(29, 29, 29);
            ClientSize = new Size(929, 538);
            Controls.Add(panel1);
            Controls.Add(GirisFormPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "E-Spor Turnuva Sistemi - Giriş";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            GirisFormPanel.ResumeLayout(false);
            GirisFormPanel.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label GirisBaslik;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private TextBox KullaniciAdiTextBox;
        private TextBox SifreTextBox;           
        private Label KullaniciAdiLabel;
        private Label SifreLabel;               
        private Panel GirisFormPanel;
        private Button GirisButon;
        private Panel panel1;
    }
}