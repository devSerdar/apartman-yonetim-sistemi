namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmAyarlar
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
            lblApartmanAdi = new Label();
            txtApartmanAdi = new TextBox();
            lblAdres = new Label();
            txtAdres = new TextBox();
            lblAidat = new Label();
            nudAidat = new NumericUpDown();
            lblGun = new Label();
            nudGun = new NumericUpDown();
            lblOran = new Label();
            nudOran = new NumericUpDown();
            lblNot = new Label();
            btnKaydet = new Button();
            btnVazgec = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAidat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGun).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudOran).BeginInit();
            SuspendLayout();
            // 
            // lblApartmanAdi
            // 
            lblApartmanAdi.AutoSize = true;
            lblApartmanAdi.Location = new Point(18, 18);
            lblApartmanAdi.Name = "lblApartmanAdi";
            lblApartmanAdi.TabIndex = 0;
            lblApartmanAdi.Text = "Apartman adı";
            // 
            // txtApartmanAdi
            // 
            txtApartmanAdi.Location = new Point(20, 40);
            txtApartmanAdi.MaxLength = 100;
            txtApartmanAdi.Name = "txtApartmanAdi";
            txtApartmanAdi.Size = new Size(400, 25);
            txtApartmanAdi.TabIndex = 1;
            // 
            // lblAdres
            // 
            lblAdres.AutoSize = true;
            lblAdres.Location = new Point(18, 78);
            lblAdres.Name = "lblAdres";
            lblAdres.TabIndex = 2;
            lblAdres.Text = "Adres";
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(20, 100);
            txtAdres.MaxLength = 200;
            txtAdres.Multiline = true;
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(400, 52);
            txtAdres.TabIndex = 3;
            // 
            // lblAidat
            // 
            lblAidat.AutoSize = true;
            lblAidat.Location = new Point(18, 166);
            lblAidat.Name = "lblAidat";
            lblAidat.TabIndex = 4;
            lblAidat.Text = "Aylık aidat (₺)";
            // 
            // nudAidat
            // 
            nudAidat.DecimalPlaces = 2;
            nudAidat.Location = new Point(20, 188);
            nudAidat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudAidat.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAidat.Name = "nudAidat";
            nudAidat.Size = new Size(124, 25);
            nudAidat.TabIndex = 5;
            nudAidat.TextAlign = HorizontalAlignment.Right;
            nudAidat.ThousandsSeparator = true;
            nudAidat.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // lblGun
            // 
            lblGun.AutoSize = true;
            lblGun.Location = new Point(156, 166);
            lblGun.Name = "lblGun";
            lblGun.TabIndex = 6;
            lblGun.Text = "Son ödeme günü";
            // 
            // nudGun
            // 
            nudGun.Location = new Point(158, 188);
            nudGun.Maximum = new decimal(new int[] { 28, 0, 0, 0 });
            nudGun.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudGun.Name = "nudGun";
            nudGun.Size = new Size(124, 25);
            nudGun.TabIndex = 7;
            nudGun.TextAlign = HorizontalAlignment.Right;
            nudGun.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // lblOran
            // 
            lblOran.AutoSize = true;
            lblOran.Location = new Point(294, 166);
            lblOran.Name = "lblOran";
            lblOran.TabIndex = 8;
            lblOran.Text = "Aylık gecikme (%)";
            // 
            // nudOran
            // 
            nudOran.DecimalPlaces = 2;
            nudOran.Location = new Point(296, 188);
            nudOran.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nudOran.Name = "nudOran";
            nudOran.Size = new Size(124, 25);
            nudOran.TabIndex = 9;
            nudOran.TextAlign = HorizontalAlignment.Right;
            nudOran.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblNot
            // 
            lblNot.Font = new Font("Segoe UI", 9F);
            lblNot.ForeColor = Color.FromArgb(91, 103, 115);
            lblNot.Location = new Point(18, 228);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(402, 72);
            lblNot.TabIndex = 10;
            lblNot.Text = "Yeni aidat tutarı ve son ödeme günü bundan sonraki tahakkuklarda geçerli olur. Gecikme oranı ödenmemiş tüm borçlara uygulanır (Kat Mülkiyeti Kanunu md. 20: aylık %5).";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(196, 320);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 11;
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
            btnVazgec.Location = new Point(320, 320);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 12;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmAyarlar
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            CancelButton = btnVazgec;
            ClientSize = new Size(440, 372);
            Controls.Add(lblApartmanAdi);
            Controls.Add(txtApartmanAdi);
            Controls.Add(lblAdres);
            Controls.Add(txtAdres);
            Controls.Add(lblAidat);
            Controls.Add(nudAidat);
            Controls.Add(lblGun);
            Controls.Add(nudGun);
            Controls.Add(lblOran);
            Controls.Add(nudOran);
            Controls.Add(lblNot);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAyarlar";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Apartman ve Aidat Ayarları";
            ((System.ComponentModel.ISupportInitialize)nudAidat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGun).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudOran).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblApartmanAdi;
        private TextBox txtApartmanAdi;
        private Label lblAdres;
        private TextBox txtAdres;
        private Label lblAidat;
        private NumericUpDown nudAidat;
        private Label lblGun;
        private NumericUpDown nudGun;
        private Label lblOran;
        private NumericUpDown nudOran;
        private Label lblNot;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
