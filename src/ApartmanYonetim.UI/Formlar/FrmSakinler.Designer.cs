namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmSakinler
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
            lblAra = new DevExpress.XtraEditors.LabelControl();
            txtAra = new DevExpress.XtraEditors.SearchControl();
            lblTip = new DevExpress.XtraEditors.LabelControl();
            cmbTip = new DevExpress.XtraEditors.ComboBoxEdit();
            lblDurum = new DevExpress.XtraEditors.LabelControl();
            cmbDurum = new DevExpress.XtraEditors.ComboBoxEdit();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnTasindi = new DevExpress.XtraEditors.SimpleButton();
            btnGeriAl = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            grdSakinler = new DevExpress.XtraGrid.GridControl();
            gvSakinler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colDaire = new DevExpress.XtraGrid.Columns.GridColumn();
            colAdSoyad = new DevExpress.XtraGrid.Columns.GridColumn();
            colUnvan = new DevExpress.XtraGrid.Columns.GridColumn();
            colTelefon = new DevExpress.XtraGrid.Columns.GridColumn();
            colEposta = new DevExpress.XtraGrid.Columns.GridColumn();
            colGiris = new DevExpress.XtraGrid.Columns.GridColumn();
            colEkBilgi = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)txtAra.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbTip.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdSakinler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvSakinler).BeginInit();
            SuspendLayout();
            // 
            // lblAra
            // 
            lblAra.Location = new Point(20, 17);
            lblAra.Name = "lblAra";
            lblAra.TabIndex = 0;
            lblAra.Text = "Ara (ad, telefon, daire)";
            // 
            // txtAra
            // 
            txtAra.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
            txtAra.Location = new Point(20, 38);
            txtAra.Name = "txtAra";
            txtAra.Properties.NullValuePrompt = "Ad, telefon veya daire";
            txtAra.Size = new Size(220, 25);
            txtAra.TabIndex = 1;
            txtAra.TextChanged += Filtre_Degisti;
            // 
            // lblTip
            // 
            lblTip.Location = new Point(252, 17);
            lblTip.Name = "lblTip";
            lblTip.TabIndex = 2;
            lblTip.Text = "Tip";
            // 
            // cmbTip
            // 
            cmbTip.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbTip.Location = new Point(252, 38);
            cmbTip.Name = "cmbTip";
            cmbTip.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbTip.Size = new Size(120, 25);
            cmbTip.TabIndex = 3;
            cmbTip.SelectedIndexChanged += Filtre_Degisti;
            // 
            // lblDurum
            // 
            lblDurum.Location = new Point(384, 17);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDurum.Location = new Point(384, 38);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDurum.Size = new Size(120, 25);
            cmbDurum.TabIndex = 5;
            cmbDurum.SelectedIndexChanged += Filtre_Degisti;
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeni.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.Appearance.ForeColor = Color.White;
            btnYeni.Appearance.Options.UseBackColor = true;
            btnYeni.Appearance.Options.UseForeColor = true;
            btnYeni.Location = new Point(640, 34);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 34);
            btnYeni.TabIndex = 6;
            btnYeni.Text = "Yeni Sakin";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDuzenle.Location = new Point(758, 34);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(90, 34);
            btnDuzenle.TabIndex = 7;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnTasindi
            // 
            btnTasindi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTasindi.Location = new Point(856, 34);
            btnTasindi.Name = "btnTasindi";
            btnTasindi.Size = new Size(90, 34);
            btnTasindi.TabIndex = 8;
            btnTasindi.Text = "Taşındı";
            btnTasindi.Click += btnTasindi_Click;
            // 
            // btnGeriAl
            // 
            btnGeriAl.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGeriAl.Location = new Point(904, 585);
            btnGeriAl.Name = "btnGeriAl";
            btnGeriAl.Size = new Size(130, 32);
            btnGeriAl.TabIndex = 12;
            btnGeriAl.Text = "Taşındı Geri Al";
            btnGeriAl.Click += btnGeriAl_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSil.Appearance.ForeColor = Color.FromArgb(180, 35, 24);
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Location = new Point(954, 34);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(80, 34);
            btnSil.TabIndex = 9;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // grdSakinler
            // 
            grdSakinler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvSakinler });
            grdSakinler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdSakinler.Location = new Point(20, 82);
            grdSakinler.MainView = gvSakinler;
            grdSakinler.Name = "grdSakinler";
            grdSakinler.Size = new Size(1014, 496);
            grdSakinler.TabIndex = 10;
            // 
            // gvSakinler
            // 
            gvSakinler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDaire, colAdSoyad, colUnvan, colTelefon, colEposta, colGiris, colEkBilgi, colDurum });
            gvSakinler.GridControl = grdSakinler;
            gvSakinler.Name = "gvSakinler";
            gvSakinler.OptionsBehavior.Editable = false;
            gvSakinler.OptionsView.ShowFooter = true;
            gvSakinler.OptionsView.ShowGroupPanel = false;
            gvSakinler.DoubleClick += gvSakinler_DoubleClick;
            // 
            // colDaire
            // 
            colDaire.Caption = "Daire";
            colDaire.FieldName = "DaireEtiketi";
            colDaire.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "DaireEtiketi", "{0} kayıt") });
            colDaire.Name = "colDaire";
            colDaire.Visible = true;
            colDaire.VisibleIndex = 0;
            colDaire.Width = 99;
            // 
            // colAdSoyad
            // 
            colAdSoyad.Caption = "Ad soyad";
            colAdSoyad.FieldName = "AdSoyad";
            colAdSoyad.Name = "colAdSoyad";
            colAdSoyad.Visible = true;
            colAdSoyad.VisibleIndex = 1;
            colAdSoyad.Width = 156;
            // 
            // colUnvan
            // 
            colUnvan.Caption = "Tip";
            colUnvan.FieldName = "Unvan";
            colUnvan.Name = "colUnvan";
            colUnvan.Visible = true;
            colUnvan.VisibleIndex = 2;
            colUnvan.Width = 88;
            // 
            // colTelefon
            // 
            colTelefon.Caption = "Telefon";
            colTelefon.FieldName = "Telefon";
            colTelefon.Name = "colTelefon";
            colTelefon.Visible = true;
            colTelefon.VisibleIndex = 3;
            colTelefon.Width = 124;
            // 
            // colEposta
            // 
            colEposta.Caption = "E-posta";
            colEposta.FieldName = "Eposta";
            colEposta.Name = "colEposta";
            colEposta.Visible = true;
            colEposta.VisibleIndex = 4;
            colEposta.Width = 205;
            // 
            // colGiris
            // 
            colGiris.Caption = "Giriş tarihi";
            colGiris.DisplayFormat.FormatString = "dd.MM.yyyy";
            colGiris.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colGiris.FieldName = "GirisTarihi";
            colGiris.Name = "colGiris";
            colGiris.Visible = true;
            colGiris.VisibleIndex = 5;
            colGiris.Width = 102;
            // 
            // colEkBilgi
            // 
            colEkBilgi.Caption = "Ek bilgi";
            colEkBilgi.FieldName = "EkBilgi";
            colEkBilgi.Name = "colEkBilgi";
            colEkBilgi.Visible = true;
            colEkBilgi.VisibleIndex = 6;
            colEkBilgi.Width = 163;
            // 
            // colDurum
            // 
            colDurum.Caption = "Durum";
            colDurum.FieldName = "DurumAdi";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 7;
            colDurum.Width = 78;
            // 
            // FrmSakinler
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(lblAra);
            Controls.Add(txtAra);
            Controls.Add(lblTip);
            Controls.Add(cmbTip);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(btnYeni);
            Controls.Add(btnDuzenle);
            Controls.Add(btnTasindi);
            Controls.Add(btnSil);
            Controls.Add(grdSakinler);
            Controls.Add(btnGeriAl);
            Name = "FrmSakinler";
            Text = "Sakinler";
            ((System.ComponentModel.ISupportInitialize)txtAra.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbTip.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdSakinler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvSakinler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAra;
        private DevExpress.XtraEditors.SearchControl txtAra;
        private DevExpress.XtraEditors.LabelControl lblTip;
        private DevExpress.XtraEditors.ComboBoxEdit cmbTip;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnTasindi;
        private DevExpress.XtraEditors.SimpleButton btnGeriAl;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraGrid.GridControl grdSakinler;
        private DevExpress.XtraGrid.Views.Grid.GridView gvSakinler;
        private DevExpress.XtraGrid.Columns.GridColumn colDaire;
        private DevExpress.XtraGrid.Columns.GridColumn colAdSoyad;
        private DevExpress.XtraGrid.Columns.GridColumn colUnvan;
        private DevExpress.XtraGrid.Columns.GridColumn colTelefon;
        private DevExpress.XtraGrid.Columns.GridColumn colEposta;
        private DevExpress.XtraGrid.Columns.GridColumn colGiris;
        private DevExpress.XtraGrid.Columns.GridColumn colEkBilgi;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
    }
}
