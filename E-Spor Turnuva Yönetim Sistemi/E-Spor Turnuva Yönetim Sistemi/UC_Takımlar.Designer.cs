namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class UC_Takımlar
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            BaslikLabel = new Label();
            TakimDataGridView = new DataGridView();
            PanelUst = new Panel();
            lblAra = new Label();
            txtAra = new TextBox();
            btnYenile = new Button();
            btnSil = new Button();
            btnDuzenle = new Button();
            btnYeniEkle = new Button();
            ((System.ComponentModel.ISupportInitialize)TakimDataGridView).BeginInit();
            PanelUst.SuspendLayout();
            SuspendLayout();
            // 
            // BaslikLabel
            // 
            BaslikLabel.AutoSize = true;
            BaslikLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            BaslikLabel.ForeColor = Color.White;
            BaslikLabel.Location = new Point(30, 20);
            BaslikLabel.Name = "BaslikLabel";
            BaslikLabel.Size = new Size(340, 54);
            BaslikLabel.TabIndex = 0;
            BaslikLabel.Text = "Takım Yönetimi";
            // 
            // TakimDataGridView
            // 
            TakimDataGridView.AllowUserToAddRows = false;
            TakimDataGridView.AllowUserToDeleteRows = false;
            TakimDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TakimDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            TakimDataGridView.BackgroundColor = Color.FromArgb(45, 45, 45);
            TakimDataGridView.BorderStyle = BorderStyle.None;
            TakimDataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(142, 68, 173);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(142, 68, 173);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            TakimDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            TakimDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(60, 60, 60);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(100, 100, 100);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            TakimDataGridView.DefaultCellStyle = dataGridViewCellStyle2;
            TakimDataGridView.EnableHeadersVisualStyles = false;
            TakimDataGridView.GridColor = Color.FromArgb(80, 80, 80);
            TakimDataGridView.Location = new Point(30, 220);
            TakimDataGridView.MultiSelect = false;
            TakimDataGridView.Name = "TakimDataGridView";
            TakimDataGridView.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(142, 68, 173);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            TakimDataGridView.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            TakimDataGridView.RowHeadersVisible = false;
            TakimDataGridView.RowHeadersWidth = 51;
            TakimDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            TakimDataGridView.Size = new Size(1600, 640);
            TakimDataGridView.TabIndex = 1;
            // 
            // PanelUst
            // 
            PanelUst.Controls.Add(lblAra);
            PanelUst.Controls.Add(txtAra);
            PanelUst.Controls.Add(btnYenile);
            PanelUst.Controls.Add(btnSil);
            PanelUst.Controls.Add(btnDuzenle);
            PanelUst.Controls.Add(btnYeniEkle);
            PanelUst.Location = new Point(30, 90);
            PanelUst.Name = "PanelUst";
            PanelUst.Size = new Size(1600, 110);
            PanelUst.TabIndex = 2;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAra.ForeColor = Color.White;
            lblAra.Location = new Point(320, 75);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(35, 23);
            lblAra.TabIndex = 5;
            lblAra.Text = "🔍";
            // 
            // txtAra
            // 
            txtAra.Font = new Font("Segoe UI", 11F);
            txtAra.Location = new Point(10, 70);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Takım adı ile ara...";
            txtAra.Size = new Size(300, 32);
            txtAra.TabIndex = 4;
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // btnYenile
            // 
            btnYenile.BackColor = Color.FromArgb(52, 152, 219);
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnYenile.ForeColor = Color.White;
            btnYenile.Location = new Point(490, 10);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(110, 45);
            btnYenile.TabIndex = 3;
            btnYenile.Text = "🔄 Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(231, 76, 60);
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(330, 10);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(140, 45);
            btnSil.TabIndex = 2;
            btnSil.Text = "🗑️ Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.BackColor = Color.FromArgb(243, 156, 18);
            btnDuzenle.FlatAppearance.BorderSize = 0;
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDuzenle.ForeColor = Color.White;
            btnDuzenle.Location = new Point(170, 10);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(140, 45);
            btnDuzenle.TabIndex = 1;
            btnDuzenle.Text = "✏️ Düzenle";
            btnDuzenle.UseVisualStyleBackColor = false;
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnYeniEkle
            // 
            btnYeniEkle.BackColor = Color.FromArgb(46, 204, 113);
            btnYeniEkle.FlatAppearance.BorderSize = 0;
            btnYeniEkle.FlatStyle = FlatStyle.Flat;
            btnYeniEkle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnYeniEkle.ForeColor = Color.White;
            btnYeniEkle.Location = new Point(10, 10);
            btnYeniEkle.Name = "btnYeniEkle";
            btnYeniEkle.Size = new Size(140, 45);
            btnYeniEkle.TabIndex = 0;
            btnYeniEkle.Text = "➕ Yeni Ekle";
            btnYeniEkle.UseVisualStyleBackColor = false;
            btnYeniEkle.Click += btnYeniEkle_Click;
            // 
            // UC_Takımlar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(29, 29, 29);
            Controls.Add(PanelUst);
            Controls.Add(TakimDataGridView);
            Controls.Add(BaslikLabel);
            Name = "UC_Takımlar";
            Size = new Size(1660, 908);
            Load += UC_Takımlar_Load;
            ((System.ComponentModel.ISupportInitialize)TakimDataGridView).EndInit();
            PanelUst.ResumeLayout(false);
            PanelUst.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label BaslikLabel;
        private DataGridView TakimDataGridView;
        private Panel PanelUst;
        private Button btnYeniEkle;
        private Button btnDuzenle;
        private Button btnSil;
        private Button btnYenile;
        private TextBox txtAra;
        private Label lblAra;
    }
}