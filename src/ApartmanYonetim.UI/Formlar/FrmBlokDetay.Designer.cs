namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmBlokDetay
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
            lblAd = new DevExpress.XtraEditors.LabelControl();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            lblKatSayisi = new DevExpress.XtraEditors.LabelControl();
            spnKatSayisi = new DevExpress.XtraEditors.SpinEdit();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            txtAciklama = new DevExpress.XtraEditors.MemoEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnKatSayisi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblAd
            // 
            lblAd.Location = new Point(20, 19);
            lblAd.Name = "lblAd";
            lblAd.TabIndex = 0;
            lblAd.Text = "Blok adı";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(20, 40);
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 30;
            txtAd.Size = new Size(240, 25);
            txtAd.TabIndex = 1;
            // 
            // lblKatSayisi
            // 
            lblKatSayisi.Location = new Point(276, 19);
            lblKatSayisi.Name = "lblKatSayisi";
            lblKatSayisi.TabIndex = 2;
            lblKatSayisi.Text = "Kat sayısı";
            // 
            // spnKatSayisi
            // 
            spnKatSayisi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnKatSayisi.Properties.MaskSettings.Set("mask", "f0");
            spnKatSayisi.EditValue = new decimal(new int[] { 4, 0, 0, 0 });
            spnKatSayisi.Location = new Point(276, 40);
            spnKatSayisi.Name = "spnKatSayisi";
            spnKatSayisi.Properties.Appearance.Options.UseTextOptions = true;
            spnKatSayisi.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnKatSayisi.Properties.IsFloatValue = false;
            spnKatSayisi.Properties.MaxValue = new decimal(new int[] { 60, 0, 0, 0 });
            spnKatSayisi.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnKatSayisi.Properties.UseMaskAsDisplayFormat = true;
            spnKatSayisi.Size = new Size(104, 25);
            spnKatSayisi.TabIndex = 3;
            // 
            // lblAciklama
            // 
            lblAciklama.Location = new Point(20, 79);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 4;
            lblAciklama.Text = "Açıklama (isteğe bağlı)";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(20, 100);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Properties.MaxLength = 200;
            txtAciklama.Size = new Size(360, 96);
            txtAciklama.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(156, 226);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(280, 226);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 7;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmBlokDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(400, 278);
            Controls.Add(lblAd);
            Controls.Add(txtAd);
            Controls.Add(lblKatSayisi);
            Controls.Add(spnKatSayisi);
            Controls.Add(lblAciklama);
            Controls.Add(txtAciklama);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmBlokDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Blok Bilgileri";
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnKatSayisi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl lblKatSayisi;
        private DevExpress.XtraEditors.SpinEdit spnKatSayisi;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.MemoEdit txtAciklama;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
