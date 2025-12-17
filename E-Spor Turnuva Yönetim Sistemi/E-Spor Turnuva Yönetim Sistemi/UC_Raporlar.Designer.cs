namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class UC_Raporlar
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            BaslikLabel = new Label();
            panelIstatistikler = new Panel();
            panelToplamOdul = new Panel();
            lblToplamOdulDeger = new Label();
            lblToplamOdul = new Label();
            panelAktifTurnuva = new Panel();
            lblAktifTurnuvaDeger = new Label();
            lblAktifTurnuva = new Label();
            panelToplamTakim = new Panel();
            lblToplamTakimDeger = new Label();
            lblToplamTakim = new Label();
            panelToplamTurnuva = new Panel();
            lblToplamTurnuvaDeger = new Label();
            lblToplamTurnuva = new Label();
            chartTurnuvalar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblGrafikBaslik = new Label();
            dgvSonTurnuvalar = new DataGridView();
            lblSonTurnuvalar = new Label();
            btnYenile = new Button();
            btnRaporAl = new Button();
            panelIstatistikler.SuspendLayout();
            panelToplamOdul.SuspendLayout();
            panelAktifTurnuva.SuspendLayout();
            panelToplamTakim.SuspendLayout();
            panelToplamTurnuva.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTurnuvalar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSonTurnuvalar).BeginInit();
            SuspendLayout();
            // 
            // BaslikLabel
            // 
            BaslikLabel.AutoSize = true;
            BaslikLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            BaslikLabel.ForeColor = Color.White;
            BaslikLabel.Location = new Point(30, 20);
            BaslikLabel.Name = "BaslikLabel";
            BaslikLabel.Size = new Size(324, 54);
            BaslikLabel.TabIndex = 0;
            BaslikLabel.Text = "Raporlar";
            // 
            // panelIstatistikler
            // 
            panelIstatistikler.Controls.Add(panelToplamOdul);
            panelIstatistikler.Controls.Add(panelAktifTurnuva);
            panelIstatistikler.Controls.Add(panelToplamTakim);
            panelIstatistikler.Controls.Add(panelToplamTurnuva);
            panelIstatistikler.Location = new Point(30, 100);
            panelIstatistikler.Name = "panelIstatistikler";
            panelIstatistikler.Size = new Size(1600, 140);
            panelIstatistikler.TabIndex = 1;
            // 
            // panelToplamOdul
            // 
            panelToplamOdul.BackColor = Color.FromArgb(241, 196, 15);
            panelToplamOdul.Controls.Add(lblToplamOdulDeger);
            panelToplamOdul.Controls.Add(lblToplamOdul);
            panelToplamOdul.Location = new Point(1200, 10);
            panelToplamOdul.Name = "panelToplamOdul";
            panelToplamOdul.Size = new Size(380, 120);
            panelToplamOdul.TabIndex = 3;
            // 
            // lblToplamOdulDeger
            // 
            lblToplamOdulDeger.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblToplamOdulDeger.ForeColor = Color.White;
            lblToplamOdulDeger.Location = new Point(10, 50);
            lblToplamOdulDeger.Name = "lblToplamOdulDeger";
            lblToplamOdulDeger.Size = new Size(360, 60);
            lblToplamOdulDeger.TabIndex = 1;
            lblToplamOdulDeger.Text = "0 TL";
            lblToplamOdulDeger.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblToplamOdul
            // 
            lblToplamOdul.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblToplamOdul.ForeColor = Color.White;
            lblToplamOdul.Location = new Point(10, 10);
            lblToplamOdul.Name = "lblToplamOdul";
            lblToplamOdul.Size = new Size(360, 30);
            lblToplamOdul.TabIndex = 0;
            lblToplamOdul.Text = "💰 Toplam Ödül";
            lblToplamOdul.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelAktifTurnuva
            // 
            panelAktifTurnuva.BackColor = Color.FromArgb(46, 204, 113);
            panelAktifTurnuva.Controls.Add(lblAktifTurnuvaDeger);
            panelAktifTurnuva.Controls.Add(lblAktifTurnuva);
            panelAktifTurnuva.Location = new Point(810, 10);
            panelAktifTurnuva.Name = "panelAktifTurnuva";
            panelAktifTurnuva.Size = new Size(380, 120);
            panelAktifTurnuva.TabIndex = 2;
            // 
            // lblAktifTurnuvaDeger
            // 
            lblAktifTurnuvaDeger.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblAktifTurnuvaDeger.ForeColor = Color.White;
            lblAktifTurnuvaDeger.Location = new Point(10, 50);
            lblAktifTurnuvaDeger.Name = "lblAktifTurnuvaDeger";
            lblAktifTurnuvaDeger.Size = new Size(360, 60);
            lblAktifTurnuvaDeger.TabIndex = 1;
            lblAktifTurnuvaDeger.Text = "0";
            lblAktifTurnuvaDeger.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAktifTurnuva
            // 
            lblAktifTurnuva.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAktifTurnuva.ForeColor = Color.White;
            lblAktifTurnuva.Location = new Point(10, 10);
            lblAktifTurnuva.Name = "lblAktifTurnuva";
            lblAktifTurnuva.Size = new Size(360, 30);
            lblAktifTurnuva.TabIndex = 0;
            lblAktifTurnuva.Text = "✅ Aktif Turnuvalar";
            lblAktifTurnuva.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelToplamTakim
            // 
            panelToplamTakim.BackColor = Color.FromArgb(52, 152, 219);
            panelToplamTakim.Controls.Add(lblToplamTakimDeger);
            panelToplamTakim.Controls.Add(lblToplamTakim);
            panelToplamTakim.Location = new Point(410, 10);
            panelToplamTakim.Name = "panelToplamTakim";
            panelToplamTakim.Size = new Size(380, 120);
            panelToplamTakim.TabIndex = 1;
            // 
            // lblToplamTakimDeger
            // 
            lblToplamTakimDeger.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblToplamTakimDeger.ForeColor = Color.White;
            lblToplamTakimDeger.Location = new Point(10, 50);
            lblToplamTakimDeger.Name = "lblToplamTakimDeger";
            lblToplamTakimDeger.Size = new Size(360, 60);
            lblToplamTakimDeger.TabIndex = 1;
            lblToplamTakimDeger.Text = "0";
            lblToplamTakimDeger.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblToplamTakim
            // 
            lblToplamTakim.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblToplamTakim.ForeColor = Color.White;
            lblToplamTakim.Location = new Point(10, 10);
            lblToplamTakim.Name = "lblToplamTakim";
            lblToplamTakim.Size = new Size(360, 30);
            lblToplamTakim.TabIndex = 0;
            lblToplamTakim.Text = "👥 Toplam Takım";
            lblToplamTakim.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelToplamTurnuva
            // 
            panelToplamTurnuva.BackColor = Color.FromArgb(142, 68, 173);
            panelToplamTurnuva.Controls.Add(lblToplamTurnuvaDeger);
            panelToplamTurnuva.Controls.Add(lblToplamTurnuva);
            panelToplamTurnuva.Location = new Point(10, 10);
            panelToplamTurnuva.Name = "panelToplamTurnuva";
            panelToplamTurnuva.Size = new Size(380, 120);
            panelToplamTurnuva.TabIndex = 0;
            // 
            // lblToplamTurnuvaDeger
            // 
            lblToplamTurnuvaDeger.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblToplamTurnuvaDeger.ForeColor = Color.White;
            lblToplamTurnuvaDeger.Location = new Point(10, 50);
            lblToplamTurnuvaDeger.Name = "lblToplamTurnuvaDeger";
            lblToplamTurnuvaDeger.Size = new Size(360, 60);
            lblToplamTurnuvaDeger.TabIndex = 1;
            lblToplamTurnuvaDeger.Text = "0";
            lblToplamTurnuvaDeger.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblToplamTurnuva
            // 
            lblToplamTurnuva.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblToplamTurnuva.ForeColor = Color.White;
            lblToplamTurnuva.Location = new Point(10, 10);
            lblToplamTurnuva.Name = "lblToplamTurnuva";
            lblToplamTurnuva.Size = new Size(360, 30);
            lblToplamTurnuva.TabIndex = 0;
            lblToplamTurnuva.Text = "🏆 Toplam Turnuva";
            lblToplamTurnuva.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // chartTurnuvalar
            // 
            chartTurnuvalar.BackColor = Color.FromArgb(45, 45, 45);
            chartArea1.BackColor = Color.FromArgb(45, 45, 45);
            chartArea1.Name = "ChartArea1";
            chartTurnuvalar.ChartAreas.Add(chartArea1);
            legend1.BackColor = Color.FromArgb(45, 45, 45);
            legend1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            legend1.ForeColor = Color.White;
            legend1.IsTextAutoFit = false;
            legend1.Name = "Legend1";
            chartTurnuvalar.Legends.Add(legend1);
            chartTurnuvalar.Location = new Point(30, 310);
            chartTurnuvalar.Name = "chartTurnuvalar";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartTurnuvalar.Series.Add(series1);
            chartTurnuvalar.Size = new Size(780, 350);
            chartTurnuvalar.TabIndex = 2;
            chartTurnuvalar.Text = "chart1";
            // 
            // lblGrafikBaslik
            // 
            lblGrafikBaslik.AutoSize = true;
            lblGrafikBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGrafikBaslik.ForeColor = Color.White;
            lblGrafikBaslik.Location = new Point(30, 270);
            lblGrafikBaslik.Name = "lblGrafikBaslik";
            lblGrafikBaslik.Size = new Size(344, 32);
            lblGrafikBaslik.TabIndex = 3;
            lblGrafikBaslik.Text = "📈 Aylık Turnuva İstatistikleri";
            // 
            // dgvSonTurnuvalar
            // 
            dgvSonTurnuvalar.AllowUserToAddRows = false;
            dgvSonTurnuvalar.AllowUserToDeleteRows = false;
            dgvSonTurnuvalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSonTurnuvalar.BackgroundColor = Color.FromArgb(45, 45, 45);
            dgvSonTurnuvalar.BorderStyle = BorderStyle.None;
            dgvSonTurnuvalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSonTurnuvalar.Location = new Point(850, 310);
            dgvSonTurnuvalar.Name = "dgvSonTurnuvalar";
            dgvSonTurnuvalar.ReadOnly = true;
            dgvSonTurnuvalar.RowHeadersVisible = false;
            dgvSonTurnuvalar.RowHeadersWidth = 51;
            dgvSonTurnuvalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSonTurnuvalar.Size = new Size(780, 350);
            dgvSonTurnuvalar.TabIndex = 4;
            // 
            // lblSonTurnuvalar
            // 
            lblSonTurnuvalar.AutoSize = true;
            lblSonTurnuvalar.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSonTurnuvalar.ForeColor = Color.White;
            lblSonTurnuvalar.Location = new Point(850, 270);
            lblSonTurnuvalar.Name = "lblSonTurnuvalar";
            lblSonTurnuvalar.Size = new Size(250, 32);
            lblSonTurnuvalar.TabIndex = 5;
            lblSonTurnuvalar.Text = "🕐 Son 10 Turnuva";
            // 
            // btnYenile
            // 
            btnYenile.BackColor = Color.FromArgb(52, 152, 219);
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnYenile.ForeColor = Color.White;
            btnYenile.Location = new Point(30, 690);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(150, 45);
            btnYenile.TabIndex = 6;
            btnYenile.Text = "🔄 Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // btnRaporAl
            // 
            btnRaporAl.BackColor = Color.FromArgb(46, 204, 113);
            btnRaporAl.FlatAppearance.BorderSize = 0;
            btnRaporAl.FlatStyle = FlatStyle.Flat;
            btnRaporAl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRaporAl.ForeColor = Color.White;
            btnRaporAl.Location = new Point(200, 690);
            btnRaporAl.Name = "btnRaporAl";
            btnRaporAl.Size = new Size(200, 45);
            btnRaporAl.TabIndex = 7;
            btnRaporAl.Text = "📄 Excel Raporu Al";
            btnRaporAl.UseVisualStyleBackColor = false;
            btnRaporAl.Click += btnRaporAl_Click;
            // 
            // UC_Raporlar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(29, 29, 29);
            Controls.Add(btnRaporAl);
            Controls.Add(btnYenile);
            Controls.Add(lblSonTurnuvalar);
            Controls.Add(dgvSonTurnuvalar);
            Controls.Add(lblGrafikBaslik);
            Controls.Add(chartTurnuvalar);
            Controls.Add(panelIstatistikler);
            Controls.Add(BaslikLabel);
            Name = "UC_Raporlar";
            Size = new Size(1660, 908);
            Load += UC_Raporlar_Load;
            panelIstatistikler.ResumeLayout(false);
            panelToplamOdul.ResumeLayout(false);
            panelAktifTurnuva.ResumeLayout(false);
            panelToplamTakim.ResumeLayout(false);
            panelToplamTurnuva.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartTurnuvalar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSonTurnuvalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label BaslikLabel;
        private Panel panelIstatistikler;
        private Panel panelToplamTurnuva;
        private Label lblToplamTurnuva;
        private Label lblToplamTurnuvaDeger;
        private Panel panelToplamTakim;
        private Label lblToplamTakimDeger;
        private Label lblToplamTakim;
        private Panel panelAktifTurnuva;
        private Label lblAktifTurnuvaDeger;
        private Label lblAktifTurnuva;
        private Panel panelToplamOdul;
        private Label lblToplamOdulDeger;
        private Label lblToplamOdul;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTurnuvalar;
        private Label lblGrafikBaslik;
        private DataGridView dgvSonTurnuvalar;
        private Label lblSonTurnuvalar;
        private Button btnYenile;
        private Button btnRaporAl;
    }
}