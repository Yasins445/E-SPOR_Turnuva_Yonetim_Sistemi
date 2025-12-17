namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class UC_Anasayfa
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            HosgeldinLabel = new Label();
            TarihLabel = new Label();
            TurnuvaFlowPanel = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // HosgeldinLabel
            // 
            HosgeldinLabel.AutoSize = true;
            HosgeldinLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            HosgeldinLabel.ForeColor = Color.White;
            HosgeldinLabel.Location = new Point(47, 36);
            HosgeldinLabel.Name = "HosgeldinLabel";
            HosgeldinLabel.Size = new Size(257, 54);
            HosgeldinLabel.TabIndex = 0;
            HosgeldinLabel.Text = "Hoşgeldiniz!";
            // 
            // TarihLabel
            // 
            TarihLabel.AutoSize = true;
            TarihLabel.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            TarihLabel.ForeColor = Color.LightGray;
            TarihLabel.Location = new Point(1403, 54);
            TarihLabel.Name = "TarihLabel";
            TarihLabel.Size = new Size(236, 32);
            TarihLabel.TabIndex = 1;
            TarihLabel.Text = "17 Kasım 2024, Pazar";
            // 
            // TurnuvaFlowPanel
            // 
            TurnuvaFlowPanel.Anchor = AnchorStyles.None;
            TurnuvaFlowPanel.Location = new Point(82, 279);
            TurnuvaFlowPanel.Name = "TurnuvaFlowPanel";
            TurnuvaFlowPanel.Size = new Size(1506, 599);
            TurnuvaFlowPanel.TabIndex = 2;
            // 
            // UC_Anasayfa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(29, 29, 29);
            Controls.Add(TurnuvaFlowPanel);
            Controls.Add(TarihLabel);
            Controls.Add(HosgeldinLabel);
            Name = "UC_Anasayfa";
            Size = new Size(1660, 908);
            Load += UC_Anasayfa_Load;
            ResumeLayout(false);
            PerformLayout();
        }





        #endregion

        private Label HosgeldinLabel;
        private Label TarihLabel;
        private FlowLayoutPanel TurnuvaFlowPanel;
    }
}