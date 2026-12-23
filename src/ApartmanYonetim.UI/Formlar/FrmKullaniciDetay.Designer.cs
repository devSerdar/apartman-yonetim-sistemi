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
            lblRol = new DevExpress.XtraEditors.LabelControl();
            cmbRol = new DevExpress.XtraEditors.ComboBoxEdit();
            lblSakin = new DevExpress.XtraEditors.LabelControl();
            lueSakin = new DevExpress.XtraEditors.LookUpEdit();
            lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
            txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            lblParola = new DevExpress.XtraEditors.LabelControl();
            txtParola = new DevExpress.XtraEditors.TextEdit();
            chkAktif = new DevExpress.XtraEditors.CheckEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)cmbRol.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lueSakin.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblRol
            // 
            lblRol.Location = new Point(20, 19);
            lblRol.Name = "lblRol";
            lblRol.TabIndex = 0;
            lblRol.Text = "Rol";
            // 
            // cmbRol
            // 
            cmbRol.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbRol.Location = new Point(20, 40);
            cmbRol.Name = "cmbRol";
            cmbRol.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbRol.Size = new Size(360, 25);
            cmbRol.TabIndex = 1;
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
            // 
            // lblSakin
            // 
            lblSakin.Location = new Point(20, 79);
            lblSakin.Name = "lblSakin";
            lblSakin.TabIndex = 2;
            lblSakin.Text = "Bağlı sakin";
            // 
            // lueSakin
            // 
            lueSakin.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lueSakin.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Ad soyad", 120, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DaireEtiketi", "Daire", 80, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Unvan", "Tip", 70, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near) });
            lueSakin.Location = new Point(20, 100);
            lueSakin.Name = "lueSakin";
            lueSakin.Properties.DisplayMember = "AdSoyad";
            lueSakin.Properties.NullText = "";
            lueSakin.Properties.PopupWidth = 360;
            lueSakin.Properties.ValueMember = "Id";
            lueSakin.Size = new Size(360, 25);
            lueSakin.TabIndex = 3;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.Location = new Point(20, 139);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.TabIndex = 4;
            lblKullaniciAdi.Text = "Kullanıcı adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(20, 160);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Properties.MaxLength = 30;
            txtKullaniciAdi.Size = new Size(360, 25);
            txtKullaniciAdi.TabIndex = 5;
            // 
            // lblParola
            // 
            lblParola.Location = new Point(20, 199);
            lblParola.Name = "lblParola";
            lblParola.TabIndex = 6;
            lblParola.Text = "Parola (en az 6 karakter)";
            // 
            // txtParola
            // 
            txtParola.Location = new Point(20, 220);
            txtParola.Name = "txtParola";
            txtParola.Properties.MaxLength = 100;
            txtParola.Properties.UseSystemPasswordChar = true;
            txtParola.Size = new Size(360, 25);
            txtParola.TabIndex = 7;
            // 
            // chkAktif
            // 
            chkAktif.EditValue = true;
            chkAktif.Location = new Point(20, 254);
            chkAktif.Name = "chkAktif";
            chkAktif.Properties.Caption = "Hesap aktif";
            chkAktif.Size = new Size(230, 25);
            chkAktif.TabIndex = 8;
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(156, 282);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 9;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(280, 282);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 10;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmKullaniciDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(400, 334);
            Controls.Add(lblRol);
            Controls.Add(cmbRol);
            Controls.Add(lblSakin);
            Controls.Add(lueSakin);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblParola);
            Controls.Add(txtParola);
            Controls.Add(chkAktif);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmKullaniciDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kullanıcı Hesabı";
            ((System.ComponentModel.ISupportInitialize)cmbRol.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lueSakin.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblRol;
        private DevExpress.XtraEditors.ComboBoxEdit cmbRol;
        private DevExpress.XtraEditors.LabelControl lblSakin;
        private DevExpress.XtraEditors.LookUpEdit lueSakin;
        private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
        private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
        private DevExpress.XtraEditors.LabelControl lblParola;
        private DevExpress.XtraEditors.TextEdit txtParola;
        private DevExpress.XtraEditors.CheckEdit chkAktif;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
