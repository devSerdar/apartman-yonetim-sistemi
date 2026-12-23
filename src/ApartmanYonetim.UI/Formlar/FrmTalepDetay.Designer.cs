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
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            SuspendLayout();
            // 
            // lblTur
            // 
            lblTur.AutoSize = true;
            lblTur.Location = new Point(18, 18);
            lblTur.Name = "lblTur";
            lblTur.TabIndex = 0;
            lblTur.Text = "Talep türü";
            // 
            // cmbTur
            // 
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.FormattingEnabled = true;
            cmbTur.Location = new Point(20, 40);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(200, 25);
            cmbTur.TabIndex = 1;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(18, 78);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 2;
            lblBaslik.Text = "Konu";
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(20, 100);
            txtBaslik.MaxLength = 100;
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(420, 25);
            txtBaslik.TabIndex = 3;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(18, 138);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 4;
            lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            txtAciklama.AcceptsReturn = true;
            txtAciklama.Location = new Point(20, 160);
            txtAciklama.MaxLength = 1000;
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(420, 140);
            txtAciklama.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(216, 320);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Gönder";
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
            btnVazgec.Location = new Point(340, 320);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 7;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmTalepDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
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
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTalepDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yeni Talep";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
