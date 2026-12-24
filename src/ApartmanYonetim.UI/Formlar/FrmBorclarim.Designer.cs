namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmBorclarim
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
            tblKartlar = new DevExpress.Utils.Layout.TablePanel();
            krtBorc = new Kontroller.BilgiKarti();
            krtGecikme = new Kontroller.BilgiKarti();
            krtSonOdeme = new Kontroller.BilgiKarti();
            grpAidatlar = new DevExpress.XtraEditors.GroupControl();
            chkSadeceBorc = new DevExpress.XtraEditors.CheckEdit();
            grdAidatlar = new DevExpress.XtraGrid.GridControl();
            gvAidatlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colDonem = new DevExpress.XtraGrid.Columns.GridColumn();
            colSonOdeme = new DevExpress.XtraGrid.Columns.GridColumn();
            colTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            colOdenen = new DevExpress.XtraGrid.Columns.GridColumn();
            colKalan = new DevExpress.XtraGrid.Columns.GridColumn();
            colGecikme = new DevExpress.XtraGrid.Columns.GridColumn();
            colToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            grpOdemeler = new DevExpress.XtraEditors.GroupControl();
            btnMakbuzGoruntule = new DevExpress.XtraEditors.SimpleButton();
            grdOdemeler = new DevExpress.XtraGrid.GridControl();
            gvOdemeler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colMakbuzNo = new DevExpress.XtraGrid.Columns.GridColumn();
            colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colDonemler = new DevExpress.XtraGrid.Columns.GridColumn();
            colYontem = new DevExpress.XtraGrid.Columns.GridColumn();
            colOdemeTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)tblKartlar).BeginInit();
            tblKartlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpAidatlar).BeginInit();
            grpAidatlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chkSadeceBorc.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdAidatlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvAidatlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpOdemeler).BeginInit();
            grpOdemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdOdemeler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvOdemeler).BeginInit();
            SuspendLayout();
            // 
            // tblKartlar
            // 
            tblKartlar.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] { new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 33.3333321F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 33.3333321F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 33.3333321F) });
            tblKartlar.Controls.Add(krtBorc);
            tblKartlar.Controls.Add(krtGecikme);
            tblKartlar.Controls.Add(krtSonOdeme);
            tblKartlar.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] { new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 100F) });
            tblKartlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblKartlar.Location = new Point(20, 18);
            tblKartlar.Name = "tblKartlar";
            tblKartlar.Size = new Size(1014, 100);
            tblKartlar.TabIndex = 0;
            // 
            // krtBorc
            // 
            krtBorc.Baslik = "Toplam borcum";
            krtBorc.Dock = DockStyle.Fill;
            krtBorc.Location = new Point(0, 0);
            krtBorc.Margin = new Padding(0, 0, 14, 12);
            krtBorc.Name = "krtBorc";
            krtBorc.Size = new Size(243, 88);
            krtBorc.TabIndex = 0;
            tblKartlar.SetColumn(krtBorc, 0);
            tblKartlar.SetRow(krtBorc, 0);
            // 
            // krtGecikme
            // 
            krtGecikme.Baslik = "İşleyen gecikme bedeli";
            krtGecikme.Dock = DockStyle.Fill;
            krtGecikme.Location = new Point(0, 0);
            krtGecikme.Margin = new Padding(0, 0, 14, 12);
            krtGecikme.Name = "krtGecikme";
            krtGecikme.Size = new Size(243, 88);
            krtGecikme.TabIndex = 1;
            tblKartlar.SetColumn(krtGecikme, 1);
            tblKartlar.SetRow(krtGecikme, 0);
            // 
            // krtSonOdeme
            // 
            krtSonOdeme.Baslik = "Son ödemem";
            krtSonOdeme.Dock = DockStyle.Fill;
            krtSonOdeme.Location = new Point(0, 0);
            krtSonOdeme.Margin = new Padding(0, 0, 0, 12);
            krtSonOdeme.Name = "krtSonOdeme";
            krtSonOdeme.Size = new Size(243, 88);
            krtSonOdeme.TabIndex = 2;
            tblKartlar.SetColumn(krtSonOdeme, 2);
            tblKartlar.SetRow(krtSonOdeme, 0);
            // 
            // grpAidatlar
            // 
            grpAidatlar.Controls.Add(chkSadeceBorc);
            grpAidatlar.Controls.Add(grdAidatlar);
            grpAidatlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpAidatlar.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpAidatlar.AppearanceCaption.Options.UseFont = true;
            grpAidatlar.Location = new Point(20, 122);
            grpAidatlar.Name = "grpAidatlar";
            grpAidatlar.Size = new Size(1014, 254);
            grpAidatlar.TabIndex = 1;
            grpAidatlar.Text = "Aidatlarım";
            // 
            // chkSadeceBorc
            // 
            chkSadeceBorc.Location = new Point(12, 28);
            chkSadeceBorc.Name = "chkSadeceBorc";
            chkSadeceBorc.Properties.Caption = "Yalnızca ödenmemişleri göster";
            chkSadeceBorc.Size = new Size(230, 25);
            chkSadeceBorc.TabIndex = 1;
            chkSadeceBorc.CheckedChanged += chkSadeceBorc_CheckedChanged;
            // 
            // grdAidatlar
            // 
            grdAidatlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvAidatlar });
            grdAidatlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdAidatlar.Location = new Point(14, 56);
            grdAidatlar.MainView = gvAidatlar;
            grdAidatlar.Name = "grdAidatlar";
            grdAidatlar.Size = new Size(986, 184);
            grdAidatlar.TabIndex = 2;
            // 
            // gvAidatlar
            // 
            gvAidatlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDonem, colSonOdeme, colTutar, colOdenen, colKalan, colGecikme, colToplam, colDurum });
            gvAidatlar.GridControl = grdAidatlar;
            gvAidatlar.Name = "gvAidatlar";
            gvAidatlar.OptionsBehavior.Editable = false;
            gvAidatlar.OptionsView.ShowGroupPanel = false;
            gvAidatlar.RowCellStyle += gvAidatlar_RowCellStyle;
            // 
            // colDonem
            // 
            colDonem.Caption = "Dönem";
            colDonem.FieldName = "DonemAdi";
            colDonem.FieldNameSortGroup = "SonOdemeTarihi";
            colDonem.Name = "colDonem";
            colDonem.Visible = true;
            colDonem.VisibleIndex = 0;
            colDonem.Width = 139;
            // 
            // colSonOdeme
            // 
            colSonOdeme.Caption = "Son ödeme";
            colSonOdeme.DisplayFormat.FormatString = "dd.MM.yyyy";
            colSonOdeme.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colSonOdeme.FieldName = "SonOdemeTarihi";
            colSonOdeme.Name = "colSonOdeme";
            colSonOdeme.Visible = true;
            colSonOdeme.VisibleIndex = 1;
            colSonOdeme.Width = 111;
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
            colTutar.Name = "colTutar";
            colTutar.Visible = true;
            colTutar.VisibleIndex = 2;
            colTutar.Width = 111;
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
            colOdenen.Name = "colOdenen";
            colOdenen.Visible = true;
            colOdenen.VisibleIndex = 3;
            colOdenen.Width = 111;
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
            colKalan.Name = "colKalan";
            colKalan.Visible = true;
            colKalan.VisibleIndex = 4;
            colKalan.Width = 111;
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
            colGecikme.Name = "colGecikme";
            colGecikme.Visible = true;
            colGecikme.VisibleIndex = 5;
            colGecikme.Width = 111;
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
            colToplam.Name = "colToplam";
            colToplam.Visible = true;
            colToplam.VisibleIndex = 6;
            colToplam.Width = 111;
            // 
            // colDurum
            // 
            colDurum.Caption = "Durum";
            colDurum.FieldName = "DurumAdi";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 7;
            colDurum.Width = 181;
            // 
            // grpOdemeler
            // 
            grpOdemeler.Controls.Add(btnMakbuzGoruntule);
            grpOdemeler.Controls.Add(grdOdemeler);
            grpOdemeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpOdemeler.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpOdemeler.AppearanceCaption.Options.UseFont = true;
            grpOdemeler.Location = new Point(20, 390);
            grpOdemeler.Name = "grpOdemeler";
            grpOdemeler.Size = new Size(1014, 215);
            grpOdemeler.TabIndex = 2;
            grpOdemeler.Text = "Ödeme geçmişim";
            // 
            // btnMakbuzGoruntule
            // 
            btnMakbuzGoruntule.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMakbuzGoruntule.Location = new Point(840, 28);
            btnMakbuzGoruntule.Name = "btnMakbuzGoruntule";
            btnMakbuzGoruntule.Size = new Size(160, 34);
            btnMakbuzGoruntule.TabIndex = 1;
            btnMakbuzGoruntule.Text = "Makbuzu Görüntüle";
            btnMakbuzGoruntule.Click += btnMakbuzGoruntule_Click;
            // 
            // grdOdemeler
            // 
            grdOdemeler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvOdemeler });
            grdOdemeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdOdemeler.Location = new Point(14, 68);
            grdOdemeler.MainView = gvOdemeler;
            grdOdemeler.Name = "grdOdemeler";
            grdOdemeler.Size = new Size(986, 133);
            grdOdemeler.TabIndex = 2;
            // 
            // gvOdemeler
            // 
            gvOdemeler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colMakbuzNo, colTarih, colDonemler, colYontem, colOdemeTutar });
            gvOdemeler.GridControl = grdOdemeler;
            gvOdemeler.Name = "gvOdemeler";
            gvOdemeler.OptionsBehavior.Editable = false;
            gvOdemeler.OptionsView.ShowGroupPanel = false;
            // 
            // colMakbuzNo
            // 
            colMakbuzNo.Caption = "Makbuz no";
            colMakbuzNo.FieldName = "MakbuzNo";
            colMakbuzNo.Name = "colMakbuzNo";
            colMakbuzNo.Visible = true;
            colMakbuzNo.VisibleIndex = 0;
            colMakbuzNo.Width = 151;
            // 
            // colTarih
            // 
            colTarih.Caption = "Tarih";
            colTarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTarih.FieldName = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.Visible = true;
            colTarih.VisibleIndex = 1;
            colTarih.Width = 141;
            // 
            // colDonemler
            // 
            colDonemler.Caption = "Dönemler";
            colDonemler.FieldName = "DonemOzeti";
            colDonemler.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            colDonemler.Name = "colDonemler";
            colDonemler.Visible = true;
            colDonemler.VisibleIndex = 2;
            colDonemler.Width = 362;
            // 
            // colYontem
            // 
            colYontem.Caption = "Yöntem";
            colYontem.FieldName = "YontemAdi";
            colYontem.Name = "colYontem";
            colYontem.Visible = true;
            colYontem.VisibleIndex = 3;
            colYontem.Width = 171;
            // 
            // colOdemeTutar
            // 
            colOdemeTutar.AppearanceCell.Options.UseTextOptions = true;
            colOdemeTutar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colOdemeTutar.AppearanceHeader.Options.UseTextOptions = true;
            colOdemeTutar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colOdemeTutar.Caption = "Tutar";
            colOdemeTutar.DisplayFormat.FormatString = "#,##0.00 ₺";
            colOdemeTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colOdemeTutar.FieldName = "Tutar";
            colOdemeTutar.Name = "colOdemeTutar";
            colOdemeTutar.Visible = true;
            colOdemeTutar.VisibleIndex = 4;
            colOdemeTutar.Width = 161;
            // 
            // FrmBorclarim
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(tblKartlar);
            Controls.Add(grpAidatlar);
            Controls.Add(grpOdemeler);
            Name = "FrmBorclarim";
            Text = "Borçlarım ve Ödemelerim";
            ((System.ComponentModel.ISupportInitialize)tblKartlar).EndInit();
            tblKartlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpAidatlar).EndInit();
            grpAidatlar.ResumeLayout(false);
            grpAidatlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chkSadeceBorc.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdAidatlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvAidatlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpOdemeler).EndInit();
            grpOdemeler.ResumeLayout(false);
            grpOdemeler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdOdemeler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvOdemeler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.Utils.Layout.TablePanel tblKartlar;
        private Kontroller.BilgiKarti krtBorc;
        private Kontroller.BilgiKarti krtGecikme;
        private Kontroller.BilgiKarti krtSonOdeme;
        private DevExpress.XtraEditors.GroupControl grpAidatlar;
        private DevExpress.XtraEditors.CheckEdit chkSadeceBorc;
        private DevExpress.XtraGrid.GridControl grdAidatlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvAidatlar;
        private DevExpress.XtraGrid.Columns.GridColumn colDonem;
        private DevExpress.XtraGrid.Columns.GridColumn colSonOdeme;
        private DevExpress.XtraGrid.Columns.GridColumn colTutar;
        private DevExpress.XtraGrid.Columns.GridColumn colOdenen;
        private DevExpress.XtraGrid.Columns.GridColumn colKalan;
        private DevExpress.XtraGrid.Columns.GridColumn colGecikme;
        private DevExpress.XtraGrid.Columns.GridColumn colToplam;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraEditors.GroupControl grpOdemeler;
        private DevExpress.XtraEditors.SimpleButton btnMakbuzGoruntule;
        private DevExpress.XtraGrid.GridControl grdOdemeler;
        private DevExpress.XtraGrid.Views.Grid.GridView gvOdemeler;
        private DevExpress.XtraGrid.Columns.GridColumn colMakbuzNo;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colDonemler;
        private DevExpress.XtraGrid.Columns.GridColumn colYontem;
        private DevExpress.XtraGrid.Columns.GridColumn colOdemeTutar;
    }
}
