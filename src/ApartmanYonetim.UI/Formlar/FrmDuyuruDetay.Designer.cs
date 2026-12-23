namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmDuyuruDetay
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
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            txtBaslik = new DevExpress.XtraEditors.TextEdit();
            lblIcerik = new DevExpress.XtraEditors.LabelControl();
            txtIcerik = new DevExpress.XtraEditors.MemoEdit();
            chkOnemli = new DevExpress.XtraEditors.CheckEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtIcerik.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkOnemli.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(20, 19);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Başlık";
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(20, 40);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Properties.MaxLength = 100;
            txtBaslik.Size = new Size(460, 25);
            txtBaslik.TabIndex = 1;
            // 
            // lblIcerik
            // 
            lblIcerik.Location = new Point(20, 79);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.TabIndex = 2;
            lblIcerik.Text = "İçerik";
            // 
            // txtIcerik
            // 
            txtIcerik.Location = new Point(20, 100);
            txtIcerik.Name = "txtIcerik";
            txtIcerik.Properties.MaxLength = 2000;
            txtIcerik.Size = new Size(460, 196);
            txtIcerik.TabIndex = 3;
            // 
            // chkOnemli
            // 
            chkOnemli.Location = new Point(20, 308);
            chkOnemli.Name = "chkOnemli";
            chkOnemli.Properties.Caption = "Önemli duyuru olarak işaretle";
            chkOnemli.Size = new Size(230, 25);
            chkOnemli.TabIndex = 4;
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(256, 350);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Yayınla";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(380, 350);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 6;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmDuyuruDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(500, 402);
            Controls.Add(lblBaslik);
            Controls.Add(txtBaslik);
            Controls.Add(lblIcerik);
            Controls.Add(txtIcerik);
            Controls.Add(chkOnemli);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDuyuruDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Duyuru";
            ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtIcerik.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkOnemli.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.TextEdit txtBaslik;
        private DevExpress.XtraEditors.LabelControl lblIcerik;
        private DevExpress.XtraEditors.MemoEdit txtIcerik;
        private DevExpress.XtraEditors.CheckEdit chkOnemli;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
