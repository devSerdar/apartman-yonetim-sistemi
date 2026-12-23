namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmTalepDetay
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
            lblTur = new DevExpress.XtraEditors.LabelControl();
            cmbTur = new DevExpress.XtraEditors.ComboBoxEdit();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            txtBaslik = new DevExpress.XtraEditors.TextEdit();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            txtAciklama = new DevExpress.XtraEditors.MemoEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblTur
            // 
            lblTur.Location = new Point(20, 19);
            lblTur.Name = "lblTur";
            lblTur.TabIndex = 0;
            lblTur.Text = "Talep türü";
            // 
            // cmbTur
            // 
            cmbTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbTur.Location = new Point(20, 40);
            cmbTur.Name = "cmbTur";
            cmbTur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbTur.Size = new Size(200, 25);
            cmbTur.TabIndex = 1;
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(20, 79);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 2;
            lblBaslik.Text = "Konu";
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(20, 100);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Properties.MaxLength = 100;
            txtBaslik.Size = new Size(420, 25);
            txtBaslik.TabIndex = 3;
            // 
            // lblAciklama
            // 
            lblAciklama.Location = new Point(20, 139);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 4;
            lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(20, 160);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Properties.MaxLength = 1000;
            txtAciklama.Size = new Size(420, 140);
            txtAciklama.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(216, 320);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Gönder";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(340, 320);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 7;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmTalepDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(460, 372);
            Controls.Add(lblTur);
            Controls.Add(cmbTur);
            Controls.Add(lblBaslik);
            Controls.Add(txtBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(txtAciklama);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTalepDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni Talep";
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.ComboBoxEdit cmbTur;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.TextEdit txtBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.MemoEdit txtAciklama;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
