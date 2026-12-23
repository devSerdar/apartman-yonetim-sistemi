namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmSakinDetay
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
            lblTip = new Label();
            cmbTip = new ComboBox();
            lblDaire = new Label();
            cmbDaire = new ComboBox();
            lblAd = new Label();
            txtAd = new TextBox();
            lblSoyad = new Label();
            txtSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblGiris = new Label();
            dtpGiris = new DateTimePicker();
            lblTapuNo = new Label();
            txtTapuNo = new TextBox();
            lblSozlesme = new Label();
            dtpSozlesme = new DateTimePicker();
            lblNot = new Label();
            btnKaydet = new Button();
            btnVazgec = new Button();
            SuspendLayout();
            // 
            // lblTip
            // 
            lblTip.AutoSize = true;
            lblTip.Location = new Point(18, 18);
            lblTip.Name = "lblTip";
            lblTip.TabIndex = 0;
            lblTip.Text = "Sakin tipi";
            // 
            // cmbTip
            // 
            cmbTip.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTip.FormattingEnabled = true;
            cmbTip.Location = new Point(20, 40);
            cmbTip.Name = "cmbTip";
            cmbTip.Size = new Size(212, 25);
            cmbTip.TabIndex = 1;
            cmbTip.SelectedIndexChanged += cmbTip_SelectedIndexChanged;
            // 
            // lblDaire
            // 
            lblDaire.AutoSize = true;
            lblDaire.Location = new Point(246, 18);
            lblDaire.Name = "lblDaire";
            lblDaire.TabIndex = 2;
            lblDaire.Text = "Daire";
            // 
            // cmbDaire
            // 
            cmbDaire.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDaire.FormattingEnabled = true;
            cmbDaire.Location = new Point(248, 40);
            cmbDaire.Name = "cmbDaire";
            cmbDaire.Size = new Size(212, 25);
            cmbDaire.TabIndex = 3;
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(18, 78);
            lblAd.Name = "lblAd";
            lblAd.TabIndex = 4;
            lblAd.Text = "Ad";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(20, 100);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(212, 25);
            txtAd.TabIndex = 5;
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(246, 78);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.TabIndex = 6;
            lblSoyad.Text = "Soyad";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(248, 100);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(212, 25);
            txtSoyad.TabIndex = 7;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(18, 138);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.TabIndex = 8;
            lblTelefon.Text = "Telefon (0 ile başlayan 11 hane)";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(20, 160);
            txtTelefon.MaxLength = 20;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(212, 25);
            txtTelefon.TabIndex = 9;
            // 
            // lblEposta
            // 
            lblEposta.AutoSize = true;
            lblEposta.Location = new Point(246, 138);
            lblEposta.Name = "lblEposta";
            lblEposta.TabIndex = 10;
            lblEposta.Text = "E-posta (isteğe bağlı)";
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(248, 160);
            txtEposta.MaxLength = 100;
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(212, 25);
            txtEposta.TabIndex = 11;
            // 
            // lblGiris
            // 
            lblGiris.AutoSize = true;
            lblGiris.Location = new Point(18, 198);
            lblGiris.Name = "lblGiris";
            lblGiris.TabIndex = 12;
            lblGiris.Text = "Giriş tarihi";
            // 
            // dtpGiris
            // 
            dtpGiris.CustomFormat = "dd.MM.yyyy";
            dtpGiris.Format = DateTimePickerFormat.Custom;
            dtpGiris.Location = new Point(20, 220);
            dtpGiris.Name = "dtpGiris";
            dtpGiris.Size = new Size(212, 25);
            dtpGiris.TabIndex = 13;
            // 
            // lblTapuNo
            // 
            lblTapuNo.AutoSize = true;
            lblTapuNo.Location = new Point(246, 198);
            lblTapuNo.Name = "lblTapuNo";
            lblTapuNo.TabIndex = 14;
            lblTapuNo.Text = "Tapu no (isteğe bağlı)";
            // 
            // txtTapuNo
            // 
            txtTapuNo.Location = new Point(248, 220);
            txtTapuNo.MaxLength = 30;
            txtTapuNo.Name = "txtTapuNo";
            txtTapuNo.Size = new Size(212, 25);
            txtTapuNo.TabIndex = 15;
            // 
            // lblSozlesme
            // 
            lblSozlesme.AutoSize = true;
            lblSozlesme.Location = new Point(246, 198);
            lblSozlesme.Name = "lblSozlesme";
            lblSozlesme.TabIndex = 16;
            lblSozlesme.Text = "Sözleşme bitişi (varsa işaretleyin)";
            // 
            // dtpSozlesme
            // 
            dtpSozlesme.Checked = false;
            dtpSozlesme.CustomFormat = "dd.MM.yyyy";
            dtpSozlesme.Format = DateTimePickerFormat.Custom;
            dtpSozlesme.Location = new Point(248, 220);
            dtpSozlesme.Name = "dtpSozlesme";
            dtpSozlesme.ShowCheckBox = true;
            dtpSozlesme.Size = new Size(212, 25);
            dtpSozlesme.TabIndex = 17;
            // 
            // lblNot
            // 
            lblNot.Font = new Font("Segoe UI", 9F);
            lblNot.ForeColor = Color.FromArgb(91, 103, 115);
            lblNot.Location = new Point(18, 264);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(442, 40);
            lblNot.TabIndex = 18;
            lblNot.Text = "Dairede hem ev sahibi hem kiracı kayıtlıysa aidat kiracıya yazılır.";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(236, 330);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 19;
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
            btnVazgec.Location = new Point(360, 330);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 20;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmSakinDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            CancelButton = btnVazgec;
            ClientSize = new Size(480, 382);
            Controls.Add(lblTip);
            Controls.Add(cmbTip);
            Controls.Add(lblDaire);
            Controls.Add(cmbDaire);
            Controls.Add(lblAd);
            Controls.Add(txtAd);
            Controls.Add(lblSoyad);
            Controls.Add(txtSoyad);
            Controls.Add(lblTelefon);
            Controls.Add(txtTelefon);
            Controls.Add(lblEposta);
            Controls.Add(txtEposta);
            Controls.Add(lblGiris);
            Controls.Add(dtpGiris);
            Controls.Add(lblTapuNo);
            Controls.Add(txtTapuNo);
            Controls.Add(lblSozlesme);
            Controls.Add(dtpSozlesme);
            Controls.Add(lblNot);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSakinDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sakin Bilgileri";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTip;
        private ComboBox cmbTip;
        private Label lblDaire;
        private ComboBox cmbDaire;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblSoyad;
        private TextBox txtSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblGiris;
        private DateTimePicker dtpGiris;
        private Label lblTapuNo;
        private TextBox txtTapuNo;
        private Label lblSozlesme;
        private DateTimePicker dtpSozlesme;
        private Label lblNot;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
