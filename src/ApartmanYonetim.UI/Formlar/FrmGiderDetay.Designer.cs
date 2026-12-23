namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmGiderDetay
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
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            lblTutar = new Label();
            nudTutar = new NumericUpDown();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            ((System.ComponentModel.ISupportInitialize)nudTutar).BeginInit();
            SuspendLayout();
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(18, 18);
            lblKategori.Name = "lblKategori";
            lblKategori.TabIndex = 0;
            lblKategori.Text = "Kategori";
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(20, 40);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(360, 25);
            cmbKategori.TabIndex = 1;
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(18, 78);
            lblTarih.Name = "lblTarih";
            lblTarih.TabIndex = 2;
            lblTarih.Text = "Tarih";
            // 
            // dtpTarih
            // 
            dtpTarih.CustomFormat = "dd.MM.yyyy";
            dtpTarih.Format = DateTimePickerFormat.Custom;
            dtpTarih.Location = new Point(20, 100);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(172, 25);
            dtpTarih.TabIndex = 3;
            // 
            // lblTutar
            // 
            lblTutar.AutoSize = true;
            lblTutar.Location = new Point(206, 78);
            lblTutar.Name = "lblTutar";
            lblTutar.TabIndex = 4;
            lblTutar.Text = "Tutar (₺)";
            // 
            // nudTutar
            // 
            nudTutar.DecimalPlaces = 2;
            nudTutar.Location = new Point(208, 100);
            nudTutar.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudTutar.Name = "nudTutar";
            nudTutar.Size = new Size(172, 25);
            nudTutar.TabIndex = 5;
            nudTutar.TextAlign = HorizontalAlignment.Right;
            nudTutar.ThousandsSeparator = true;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(18, 138);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 6;
            lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(20, 160);
            txtAciklama.MaxLength = 200;
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(360, 64);
            txtAciklama.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(156, 248);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 8;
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
            btnVazgec.Location = new Point(280, 248);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 9;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmGiderDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            CancelButton = btnVazgec;
            ClientSize = new Size(400, 300);
            Controls.Add(lblKategori);
            Controls.Add(cmbKategori);
            Controls.Add(lblTarih);
            Controls.Add(dtpTarih);
            Controls.Add(lblTutar);
            Controls.Add(nudTutar);
            Controls.Add(lblAciklama);
            Controls.Add(txtAciklama);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGiderDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gider Bilgileri";
            ((System.ComponentModel.ISupportInitialize)nudTutar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKategori;
        private ComboBox cmbKategori;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Label lblTutar;
        private NumericUpDown nudTutar;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
