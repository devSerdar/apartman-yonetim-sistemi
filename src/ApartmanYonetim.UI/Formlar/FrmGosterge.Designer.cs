namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmGosterge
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
            krtDaire = new Kontroller.BilgiKarti();
            krtSakin = new Kontroller.BilgiKarti();
            krtTahakkuk = new Kontroller.BilgiKarti();
            krtTahsilat = new Kontroller.BilgiKarti();
            krtBorc = new Kontroller.BilgiKarti();
            krtGider = new Kontroller.BilgiKarti();
            krtKasa = new Kontroller.BilgiKarti();
            krtTalep = new Kontroller.BilgiKarti();
            tblListeler = new DevExpress.Utils.Layout.TablePanel();
            grpDuyurular = new DevExpress.XtraEditors.GroupControl();
            grdDuyurular = new DevExpress.XtraGrid.GridControl();
            gvDuyurular = new DevExpress.XtraGrid.Views.Grid.GridView();
            colDuyuruTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colDuyuruBaslik = new DevExpress.XtraGrid.Columns.GridColumn();
            colDuyuruOnem = new DevExpress.XtraGrid.Columns.GridColumn();
            grpTalepler = new DevExpress.XtraEditors.GroupControl();
            grdTalepler = new DevExpress.XtraGrid.GridControl();
            gvTalepler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colTalepTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colTalepDaire = new DevExpress.XtraGrid.Columns.GridColumn();
            colTalepKonu = new DevExpress.XtraGrid.Columns.GridColumn();
            colTalepDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)tblKartlar).BeginInit();
            tblKartlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tblListeler).BeginInit();
            tblListeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpDuyurular).BeginInit();
            grpDuyurular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdDuyurular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvDuyurular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpTalepler).BeginInit();
            grpTalepler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdTalepler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvTalepler).BeginInit();
            SuspendLayout();
            // 
            // tblKartlar
            // 
            tblKartlar.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] { new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 25F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 25F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 25F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 25F) });
            tblKartlar.Controls.Add(krtDaire);
            tblKartlar.Controls.Add(krtSakin);
            tblKartlar.Controls.Add(krtTahakkuk);
            tblKartlar.Controls.Add(krtTahsilat);
            tblKartlar.Controls.Add(krtBorc);
            tblKartlar.Controls.Add(krtGider);
            tblKartlar.Controls.Add(krtKasa);
            tblKartlar.Controls.Add(krtTalep);
            tblKartlar.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] { new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F), new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F) });
            tblKartlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblKartlar.Location = new Point(20, 18);
            tblKartlar.Name = "tblKartlar";
            tblKartlar.Size = new Size(1014, 200);
            tblKartlar.TabIndex = 0;
            // 
            // krtDaire
            // 
            krtDaire.Baslik = "Daireler";
            krtDaire.Dock = DockStyle.Fill;
            krtDaire.Location = new Point(0, 0);
            krtDaire.Margin = new Padding(0, 0, 14, 12);
            krtDaire.Name = "krtDaire";
            krtDaire.Size = new Size(243, 88);
            krtDaire.TabIndex = 0;
            tblKartlar.SetColumn(krtDaire, 0);
            tblKartlar.SetRow(krtDaire, 0);
            // 
            // krtSakin
            // 
            krtSakin.Baslik = "Aktif sakin";
            krtSakin.Dock = DockStyle.Fill;
            krtSakin.Location = new Point(0, 0);
            krtSakin.Margin = new Padding(0, 0, 14, 12);
            krtSakin.Name = "krtSakin";
            krtSakin.Size = new Size(243, 88);
            krtSakin.TabIndex = 1;
            tblKartlar.SetColumn(krtSakin, 1);
            tblKartlar.SetRow(krtSakin, 0);
            // 
            // krtTahakkuk
            // 
            krtTahakkuk.Baslik = "Bu ay tahakkuk eden aidat";
            krtTahakkuk.Dock = DockStyle.Fill;
            krtTahakkuk.Location = new Point(0, 0);
            krtTahakkuk.Margin = new Padding(0, 0, 14, 12);
            krtTahakkuk.Name = "krtTahakkuk";
            krtTahakkuk.Size = new Size(243, 88);
            krtTahakkuk.TabIndex = 2;
            tblKartlar.SetColumn(krtTahakkuk, 2);
            tblKartlar.SetRow(krtTahakkuk, 0);
            // 
            // krtTahsilat
            // 
            krtTahsilat.Baslik = "Bu ayın aidatından tahsil edilen";
            krtTahsilat.Dock = DockStyle.Fill;
            krtTahsilat.Location = new Point(0, 0);
            krtTahsilat.Margin = new Padding(0, 0, 0, 12);
            krtTahsilat.Name = "krtTahsilat";
            krtTahsilat.Size = new Size(243, 88);
            krtTahsilat.TabIndex = 3;
            tblKartlar.SetColumn(krtTahsilat, 3);
            tblKartlar.SetRow(krtTahsilat, 0);
            // 
            // krtBorc
            // 
            krtBorc.Baslik = "Toplam alacak";
            krtBorc.Dock = DockStyle.Fill;
            krtBorc.Location = new Point(0, 0);
            krtBorc.Margin = new Padding(0, 0, 14, 12);
            krtBorc.Name = "krtBorc";
            krtBorc.Size = new Size(243, 88);
            krtBorc.TabIndex = 4;
            tblKartlar.SetColumn(krtBorc, 0);
            tblKartlar.SetRow(krtBorc, 1);
            // 
            // krtGider
            // 
            krtGider.Baslik = "Bu ayki giderler";
            krtGider.Dock = DockStyle.Fill;
            krtGider.Location = new Point(0, 0);
            krtGider.Margin = new Padding(0, 0, 14, 12);
            krtGider.Name = "krtGider";
            krtGider.Size = new Size(243, 88);
            krtGider.TabIndex = 5;
            tblKartlar.SetColumn(krtGider, 1);
            tblKartlar.SetRow(krtGider, 1);
            // 
            // krtKasa
            // 
            krtKasa.Baslik = "Kasa bakiyesi";
            krtKasa.Dock = DockStyle.Fill;
            krtKasa.Location = new Point(0, 0);
            krtKasa.Margin = new Padding(0, 0, 14, 12);
            krtKasa.Name = "krtKasa";
            krtKasa.Size = new Size(243, 88);
            krtKasa.TabIndex = 6;
            tblKartlar.SetColumn(krtKasa, 2);
            tblKartlar.SetRow(krtKasa, 1);
            // 
            // krtTalep
            // 
            krtTalep.Baslik = "Bekleyen talep";
            krtTalep.Dock = DockStyle.Fill;
            krtTalep.Location = new Point(0, 0);
            krtTalep.Margin = new Padding(0, 0, 0, 12);
            krtTalep.Name = "krtTalep";
            krtTalep.Size = new Size(243, 88);
            krtTalep.TabIndex = 7;
            tblKartlar.SetColumn(krtTalep, 3);
            tblKartlar.SetRow(krtTalep, 1);
            // 
            // tblListeler
            // 
            tblListeler.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] { new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F) });
            tblListeler.Controls.Add(grpDuyurular);
            tblListeler.Controls.Add(grpTalepler);
            tblListeler.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] { new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 100F) });
            tblListeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tblListeler.Location = new Point(20, 222);
            tblListeler.Name = "tblListeler";
            tblListeler.Size = new Size(1014, 384);
            tblListeler.TabIndex = 1;
            // 
            // grpDuyurular
            // 
            grpDuyurular.Controls.Add(grdDuyurular);
            grpDuyurular.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpDuyurular.AppearanceCaption.Options.UseFont = true;
            grpDuyurular.Dock = DockStyle.Fill;
            grpDuyurular.Location = new Point(0, 0);
            grpDuyurular.Margin = new Padding(0, 0, 7, 0);
            grpDuyurular.Name = "grpDuyurular";
            grpDuyurular.Size = new Size(500, 386);
            grpDuyurular.TabIndex = 0;
            grpDuyurular.Text = "Son duyurular";
            tblListeler.SetColumn(grpDuyurular, 0);
            tblListeler.SetRow(grpDuyurular, 0);
            // 
            // grdDuyurular
            // 
            grdDuyurular.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvDuyurular });
            grdDuyurular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdDuyurular.Location = new Point(14, 36);
            grdDuyurular.MainView = gvDuyurular;
            grdDuyurular.Name = "grdDuyurular";
            grdDuyurular.Size = new Size(472, 336);
            grdDuyurular.TabIndex = 1;
            // 
            // gvDuyurular
            // 
            gvDuyurular.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDuyuruTarih, colDuyuruBaslik, colDuyuruOnem });
            gvDuyurular.GridControl = grdDuyurular;
            gvDuyurular.Name = "gvDuyurular";
            gvDuyurular.OptionsBehavior.Editable = false;
            gvDuyurular.OptionsView.ShowGroupPanel = false;
            // 
            // colDuyuruTarih
            // 
            colDuyuruTarih.Caption = "Tarih";
            colDuyuruTarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            colDuyuruTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colDuyuruTarih.FieldName = "Tarih";
            colDuyuruTarih.Name = "colDuyuruTarih";
            colDuyuruTarih.Visible = true;
            colDuyuruTarih.VisibleIndex = 0;
            colDuyuruTarih.Width = 104;
            // 
            // colDuyuruBaslik
            // 
            colDuyuruBaslik.Caption = "Başlık";
            colDuyuruBaslik.FieldName = "Baslik";
            colDuyuruBaslik.Name = "colDuyuruBaslik";
            colDuyuruBaslik.Visible = true;
            colDuyuruBaslik.VisibleIndex = 1;
            colDuyuruBaslik.Width = 274;
            // 
            // colDuyuruOnem
            // 
            colDuyuruOnem.Caption = "Önem";
            colDuyuruOnem.FieldName = "OnemAdi";
            colDuyuruOnem.Name = "colDuyuruOnem";
            colDuyuruOnem.Visible = true;
            colDuyuruOnem.VisibleIndex = 2;
            colDuyuruOnem.Width = 94;
            // 
            // grpTalepler
            // 
            grpTalepler.Controls.Add(grdTalepler);
            grpTalepler.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpTalepler.AppearanceCaption.Options.UseFont = true;
            grpTalepler.Dock = DockStyle.Fill;
            grpTalepler.Location = new Point(0, 0);
            grpTalepler.Margin = new Padding(7, 0, 0, 0);
            grpTalepler.Name = "grpTalepler";
            grpTalepler.Size = new Size(500, 386);
            grpTalepler.TabIndex = 1;
            grpTalepler.Text = "Bekleyen talepler";
            tblListeler.SetColumn(grpTalepler, 1);
            tblListeler.SetRow(grpTalepler, 0);
            // 
            // grdTalepler
            // 
            grdTalepler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvTalepler });
            grdTalepler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdTalepler.Location = new Point(14, 36);
            grdTalepler.MainView = gvTalepler;
            grdTalepler.Name = "grdTalepler";
            grdTalepler.Size = new Size(472, 336);
            grdTalepler.TabIndex = 1;
            // 
            // gvTalepler
            // 
            gvTalepler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colTalepTarih, colTalepDaire, colTalepKonu, colTalepDurum });
            gvTalepler.GridControl = grdTalepler;
            gvTalepler.Name = "gvTalepler";
            gvTalepler.OptionsBehavior.Editable = false;
            gvTalepler.OptionsView.ShowGroupPanel = false;
            // 
            // colTalepTarih
            // 
            colTalepTarih.Caption = "Tarih";
            colTalepTarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            colTalepTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTalepTarih.FieldName = "Tarih";
            colTalepTarih.Name = "colTalepTarih";
            colTalepTarih.Visible = true;
            colTalepTarih.VisibleIndex = 0;
            colTalepTarih.Width = 94;
            // 
            // colTalepDaire
            // 
            colTalepDaire.Caption = "Daire";
            colTalepDaire.FieldName = "DaireEtiketi";
            colTalepDaire.Name = "colTalepDaire";
            colTalepDaire.Visible = true;
            colTalepDaire.VisibleIndex = 1;
            colTalepDaire.Width = 98;
            // 
            // colTalepKonu
            // 
            colTalepKonu.Caption = "Konu";
            colTalepKonu.FieldName = "Baslik";
            colTalepKonu.Name = "colTalepKonu";
            colTalepKonu.Visible = true;
            colTalepKonu.VisibleIndex = 2;
            colTalepKonu.Width = 197;
            // 
            // colTalepDurum
            // 
            colTalepDurum.Caption = "Durum";
            colTalepDurum.FieldName = "DurumAdi";
            colTalepDurum.Name = "colTalepDurum";
            colTalepDurum.Visible = true;
            colTalepDurum.VisibleIndex = 3;
            colTalepDurum.Width = 83;
            // 
            // FrmGosterge
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(tblKartlar);
            Controls.Add(tblListeler);
            Name = "FrmGosterge";
            Text = "Ana Sayfa";
            ((System.ComponentModel.ISupportInitialize)tblKartlar).EndInit();
            tblKartlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tblListeler).EndInit();
            tblListeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpDuyurular).EndInit();
            grpDuyurular.ResumeLayout(false);
            grpDuyurular.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdDuyurular).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvDuyurular).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpTalepler).EndInit();
            grpTalepler.ResumeLayout(false);
            grpTalepler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdTalepler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvTalepler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.Utils.Layout.TablePanel tblKartlar;
        private Kontroller.BilgiKarti krtDaire;
        private Kontroller.BilgiKarti krtSakin;
        private Kontroller.BilgiKarti krtTahakkuk;
        private Kontroller.BilgiKarti krtTahsilat;
        private Kontroller.BilgiKarti krtBorc;
        private Kontroller.BilgiKarti krtGider;
        private Kontroller.BilgiKarti krtKasa;
        private Kontroller.BilgiKarti krtTalep;
        private DevExpress.Utils.Layout.TablePanel tblListeler;
        private DevExpress.XtraEditors.GroupControl grpDuyurular;
        private DevExpress.XtraGrid.GridControl grdDuyurular;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDuyurular;
        private DevExpress.XtraGrid.Columns.GridColumn colDuyuruTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colDuyuruBaslik;
        private DevExpress.XtraGrid.Columns.GridColumn colDuyuruOnem;
        private DevExpress.XtraEditors.GroupControl grpTalepler;
        private DevExpress.XtraGrid.GridControl grdTalepler;
        private DevExpress.XtraGrid.Views.Grid.GridView gvTalepler;
        private DevExpress.XtraGrid.Columns.GridColumn colTalepTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colTalepDaire;
        private DevExpress.XtraGrid.Columns.GridColumn colTalepKonu;
        private DevExpress.XtraGrid.Columns.GridColumn colTalepDurum;
    }
}
