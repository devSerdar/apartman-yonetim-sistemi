namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmRaporOnizleme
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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            btnPdfKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnYazdir = new DevExpress.XtraEditors.SimpleButton();
            btnOnceki = new DevExpress.XtraEditors.SimpleButton();
            lblSayfa = new DevExpress.XtraEditors.LabelControl();
            btnSonraki = new DevExpress.XtraEditors.SimpleButton();
            btnUzaklastir = new DevExpress.XtraEditors.SimpleButton();
            btnYakinlastir = new DevExpress.XtraEditors.SimpleButton();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            dvBelge = new DevExpress.XtraPrinting.Preview.DocumentViewer();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(btnPdfKaydet);
            pnlUst.Controls.Add(btnYazdir);
            pnlUst.Controls.Add(btnOnceki);
            pnlUst.Controls.Add(lblSayfa);
            pnlUst.Controls.Add(btnSonraki);
            pnlUst.Controls.Add(btnUzaklastir);
            pnlUst.Controls.Add(btnYakinlastir);
            pnlUst.Controls.Add(btnKapat);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(984, 54);
            pnlUst.TabIndex = 0;
            // 
            // btnPdfKaydet
            // 
            btnPdfKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnPdfKaydet.Appearance.ForeColor = Color.White;
            btnPdfKaydet.Appearance.Options.UseBackColor = true;
            btnPdfKaydet.Appearance.Options.UseForeColor = true;
            btnPdfKaydet.Location = new Point(14, 10);
            btnPdfKaydet.Name = "btnPdfKaydet";
            btnPdfKaydet.Size = new Size(120, 34);
            btnPdfKaydet.TabIndex = 0;
            btnPdfKaydet.Text = "PDF Kaydet";
            btnPdfKaydet.Click += btnPdfKaydet_Click;
            // 
            // btnYazdir
            // 
            btnYazdir.Location = new Point(142, 10);
            btnYazdir.Name = "btnYazdir";
            btnYazdir.Size = new Size(100, 34);
            btnYazdir.TabIndex = 1;
            btnYazdir.Text = "Yazdır";
            btnYazdir.Click += btnYazdir_Click;
            // 
            // btnOnceki
            // 
            btnOnceki.Location = new Point(340, 10);
            btnOnceki.Name = "btnOnceki";
            btnOnceki.Size = new Size(80, 34);
            btnOnceki.TabIndex = 2;
            btnOnceki.Text = "Önceki";
            btnOnceki.Click += btnOnceki_Click;
            // 
            // lblSayfa
            // 
            lblSayfa.Appearance.Options.UseTextOptions = true;
            lblSayfa.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblSayfa.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSayfa.Location = new Point(426, 10);
            lblSayfa.Name = "lblSayfa";
            lblSayfa.Size = new Size(110, 34);
            lblSayfa.TabIndex = 3;
            lblSayfa.Text = "Sayfa 1 / 1";
            // 
            // btnSonraki
            // 
            btnSonraki.Location = new Point(542, 10);
            btnSonraki.Name = "btnSonraki";
            btnSonraki.Size = new Size(80, 34);
            btnSonraki.TabIndex = 4;
            btnSonraki.Text = "Sonraki";
            btnSonraki.Click += btnSonraki_Click;
            // 
            // btnUzaklastir
            // 
            btnUzaklastir.Location = new Point(652, 10);
            btnUzaklastir.Name = "btnUzaklastir";
            btnUzaklastir.Size = new Size(96, 34);
            btnUzaklastir.TabIndex = 5;
            btnUzaklastir.Text = "Uzaklaştır";
            btnUzaklastir.Click += btnUzaklastir_Click;
            // 
            // btnYakinlastir
            // 
            btnYakinlastir.Location = new Point(754, 10);
            btnYakinlastir.Name = "btnYakinlastir";
            btnYakinlastir.Size = new Size(96, 34);
            btnYakinlastir.TabIndex = 6;
            btnYakinlastir.Text = "Yakınlaştır";
            btnYakinlastir.Click += btnYakinlastir_Click;
            // 
            // btnKapat
            // 
            btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKapat.DialogResult = DialogResult.Cancel;
            btnKapat.Location = new Point(880, 10);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(90, 34);
            btnKapat.TabIndex = 7;
            btnKapat.Text = "Kapat";
            // 
            // dvBelge
            // 
            dvBelge.Dock = DockStyle.Fill;
            dvBelge.IsMetric = true;
            dvBelge.Location = new Point(0, 54);
            dvBelge.Name = "dvBelge";
            dvBelge.ShowPageMargins = false;
            dvBelge.Size = new Size(984, 607);
            dvBelge.TabIndex = 1;
            dvBelge.Visible = false;
            dvBelge.SelectedPageChanged += dvBelge_SelectedPageChanged;
            // 
            // FrmRaporOnizleme
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnKapat;
            ClientSize = new Size(984, 661);
            Controls.Add(dvBelge);
            Controls.Add(pnlUst);
            MinimizeBox = false;
            MinimumSize = new Size(1000, 500);
            Name = "FrmRaporOnizleme";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Rapor Önizleme";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.SimpleButton btnPdfKaydet;
        private DevExpress.XtraEditors.SimpleButton btnYazdir;
        private DevExpress.XtraEditors.SimpleButton btnOnceki;
        private DevExpress.XtraEditors.LabelControl lblSayfa;
        private DevExpress.XtraEditors.SimpleButton btnSonraki;
        private DevExpress.XtraEditors.SimpleButton btnUzaklastir;
        private DevExpress.XtraEditors.SimpleButton btnYakinlastir;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
        private DevExpress.XtraPrinting.Preview.DocumentViewer dvBelge;
    }
}
