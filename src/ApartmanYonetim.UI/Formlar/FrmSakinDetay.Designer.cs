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
            lblTip = new DevExpress.XtraEditors.LabelControl();
            cmbTip = new DevExpress.XtraEditors.ComboBoxEdit();
            lblDaire = new DevExpress.XtraEditors.LabelControl();
            lueDaire = new DevExpress.XtraEditors.LookUpEdit();
            lblAd = new DevExpress.XtraEditors.LabelControl();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            lblSoyad = new DevExpress.XtraEditors.LabelControl();
            txtSoyad = new DevExpress.XtraEditors.TextEdit();
            lblTelefon = new DevExpress.XtraEditors.LabelControl();
            txtTelefon = new DevExpress.XtraEditors.TextEdit();
            lblEposta = new DevExpress.XtraEditors.LabelControl();
            txtEposta = new DevExpress.XtraEditors.TextEdit();
            lblGiris = new DevExpress.XtraEditors.LabelControl();
            dteGiris = new ApartmanYonetim.UI.Kontroller.TarihKutusu();
            lblTapuNo = new DevExpress.XtraEditors.LabelControl();
            txtTapuNo = new DevExpress.XtraEditors.TextEdit();
            lblSozlesme = new DevExpress.XtraEditors.LabelControl();
            dteSozlesme = new ApartmanYonetim.UI.Kontroller.TarihKutusu();
            lblNot = new DevExpress.XtraEditors.LabelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)cmbTip.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lueDaire.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dteGiris.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dteGiris.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTapuNo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dteSozlesme.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dteSozlesme.Properties.CalendarTimeProperties).BeginInit();
            SuspendLayout();
            // 
            // lblTip
            // 
            lblTip.Location = new Point(20, 19);
            lblTip.Name = "lblTip";
            lblTip.TabIndex = 0;
            lblTip.Text = "Sakin tipi";
            // 
            // cmbTip
            // 
            cmbTip.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbTip.Location = new Point(20, 40);
            cmbTip.Name = "cmbTip";
            cmbTip.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbTip.Size = new Size(212, 25);
            cmbTip.TabIndex = 1;
            cmbTip.SelectedIndexChanged += cmbTip_SelectedIndexChanged;
            // 
            // lblDaire
            // 
            lblDaire.Location = new Point(248, 19);
            lblDaire.Name = "lblDaire";
            lblDaire.TabIndex = 2;
            lblDaire.Text = "Daire";
            // 
            // lueDaire
            // 
            lueDaire.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lueDaire.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Etiket", "Daire", 90, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Tip", "Tip", 60, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DurumAdi", "Durum", 80, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near) });
            lueDaire.Location = new Point(248, 40);
            lueDaire.Name = "lueDaire";
            lueDaire.Properties.DisplayMember = "Etiket";
            lueDaire.Properties.NullText = "";
            lueDaire.Properties.PopupWidth = 300;
            lueDaire.Properties.ValueMember = "Id";
            lueDaire.Size = new Size(212, 25);
            lueDaire.TabIndex = 3;
            // 
            // lblAd
            // 
            lblAd.Location = new Point(20, 79);
            lblAd.Name = "lblAd";
            lblAd.TabIndex = 4;
            lblAd.Text = "Ad";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(20, 100);
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 50;
            txtAd.Size = new Size(212, 25);
            txtAd.TabIndex = 5;
            // 
            // lblSoyad
            // 
            lblSoyad.Location = new Point(248, 79);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.TabIndex = 6;
            lblSoyad.Text = "Soyad";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(248, 100);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Properties.MaxLength = 50;
            txtSoyad.Size = new Size(212, 25);
            txtSoyad.TabIndex = 7;
            // 
            // lblTelefon
            // 
            lblTelefon.Location = new Point(20, 139);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.TabIndex = 8;
            lblTelefon.Text = "Telefon (0 ile başlayan 11 hane)";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(20, 160);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Properties.MaxLength = 20;
            txtTelefon.Size = new Size(212, 25);
            txtTelefon.TabIndex = 9;
            // 
            // lblEposta
            // 
            lblEposta.Location = new Point(248, 139);
            lblEposta.Name = "lblEposta";
            lblEposta.TabIndex = 10;
            lblEposta.Text = "E-posta (isteğe bağlı)";
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(248, 160);
            txtEposta.Name = "txtEposta";
            txtEposta.Properties.MaxLength = 100;
            txtEposta.Size = new Size(212, 25);
            txtEposta.TabIndex = 11;
            // 
            // lblGiris
            // 
            lblGiris.Location = new Point(20, 199);
            lblGiris.Name = "lblGiris";
            lblGiris.TabIndex = 12;
            lblGiris.Text = "Giriş tarihi";
            // 
            // dteGiris
            // 
            dteGiris.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteGiris.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteGiris.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.DateTimeMaskManager));
            dteGiris.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
            dteGiris.Properties.MaskSettings.Set("useAdvancingCaret", true);
            dteGiris.EditValue = null;
            dteGiris.Location = new Point(20, 220);
            dteGiris.Name = "dteGiris";
            dteGiris.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            dteGiris.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            dteGiris.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteGiris.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            dteGiris.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteGiris.Size = new Size(212, 25);
            dteGiris.TabIndex = 13;
            // 
            // lblTapuNo
            // 
            lblTapuNo.Location = new Point(248, 199);
            lblTapuNo.Name = "lblTapuNo";
            lblTapuNo.TabIndex = 14;
            lblTapuNo.Text = "Tapu no (isteğe bağlı)";
            // 
            // txtTapuNo
            // 
            txtTapuNo.Location = new Point(248, 220);
            txtTapuNo.Name = "txtTapuNo";
            txtTapuNo.Properties.MaxLength = 30;
            txtTapuNo.Size = new Size(212, 25);
            txtTapuNo.TabIndex = 15;
            // 
            // lblSozlesme
            // 
            lblSozlesme.Location = new Point(248, 199);
            lblSozlesme.Name = "lblSozlesme";
            lblSozlesme.TabIndex = 16;
            lblSozlesme.Text = "Sözleşme bitişi (isteğe bağlı)";
            // 
            // dteSozlesme
            // 
            dteSozlesme.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteSozlesme.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteSozlesme.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.DateTimeMaskManager));
            dteSozlesme.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
            dteSozlesme.Properties.MaskSettings.Set("useAdvancingCaret", true);
            dteSozlesme.EditValue = null;
            dteSozlesme.Location = new Point(248, 220);
            dteSozlesme.Name = "dteSozlesme";
            dteSozlesme.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            dteSozlesme.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            dteSozlesme.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteSozlesme.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            dteSozlesme.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteSozlesme.Properties.NullText = "Belirtilmedi";
            dteSozlesme.Size = new Size(212, 25);
            dteSozlesme.TabIndex = 17;
            // 
            // lblNot
            // 
            lblNot.Appearance.Font = new Font("Segoe UI", 9F);
            lblNot.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblNot.Appearance.Options.UseFont = true;
            lblNot.Appearance.Options.UseForeColor = true;
            lblNot.Appearance.Options.UseTextOptions = true;
            lblNot.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblNot.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblNot.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblNot.Location = new Point(20, 265);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(442, 40);
            lblNot.TabIndex = 18;
            lblNot.Text = "Dairede hem ev sahibi hem kiracı kayıtlıysa aidat kiracıya yazılır.";
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(236, 330);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 19;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(360, 330);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 20;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmSakinDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(480, 382);
            Controls.Add(lblTip);
            Controls.Add(cmbTip);
            Controls.Add(lblDaire);
            Controls.Add(lueDaire);
            Controls.Add(lblAd);
            Controls.Add(txtAd);
            Controls.Add(lblSoyad);
            Controls.Add(txtSoyad);
            Controls.Add(lblTelefon);
            Controls.Add(txtTelefon);
            Controls.Add(lblEposta);
            Controls.Add(txtEposta);
            Controls.Add(lblGiris);
            Controls.Add(dteGiris);
            Controls.Add(lblTapuNo);
            Controls.Add(txtTapuNo);
            Controls.Add(lblSozlesme);
            Controls.Add(dteSozlesme);
            Controls.Add(lblNot);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSakinDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sakin Bilgileri";
            ((System.ComponentModel.ISupportInitialize)cmbTip.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lueDaire.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dteGiris.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dteGiris.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTapuNo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dteSozlesme.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dteSozlesme.Properties.CalendarTimeProperties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTip;
        private DevExpress.XtraEditors.ComboBoxEdit cmbTip;
        private DevExpress.XtraEditors.LabelControl lblDaire;
        private DevExpress.XtraEditors.LookUpEdit lueDaire;
        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl lblSoyad;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.LabelControl lblTelefon;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.LabelControl lblEposta;
        private DevExpress.XtraEditors.TextEdit txtEposta;
        private DevExpress.XtraEditors.LabelControl lblGiris;
        private ApartmanYonetim.UI.Kontroller.TarihKutusu dteGiris;
        private DevExpress.XtraEditors.LabelControl lblTapuNo;
        private DevExpress.XtraEditors.TextEdit txtTapuNo;
        private DevExpress.XtraEditors.LabelControl lblSozlesme;
        private ApartmanYonetim.UI.Kontroller.TarihKutusu dteSozlesme;
        private DevExpress.XtraEditors.LabelControl lblNot;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
