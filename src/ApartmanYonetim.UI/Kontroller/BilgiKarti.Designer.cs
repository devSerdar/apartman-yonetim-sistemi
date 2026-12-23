namespace ApartmanYonetim.UI.Kontroller
{
    partial class BilgiKarti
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblAciklama = new Label();
            lblDeger = new Label();
            lblBaslik = new Label();
            pnlSerit = new Panel();
            SuspendLayout();
            // 
            // lblAciklama
            // 
            lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAciklama.AutoEllipsis = true;
            lblAciklama.Font = new Font("Segoe UI", 8.25F);
            lblAciklama.ForeColor = Color.FromArgb(91, 103, 115);
            lblAciklama.Location = new Point(16, 60);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(218, 18);
            lblAciklama.TabIndex = 0;
            lblAciklama.Text = "Açıklama";
            // 
            // lblDeger
            // 
            lblDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDeger.AutoEllipsis = true;
            lblDeger.Font = new Font("Segoe UI Semibold", 14.25F);
            lblDeger.ForeColor = Color.FromArgb(31, 41, 55);
            lblDeger.Location = new Point(14, 28);
            lblDeger.Name = "lblDeger";
            lblDeger.Size = new Size(220, 30);
            lblDeger.TabIndex = 1;
            lblDeger.Text = "0";
            // 
            // lblBaslik
            // 
            lblBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBaslik.Font = new Font("Segoe UI", 9F);
            lblBaslik.ForeColor = Color.FromArgb(91, 103, 115);
            lblBaslik.Location = new Point(16, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(218, 18);
            lblBaslik.TabIndex = 2;
            lblBaslik.Text = "Başlık";
            // 
            // pnlSerit
            // 
            pnlSerit.BackColor = Color.FromArgb(15, 118, 110);
            pnlSerit.Dock = DockStyle.Left;
            pnlSerit.Location = new Point(0, 0);
            pnlSerit.Name = "pnlSerit";
            pnlSerit.Size = new Size(4, 88);
            pnlSerit.TabIndex = 3;
            // 
            // BilgiKarti
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            Size = new Size(243, 88);
            Controls.Add(lblAciklama);
            Controls.Add(lblDeger);
            Controls.Add(lblBaslik);
            Controls.Add(pnlSerit);
            Font = new Font("Segoe UI", 9.75F);
            Name = "BilgiKarti";
            ResumeLayout(false);
        }

        #endregion

        private Label lblAciklama;
        private Label lblDeger;
        private Label lblBaslik;
        private Panel pnlSerit;
    }
}
