namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmAidatlar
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
            lblDonem = new DevExpress.XtraEditors.LabelControl();
            cmbDonem = new DevExpress.XtraEditors.ComboBoxEdit();
            lblBlok = new DevExpress.XtraEditors.LabelControl();
            cmbBlok = new DevExpress.XtraEditors.ComboBoxEdit();
            lblDurum = new DevExpress.XtraEditors.LabelControl();
            cmbDurum = new DevExpress.XtraEditors.ComboBoxEdit();
            btnTahakkuk = new DevExpress.XtraEditors.SimpleButton();
            btnAyarlar = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            grdAidatlar = new DevExpress.XtraGrid.GridControl();
            gvAidatlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colDaire = new DevExpress.XtraGrid.Columns.GridColumn();
            colSakin = new DevExpress.XtraGrid.Columns.GridColumn();
            colDonem = new DevExpress.XtraGrid.Columns.GridColumn();
            colSonOdeme = new DevExpress.XtraGrid.Columns.GridColumn();
            colTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            colOdenen = new DevExpress.XtraGrid.Columns.GridColumn();
            colKalan = new DevExpress.XtraGrid.Columns.GridColumn();
            colGecikme = new DevExpress.XtraGrid.Columns.GridColumn();
            colToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbBlok.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdAidatlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvAidatlar).BeginInit();
            SuspendLayout();
            // 
            // lblDonem
            // 
            lblDonem.Location = new Point(20, 17);
            lblDonem.Name = "lblDonem";
            lblDonem.TabIndex = 0;
            lblDonem.Text = "Dönem";
            // 
            // cmbDonem
            // 
            cmbDonem.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDonem.Location = new Point(20, 38);
            cmbDonem.Name = "cmbDonem";
            cmbDonem.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDonem.Size = new Size(150, 25);
            cmbDonem.TabIndex = 1;
            cmbDonem.SelectedIndexChanged += Filtre_Degisti;
            // 
            // lblBlok
            // 
            lblBlok.Location = new Point(182, 17);
            lblBlok.Name = "lblBlok";
            lblBlok.TabIndex = 2;
            lblBlok.Text = "Blok";
            // 
            // cmbBlok
            // 
            cmbBlok.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbBlok.Location = new Point(182, 38);
            cmbBlok.Name = "cmbBlok";
            cmbBlok.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbBlok.Size = new Size(130, 25);
            cmbBlok.TabIndex = 3;
            cmbBlok.SelectedIndexChanged += Filtre_Degisti;
            // 
            // lblDurum
            // 
            lblDurum.Location = new Point(324, 17);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Ödeme durumu";
            // 
            // cmbDurum
            // 
            cmbDurum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDurum.Location = new Point(324, 38);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDurum.Size = new Size(140, 25);
            cmbDurum.TabIndex = 5;
            cmbDurum.SelectedIndexChanged += Filtre_Degisti;
            // 
            // btnTahakkuk
            // 
            btnTahakkuk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTahakkuk.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnTahakkuk.Appearance.ForeColor = Color.White;
            btnTahakkuk.Appearance.Options.UseBackColor = true;
            btnTahakkuk.Appearance.Options.UseForeColor = true;
            btnTahakkuk.Location = new Point(668, 34);
            btnTahakkuk.Name = "btnTahakkuk";
            btnTahakkuk.Size = new Size(130, 34);
            btnTahakkuk.TabIndex = 6;
            btnTahakkuk.Text = "Toplu Tahakkuk";
            btnTahakkuk.Click += btnTahakkuk_Click;
            // 
            // btnAyarlar
            // 
            btnAyarlar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAyarlar.Location = new Point(806, 34);
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Size = new Size(120, 34);
            btnAyarlar.TabIndex = 7;
            btnAyarlar.Text = "Aidat Ayarları";
            btnAyarlar.Click += btnAyarlar_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSil.Appearance.ForeColor = Color.FromArgb(180, 35, 24);
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Location = new Point(934, 34);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 34);
            btnSil.TabIndex = 8;
            btnSil.Text = "Borcu Sil";
            btnSil.Click += btnSil_Click;
            // 
            // grdAidatlar
            // 
            grdAidatlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvAidatlar });
            grdAidatlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdAidatlar.Location = new Point(20, 82);
            grdAidatlar.MainView = gvAidatlar;
            grdAidatlar.Name = "grdAidatlar";
            grdAidatlar.Size = new Size(1014, 496);
            grdAidatlar.TabIndex = 9;
            // 
            // gvAidatlar
            // 
            gvAidatlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDaire, colSakin, colDonem, colSonOdeme, colTutar, colOdenen, colKalan, colGecikme, colToplam, colDurum });
            gvAidatlar.GridControl = grdAidatlar;
            gvAidatlar.Name = "gvAidatlar";
            gvAidatlar.OptionsBehavior.Editable = false;
            gvAidatlar.OptionsFind.AlwaysVisible = true;
            gvAidatlar.OptionsFind.FindDelay = 300;
            gvAidatlar.OptionsFind.FindNullPrompt = "Listede ara (daire, sakin, dönem veya durum)";
            gvAidatlar.OptionsFind.ShowFindButton = false;
            gvAidatlar.OptionsFind.ParserKind = DevExpress.Data.Filtering.FindPanelParserKind.Exact;
            gvAidatlar.OptionsView.ShowFooter = true;
            gvAidatlar.OptionsView.ShowGroupPanel = false;
            gvAidatlar.RowCellStyle += gvAidatlar_RowCellStyle;
            // 
            // colDaire
            // 
            colDaire.Caption = "Daire";
            colDaire.FieldName = "DaireEtiketi";
            colDaire.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "DaireEtiketi", "{0} kayıt") });
            colDaire.Name = "colDaire";
            colDaire.Visible = true;
            colDaire.VisibleIndex = 0;
            colDaire.Width = 76;
            // 
            // colSakin
            // 
            colSakin.Caption = "Sorumlu sakin";
            colSakin.FieldName = "SakinAdi";
            colSakin.Name = "colSakin";
            colSakin.Visible = true;
            colSakin.VisibleIndex = 1;
            colSakin.Width = 118;
            // 
            // colDonem
            // 
            colDonem.Caption = "Dönem";
            colDonem.FieldName = "DonemAdi";
            colDonem.FieldNameSortGroup = "SonOdemeTarihi";
            colDonem.Name = "colDonem";
            colDonem.Visible = true;
            colDonem.VisibleIndex = 2;
            colDonem.Width = 92;
            // 
            // colSonOdeme
            // 
            colSonOdeme.Caption = "Son ödeme";
            colSonOdeme.DisplayFormat.FormatString = "dd.MM.yyyy";
            colSonOdeme.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colSonOdeme.FieldName = "SonOdemeTarihi";
            colSonOdeme.Name = "colSonOdeme";
            colSonOdeme.Visible = true;
            colSonOdeme.VisibleIndex = 3;
            colSonOdeme.Width = 82;
            // 
            // colTutar
            // 
            colTutar.AppearanceCell.Options.UseTextOptions = true;
            colTutar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colTutar.AppearanceHeader.Options.UseTextOptions = true;
            colTutar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colTutar.Caption = "Aidat";
            colTutar.DisplayFormat.FormatString = "#,##0.00 ₺";
            colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colTutar.FieldName = "Tutar";
            colTutar.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Tutar", "{0:#,##0.00 ₺}") });
            colTutar.Name = "colTutar";
            colTutar.Visible = true;
            colTutar.VisibleIndex = 4;
            colTutar.Width = 107;
            // 
            // colOdenen
            // 
            colOdenen.AppearanceCell.Options.UseTextOptions = true;
            colOdenen.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colOdenen.AppearanceHeader.Options.UseTextOptions = true;
            colOdenen.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colOdenen.Caption = "Ödenen";
            colOdenen.DisplayFormat.FormatString = "#,##0.00 ₺";
            colOdenen.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colOdenen.FieldName = "Odenen";
            colOdenen.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Odenen", "{0:#,##0.00 ₺}") });
            colOdenen.Name = "colOdenen";
            colOdenen.Visible = true;
            colOdenen.VisibleIndex = 5;
            colOdenen.Width = 96;
            // 
            // colKalan
            // 
            colKalan.AppearanceCell.Options.UseTextOptions = true;
            colKalan.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colKalan.AppearanceHeader.Options.UseTextOptions = true;
            colKalan.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colKalan.Caption = "Kalan";
            colKalan.DisplayFormat.FormatString = "#,##0.00 ₺";
            colKalan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colKalan.FieldName = "Kalan";
            colKalan.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Kalan", "{0:#,##0.00 ₺}") });
            colKalan.Name = "colKalan";
            colKalan.Visible = true;
            colKalan.VisibleIndex = 6;
            colKalan.Width = 94;
            // 
            // colGecikme
            // 
            colGecikme.AppearanceCell.Options.UseTextOptions = true;
            colGecikme.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colGecikme.AppearanceHeader.Options.UseTextOptions = true;
            colGecikme.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colGecikme.Caption = "Gecikme";
            colGecikme.DisplayFormat.FormatString = "#,##0.00 ₺";
            colGecikme.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colGecikme.FieldName = "Gecikme";
            colGecikme.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Gecikme", "{0:#,##0.00 ₺}") });
            colGecikme.Name = "colGecikme";
            colGecikme.Visible = true;
            colGecikme.VisibleIndex = 7;
            colGecikme.Width = 84;
            // 
            // colToplam
            // 
            colToplam.AppearanceCell.Options.UseTextOptions = true;
            colToplam.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colToplam.AppearanceHeader.Options.UseTextOptions = true;
            colToplam.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colToplam.Caption = "Toplam borç";
            colToplam.DisplayFormat.FormatString = "#,##0.00 ₺";
            colToplam.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colToplam.FieldName = "Toplam";
            colToplam.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Toplam", "{0:#,##0.00 ₺}") });
            colToplam.Name = "colToplam";
            colToplam.Visible = true;
            colToplam.VisibleIndex = 8;
            colToplam.Width = 98;
            // 
            // colDurum
            // 
            colDurum.Caption = "Durum";
            colDurum.FieldName = "DurumAdi";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 9;
            colDurum.Width = 172;
            // 
            // FrmAidatlar
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(lblDonem);
            Controls.Add(cmbDonem);
            Controls.Add(lblBlok);
            Controls.Add(cmbBlok);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(btnTahakkuk);
            Controls.Add(btnAyarlar);
            Controls.Add(btnSil);
            Controls.Add(grdAidatlar);
            Name = "FrmAidatlar";
            Text = "Aidatlar";
            ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbBlok.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdAidatlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvAidatlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblDonem;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDonem;
        private DevExpress.XtraEditors.LabelControl lblBlok;
        private DevExpress.XtraEditors.ComboBoxEdit cmbBlok;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.SimpleButton btnTahakkuk;
        private DevExpress.XtraEditors.SimpleButton btnAyarlar;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraGrid.GridControl grdAidatlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvAidatlar;
        private DevExpress.XtraGrid.Columns.GridColumn colDaire;
        private DevExpress.XtraGrid.Columns.GridColumn colSakin;
        private DevExpress.XtraGrid.Columns.GridColumn colDonem;
        private DevExpress.XtraGrid.Columns.GridColumn colSonOdeme;
        private DevExpress.XtraGrid.Columns.GridColumn colTutar;
        private DevExpress.XtraGrid.Columns.GridColumn colOdenen;
        private DevExpress.XtraGrid.Columns.GridColumn colKalan;
        private DevExpress.XtraGrid.Columns.GridColumn colGecikme;
        private DevExpress.XtraGrid.Columns.GridColumn colToplam;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
    }
}
