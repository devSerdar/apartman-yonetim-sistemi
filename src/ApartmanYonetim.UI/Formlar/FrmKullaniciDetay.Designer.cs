namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmKullaniciDetay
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
            lblRol = new Label();
            cmbRol = new ComboBox();
            lblSakin = new Label();
            cmbSakin = new ComboBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblParola = new Label();
            txtParola = new TextBox();
            chkAktif = new CheckBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            SuspendLayout();
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(18, 18);
            lblRol.Name = "lblRol";
            lblRol.TabIndex = 0;
            lblRol.Text = "Rol";
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(20, 40);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(360, 25);
            cmbRol.TabIndex = 1;
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
            // 
            // lblSakin
            // 
            lblSakin.AutoSize = true;
            lblSakin.Location = new Point(18, 78);
            lblSakin.Name = "lblSakin";
            lblSakin.TabIndex = 2;
            lblSakin.Text = "Bağlı sakin";
            // 
            // cmbSakin
            // 
            cmbSakin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSakin.FormattingEnabled = true;
            cmbSakin.Location = new Point(20, 100);
            cmbSakin.Name = "cmbSakin";
            cmbSakin.Size = new Size(360, 25);
            cmbSakin.TabIndex = 3;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(18, 138);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.TabIndex = 4;
            lblKullaniciAdi.Text = "Kullanıcı adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(20, 160);
            txtKullaniciAdi.MaxLength = 30;
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(360, 25);
            txtKullaniciAdi.TabIndex = 5;
            // 
            // lblParola
            // 
            lblParola.AutoSize = true;
            lblParola.Location = new Point(18, 198);
            lblParola.Name = "lblParola";
            lblParola.TabIndex = 6;
            lblParola.Text = "Parola (en az 6 karakter)";
            // 
            // txtParola
            // 
            txtParola.Location = new Point(20, 220);
            txtParola.MaxLength = 100;
            txtParola.Name = "txtParola";
            txtParola.Size = new Size(360, 25);
            txtParola.TabIndex = 7;
            txtParola.UseSystemPasswordChar = true;
            // 
            // chkAktif
            // 
            chkAktif.AutoSize = true;
            chkAktif.CheckState = CheckState.Checked;
            chkAktif.Checked = true;
            chkAktif.Location = new Point(20, 254);
            chkAktif.Name = "chkAktif";
            chkAktif.TabIndex = 8;
            chkAktif.Text = "Hesap aktif";
            chkAktif.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(156, 282);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 9;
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
            btnVazgec.Location = new Point(280, 282);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 10;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmKullaniciDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            CancelButton = btnVazgec;
            ClientSize = new Size(400, 334);
            Controls.Add(lblRol);
            Controls.Add(cmbRol);
            Controls.Add(lblSakin);
            Controls.Add(cmbSakin);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblParola);
            Controls.Add(txtParola);
            Controls.Add(chkAktif);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmKullaniciDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kullanıcı Hesabı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRol;
        private ComboBox cmbRol;
        private Label lblSakin;
        private ComboBox cmbSakin;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblParola;
        private TextBox txtParola;
        private CheckBox chkAktif;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
