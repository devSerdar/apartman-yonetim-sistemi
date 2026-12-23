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
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblIcerik = new Label();
            txtIcerik = new TextBox();
            chkOnemli = new CheckBox();
            btnKaydet = new Button();
            btnVazgec = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(18, 18);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Başlık";
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(20, 40);
            txtBaslik.MaxLength = 100;
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(460, 25);
            txtBaslik.TabIndex = 1;
            // 
            // lblIcerik
            // 
            lblIcerik.AutoSize = true;
            lblIcerik.Location = new Point(18, 78);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.TabIndex = 2;
            lblIcerik.Text = "İçerik";
            // 
            // txtIcerik
            // 
            txtIcerik.AcceptsReturn = true;
            txtIcerik.Location = new Point(20, 100);
            txtIcerik.MaxLength = 2000;
            txtIcerik.Multiline = true;
            txtIcerik.Name = "txtIcerik";
            txtIcerik.ScrollBars = ScrollBars.Vertical;
            txtIcerik.Size = new Size(460, 196);
            txtIcerik.TabIndex = 3;
            // 
            // chkOnemli
            // 
            chkOnemli.AutoSize = true;
            chkOnemli.Location = new Point(20, 308);
            chkOnemli.Name = "chkOnemli";
            chkOnemli.TabIndex = 4;
            chkOnemli.Text = "Önemli duyuru olarak işaretle";
            chkOnemli.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(256, 350);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Yayınla";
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
            btnVazgec.Location = new Point(380, 350);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 6;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmDuyuruDetay
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            CancelButton = btnVazgec;
            ClientSize = new Size(500, 402);
            Controls.Add(lblBaslik);
            Controls.Add(txtBaslik);
            Controls.Add(lblIcerik);
            Controls.Add(txtIcerik);
            Controls.Add(chkOnemli);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDuyuruDetay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Duyuru";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblIcerik;
        private TextBox txtIcerik;
        private CheckBox chkOnemli;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
