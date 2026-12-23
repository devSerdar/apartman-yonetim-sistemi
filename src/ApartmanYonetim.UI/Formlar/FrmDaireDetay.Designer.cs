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
            lblBlok = new DevExpress.XtraEditors.LabelControl();
            lueBlok = new DevExpress.XtraEditors.LookUpEdit();
            lblNo = new DevExpress.XtraEditors.LabelControl();
            spnNo = new DevExpress.XtraEditors.SpinEdit();
            lblKat = new DevExpress.XtraEditors.LabelControl();
            spnKat = new DevExpress.XtraEditors.SpinEdit();
            lblTip = new DevExpress.XtraEditors.LabelControl();
            cmbTip = new DevExpress.XtraEditors.ComboBoxEdit();
            lblMetrekare = new DevExpress.XtraEditors.LabelControl();
            spnMetrekare = new DevExpress.XtraEditors.SpinEdit();
            lblDurum = new DevExpress.XtraEditors.LabelControl();
            cmbDurum = new DevExpress.XtraEditors.ComboBoxEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)lueBlok.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnNo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnKat.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbTip.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnMetrekare.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblBlok
            // 
            lblBlok.Location = new Point(20, 19);
            lblBlok.Name = "lblBlok";
            lblBlok.TabIndex = 0;
            lblBlok.Text = "Blok";
            // 
            // lueBlok
            // 
            lueBlok.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lueBlok.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Blok", 90, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("KatSayisi", "Kat sayısı", 70, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near) });
            lueBlok.Location = new Point(20, 40);
            lueBlok.Name = "lueBlok";
            lueBlok.Properties.DisplayMember = "Ad";
            lueBlok.Properties.NullText = "";
            lueBlok.Properties.PopupWidth = 240;
            lueBlok.Properties.ValueMember = "Id";
            lueBlok.Size = new Size(172, 25);
            lueBlok.TabIndex = 1;
            // 
            // lblNo
            // 
            lblNo.Location = new Point(208, 19);
            lblNo.Name = "lblNo";
            lblNo.TabIndex = 2;
            lblNo.Text = "Daire no";
            // 
            // spnNo
            // 
            spnNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnNo.Properties.MaskSettings.Set("mask", "f0");
            spnNo.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnNo.Location = new Point(208, 40);
            spnNo.Name = "spnNo";
            spnNo.Properties.Appearance.Options.UseTextOptions = true;
            spnNo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnNo.Properties.IsFloatValue = false;
            spnNo.Properties.MaxValue = new decimal(new int[] { 999, 0, 0, 0 });
            spnNo.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnNo.Properties.UseMaskAsDisplayFormat = true;
            spnNo.Size = new Size(172, 25);
            spnNo.TabIndex = 3;
            // 
            // lblKat
            // 
            lblKat.Location = new Point(20, 79);
            lblKat.Name = "lblKat";
            lblKat.TabIndex = 4;
            lblKat.Text = "Kat";
            // 
            // spnKat
            // 
            spnKat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnKat.Properties.MaskSettings.Set("mask", "f0");
            spnKat.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnKat.Location = new Point(20, 100);
            spnKat.Name = "spnKat";
            spnKat.Properties.Appearance.Options.UseTextOptions = true;
            spnKat.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnKat.Properties.IsFloatValue = false;
            spnKat.Properties.MaxValue = new decimal(new int[] { 60, 0, 0, 0 });
            spnKat.Properties.UseMaskAsDisplayFormat = true;
            spnKat.Size = new Size(172, 25);
            spnKat.TabIndex = 5;
            // 
            // lblTip
            // 
            lblTip.Location = new Point(208, 79);
            lblTip.Name = "lblTip";
            lblTip.TabIndex = 6;
            lblTip.Text = "Daire tipi";
            // 
            // cmbTip
            // 
            cmbTip.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbTip.Location = new Point(208, 100);
            cmbTip.Name = "cmbTip";
            cmbTip.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbTip.Size = new Size(172, 25);
            cmbTip.TabIndex = 7;
            // 
            // lblMetrekare
            // 
            lblMetrekare.Location = new Point(20, 139);
            lblMetrekare.Name = "lblMetrekare";
            lblMetrekare.TabIndex = 8;
            lblMetrekare.Text = "Metrekare";
            // 
            // spnMetrekare
            // 
            spnMetrekare.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnMetrekare.Properties.MaskSettings.Set("mask", "f0");
            spnMetrekare.EditValue = new decimal(new int[] { 100, 0, 0, 0 });
            spnMetrekare.Location = new Point(20, 160);
            spnMetrekare.Name = "spnMetrekare";
            spnMetrekare.Properties.Appearance.Options.UseTextOptions = true;
            spnMetrekare.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnMetrekare.Properties.IsFloatValue = false;
            spnMetrekare.Properties.MaxValue = new decimal(new int[] { 1000, 0, 0, 0 });
            spnMetrekare.Properties.MinValue = new decimal(new int[] { 10, 0, 0, 0 });
            spnMetrekare.Properties.UseMaskAsDisplayFormat = true;
            spnMetrekare.Size = new Size(172, 25);
            spnMetrekare.TabIndex = 9;
            // 
            // lblDurum
            // 
            lblDurum.Location = new Point(208, 139);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 10;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDurum.Location = new Point(208, 160);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDurum.Size = new Size(172, 25);
            cmbDurum.TabIndex = 11;
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(156, 210);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(280, 210);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 13;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmDaireDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(400, 262);
            Controls.Add(lblBlok);
            Controls.Add(lueBlok);
            Controls.Add(lblNo);
            Controls.Add(spnNo);
            Controls.Add(lblKat);
            Controls.Add(spnKat);
            Controls.Add(lblTip);
            Controls.Add(cmbTip);
            Controls.Add(lblMetrekare);
            Controls.Add(spnMetrekare);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDaireDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Daire Bilgileri";
            ((System.ComponentModel.ISupportInitialize)lueBlok.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnNo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnKat.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbTip.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnMetrekare.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBlok;
        private DevExpress.XtraEditors.LookUpEdit lueBlok;
        private DevExpress.XtraEditors.LabelControl lblNo;
        private DevExpress.XtraEditors.SpinEdit spnNo;
        private DevExpress.XtraEditors.LabelControl lblKat;
        private DevExpress.XtraEditors.SpinEdit spnKat;
        private DevExpress.XtraEditors.LabelControl lblTip;
        private DevExpress.XtraEditors.ComboBoxEdit cmbTip;
        private DevExpress.XtraEditors.LabelControl lblMetrekare;
        private DevExpress.XtraEditors.SpinEdit spnMetrekare;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
