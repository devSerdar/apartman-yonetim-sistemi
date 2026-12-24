namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmTahsilat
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
            grpBorclar = new DevExpress.XtraEditors.GroupControl();
            lblDaire = new DevExpress.XtraEditors.LabelControl();
            lueDaire = new DevExpress.XtraEditors.LookUpEdit();
            grdBorclar = new DevExpress.XtraGrid.GridControl();
            gvBorclar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colDonem = new DevExpress.XtraGrid.Columns.GridColumn();
            colSorumlu = new DevExpress.XtraGrid.Columns.GridColumn();
            colSonOdeme = new DevExpress.XtraGrid.Columns.GridColumn();
            colKalan = new DevExpress.XtraGrid.Columns.GridColumn();
            colGecikme = new DevExpress.XtraGrid.Columns.GridColumn();
            colToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            grpOdeme = new DevExpress.XtraEditors.GroupControl();
            lblSecilen = new DevExpress.XtraEditors.LabelControl();
            lblToplam = new DevExpress.XtraEditors.LabelControl();
            lblTutar = new DevExpress.XtraEditors.LabelControl();
            spnTutar = new ApartmanYonetim.UI.Kontroller.ParaKutusu();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            dteTarih = new ApartmanYonetim.UI.Kontroller.TarihKutusu();
            lblYontem = new DevExpress.XtraEditors.LabelControl();
            cmbYontem = new DevExpress.XtraEditors.ComboBoxEdit();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            txtAciklama = new DevExpress.XtraEditors.TextEdit();
            btnTahsilEt = new DevExpress.XtraEditors.SimpleButton();
            grpMakbuzlar = new DevExpress.XtraEditors.GroupControl();
            btnMakbuzGoruntule = new DevExpress.XtraEditors.SimpleButton();
            grdMakbuzlar = new DevExpress.XtraGrid.GridControl();
            gvMakbuzlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colMakbuzNo = new DevExpress.XtraGrid.Columns.GridColumn();
            colMakbuzTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colMakbuzDaire = new DevExpress.XtraGrid.Columns.GridColumn();
            colMakbuzSakin = new DevExpress.XtraGrid.Columns.GridColumn();
            colMakbuzDonem = new DevExpress.XtraGrid.Columns.GridColumn();
            colMakbuzYontem = new DevExpress.XtraGrid.Columns.GridColumn();
            colMakbuzTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)grpBorclar).BeginInit();
            grpBorclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lueDaire.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdBorclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvBorclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpOdeme).BeginInit();
            grpOdeme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbYontem.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpMakbuzlar).BeginInit();
            grpMakbuzlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdMakbuzlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvMakbuzlar).BeginInit();
            SuspendLayout();
            // 
            // grpBorclar
            // 
            grpBorclar.Controls.Add(lblDaire);
            grpBorclar.Controls.Add(lueDaire);
            grpBorclar.Controls.Add(grdBorclar);
            grpBorclar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpBorclar.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpBorclar.AppearanceCaption.Options.UseFont = true;
            grpBorclar.Location = new Point(20, 18);
            grpBorclar.Name = "grpBorclar";
            grpBorclar.Size = new Size(690, 316);
            grpBorclar.TabIndex = 0;
            grpBorclar.Text = "Ödenmemiş borçlar";
            // 
            // lblDaire
            // 
            lblDaire.Location = new Point(14, 37);
            lblDaire.Name = "lblDaire";
            lblDaire.TabIndex = 1;
            lblDaire.Text = "Daire";
            // 
            // lueDaire
            // 
            lueDaire.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lueDaire.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Etiket", "Daire", 90, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Tip", "Tip", 60, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DurumAdi", "Durum", 80, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near) });
            lueDaire.Location = new Point(56, 32);
            lueDaire.Name = "lueDaire";
            lueDaire.Properties.DisplayMember = "Etiket";
            lueDaire.Properties.NullText = "";
            lueDaire.Properties.PopupWidth = 340;
            lueDaire.Properties.ValueMember = "Id";
            lueDaire.Size = new Size(300, 25);
            lueDaire.TabIndex = 2;
            lueDaire.EditValueChanged += lueDaire_EditValueChanged;
            // 
            // grdBorclar
            // 
            grdBorclar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvBorclar });
            grdBorclar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdBorclar.Location = new Point(14, 66);
            grdBorclar.MainView = gvBorclar;
            grdBorclar.Name = "grdBorclar";
            grdBorclar.Size = new Size(662, 236);
            grdBorclar.TabIndex = 3;
            // 
            // gvBorclar
            // 
            gvBorclar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDonem, colSorumlu, colSonOdeme, colKalan, colGecikme, colToplam });
            gvBorclar.GridControl = grdBorclar;
            gvBorclar.Name = "gvBorclar";
            gvBorclar.OptionsBehavior.Editable = false;
            gvBorclar.OptionsSelection.CheckBoxSelectorColumnWidth = 44;
            gvBorclar.OptionsSelection.MultiSelect = true;
            gvBorclar.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            gvBorclar.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.False;
            gvBorclar.OptionsView.ShowGroupPanel = false;
            gvBorclar.SelectionChanged += gvBorclar_SelectionChanged;
            // 
            // colDonem
            // 
            colDonem.Caption = "Dönem";
            colDonem.FieldName = "DonemAdi";
            colDonem.FieldNameSortGroup = "SonOdemeTarihi";
            colDonem.Name = "colDonem";
            colDonem.Visible = true;
            colDonem.VisibleIndex = 0;
            colDonem.Width = 112;
            // 
            // colSorumlu
            // 
            colSorumlu.Caption = "Sorumlu sakin";
            colSorumlu.FieldName = "SakinAdi";
            colSorumlu.Name = "colSorumlu";
            colSorumlu.Visible = true;
            colSorumlu.VisibleIndex = 1;
            colSorumlu.Width = 138;
            // 
            // colSonOdeme
            // 
            colSonOdeme.Caption = "Son ödeme";
            colSonOdeme.DisplayFormat.FormatString = "dd.MM.yyyy";
            colSonOdeme.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colSonOdeme.FieldName = "SonOdemeTarihi";
            colSonOdeme.Name = "colSonOdeme";
            colSonOdeme.Visible = true;
            colSonOdeme.VisibleIndex = 2;
            colSonOdeme.Width = 102;
            // 
            // colKalan
            // 
            colKalan.AppearanceCell.Options.UseTextOptions = true;
            colKalan.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colKalan.AppearanceHeader.Options.UseTextOptions = true;
            colKalan.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colKalan.Caption = "Kalan aidat";
            colKalan.DisplayFormat.FormatString = "#,##0.00 ₺";
            colKalan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colKalan.FieldName = "Kalan";
            colKalan.Name = "colKalan";
            colKalan.Visible = true;
            colKalan.VisibleIndex = 3;
            colKalan.Width = 108;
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
            colGecikme.VisibleIndex = 4;
            colGecikme.Width = 95;
            // 
            // colToplam
            // 
            colToplam.AppearanceCell.Options.UseTextOptions = true;
            colToplam.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colToplam.AppearanceHeader.Options.UseTextOptions = true;
            colToplam.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colToplam.Caption = "Toplam";
            colToplam.DisplayFormat.FormatString = "#,##0.00 ₺";
            colToplam.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colToplam.FieldName = "Toplam";
            colToplam.Name = "colToplam";
            colToplam.Visible = true;
            colToplam.VisibleIndex = 5;
            colToplam.Width = 108;
            // 
            // grpOdeme
            // 
            grpOdeme.Controls.Add(lblSecilen);
            grpOdeme.Controls.Add(lblToplam);
            grpOdeme.Controls.Add(lblTutar);
            grpOdeme.Controls.Add(spnTutar);
            grpOdeme.Controls.Add(lblTarih);
            grpOdeme.Controls.Add(dteTarih);
            grpOdeme.Controls.Add(lblYontem);
            grpOdeme.Controls.Add(cmbYontem);
            grpOdeme.Controls.Add(lblAciklama);
            grpOdeme.Controls.Add(txtAciklama);
            grpOdeme.Controls.Add(btnTahsilEt);
            grpOdeme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpOdeme.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpOdeme.AppearanceCaption.Options.UseFont = true;
            grpOdeme.Location = new Point(724, 18);
            grpOdeme.Name = "grpOdeme";
            grpOdeme.Size = new Size(310, 316);
            grpOdeme.TabIndex = 1;
            grpOdeme.Text = "Ödeme bilgileri";
            // 
            // lblSecilen
            // 
            lblSecilen.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblSecilen.Appearance.Options.UseForeColor = true;
            lblSecilen.Location = new Point(16, 47);
            lblSecilen.Name = "lblSecilen";
            lblSecilen.TabIndex = 1;
            lblSecilen.Text = "Seçilen borç toplamı";
            // 
            // lblToplam
            // 
            lblToplam.Appearance.Font = new Font("Segoe UI Semibold", 15.75F);
            lblToplam.Appearance.ForeColor = Color.FromArgb(15, 118, 110);
            lblToplam.Appearance.Options.UseFont = true;
            lblToplam.Appearance.Options.UseForeColor = true;
            lblToplam.Appearance.Options.UseTextOptions = true;
            lblToplam.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblToplam.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblToplam.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblToplam.Location = new Point(15, 65);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(280, 30);
            lblToplam.TabIndex = 2;
            lblToplam.Text = "0,00 ₺";
            // 
            // lblTutar
            // 
            lblTutar.Location = new Point(16, 103);
            lblTutar.Name = "lblTutar";
            lblTutar.TabIndex = 3;
            lblTutar.Text = "Ödenen tutar (₺)";
            // 
            // spnTutar
            // 
            spnTutar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnTutar.Properties.MaskSettings.Set("mask", "n2");
            spnTutar.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnTutar.Location = new Point(16, 123);
            spnTutar.Name = "spnTutar";
            spnTutar.Properties.Appearance.Options.UseTextOptions = true;
            spnTutar.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnTutar.Properties.MaxValue = new decimal(new int[] { 10000000, 0, 0, 0 });
            spnTutar.Properties.UseMaskAsDisplayFormat = true;
            spnTutar.Size = new Size(134, 25);
            spnTutar.TabIndex = 4;
            // 
            // lblTarih
            // 
            lblTarih.Location = new Point(160, 103);
            lblTarih.Name = "lblTarih";
            lblTarih.TabIndex = 5;
            lblTarih.Text = "Ödeme tarihi";
            // 
            // dteTarih
            // 
            dteTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteTarih.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.DateTimeMaskManager));
            dteTarih.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
            dteTarih.Properties.MaskSettings.Set("useAdvancingCaret", true);
            dteTarih.EditValue = null;
            dteTarih.Location = new Point(160, 123);
            dteTarih.Name = "dteTarih";
            dteTarih.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            dteTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            dteTarih.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteTarih.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            dteTarih.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteTarih.Size = new Size(134, 25);
            dteTarih.TabIndex = 6;
            dteTarih.EditValueChanged += dteTarih_EditValueChanged;
            // 
            // lblYontem
            // 
            lblYontem.Location = new Point(16, 157);
            lblYontem.Name = "lblYontem";
            lblYontem.TabIndex = 7;
            lblYontem.Text = "Ödeme yöntemi";
            // 
            // cmbYontem
            // 
            cmbYontem.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbYontem.Location = new Point(16, 177);
            cmbYontem.Name = "cmbYontem";
            cmbYontem.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbYontem.Size = new Size(278, 25);
            cmbYontem.TabIndex = 8;
            // 
            // lblAciklama
            // 
            lblAciklama.Location = new Point(16, 211);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 9;
            lblAciklama.Text = "Açıklama (isteğe bağlı)";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(16, 231);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Properties.MaxLength = 200;
            txtAciklama.Size = new Size(278, 25);
            txtAciklama.TabIndex = 10;
            // 
            // btnTahsilEt
            // 
            btnTahsilEt.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnTahsilEt.Appearance.ForeColor = Color.White;
            btnTahsilEt.Appearance.Options.UseBackColor = true;
            btnTahsilEt.Appearance.Options.UseForeColor = true;
            btnTahsilEt.Location = new Point(16, 268);
            btnTahsilEt.Name = "btnTahsilEt";
            btnTahsilEt.Size = new Size(278, 36);
            btnTahsilEt.TabIndex = 11;
            btnTahsilEt.Text = "Tahsil Et ve Makbuz Kes";
            btnTahsilEt.Click += btnTahsilEt_Click;
            // 
            // grpMakbuzlar
            // 
            grpMakbuzlar.Controls.Add(btnMakbuzGoruntule);
            grpMakbuzlar.Controls.Add(grdMakbuzlar);
            grpMakbuzlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpMakbuzlar.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpMakbuzlar.AppearanceCaption.Options.UseFont = true;
            grpMakbuzlar.Location = new Point(20, 348);
            grpMakbuzlar.Name = "grpMakbuzlar";
            grpMakbuzlar.Size = new Size(1014, 257);
            grpMakbuzlar.TabIndex = 2;
            grpMakbuzlar.Text = "Son makbuzlar";
            // 
            // btnMakbuzGoruntule
            // 
            btnMakbuzGoruntule.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMakbuzGoruntule.Location = new Point(840, 30);
            btnMakbuzGoruntule.Name = "btnMakbuzGoruntule";
            btnMakbuzGoruntule.Size = new Size(160, 34);
            btnMakbuzGoruntule.TabIndex = 1;
            btnMakbuzGoruntule.Text = "Makbuzu Görüntüle";
            btnMakbuzGoruntule.Click += btnMakbuzGoruntule_Click;
            // 
            // grdMakbuzlar
            // 
            grdMakbuzlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvMakbuzlar });
            grdMakbuzlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdMakbuzlar.Location = new Point(14, 70);
            grdMakbuzlar.MainView = gvMakbuzlar;
            grdMakbuzlar.Name = "grdMakbuzlar";
            grdMakbuzlar.Size = new Size(986, 173);
            grdMakbuzlar.TabIndex = 2;
            // 
            // gvMakbuzlar
            // 
            gvMakbuzlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colMakbuzNo, colMakbuzTarih, colMakbuzDaire, colMakbuzSakin, colMakbuzDonem, colMakbuzYontem, colMakbuzTutar });
            gvMakbuzlar.GridControl = grdMakbuzlar;
            gvMakbuzlar.Name = "gvMakbuzlar";
            gvMakbuzlar.OptionsBehavior.Editable = false;
            gvMakbuzlar.OptionsView.ShowGroupPanel = false;
            // 
            // colMakbuzNo
            // 
            colMakbuzNo.Caption = "Makbuz no";
            colMakbuzNo.FieldName = "MakbuzNo";
            colMakbuzNo.Name = "colMakbuzNo";
            colMakbuzNo.Visible = true;
            colMakbuzNo.VisibleIndex = 0;
            colMakbuzNo.Width = 110;
            // 
            // colMakbuzTarih
            // 
            colMakbuzTarih.Caption = "Tarih";
            colMakbuzTarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            colMakbuzTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colMakbuzTarih.FieldName = "Tarih";
            colMakbuzTarih.Name = "colMakbuzTarih";
            colMakbuzTarih.Visible = true;
            colMakbuzTarih.VisibleIndex = 1;
            colMakbuzTarih.Width = 102;
            // 
            // colMakbuzDaire
            // 
            colMakbuzDaire.Caption = "Daire";
            colMakbuzDaire.FieldName = "DaireEtiketi";
            colMakbuzDaire.Name = "colMakbuzDaire";
            colMakbuzDaire.Visible = true;
            colMakbuzDaire.VisibleIndex = 2;
            colMakbuzDaire.Width = 110;
            // 
            // colMakbuzSakin
            // 
            colMakbuzSakin.Caption = "Ödeyen";
            colMakbuzSakin.FieldName = "SakinAdi";
            colMakbuzSakin.Name = "colMakbuzSakin";
            colMakbuzSakin.Visible = true;
            colMakbuzSakin.VisibleIndex = 3;
            colMakbuzSakin.Width = 161;
            // 
            // colMakbuzDonem
            // 
            colMakbuzDonem.Caption = "Dönemler";
            colMakbuzDonem.FieldName = "DonemOzeti";
            colMakbuzDonem.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            colMakbuzDonem.Name = "colMakbuzDonem";
            colMakbuzDonem.Visible = true;
            colMakbuzDonem.VisibleIndex = 4;
            colMakbuzDonem.Width = 263;
            // 
            // colMakbuzYontem
            // 
            colMakbuzYontem.Caption = "Yöntem";
            colMakbuzYontem.FieldName = "YontemAdi";
            colMakbuzYontem.Name = "colMakbuzYontem";
            colMakbuzYontem.Visible = true;
            colMakbuzYontem.VisibleIndex = 5;
            colMakbuzYontem.Width = 124;
            // 
            // colMakbuzTutar
            // 
            colMakbuzTutar.AppearanceCell.Options.UseTextOptions = true;
            colMakbuzTutar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colMakbuzTutar.AppearanceHeader.Options.UseTextOptions = true;
            colMakbuzTutar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            colMakbuzTutar.Caption = "Tutar";
            colMakbuzTutar.DisplayFormat.FormatString = "#,##0.00 ₺";
            colMakbuzTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colMakbuzTutar.FieldName = "Tutar";
            colMakbuzTutar.Name = "colMakbuzTutar";
            colMakbuzTutar.Visible = true;
            colMakbuzTutar.VisibleIndex = 6;
            colMakbuzTutar.Width = 117;
            // 
            // FrmTahsilat
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(grpBorclar);
            Controls.Add(grpOdeme);
            Controls.Add(grpMakbuzlar);
            Name = "FrmTahsilat";
            Text = "Tahsilat";
            ((System.ComponentModel.ISupportInitialize)grpBorclar).EndInit();
            grpBorclar.ResumeLayout(false);
            grpBorclar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)lueDaire.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdBorclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvBorclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpOdeme).EndInit();
            grpOdeme.ResumeLayout(false);
            grpOdeme.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbYontem.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpMakbuzlar).EndInit();
            grpMakbuzlar.ResumeLayout(false);
            grpMakbuzlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdMakbuzlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvMakbuzlar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpBorclar;
        private DevExpress.XtraEditors.LabelControl lblDaire;
        private DevExpress.XtraEditors.LookUpEdit lueDaire;
        private DevExpress.XtraGrid.GridControl grdBorclar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBorclar;
        private DevExpress.XtraGrid.Columns.GridColumn colDonem;
        private DevExpress.XtraGrid.Columns.GridColumn colSorumlu;
        private DevExpress.XtraGrid.Columns.GridColumn colSonOdeme;
        private DevExpress.XtraGrid.Columns.GridColumn colKalan;
        private DevExpress.XtraGrid.Columns.GridColumn colGecikme;
        private DevExpress.XtraGrid.Columns.GridColumn colToplam;
        private DevExpress.XtraEditors.GroupControl grpOdeme;
        private DevExpress.XtraEditors.LabelControl lblSecilen;
        private DevExpress.XtraEditors.LabelControl lblToplam;
        private DevExpress.XtraEditors.LabelControl lblTutar;
        private ApartmanYonetim.UI.Kontroller.ParaKutusu spnTutar;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private ApartmanYonetim.UI.Kontroller.TarihKutusu dteTarih;
        private DevExpress.XtraEditors.LabelControl lblYontem;
        private DevExpress.XtraEditors.ComboBoxEdit cmbYontem;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.TextEdit txtAciklama;
        private DevExpress.XtraEditors.SimpleButton btnTahsilEt;
        private DevExpress.XtraEditors.GroupControl grpMakbuzlar;
        private DevExpress.XtraEditors.SimpleButton btnMakbuzGoruntule;
        private DevExpress.XtraGrid.GridControl grdMakbuzlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvMakbuzlar;
        private DevExpress.XtraGrid.Columns.GridColumn colMakbuzNo;
        private DevExpress.XtraGrid.Columns.GridColumn colMakbuzTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colMakbuzDaire;
        private DevExpress.XtraGrid.Columns.GridColumn colMakbuzSakin;
        private DevExpress.XtraGrid.Columns.GridColumn colMakbuzDonem;
        private DevExpress.XtraGrid.Columns.GridColumn colMakbuzYontem;
        private DevExpress.XtraGrid.Columns.GridColumn colMakbuzTutar;
    }
}
