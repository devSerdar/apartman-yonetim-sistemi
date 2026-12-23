namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmGiderler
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
            lblKategori = new DevExpress.XtraEditors.LabelControl();
            cmbKategori = new DevExpress.XtraEditors.ComboBoxEdit();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            grdGiderler = new DevExpress.XtraGrid.GridControl();
            gvGiderler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colKategori = new DevExpress.XtraGrid.Columns.GridColumn();
            colAciklama = new DevExpress.XtraGrid.Columns.GridColumn();
            colTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdGiderler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvGiderler).BeginInit();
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
            cmbDonem.Size = new Size(160, 25);
            cmbDonem.TabIndex = 1;
            cmbDonem.SelectedIndexChanged += Filtre_Degisti;
            // 
            // lblKategori
            // 
            lblKategori.Location = new Point(192, 17);
            lblKategori.Name = "lblKategori";
            lblKategori.TabIndex = 2;
            lblKategori.Text = "Kategori";
            // 
            // cmbKategori
            // 
            cmbKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbKategori.Location = new Point(192, 38);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbKategori.Size = new Size(160, 25);
            cmbKategori.TabIndex = 3;
            cmbKategori.SelectedIndexChanged += Filtre_Degisti;
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeni.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.Appearance.ForeColor = Color.White;
            btnYeni.Appearance.Options.UseBackColor = true;
            btnYeni.Appearance.Options.UseForeColor = true;
            btnYeni.Location = new Point(738, 34);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 34);
            btnYeni.TabIndex = 4;
            btnYeni.Text = "Yeni Gider";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDuzenle.Location = new Point(856, 34);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(90, 34);
            btnDuzenle.TabIndex = 5;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSil.Appearance.ForeColor = Color.FromArgb(180, 35, 24);
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Location = new Point(954, 34);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(80, 34);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // grdGiderler
            // 
            grdGiderler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvGiderler });
            grdGiderler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdGiderler.Location = new Point(20, 82);
            grdGiderler.MainView = gvGiderler;
            grdGiderler.Name = "grdGiderler";
            grdGiderler.Size = new Size(1014, 496);
            grdGiderler.TabIndex = 7;
            // 
            // gvGiderler
            // 
            gvGiderler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colTarih, colKategori, colAciklama, colTutar });
            gvGiderler.GridControl = grdGiderler;
            gvGiderler.Name = "gvGiderler";
            gvGiderler.OptionsBehavior.Editable = false;
            gvGiderler.OptionsView.ShowAutoFilterRow = true;
            gvGiderler.OptionsView.ShowFooter = true;
            gvGiderler.OptionsView.ShowGroupPanel = false;
            gvGiderler.DoubleClick += gvGiderler_DoubleClick;
            // 
            // colTarih
            // 
            colTarih.Caption = "Tarih";
            colTarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTarih.FieldName = "Tarih";
            colTarih.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Tarih", "{0} kayıt") });
            colTarih.Name = "colTarih";
            colTarih.OptionsFilter.AllowAutoFilter = false;
            colTarih.Visible = true;
            colTarih.VisibleIndex = 0;
            colTarih.Width = 132;
            // 
            // colKategori
            // 
            colKategori.Caption = "Kategori";
            colKategori.FieldName = "KategoriAdi";
            colKategori.Name = "colKategori";
            colKategori.Visible = true;
            colKategori.VisibleIndex = 1;
            colKategori.Width = 176;
            // 
            // colAciklama
            // 
            colAciklama.Caption = "Açıklama";
            colAciklama.FieldName = "Aciklama";
            colAciklama.Name = "colAciklama";
            colAciklama.Visible = true;
            colAciklama.VisibleIndex = 2;
            colAciklama.Width = 529;
            // 
            // colTutar
            // 
            colTutar.AppearanceCell.Options.UseTextOptions = true;
            colTutar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colTutar.AppearanceHeader.Options.UseTextOptions = true;
            colTutar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colTutar.Caption = "Tutar";
            colTutar.DisplayFormat.FormatString = "#,##0.00 ₺";
            colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colTutar.FieldName = "Tutar";
            colTutar.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Tutar", "{0:#,##0.00 ₺}") });
            colTutar.Name = "colTutar";
            colTutar.Visible = true;
            colTutar.VisibleIndex = 3;
            colTutar.Width = 176;
            // 
            // FrmGiderler
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(lblDonem);
            Controls.Add(cmbDonem);
            Controls.Add(lblKategori);
            Controls.Add(cmbKategori);
            Controls.Add(btnYeni);
            Controls.Add(btnDuzenle);
            Controls.Add(btnSil);
            Controls.Add(grdGiderler);
            Name = "FrmGiderler";
            Text = "Giderler";
            ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdGiderler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvGiderler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblDonem;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDonem;
        private DevExpress.XtraEditors.LabelControl lblKategori;
        private DevExpress.XtraEditors.ComboBoxEdit cmbKategori;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraGrid.GridControl grdGiderler;
        private DevExpress.XtraGrid.Views.Grid.GridView gvGiderler;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colKategori;
        private DevExpress.XtraGrid.Columns.GridColumn colAciklama;
        private DevExpress.XtraGrid.Columns.GridColumn colTutar;
    }
}
