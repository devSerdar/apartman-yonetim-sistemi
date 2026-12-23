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
            lblAd = new Label();
            txtAd = new TextBox();
            lblKatSayisi = new Label();
            nudKatSayisi = new NumericUpDown();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            ((System.ComponentModel.ISupportInitialize)nudKatSayisi).BeginInit();
            SuspendLayout();
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(18, 18);
            lblAd.Name = "lblAd";
            lblAd.TabIndex = 0;
            lblAd.Text = "Blok adı";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(20, 40);
            txtAd.MaxLength = 30;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(240, 25);
            txtAd.TabIndex = 1;
            // 
            // lblKatSayisi
            // 
            lblKatSayisi.AutoSize = true;
            lblKatSayisi.Location = new Point(274, 18);
            lblKatSayisi.Name = "lblKatSayisi";
            lblKatSayisi.TabIndex = 2;
            lblKatSayisi.Text = "Kat sayısı";
            // 
            // nudKatSayisi
            // 
            nudKatSayisi.Location = new Point(276, 40);
            nudKatSayisi.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudKatSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKatSayisi.Name = "nudKatSayisi";
            nudKatSayisi.Size = new Size(104, 25);
            nudKatSayisi.TabIndex = 3;
            nudKatSayisi.TextAlign = HorizontalAlignment.Right;
            nudKatSayisi.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(18, 78);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 4;
            lblAciklama.Text = "Açıklama (isteğe bağlı)";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(20, 100);
            txtAciklama.MaxLength = 200;
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(360, 96);
            txtAciklama.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(156, 226);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 6;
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
            btnVazgec.Location = new Point(280, 226);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 7;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmBlokDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            CancelButton = btnVazgec;
            ClientSize = new Size(400, 278);
            Controls.Add(lblAd);
            Controls.Add(txtAd);
            Controls.Add(lblKatSayisi);
            Controls.Add(nudKatSayisi);
            Controls.Add(lblAciklama);
            Controls.Add(txtAciklama);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmBlokDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Blok Bilgileri";
            ((System.ComponentModel.ISupportInitialize)nudKatSayisi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAd;
        private TextBox txtAd;
        private Label lblKatSayisi;
        private NumericUpDown nudKatSayisi;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
