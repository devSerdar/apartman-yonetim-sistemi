namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmParola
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
            lblHesap = new DevExpress.XtraEditors.LabelControl();
            lblEski = new DevExpress.XtraEditors.LabelControl();
            txtEski = new DevExpress.XtraEditors.TextEdit();
            lblYeni = new DevExpress.XtraEditors.LabelControl();
            txtYeni = new DevExpress.XtraEditors.TextEdit();
            lblTekrar = new DevExpress.XtraEditors.LabelControl();
            txtTekrar = new DevExpress.XtraEditors.TextEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtEski.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtYeni.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTekrar.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblHesap
            // 
            lblHesap.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblHesap.Appearance.Options.UseForeColor = true;
            lblHesap.Appearance.Options.UseTextOptions = true;
            lblHesap.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblHesap.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblHesap.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblHesap.Location = new Point(20, 15);
            lblHesap.Name = "lblHesap";
            lblHesap.UseMnemonic = false;
            lblHesap.Size = new Size(322, 20);
            lblHesap.TabIndex = 0;
            lblHesap.Text = "Hesap";
            // 
            // lblEski
            // 
            lblEski.Location = new Point(20, 43);
            lblEski.Name = "lblEski";
            lblEski.TabIndex = 1;
            lblEski.Text = "Mevcut parola";
            // 
            // txtEski
            // 
            txtEski.Location = new Point(20, 64);
            txtEski.Name = "txtEski";
            txtEski.Properties.MaxLength = 100;
            txtEski.Properties.UseSystemPasswordChar = true;
            txtEski.Size = new Size(320, 25);
            txtEski.TabIndex = 2;
            // 
            // lblYeni
            // 
            lblYeni.Location = new Point(20, 101);
            lblYeni.Name = "lblYeni";
            lblYeni.TabIndex = 3;
            lblYeni.Text = "Yeni parola (en az 6 karakter)";
            // 
            // txtYeni
            // 
            txtYeni.Location = new Point(20, 122);
            txtYeni.Name = "txtYeni";
            txtYeni.Properties.MaxLength = 100;
            txtYeni.Properties.UseSystemPasswordChar = true;
            txtYeni.Size = new Size(320, 25);
            txtYeni.TabIndex = 4;
            // 
            // lblTekrar
            // 
            lblTekrar.Location = new Point(20, 159);
            lblTekrar.Name = "lblTekrar";
            lblTekrar.TabIndex = 5;
            lblTekrar.Text = "Yeni parola (tekrar)";
            // 
            // txtTekrar
            // 
            txtTekrar.Location = new Point(20, 180);
            txtTekrar.Name = "txtTekrar";
            txtTekrar.Properties.MaxLength = 100;
            txtTekrar.Properties.UseSystemPasswordChar = true;
            txtTekrar.Size = new Size(320, 25);
            txtTekrar.TabIndex = 6;
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(116, 234);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(240, 234);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 8;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmParola
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(360, 286);
            Controls.Add(lblHesap);
            Controls.Add(lblEski);
            Controls.Add(txtEski);
            Controls.Add(lblYeni);
            Controls.Add(txtYeni);
            Controls.Add(lblTekrar);
            Controls.Add(txtTekrar);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmParola";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Parola Değiştir";
            ((System.ComponentModel.ISupportInitialize)txtEski.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtYeni.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTekrar.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblHesap;
        private DevExpress.XtraEditors.LabelControl lblEski;
        private DevExpress.XtraEditors.TextEdit txtEski;
        private DevExpress.XtraEditors.LabelControl lblYeni;
        private DevExpress.XtraEditors.TextEdit txtYeni;
        private DevExpress.XtraEditors.LabelControl lblTekrar;
        private DevExpress.XtraEditors.TextEdit txtTekrar;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
