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
            lblApartmanAdi = new DevExpress.XtraEditors.LabelControl();
            txtApartmanAdi = new DevExpress.XtraEditors.TextEdit();
            lblAdres = new DevExpress.XtraEditors.LabelControl();
            txtAdres = new DevExpress.XtraEditors.MemoEdit();
            lblAidat = new DevExpress.XtraEditors.LabelControl();
            spnAidat = new ApartmanYonetim.UI.Kontroller.ParaKutusu();
            lblGun = new DevExpress.XtraEditors.LabelControl();
            spnGun = new DevExpress.XtraEditors.SpinEdit();
            lblOran = new DevExpress.XtraEditors.LabelControl();
            spnOran = new ApartmanYonetim.UI.Kontroller.ParaKutusu();
            lblNot = new DevExpress.XtraEditors.LabelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtApartmanAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAdres.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnAidat.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnGun.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnOran.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblApartmanAdi
            // 
            lblApartmanAdi.Location = new Point(20, 19);
            lblApartmanAdi.Name = "lblApartmanAdi";
            lblApartmanAdi.TabIndex = 0;
            lblApartmanAdi.Text = "Apartman adı";
            // 
            // txtApartmanAdi
            // 
            txtApartmanAdi.Location = new Point(20, 40);
            txtApartmanAdi.Name = "txtApartmanAdi";
            txtApartmanAdi.Properties.MaxLength = 100;
            txtApartmanAdi.Size = new Size(400, 25);
            txtApartmanAdi.TabIndex = 1;
            // 
            // lblAdres
            // 
            lblAdres.Location = new Point(20, 79);
            lblAdres.Name = "lblAdres";
            lblAdres.TabIndex = 2;
            lblAdres.Text = "Adres";
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(20, 100);
            txtAdres.Name = "txtAdres";
            txtAdres.Properties.MaxLength = 200;
            txtAdres.Size = new Size(400, 52);
            txtAdres.TabIndex = 3;
            // 
            // lblAidat
            // 
            lblAidat.Location = new Point(20, 167);
            lblAidat.Name = "lblAidat";
            lblAidat.TabIndex = 4;
            lblAidat.Text = "Aylık aidat (₺)";
            // 
            // spnAidat
            // 
            spnAidat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnAidat.Properties.MaskSettings.Set("mask", "n2");
            spnAidat.EditValue = new decimal(new int[] { 1000, 0, 0, 0 });
            spnAidat.Location = new Point(20, 188);
            spnAidat.Name = "spnAidat";
            spnAidat.Properties.Appearance.Options.UseTextOptions = true;
            spnAidat.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnAidat.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
            spnAidat.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnAidat.Properties.UseMaskAsDisplayFormat = true;
            spnAidat.Size = new Size(124, 25);
            spnAidat.TabIndex = 5;
            // 
            // lblGun
            // 
            lblGun.Location = new Point(158, 167);
            lblGun.Name = "lblGun";
            lblGun.TabIndex = 6;
            lblGun.Text = "Son ödeme günü";
            // 
            // spnGun
            // 
            spnGun.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnGun.Properties.MaskSettings.Set("mask", "f0");
            spnGun.EditValue = new decimal(new int[] { 15, 0, 0, 0 });
            spnGun.Location = new Point(158, 188);
            spnGun.Name = "spnGun";
            spnGun.Properties.Appearance.Options.UseTextOptions = true;
            spnGun.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnGun.Properties.IsFloatValue = false;
            spnGun.Properties.MaxValue = new decimal(new int[] { 28, 0, 0, 0 });
            spnGun.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnGun.Properties.UseMaskAsDisplayFormat = true;
            spnGun.Size = new Size(124, 25);
            spnGun.TabIndex = 7;
            // 
            // lblOran
            // 
            lblOran.Location = new Point(296, 167);
            lblOran.Name = "lblOran";
            lblOran.TabIndex = 8;
            lblOran.Text = "Aylık gecikme (%)";
            // 
            // spnOran
            // 
            spnOran.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnOran.Properties.MaskSettings.Set("mask", "n2");
            spnOran.EditValue = new decimal(new int[] { 5, 0, 0, 0 });
            spnOran.Location = new Point(296, 188);
            spnOran.Name = "spnOran";
            spnOran.NoktaOndalik = true;
            spnOran.Properties.Appearance.Options.UseTextOptions = true;
            spnOran.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnOran.Properties.MaxValue = new decimal(new int[] { 5, 0, 0, 0 });
            spnOran.Properties.UseMaskAsDisplayFormat = true;
            spnOran.Size = new Size(124, 25);
            spnOran.TabIndex = 9;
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
            lblNot.Location = new Point(20, 229);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(402, 72);
            lblNot.TabIndex = 10;
            lblNot.Text = "Yeni aidat tutarı ve son ödeme günü bundan sonraki tahakkuklarda geçerli olur. Gecikme oranı ödenmemiş tüm borçlara uygulanır (Kat Mülkiyeti Kanunu md. 20: aylık %5).";
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(196, 320);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 11;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(320, 320);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 12;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmAyarlar
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(440, 372);
            Controls.Add(lblApartmanAdi);
            Controls.Add(txtApartmanAdi);
            Controls.Add(lblAdres);
            Controls.Add(txtAdres);
            Controls.Add(lblAidat);
            Controls.Add(spnAidat);
            Controls.Add(lblGun);
            Controls.Add(spnGun);
            Controls.Add(lblOran);
            Controls.Add(spnOran);
            Controls.Add(lblNot);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAyarlar";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Apartman ve Aidat Ayarları";
            ((System.ComponentModel.ISupportInitialize)txtApartmanAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAdres.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnAidat.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnGun.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnOran.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblApartmanAdi;
        private DevExpress.XtraEditors.TextEdit txtApartmanAdi;
        private DevExpress.XtraEditors.LabelControl lblAdres;
        private DevExpress.XtraEditors.MemoEdit txtAdres;
        private DevExpress.XtraEditors.LabelControl lblAidat;
        private ApartmanYonetim.UI.Kontroller.ParaKutusu spnAidat;
        private DevExpress.XtraEditors.LabelControl lblGun;
        private DevExpress.XtraEditors.SpinEdit spnGun;
        private DevExpress.XtraEditors.LabelControl lblOran;
        private ApartmanYonetim.UI.Kontroller.ParaKutusu spnOran;
        private DevExpress.XtraEditors.LabelControl lblNot;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
