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
            pnlSol = new Panel();
            lblUygulama = new Label();
            lblTanitim = new Label();
            lblHosgeldiniz = new Label();
            lblBilgi = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblParola = new Label();
            txtParola = new TextBox();
            chkGoster = new CheckBox();
            btnGiris = new Button();
            pnlSol.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSol
            // 
            pnlSol.Controls.Add(lblUygulama);
            pnlSol.Controls.Add(lblTanitim);
            pnlSol.BackColor = Color.FromArgb(15, 118, 110);
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(320, 430);
            pnlSol.TabIndex = 0;
            // 
            // lblUygulama
            // 
            lblUygulama.Font = new Font("Segoe UI Semibold", 20.25F);
            lblUygulama.ForeColor = Color.White;
            lblUygulama.Location = new Point(32, 140);
            lblUygulama.Name = "lblUygulama";
            lblUygulama.Size = new Size(270, 84);
            lblUygulama.TabIndex = 0;
            lblUygulama.Text = "Apartman\r\nYönetim Sistemi";
            // 
            // lblTanitim
            // 
            lblTanitim.Font = new Font("Segoe UI", 9.75F);
            lblTanitim.ForeColor = Color.FromArgb(209, 233, 230);
            lblTanitim.Location = new Point(35, 234);
            lblTanitim.Name = "lblTanitim";
            lblTanitim.Size = new Size(270, 44);
            lblTanitim.TabIndex = 1;
            lblTanitim.Text = "Aidat, gider, duyuru ve taleplerinizi\r\ntek yerden yönetin.";
            // 
            // lblHosgeldiniz
            // 
            lblHosgeldiniz.AutoSize = true;
            lblHosgeldiniz.Font = new Font("Segoe UI Semibold", 18F);
            lblHosgeldiniz.ForeColor = Color.FromArgb(31, 41, 55);
            lblHosgeldiniz.Location = new Point(380, 72);
            lblHosgeldiniz.Name = "lblHosgeldiniz";
            lblHosgeldiniz.TabIndex = 1;
            lblHosgeldiniz.Text = "Hoş geldiniz";
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = true;
            lblBilgi.ForeColor = Color.FromArgb(91, 103, 115);
            lblBilgi.Location = new Point(383, 110);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.TabIndex = 2;
            lblBilgi.Text = "Devam etmek için giriş yapınız.";
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(382, 154);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.TabIndex = 3;
            lblKullaniciAdi.Text = "Kullanıcı adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(384, 176);
            txtKullaniciAdi.MaxLength = 30;
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(316, 25);
            txtKullaniciAdi.TabIndex = 4;
            // 
            // lblParola
            // 
            lblParola.AutoSize = true;
            lblParola.Location = new Point(382, 214);
            lblParola.Name = "lblParola";
            lblParola.TabIndex = 5;
            lblParola.Text = "Parola";
            // 
            // txtParola
            // 
            txtParola.Location = new Point(384, 236);
            txtParola.MaxLength = 100;
            txtParola.Name = "txtParola";
            txtParola.Size = new Size(316, 25);
            txtParola.TabIndex = 6;
            txtParola.UseSystemPasswordChar = true;
            // 
            // chkGoster
            // 
            chkGoster.AutoSize = true;
            chkGoster.Location = new Point(384, 270);
            chkGoster.Name = "chkGoster";
            chkGoster.TabIndex = 7;
            chkGoster.Text = "Parolayı göster";
            chkGoster.UseVisualStyleBackColor = true;
            chkGoster.CheckedChanged += chkGoster_CheckedChanged;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.FromArgb(15, 118, 110);
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(384, 312);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(316, 40);
            btnGiris.TabIndex = 8;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // FrmGiris
            // 
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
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
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Apartman Yönetim Sistemi - Giriş";
            pnlSol.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSol;
        private Label lblUygulama;
        private Label lblTanitim;
        private Label lblHosgeldiniz;
        private Label lblBilgi;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblParola;
        private TextBox txtParola;
        private CheckBox chkGoster;
        private Button btnGiris;
    }
}
