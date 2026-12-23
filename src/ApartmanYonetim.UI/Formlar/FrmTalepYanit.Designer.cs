namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmTalepYanit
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblKonu = new Label();
            lblGonderen = new Label();
            rtbTalep = new RichTextBox();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            lblYanit = new Label();
            txtYanit = new TextBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            SuspendLayout();
            // 
            // lblKonu
            // 
            lblKonu.AutoEllipsis = true;
            lblKonu.Font = new Font("Segoe UI Semibold", 11.25F);
            lblKonu.ForeColor = Color.FromArgb(31, 41, 55);
            lblKonu.Location = new Point(18, 16);
            lblKonu.Name = "lblKonu";
            lblKonu.Size = new Size(442, 24);
            lblKonu.TabIndex = 0;
            lblKonu.Text = "Konu";
            // 
            // lblGonderen
            // 
            lblGonderen.ForeColor = Color.FromArgb(91, 103, 115);
            lblGonderen.Location = new Point(18, 42);
            lblGonderen.Name = "lblGonderen";
            lblGonderen.Size = new Size(442, 20);
            lblGonderen.TabIndex = 1;
            lblGonderen.Text = "Gönderen";
            // 
            // rtbTalep
            // 
            rtbTalep.BackColor = Color.White;
            rtbTalep.BorderStyle = BorderStyle.None;
            rtbTalep.DetectUrls = false;
            rtbTalep.Location = new Point(20, 70);
            rtbTalep.Name = "rtbTalep";
            rtbTalep.ReadOnly = true;
            rtbTalep.Size = new Size(440, 96);
            rtbTalep.TabIndex = 2;
            rtbTalep.TabStop = false;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(18, 180);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 3;
            lblDurum.Text = "Yeni durum";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(20, 202);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(200, 25);
            cmbDurum.TabIndex = 4;
            // 
            // lblYanit
            // 
            lblYanit.AutoSize = true;
            lblYanit.Location = new Point(18, 240);
            lblYanit.Name = "lblYanit";
            lblYanit.TabIndex = 5;
            lblYanit.Text = "Yanıt";
            // 
            // txtYanit
            // 
            txtYanit.AcceptsReturn = true;
            txtYanit.Location = new Point(20, 262);
            txtYanit.MaxLength = 1000;
            txtYanit.Multiline = true;
            txtYanit.Name = "txtYanit";
            txtYanit.Size = new Size(440, 108);
            txtYanit.TabIndex = 6;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(236, 388);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.BackColor = Color.White;
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnVazgec.FlatStyle = FlatStyle.Flat;
            btnVazgec.ForeColor = Color.FromArgb(31, 41, 55);
            btnVazgec.Location = new Point(360, 388);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 8;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmTalepYanit
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            CancelButton = btnVazgec;
            ClientSize = new Size(480, 440);
            Controls.Add(lblKonu);
            Controls.Add(lblGonderen);
            Controls.Add(rtbTalep);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(lblYanit);
            Controls.Add(txtYanit);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTalepYanit";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Talebi Yanıtla";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKonu;
        private Label lblGonderen;
        private RichTextBox rtbTalep;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Label lblYanit;
        private TextBox txtYanit;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
