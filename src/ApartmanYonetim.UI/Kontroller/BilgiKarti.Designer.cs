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
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            lblDeger = new DevExpress.XtraEditors.LabelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            pnlSerit = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)pnlSerit).BeginInit();
            SuspendLayout();
            // 
            // lblAciklama
            // 
            lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAciklama.AutoEllipsis = true;
            lblAciklama.Appearance.Font = new Font("Segoe UI", 8.25F);
            lblAciklama.Appearance.Options.UseFont = true;
            lblAciklama.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblAciklama.Location = new Point(16, 60);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.UseMnemonic = false;
            lblAciklama.Size = new Size(218, 18);
            lblAciklama.TabIndex = 0;
            lblAciklama.Text = "Açıklama";
            // 
            // lblDeger
            // 
            lblDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDeger.AutoEllipsis = true;
            lblDeger.Appearance.Font = new Font("Segoe UI Semibold", 14.25F);
            lblDeger.Appearance.Options.UseFont = true;
            lblDeger.Appearance.ForeColor = Color.FromArgb(31, 41, 55);
            lblDeger.Appearance.Options.UseForeColor = true;
            lblDeger.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblDeger.Location = new Point(16, 28);
            lblDeger.Name = "lblDeger";
            lblDeger.UseMnemonic = false;
            lblDeger.Size = new Size(220, 30);
            lblDeger.TabIndex = 1;
            lblDeger.Text = "0";
            // 
            // lblBaslik
            // 
            lblBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBaslik.Appearance.Font = new Font("Segoe UI", 9F);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblBaslik.Appearance.Options.UseForeColor = true;
            lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblBaslik.Location = new Point(16, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.UseMnemonic = false;
            lblBaslik.Size = new Size(218, 18);
            lblBaslik.TabIndex = 2;
            lblBaslik.Text = "Başlık";
            // 
            // pnlSerit
            // 
            pnlSerit.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            pnlSerit.Appearance.Options.UseBackColor = true;
            pnlSerit.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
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
            Appearance.BackColor = Color.White;
            Appearance.Options.UseBackColor = true;
            Size = new Size(243, 88);
            Controls.Add(lblAciklama);
            Controls.Add(lblDeger);
            Controls.Add(lblBaslik);
            Controls.Add(pnlSerit);
            Name = "BilgiKarti";
            ((System.ComponentModel.ISupportInitialize)pnlSerit).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.LabelControl lblDeger;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.PanelControl pnlSerit;
    }
}
