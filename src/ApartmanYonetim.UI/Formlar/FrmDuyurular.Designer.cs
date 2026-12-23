namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmDuyurular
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
            grpListe = new DevExpress.XtraEditors.GroupControl();
            grdDuyurular = new DevExpress.XtraGrid.GridControl();
            gvDuyurular = new DevExpress.XtraGrid.Views.Grid.GridView();
            colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colBaslik = new DevExpress.XtraGrid.Columns.GridColumn();
            colOnem = new DevExpress.XtraGrid.Columns.GridColumn();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            grpOku = new DevExpress.XtraEditors.GroupControl();
            lblSeciliBaslik = new DevExpress.XtraEditors.LabelControl();
            lblSeciliTarih = new DevExpress.XtraEditors.LabelControl();
            mmoIcerik = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)grpListe).BeginInit();
            grpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdDuyurular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvDuyurular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpOku).BeginInit();
            grpOku.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mmoIcerik.Properties).BeginInit();
            SuspendLayout();
            // 
            // grpListe
            // 
            grpListe.Controls.Add(grdDuyurular);
            grpListe.Controls.Add(btnYeni);
            grpListe.Controls.Add(btnDuzenle);
            grpListe.Controls.Add(btnSil);
            grpListe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpListe.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpListe.AppearanceCaption.Options.UseFont = true;
            grpListe.Location = new Point(20, 18);
            grpListe.Name = "grpListe";
            grpListe.Size = new Size(520, 587);
            grpListe.TabIndex = 0;
            grpListe.Text = "Duyuru listesi";
            // 
            // grdDuyurular
            // 
            grdDuyurular.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvDuyurular });
            grdDuyurular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdDuyurular.Location = new Point(14, 36);
            grdDuyurular.MainView = gvDuyurular;
            grdDuyurular.Name = "grdDuyurular";
            grdDuyurular.Size = new Size(492, 492);
            grdDuyurular.TabIndex = 1;
            // 
            // gvDuyurular
            // 
            gvDuyurular.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colTarih, colBaslik, colOnem });
            gvDuyurular.GridControl = grdDuyurular;
            gvDuyurular.Name = "gvDuyurular";
            gvDuyurular.OptionsBehavior.Editable = false;
            gvDuyurular.OptionsView.ShowGroupPanel = false;
            gvDuyurular.FocusedRowChanged += gvDuyurular_FocusedRowChanged;
            // 
            // colTarih
            // 
            colTarih.Caption = "Tarih";
            colTarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTarih.FieldName = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.Visible = true;
            colTarih.VisibleIndex = 0;
            colTarih.Width = 111;
            // 
            // colBaslik
            // 
            colBaslik.Caption = "Başlık";
            colBaslik.FieldName = "Baslik";
            colBaslik.Name = "colBaslik";
            colBaslik.Visible = true;
            colBaslik.VisibleIndex = 1;
            colBaslik.Width = 287;
            // 
            // colOnem
            // 
            colOnem.Caption = "Önem";
            colOnem.FieldName = "OnemAdi";
            colOnem.Name = "colOnem";
            colOnem.Visible = true;
            colOnem.VisibleIndex = 2;
            colOnem.Width = 93;
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYeni.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.Appearance.ForeColor = Color.White;
            btnYeni.Appearance.Options.UseBackColor = true;
            btnYeni.Appearance.Options.UseForeColor = true;
            btnYeni.Location = new Point(14, 540);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(120, 34);
            btnYeni.TabIndex = 2;
            btnYeni.Text = "Yeni Duyuru";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDuzenle.Location = new Point(142, 540);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(100, 34);
            btnDuzenle.TabIndex = 3;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSil.Appearance.ForeColor = Color.FromArgb(180, 35, 24);
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Location = new Point(250, 540);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 34);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // grpOku
            // 
            grpOku.Controls.Add(lblSeciliBaslik);
            grpOku.Controls.Add(lblSeciliTarih);
            grpOku.Controls.Add(mmoIcerik);
            grpOku.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpOku.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpOku.AppearanceCaption.Options.UseFont = true;
            grpOku.Location = new Point(554, 18);
            grpOku.Name = "grpOku";
            grpOku.Size = new Size(480, 587);
            grpOku.TabIndex = 1;
            grpOku.Text = "Seçili duyuru";
            // 
            // lblSeciliBaslik
            // 
            lblSeciliBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSeciliBaslik.Appearance.Font = new Font("Segoe UI Semibold", 12.75F);
            lblSeciliBaslik.Appearance.ForeColor = Color.FromArgb(31, 41, 55);
            lblSeciliBaslik.Appearance.Options.UseFont = true;
            lblSeciliBaslik.Appearance.Options.UseForeColor = true;
            lblSeciliBaslik.Appearance.Options.UseTextOptions = true;
            lblSeciliBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblSeciliBaslik.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblSeciliBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSeciliBaslik.Location = new Point(16, 36);
            lblSeciliBaslik.Name = "lblSeciliBaslik";
            lblSeciliBaslik.UseMnemonic = false;
            lblSeciliBaslik.Size = new Size(452, 52);
            lblSeciliBaslik.TabIndex = 0;
            lblSeciliBaslik.Text = "";
            // 
            // lblSeciliTarih
            // 
            lblSeciliTarih.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblSeciliTarih.Appearance.Options.UseForeColor = true;
            lblSeciliTarih.Location = new Point(17, 90);
            lblSeciliTarih.Name = "lblSeciliTarih";
            lblSeciliTarih.TabIndex = 1;
            lblSeciliTarih.Text = "";
            // 
            // mmoIcerik
            // 
            mmoIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mmoIcerik.Location = new Point(14, 118);
            mmoIcerik.Name = "mmoIcerik";
            mmoIcerik.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            mmoIcerik.Properties.ReadOnly = true;
            mmoIcerik.Size = new Size(452, 450);
            mmoIcerik.TabIndex = 2;
            // 
            // FrmDuyurular
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(grpListe);
            Controls.Add(grpOku);
            Name = "FrmDuyurular";
            Text = "Duyurular";
            ((System.ComponentModel.ISupportInitialize)grpListe).EndInit();
            grpListe.ResumeLayout(false);
            grpListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdDuyurular).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvDuyurular).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpOku).EndInit();
            grpOku.ResumeLayout(false);
            grpOku.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)mmoIcerik.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpListe;
        private DevExpress.XtraGrid.GridControl grdDuyurular;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDuyurular;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colBaslik;
        private DevExpress.XtraGrid.Columns.GridColumn colOnem;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.GroupControl grpOku;
        private DevExpress.XtraEditors.LabelControl lblSeciliBaslik;
        private DevExpress.XtraEditors.LabelControl lblSeciliTarih;
        private DevExpress.XtraEditors.MemoEdit mmoIcerik;
    }
}
