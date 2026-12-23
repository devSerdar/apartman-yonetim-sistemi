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
            lblKategori = new DevExpress.XtraEditors.LabelControl();
            cmbKategori = new DevExpress.XtraEditors.ComboBoxEdit();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            dteTarih = new ApartmanYonetim.UI.Kontroller.TarihKutusu();
            lblTutar = new DevExpress.XtraEditors.LabelControl();
            spnTutar = new ApartmanYonetim.UI.Kontroller.ParaKutusu();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            txtAciklama = new DevExpress.XtraEditors.MemoEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblKategori
            // 
            lblKategori.Location = new Point(20, 19);
            lblKategori.Name = "lblKategori";
            lblKategori.TabIndex = 0;
            lblKategori.Text = "Kategori";
            // 
            // cmbKategori
            // 
            cmbKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKategori.Location = new Point(20, 40);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbKategori.Size = new Size(360, 25);
            cmbKategori.TabIndex = 1;
            // 
            // lblTarih
            // 
            lblTarih.Location = new Point(20, 79);
            lblTarih.Name = "lblTarih";
            lblTarih.TabIndex = 2;
            lblTarih.Text = "Tarih";
            // 
            // dteTarih
            // 
            dteTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteTarih.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.DateTimeMaskManager));
            dteTarih.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
            dteTarih.Properties.MaskSettings.Set("useAdvancingCaret", true);
            dteTarih.EditValue = null;
            dteTarih.Location = new Point(20, 100);
            dteTarih.Name = "dteTarih";
            dteTarih.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            dteTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            dteTarih.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteTarih.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            dteTarih.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteTarih.Size = new Size(172, 25);
            dteTarih.TabIndex = 3;
            // 
            // lblTutar
            // 
            lblTutar.Location = new Point(208, 79);
            lblTutar.Name = "lblTutar";
            lblTutar.TabIndex = 4;
            lblTutar.Text = "Tutar (₺)";
            // 
            // spnTutar
            // 
            spnTutar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnTutar.Properties.MaskSettings.Set("mask", "n2");
            spnTutar.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnTutar.Location = new Point(208, 100);
            spnTutar.Name = "spnTutar";
            spnTutar.Properties.Appearance.Options.UseTextOptions = true;
            spnTutar.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnTutar.Properties.MaxValue = new decimal(new int[] { 10000000, 0, 0, 0 });
            spnTutar.Properties.UseMaskAsDisplayFormat = true;
            spnTutar.Size = new Size(172, 25);
            spnTutar.TabIndex = 5;
            // 
            // lblAciklama
            // 
            lblAciklama.Location = new Point(20, 139);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 6;
            lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(20, 160);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Properties.MaxLength = 200;
            txtAciklama.Size = new Size(360, 64);
            txtAciklama.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(156, 248);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(280, 248);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 9;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmGiderDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(400, 300);
            Controls.Add(lblKategori);
            Controls.Add(cmbKategori);
            Controls.Add(lblTarih);
            Controls.Add(dteTarih);
            Controls.Add(lblTutar);
            Controls.Add(spnTutar);
            Controls.Add(lblAciklama);
            Controls.Add(txtAciklama);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGiderDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gider Bilgileri";
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblKategori;
        private DevExpress.XtraEditors.ComboBoxEdit cmbKategori;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private ApartmanYonetim.UI.Kontroller.TarihKutusu dteTarih;
        private DevExpress.XtraEditors.LabelControl lblTutar;
        private ApartmanYonetim.UI.Kontroller.ParaKutusu spnTutar;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.MemoEdit txtAciklama;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
