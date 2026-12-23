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
            lblHesap = new Label();
            lblEski = new Label();
            txtEski = new TextBox();
            lblYeni = new Label();
            txtYeni = new TextBox();
            lblTekrar = new Label();
            txtTekrar = new TextBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            SuspendLayout();
            // 
            // lblHesap
            // 
            lblHesap.ForeColor = Color.FromArgb(91, 103, 115);
            lblHesap.Location = new Point(18, 14);
            lblHesap.Name = "lblHesap";
            lblHesap.Size = new Size(322, 20);
            lblHesap.TabIndex = 0;
            lblHesap.Text = "Hesap";
            // 
            // lblEski
            // 
            lblEski.AutoSize = true;
            lblEski.Location = new Point(18, 42);
            lblEski.Name = "lblEski";
            lblEski.TabIndex = 1;
            lblEski.Text = "Mevcut parola";
            // 
            // txtEski
            // 
            txtEski.Location = new Point(20, 64);
            txtEski.MaxLength = 100;
            txtEski.Name = "txtEski";
            txtEski.Size = new Size(320, 25);
            txtEski.TabIndex = 2;
            txtEski.UseSystemPasswordChar = true;
            // 
            // lblYeni
            // 
            lblYeni.AutoSize = true;
            lblYeni.Location = new Point(18, 100);
            lblYeni.Name = "lblYeni";
            lblYeni.TabIndex = 3;
            lblYeni.Text = "Yeni parola (en az 6 karakter)";
            // 
            // txtYeni
            // 
            txtYeni.Location = new Point(20, 122);
            txtYeni.MaxLength = 100;
            txtYeni.Name = "txtYeni";
            txtYeni.Size = new Size(320, 25);
            txtYeni.TabIndex = 4;
            txtYeni.UseSystemPasswordChar = true;
            // 
            // lblTekrar
            // 
            lblTekrar.AutoSize = true;
            lblTekrar.Location = new Point(18, 158);
            lblTekrar.Name = "lblTekrar";
            lblTekrar.TabIndex = 5;
            lblTekrar.Text = "Yeni parola (tekrar)";
            // 
            // txtTekrar
            // 
            txtTekrar.Location = new Point(20, 180);
            txtTekrar.MaxLength = 100;
            txtTekrar.Name = "txtTekrar";
            txtTekrar.Size = new Size(320, 25);
            txtTekrar.TabIndex = 6;
            txtTekrar.UseSystemPasswordChar = true;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(116, 234);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.BackColor = Color.White;
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnVazgec.FlatStyle = FlatStyle.Flat;
            btnVazgec.ForeColor = Color.FromArgb(31, 41, 55);
            btnVazgec.Location = new Point(240, 234);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 8;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmParola
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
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
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmParola";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Parola Değiştir";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHesap;
        private Label lblEski;
        private TextBox txtEski;
        private Label lblYeni;
        private TextBox txtYeni;
        private Label lblTekrar;
        private TextBox txtTekrar;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
