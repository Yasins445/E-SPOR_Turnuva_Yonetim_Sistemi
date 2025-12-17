namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            PanelTop = new Panel();
            pictureBox1 = new PictureBox();
            PanelLeft = new Panel();
            CikisBtn = new Button();
            AyarlarBtn = new Button();
            KullaniciBtn = new Button();
            RaporlarBtn = new Button();
            TakimlarBtn = new Button();
            TurnuvaBtn = new Button();
            AnasayfaBtn = new Button();
            PanelContent = new Panel();
            PanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            PanelLeft.SuspendLayout();
            SuspendLayout();
            // 
            // PanelTop
            // 
            PanelTop.BackColor = Color.FromArgb(11, 10, 34);
            PanelTop.Controls.Add(pictureBox1);
            PanelTop.Dock = DockStyle.Top;
            PanelTop.Location = new Point(0, 0);
            PanelTop.Name = "PanelTop";
            PanelTop.Size = new Size(1902, 125);
            PanelTop.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(191, 122);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // PanelLeft
            // 
            PanelLeft.BackColor = Color.FromArgb(18, 51, 46);
            PanelLeft.Controls.Add(CikisBtn);
            PanelLeft.Controls.Add(AyarlarBtn);
            PanelLeft.Controls.Add(KullaniciBtn);
            PanelLeft.Controls.Add(RaporlarBtn);
            PanelLeft.Controls.Add(TakimlarBtn);
            PanelLeft.Controls.Add(TurnuvaBtn);
            PanelLeft.Controls.Add(AnasayfaBtn);
            PanelLeft.Dock = DockStyle.Left;
            PanelLeft.Location = new Point(0, 125);
            PanelLeft.Name = "PanelLeft";
            PanelLeft.Size = new Size(242, 908);
            PanelLeft.TabIndex = 1;
            // 
            // CikisBtn
            // 
            CikisBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CikisBtn.BackColor = Color.FromArgb(139, 0, 0);
            CikisBtn.FlatAppearance.BorderSize = 0;
            CikisBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(178, 34, 34);
            CikisBtn.FlatStyle = FlatStyle.Flat;
            CikisBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            CikisBtn.ForeColor = Color.White;
            CikisBtn.Location = new Point(12, 846);
            CikisBtn.Name = "CikisBtn";
            CikisBtn.Size = new Size(218, 50);
            CikisBtn.TabIndex = 6;
            CikisBtn.Text = "Çıkış Yap";
            CikisBtn.UseVisualStyleBackColor = false;
            CikisBtn.Click += CikisBtn_Click;
            // 
            // AyarlarBtn
            // 
            AyarlarBtn.BackColor = Color.FromArgb(11, 10, 34);
            AyarlarBtn.FlatAppearance.BorderSize = 0;
            AyarlarBtn.FlatStyle = FlatStyle.Flat;
            AyarlarBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            AyarlarBtn.ForeColor = Color.White;
            AyarlarBtn.Location = new Point(12, 376);
            AyarlarBtn.Name = "AyarlarBtn";
            AyarlarBtn.Size = new Size(218, 50);
            AyarlarBtn.TabIndex = 5;
            AyarlarBtn.Text = "Ayarlar";
            AyarlarBtn.TextAlign = ContentAlignment.MiddleLeft;
            AyarlarBtn.UseVisualStyleBackColor = false;
            AyarlarBtn.Click += AyarlarBtn_Click;
            AyarlarBtn.MouseEnter += MenuButton_MouseEnter;
            AyarlarBtn.MouseLeave += MenuButton_MouseLeave;
            // 
            // KullaniciBtn
            // 
            KullaniciBtn.BackColor = Color.FromArgb(11, 10, 34);
            KullaniciBtn.FlatAppearance.BorderSize = 0;
            KullaniciBtn.FlatStyle = FlatStyle.Flat;
            KullaniciBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            KullaniciBtn.ForeColor = Color.White;
            KullaniciBtn.Location = new Point(12, 307);
            KullaniciBtn.Name = "KullaniciBtn";
            KullaniciBtn.Size = new Size(218, 50);
            KullaniciBtn.TabIndex = 4;
            KullaniciBtn.Text = "Kullanıcılar";
            KullaniciBtn.TextAlign = ContentAlignment.MiddleLeft;
            KullaniciBtn.UseVisualStyleBackColor = false;
            KullaniciBtn.Click += KullaniciBtn_Click;
            KullaniciBtn.MouseEnter += MenuButton_MouseEnter;
            KullaniciBtn.MouseLeave += MenuButton_MouseLeave;
            // 
            // RaporlarBtn
            // 
            RaporlarBtn.BackColor = Color.FromArgb(11, 10, 34);
            RaporlarBtn.FlatAppearance.BorderSize = 0;
            RaporlarBtn.FlatStyle = FlatStyle.Flat;
            RaporlarBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            RaporlarBtn.ForeColor = Color.White;
            RaporlarBtn.Location = new Point(12, 238);
            RaporlarBtn.Name = "RaporlarBtn";
            RaporlarBtn.Size = new Size(218, 50);
            RaporlarBtn.TabIndex = 3;
            RaporlarBtn.Text = "Raporlar";
            RaporlarBtn.TextAlign = ContentAlignment.MiddleLeft;
            RaporlarBtn.UseVisualStyleBackColor = false;
            RaporlarBtn.Click += RaporlarBtn_Click;
            RaporlarBtn.MouseEnter += MenuButton_MouseEnter;
            RaporlarBtn.MouseLeave += MenuButton_MouseLeave;
            // 
            // TakimlarBtn
            // 
            TakimlarBtn.BackColor = Color.FromArgb(11, 10, 34);
            TakimlarBtn.FlatAppearance.BorderSize = 0;
            TakimlarBtn.FlatStyle = FlatStyle.Flat;
            TakimlarBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            TakimlarBtn.ForeColor = Color.White;
            TakimlarBtn.Location = new Point(12, 169);
            TakimlarBtn.Name = "TakimlarBtn";
            TakimlarBtn.Size = new Size(218, 50);
            TakimlarBtn.TabIndex = 2;
            TakimlarBtn.Text = "Takımlar";
            TakimlarBtn.TextAlign = ContentAlignment.MiddleLeft;
            TakimlarBtn.UseVisualStyleBackColor = false;
            TakimlarBtn.Click += TakimlarBtn_Click;
            TakimlarBtn.MouseEnter += MenuButton_MouseEnter;
            TakimlarBtn.MouseLeave += MenuButton_MouseLeave;
            // 
            // TurnuvaBtn
            // 
            TurnuvaBtn.BackColor = Color.FromArgb(11, 10, 34);
            TurnuvaBtn.FlatAppearance.BorderSize = 0;
            TurnuvaBtn.FlatStyle = FlatStyle.Flat;
            TurnuvaBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            TurnuvaBtn.ForeColor = Color.White;
            TurnuvaBtn.Location = new Point(12, 100);
            TurnuvaBtn.Name = "TurnuvaBtn";
            TurnuvaBtn.Size = new Size(218, 50);
            TurnuvaBtn.TabIndex = 1;
            TurnuvaBtn.Text = "Turnuva Yönetimi";
            TurnuvaBtn.TextAlign = ContentAlignment.MiddleLeft;
            TurnuvaBtn.UseVisualStyleBackColor = false;
            TurnuvaBtn.Click += TurnuvaBtn_Click;
            TurnuvaBtn.MouseEnter += MenuButton_MouseEnter;
            TurnuvaBtn.MouseLeave += MenuButton_MouseLeave;
            // 
            // AnasayfaBtn
            // 
            AnasayfaBtn.BackColor = Color.FromArgb(11, 10, 34);
            AnasayfaBtn.FlatAppearance.BorderSize = 0;
            AnasayfaBtn.FlatStyle = FlatStyle.Flat;
            AnasayfaBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            AnasayfaBtn.ForeColor = Color.White;
            AnasayfaBtn.Location = new Point(12, 31);
            AnasayfaBtn.Name = "AnasayfaBtn";
            AnasayfaBtn.Size = new Size(218, 50);
            AnasayfaBtn.TabIndex = 0;
            AnasayfaBtn.Text = "Anasayfa";
            AnasayfaBtn.TextAlign = ContentAlignment.MiddleLeft;
            AnasayfaBtn.UseVisualStyleBackColor = false;
            AnasayfaBtn.Click += AnasayfaBtn_Click;
            AnasayfaBtn.MouseEnter += MenuButton_MouseEnter;
            AnasayfaBtn.MouseLeave += MenuButton_MouseLeave;
            // 
            // PanelContent
            // 
            PanelContent.BackColor = Color.FromArgb(29, 29, 29);
            PanelContent.Dock = DockStyle.Fill;
            PanelContent.Location = new Point(242, 125);
            PanelContent.Name = "PanelContent";
            PanelContent.Size = new Size(1660, 908);
            PanelContent.TabIndex = 2;
            PanelContent.Paint += PanelContent_Paint;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1902, 1033);
            Controls.Add(PanelContent);
            Controls.Add(PanelLeft);
            Controls.Add(PanelTop);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "E-Spor Turnuva Yönetim Sistemi";
            WindowState = FormWindowState.Maximized;
            PanelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            PanelLeft.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelTop;
        private PictureBox pictureBox1;
        private Panel PanelLeft;
        private Button CikisBtn;
        private Button AyarlarBtn;
        private Button KullaniciBtn;
        private Button RaporlarBtn;
        private Button TakimlarBtn;
        private Button TurnuvaBtn;
        private Button AnasayfaBtn;
        private Panel PanelContent;
    }
}