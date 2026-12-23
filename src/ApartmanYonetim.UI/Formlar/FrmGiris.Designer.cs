namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmGiris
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
            pnlSol = new DevExpress.XtraEditors.PanelControl();
            lblUygulama = new DevExpress.XtraEditors.LabelControl();
            lblTanitim = new DevExpress.XtraEditors.LabelControl();
            lblHosgeldiniz = new DevExpress.XtraEditors.LabelControl();
            lblBilgi = new DevExpress.XtraEditors.LabelControl();
            lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
            txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            lblParola = new DevExpress.XtraEditors.LabelControl();
            txtParola = new DevExpress.XtraEditors.TextEdit();
            chkGoster = new DevExpress.XtraEditors.CheckEdit();
            btnGiris = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlSol).BeginInit();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkGoster.Properties).BeginInit();
            SuspendLayout();
            // 
            // pnlSol
            // 
            pnlSol.Controls.Add(lblUygulama);
            pnlSol.Controls.Add(lblTanitim);
            pnlSol.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            pnlSol.Appearance.Options.UseBackColor = true;
            pnlSol.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(320, 430);
            pnlSol.TabIndex = 0;
            // 
            // lblUygulama
            // 
            lblUygulama.Appearance.Font = new Font("Segoe UI Semibold", 20.25F);
            lblUygulama.Appearance.ForeColor = Color.White;
            lblUygulama.Appearance.Options.UseFont = true;
            lblUygulama.Appearance.Options.UseForeColor = true;
            lblUygulama.Appearance.Options.UseTextOptions = true;
            lblUygulama.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblUygulama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblUygulama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblUygulama.Location = new Point(36, 141);
            lblUygulama.Name = "lblUygulama";
            lblUygulama.Size = new Size(270, 84);
            lblUygulama.TabIndex = 0;
            lblUygulama.Text = "Apartman\r\nYönetim Sistemi";
            // 
            // lblTanitim
            // 
            lblTanitim.Appearance.ForeColor = Color.FromArgb(209, 233, 230);
            lblTanitim.Appearance.Options.UseForeColor = true;
            lblTanitim.Appearance.Options.UseTextOptions = true;
            lblTanitim.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblTanitim.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblTanitim.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTanitim.Location = new Point(37, 235);
            lblTanitim.Name = "lblTanitim";
            lblTanitim.Size = new Size(270, 44);
            lblTanitim.TabIndex = 1;
            lblTanitim.Text = "Aidat, gider, duyuru ve taleplerinizi\r\ntek yerden yönetin.";
            // 
            // lblHosgeldiniz
            // 
            lblHosgeldiniz.Appearance.Font = new Font("Segoe UI Semibold", 18F);
            lblHosgeldiniz.Appearance.ForeColor = Color.FromArgb(31, 41, 55);
            lblHosgeldiniz.Appearance.Options.UseFont = true;
            lblHosgeldiniz.Appearance.Options.UseForeColor = true;
            lblHosgeldiniz.Location = new Point(384, 73);
            lblHosgeldiniz.Name = "lblHosgeldiniz";
            lblHosgeldiniz.TabIndex = 1;
            lblHosgeldiniz.Text = "Hoş geldiniz";
            // 
            // lblBilgi
            // 
            lblBilgi.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblBilgi.Appearance.Options.UseForeColor = true;
            lblBilgi.Location = new Point(385, 111);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.TabIndex = 2;
            lblBilgi.Text = "Devam etmek için giriş yapınız.";
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.Location = new Point(384, 155);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.TabIndex = 3;
            lblKullaniciAdi.Text = "Kullanıcı adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(384, 176);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Properties.MaxLength = 30;
            txtKullaniciAdi.Size = new Size(316, 25);
            txtKullaniciAdi.TabIndex = 4;
            // 
            // lblParola
            // 
            lblParola.Location = new Point(384, 215);
            lblParola.Name = "lblParola";
            lblParola.TabIndex = 5;
            lblParola.Text = "Parola";
            // 
            // txtParola
            // 
            txtParola.Location = new Point(384, 236);
            txtParola.Name = "txtParola";
            txtParola.Properties.MaxLength = 100;
            txtParola.Properties.UseSystemPasswordChar = true;
            txtParola.Size = new Size(316, 25);
            txtParola.TabIndex = 6;
            // 
            // chkGoster
            // 
            chkGoster.Location = new Point(384, 270);
            chkGoster.Name = "chkGoster";
            chkGoster.Properties.Caption = "Parolayı göster";
            chkGoster.Size = new Size(230, 25);
            chkGoster.TabIndex = 7;
            chkGoster.CheckedChanged += chkGoster_CheckedChanged;
            // 
            // btnGiris
            // 
            btnGiris.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnGiris.Appearance.ForeColor = Color.White;
            btnGiris.Appearance.Options.UseBackColor = true;
            btnGiris.Appearance.Options.UseForeColor = true;
            btnGiris.Location = new Point(384, 312);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(316, 40);
            btnGiris.TabIndex = 8;
            btnGiris.Text = "Giriş Yap";
            btnGiris.Click += btnGiris_Click;
            // 
            // FrmGiris
            // 
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.White;
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(760, 430);
            Controls.Add(pnlSol);
            Controls.Add(lblHosgeldiniz);
            Controls.Add(lblBilgi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblParola);
            Controls.Add(txtParola);
            Controls.Add(chkGoster);
            Controls.Add(btnGiris);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Apartman Yönetim Sistemi - Giriş";
            ((System.ComponentModel.ISupportInitialize)pnlSol).EndInit();
            pnlSol.ResumeLayout(false);
            pnlSol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtParola.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkGoster.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlSol;
        private DevExpress.XtraEditors.LabelControl lblUygulama;
        private DevExpress.XtraEditors.LabelControl lblTanitim;
        private DevExpress.XtraEditors.LabelControl lblHosgeldiniz;
        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
        private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
        private DevExpress.XtraEditors.LabelControl lblParola;
        private DevExpress.XtraEditors.TextEdit txtParola;
        private DevExpress.XtraEditors.CheckEdit chkGoster;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
    }
}
