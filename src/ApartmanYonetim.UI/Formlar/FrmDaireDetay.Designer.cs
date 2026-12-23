namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmDaireDetay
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
            lblBlok = new Label();
            cmbBlok = new ComboBox();
            lblNo = new Label();
            nudNo = new NumericUpDown();
            lblKat = new Label();
            nudKat = new NumericUpDown();
            lblTip = new Label();
            cmbTip = new ComboBox();
            lblMetrekare = new Label();
            nudMetrekare = new NumericUpDown();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            ((System.ComponentModel.ISupportInitialize)nudNo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMetrekare).BeginInit();
            SuspendLayout();
            // 
            // lblBlok
            // 
            lblBlok.AutoSize = true;
            lblBlok.Location = new Point(18, 18);
            lblBlok.Name = "lblBlok";
            lblBlok.TabIndex = 0;
            lblBlok.Text = "Blok";
            // 
            // cmbBlok
            // 
            cmbBlok.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBlok.FormattingEnabled = true;
            cmbBlok.Location = new Point(20, 40);
            cmbBlok.Name = "cmbBlok";
            cmbBlok.Size = new Size(172, 25);
            cmbBlok.TabIndex = 1;
            // 
            // lblNo
            // 
            lblNo.AutoSize = true;
            lblNo.Location = new Point(206, 18);
            lblNo.Name = "lblNo";
            lblNo.TabIndex = 2;
            lblNo.Text = "Daire no";
            // 
            // nudNo
            // 
            nudNo.Location = new Point(208, 40);
            nudNo.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nudNo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudNo.Name = "nudNo";
            nudNo.Size = new Size(172, 25);
            nudNo.TabIndex = 3;
            nudNo.TextAlign = HorizontalAlignment.Right;
            nudNo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblKat
            // 
            lblKat.AutoSize = true;
            lblKat.Location = new Point(18, 78);
            lblKat.Name = "lblKat";
            lblKat.TabIndex = 4;
            lblKat.Text = "Kat";
            // 
            // nudKat
            // 
            nudKat.Location = new Point(20, 100);
            nudKat.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudKat.Name = "nudKat";
            nudKat.Size = new Size(172, 25);
            nudKat.TabIndex = 5;
            nudKat.TextAlign = HorizontalAlignment.Right;
            // 
            // lblTip
            // 
            lblTip.AutoSize = true;
            lblTip.Location = new Point(206, 78);
            lblTip.Name = "lblTip";
            lblTip.TabIndex = 6;
            lblTip.Text = "Daire tipi";
            // 
            // cmbTip
            // 
            cmbTip.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTip.FormattingEnabled = true;
            cmbTip.Location = new Point(208, 100);
            cmbTip.Name = "cmbTip";
            cmbTip.Size = new Size(172, 25);
            cmbTip.TabIndex = 7;
            // 
            // lblMetrekare
            // 
            lblMetrekare.AutoSize = true;
            lblMetrekare.Location = new Point(18, 138);
            lblMetrekare.Name = "lblMetrekare";
            lblMetrekare.TabIndex = 8;
            lblMetrekare.Text = "Metrekare";
            // 
            // nudMetrekare
            // 
            nudMetrekare.Location = new Point(20, 160);
            nudMetrekare.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMetrekare.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudMetrekare.Name = "nudMetrekare";
            nudMetrekare.Size = new Size(172, 25);
            nudMetrekare.TabIndex = 9;
            nudMetrekare.TextAlign = HorizontalAlignment.Right;
            nudMetrekare.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(206, 138);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 10;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(208, 160);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(172, 25);
            cmbDurum.TabIndex = 11;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(156, 210);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 12;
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
            btnVazgec.Location = new Point(280, 210);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 13;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmDaireDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            CancelButton = btnVazgec;
            ClientSize = new Size(400, 262);
            Controls.Add(lblBlok);
            Controls.Add(cmbBlok);
            Controls.Add(lblNo);
            Controls.Add(nudNo);
            Controls.Add(lblKat);
            Controls.Add(nudKat);
            Controls.Add(lblTip);
            Controls.Add(cmbTip);
            Controls.Add(lblMetrekare);
            Controls.Add(nudMetrekare);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDaireDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Daire Bilgileri";
            ((System.ComponentModel.ISupportInitialize)nudNo).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMetrekare).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBlok;
        private ComboBox cmbBlok;
        private Label lblNo;
        private NumericUpDown nudNo;
        private Label lblKat;
        private NumericUpDown nudKat;
        private Label lblTip;
        private ComboBox cmbTip;
        private Label lblMetrekare;
        private NumericUpDown nudMetrekare;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
