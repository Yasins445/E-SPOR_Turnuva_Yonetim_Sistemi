namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class FormTurnuvaAgac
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
            panelTop = new Panel();
            lblTurnuvaAdi = new Label();
            btnKapat = new Button();
            panelAgac = new Panel();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(11, 10, 34);
            panelTop.Controls.Add(btnKapat);
            panelTop.Controls.Add(lblTurnuvaAdi);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1400, 80);
            panelTop.TabIndex = 0;
            // 
            // lblTurnuvaAdi
            // 
            lblTurnuvaAdi.AutoSize = true;
            lblTurnuvaAdi.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTurnuvaAdi.ForeColor = Color.White;
            lblTurnuvaAdi.Location = new Point(20, 20);
            lblTurnuvaAdi.Name = "lblTurnuvaAdi";
            lblTurnuvaAdi.Size = new Size(275, 46);
            lblTurnuvaAdi.TabIndex = 0;
            lblTurnuvaAdi.Text = "Turnuva Ağacı";
            // 
            // btnKapat
            // 
            btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKapat.BackColor = Color.FromArgb(231, 76, 60);
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnKapat.ForeColor = Color.White;
            btnKapat.Location = new Point(1270, 20);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(110, 45);
            btnKapat.TabIndex = 1;
            btnKapat.Text = "❌ Kapat";
            btnKapat.UseVisualStyleBackColor = false;
            btnKapat.Click += btnKapat_Click;
            // 
            // panelAgac
            // 
            panelAgac.AutoScroll = true;
            panelAgac.BackColor = Color.FromArgb(29, 29, 29);
            panelAgac.Dock = DockStyle.Fill;
            panelAgac.Location = new Point(0, 80);
            panelAgac.Name = "panelAgac";
            panelAgac.Size = new Size(1400, 820);
            panelAgac.TabIndex = 1;
            panelAgac.Paint += panelAgac_Paint;
            // 
            // FormTurnuvaAgac
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 900);
            Controls.Add(panelAgac);
            Controls.Add(panelTop);
            Name = "FormTurnuvaAgac";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Turnuva Ağacı";
            WindowState = FormWindowState.Maximized;
            Load += FormTurnuvaAgac_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label lblTurnuvaAdi;
        private Button btnKapat;
        private Panel panelAgac;
    }
}