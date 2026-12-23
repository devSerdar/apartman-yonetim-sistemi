namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmDaireler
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
            grpBloklar = new DevExpress.XtraEditors.GroupControl();
            grdBloklar = new DevExpress.XtraGrid.GridControl();
            gvBloklar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colBlokAd = new DevExpress.XtraGrid.Columns.GridColumn();
            colBlokKat = new DevExpress.XtraGrid.Columns.GridColumn();
            btnBlokEkle = new DevExpress.XtraEditors.SimpleButton();
            btnBlokDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnBlokSil = new DevExpress.XtraEditors.SimpleButton();
            grpDaireler = new DevExpress.XtraEditors.GroupControl();
            chkTumBloklar = new DevExpress.XtraEditors.CheckEdit();
            grdDaireler = new DevExpress.XtraGrid.GridControl();
            gvDaireler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colBlok = new DevExpress.XtraGrid.Columns.GridColumn();
            colNo = new DevExpress.XtraGrid.Columns.GridColumn();
            colKat = new DevExpress.XtraGrid.Columns.GridColumn();
            colTip = new DevExpress.XtraGrid.Columns.GridColumn();
            colMetrekare = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            btnDaireEkle = new DevExpress.XtraEditors.SimpleButton();
            btnDaireDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnDaireSil = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)grpBloklar).BeginInit();
            grpBloklar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdBloklar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvBloklar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpDaireler).BeginInit();
            grpDaireler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chkTumBloklar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdDaireler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvDaireler).BeginInit();
            SuspendLayout();
            // 
            // grpBloklar
            // 
            grpBloklar.Controls.Add(grdBloklar);
            grpBloklar.Controls.Add(btnBlokEkle);
            grpBloklar.Controls.Add(btnBlokDuzenle);
            grpBloklar.Controls.Add(btnBlokSil);
            grpBloklar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpBloklar.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpBloklar.AppearanceCaption.Options.UseFont = true;
            grpBloklar.Location = new Point(20, 18);
            grpBloklar.Name = "grpBloklar";
            grpBloklar.Size = new Size(330, 587);
            grpBloklar.TabIndex = 0;
            grpBloklar.Text = "Bloklar";
            // 
            // grdBloklar
            // 
            grdBloklar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvBloklar });
            grdBloklar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdBloklar.Location = new Point(14, 36);
            grdBloklar.MainView = gvBloklar;
            grdBloklar.Name = "grdBloklar";
            grdBloklar.Size = new Size(302, 492);
            grdBloklar.TabIndex = 1;
            // 
            // gvBloklar
            // 
            gvBloklar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colBlokAd, colBlokKat });
            gvBloklar.GridControl = grdBloklar;
            gvBloklar.Name = "gvBloklar";
            gvBloklar.OptionsBehavior.Editable = false;
            gvBloklar.OptionsView.ShowGroupPanel = false;
            gvBloklar.FocusedRowChanged += gvBloklar_FocusedRowChanged;
            // 
            // colBlokAd
            // 
            colBlokAd.Caption = "Blok";
            colBlokAd.FieldName = "Ad";
            colBlokAd.Name = "colBlokAd";
            colBlokAd.Visible = true;
            colBlokAd.VisibleIndex = 0;
            colBlokAd.Width = 173;
            // 
            // colBlokKat
            // 
            colBlokKat.AppearanceCell.Options.UseTextOptions = true;
            colBlokKat.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colBlokKat.AppearanceHeader.Options.UseTextOptions = true;
            colBlokKat.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colBlokKat.Caption = "Kat sayısı";
            colBlokKat.FieldName = "KatSayisi";
            colBlokKat.Name = "colBlokKat";
            colBlokKat.Visible = true;
            colBlokKat.VisibleIndex = 1;
            colBlokKat.Width = 129;
            // 
            // btnBlokEkle
            // 
            btnBlokEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBlokEkle.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnBlokEkle.Appearance.ForeColor = Color.White;
            btnBlokEkle.Appearance.Options.UseBackColor = true;
            btnBlokEkle.Appearance.Options.UseForeColor = true;
            btnBlokEkle.Location = new Point(14, 540);
            btnBlokEkle.Name = "btnBlokEkle";
            btnBlokEkle.Size = new Size(98, 34);
            btnBlokEkle.TabIndex = 2;
            btnBlokEkle.Text = "Yeni Blok";
            btnBlokEkle.Click += btnBlokEkle_Click;
            // 
            // btnBlokDuzenle
            // 
            btnBlokDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBlokDuzenle.Location = new Point(118, 540);
            btnBlokDuzenle.Name = "btnBlokDuzenle";
            btnBlokDuzenle.Size = new Size(96, 34);
            btnBlokDuzenle.TabIndex = 3;
            btnBlokDuzenle.Text = "Düzenle";
            btnBlokDuzenle.Click += btnBlokDuzenle_Click;
            // 
            // btnBlokSil
            // 
            btnBlokSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBlokSil.Appearance.ForeColor = Color.FromArgb(180, 35, 24);
            btnBlokSil.Appearance.Options.UseForeColor = true;
            btnBlokSil.Location = new Point(220, 540);
            btnBlokSil.Name = "btnBlokSil";
            btnBlokSil.Size = new Size(96, 34);
            btnBlokSil.TabIndex = 4;
            btnBlokSil.Text = "Sil";
            btnBlokSil.Click += btnBlokSil_Click;
            // 
            // grpDaireler
            // 
            grpDaireler.Controls.Add(chkTumBloklar);
            grpDaireler.Controls.Add(grdDaireler);
            grpDaireler.Controls.Add(btnDaireEkle);
            grpDaireler.Controls.Add(btnDaireDuzenle);
            grpDaireler.Controls.Add(btnDaireSil);
            grpDaireler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDaireler.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpDaireler.AppearanceCaption.Options.UseFont = true;
            grpDaireler.Location = new Point(364, 18);
            grpDaireler.Name = "grpDaireler";
            grpDaireler.Size = new Size(670, 587);
            grpDaireler.TabIndex = 1;
            grpDaireler.Text = "Daireler";
            // 
            // chkTumBloklar
            // 
            chkTumBloklar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            chkTumBloklar.Location = new Point(426, 545);
            chkTumBloklar.Name = "chkTumBloklar";
            chkTumBloklar.Properties.Caption = "Tüm blokların dairelerini göster";
            chkTumBloklar.Size = new Size(230, 25);
            chkTumBloklar.TabIndex = 1;
            chkTumBloklar.CheckedChanged += chkTumBloklar_CheckedChanged;
            // 
            // grdDaireler
            // 
            grdDaireler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvDaireler });
            grdDaireler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdDaireler.Location = new Point(14, 36);
            grdDaireler.MainView = gvDaireler;
            grdDaireler.Name = "grdDaireler";
            grdDaireler.Size = new Size(642, 492);
            grdDaireler.TabIndex = 2;
            // 
            // gvDaireler
            // 
            gvDaireler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colBlok, colNo, colKat, colTip, colMetrekare, colDurum });
            gvDaireler.GridControl = grdDaireler;
            gvDaireler.Name = "gvDaireler";
            gvDaireler.OptionsBehavior.Editable = false;
            gvDaireler.OptionsView.ShowGroupPanel = false;
            gvDaireler.DoubleClick += gvDaireler_DoubleClick;
            // 
            // colBlok
            // 
            colBlok.Caption = "Blok";
            colBlok.FieldName = "BlokAdi";
            colBlok.Name = "colBlok";
            colBlok.Visible = true;
            colBlok.VisibleIndex = 0;
            colBlok.Width = 137;
            // 
            // colNo
            // 
            colNo.AppearanceCell.Options.UseTextOptions = true;
            colNo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colNo.AppearanceHeader.Options.UseTextOptions = true;
            colNo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colNo.Caption = "Daire no";
            colNo.FieldName = "No";
            colNo.Name = "colNo";
            colNo.Visible = true;
            colNo.VisibleIndex = 1;
            colNo.Width = 96;
            // 
            // colKat
            // 
            colKat.AppearanceCell.Options.UseTextOptions = true;
            colKat.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colKat.AppearanceHeader.Options.UseTextOptions = true;
            colKat.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colKat.Caption = "Kat";
            colKat.FieldName = "Kat";
            colKat.Name = "colKat";
            colKat.Visible = true;
            colKat.VisibleIndex = 2;
            colKat.Width = 82;
            // 
            // colTip
            // 
            colTip.Caption = "Tip";
            colTip.FieldName = "Tip";
            colTip.Name = "colTip";
            colTip.Visible = true;
            colTip.VisibleIndex = 3;
            colTip.Width = 96;
            // 
            // colMetrekare
            // 
            colMetrekare.AppearanceCell.Options.UseTextOptions = true;
            colMetrekare.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colMetrekare.AppearanceHeader.Options.UseTextOptions = true;
            colMetrekare.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colMetrekare.Caption = "Metrekare";
            colMetrekare.FieldName = "Metrekare";
            colMetrekare.Name = "colMetrekare";
            colMetrekare.Visible = true;
            colMetrekare.VisibleIndex = 4;
            colMetrekare.Width = 109;
            // 
            // colDurum
            // 
            colDurum.Caption = "Durum";
            colDurum.FieldName = "DurumAdi";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 5;
            colDurum.Width = 123;
            // 
            // btnDaireEkle
            // 
            btnDaireEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDaireEkle.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnDaireEkle.Appearance.ForeColor = Color.White;
            btnDaireEkle.Appearance.Options.UseBackColor = true;
            btnDaireEkle.Appearance.Options.UseForeColor = true;
            btnDaireEkle.Location = new Point(14, 540);
            btnDaireEkle.Name = "btnDaireEkle";
            btnDaireEkle.Size = new Size(110, 34);
            btnDaireEkle.TabIndex = 3;
            btnDaireEkle.Text = "Yeni Daire";
            btnDaireEkle.Click += btnDaireEkle_Click;
            // 
            // btnDaireDuzenle
            // 
            btnDaireDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDaireDuzenle.Location = new Point(130, 540);
            btnDaireDuzenle.Name = "btnDaireDuzenle";
            btnDaireDuzenle.Size = new Size(100, 34);
            btnDaireDuzenle.TabIndex = 4;
            btnDaireDuzenle.Text = "Düzenle";
            btnDaireDuzenle.Click += btnDaireDuzenle_Click;
            // 
            // btnDaireSil
            // 
            btnDaireSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDaireSil.Appearance.ForeColor = Color.FromArgb(180, 35, 24);
            btnDaireSil.Appearance.Options.UseForeColor = true;
            btnDaireSil.Location = new Point(236, 540);
            btnDaireSil.Name = "btnDaireSil";
            btnDaireSil.Size = new Size(100, 34);
            btnDaireSil.TabIndex = 5;
            btnDaireSil.Text = "Sil";
            btnDaireSil.Click += btnDaireSil_Click;
            // 
            // FrmDaireler
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(grpBloklar);
            Controls.Add(grpDaireler);
            Name = "FrmDaireler";
            Text = "Blok ve Daireler";
            ((System.ComponentModel.ISupportInitialize)grpBloklar).EndInit();
            grpBloklar.ResumeLayout(false);
            grpBloklar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdBloklar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvBloklar).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpDaireler).EndInit();
            grpDaireler.ResumeLayout(false);
            grpDaireler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chkTumBloklar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdDaireler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvDaireler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpBloklar;
        private DevExpress.XtraGrid.GridControl grdBloklar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBloklar;
        private DevExpress.XtraGrid.Columns.GridColumn colBlokAd;
        private DevExpress.XtraGrid.Columns.GridColumn colBlokKat;
        private DevExpress.XtraEditors.SimpleButton btnBlokEkle;
        private DevExpress.XtraEditors.SimpleButton btnBlokDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnBlokSil;
        private DevExpress.XtraEditors.GroupControl grpDaireler;
        private DevExpress.XtraEditors.CheckEdit chkTumBloklar;
        private DevExpress.XtraGrid.GridControl grdDaireler;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDaireler;
        private DevExpress.XtraGrid.Columns.GridColumn colBlok;
        private DevExpress.XtraGrid.Columns.GridColumn colNo;
        private DevExpress.XtraGrid.Columns.GridColumn colKat;
        private DevExpress.XtraGrid.Columns.GridColumn colTip;
        private DevExpress.XtraGrid.Columns.GridColumn colMetrekare;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraEditors.SimpleButton btnDaireEkle;
        private DevExpress.XtraEditors.SimpleButton btnDaireDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnDaireSil;
    }
}
