namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmKullanicilar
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
            lblBilgi = new DevExpress.XtraEditors.LabelControl();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnParola = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            grdKullanicilar = new DevExpress.XtraGrid.GridControl();
            gvKullanicilar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colKullaniciAdi = new DevExpress.XtraGrid.Columns.GridColumn();
            colRol = new DevExpress.XtraGrid.Columns.GridColumn();
            colGorunenAd = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)grdKullanicilar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvKullanicilar).BeginInit();
            SuspendLayout();
            // 
            // lblBilgi
            // 
            lblBilgi.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblBilgi.Appearance.Options.UseForeColor = true;
            lblBilgi.Location = new Point(20, 43);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.TabIndex = 0;
            lblBilgi.Text = "Programa giriş yapabilen hesaplar. Sakin hesapları yalnızca kendi bilgilerini görür.";
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeni.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.Appearance.ForeColor = Color.White;
            btnYeni.Appearance.Options.UseBackColor = true;
            btnYeni.Appearance.Options.UseForeColor = true;
            btnYeni.Location = new Point(610, 34);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 34);
            btnYeni.TabIndex = 1;
            btnYeni.Text = "Yeni Hesap";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDuzenle.Location = new Point(728, 34);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(90, 34);
            btnDuzenle.TabIndex = 2;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnParola
            // 
            btnParola.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnParola.Location = new Point(826, 34);
            btnParola.Name = "btnParola";
            btnParola.Size = new Size(120, 34);
            btnParola.TabIndex = 3;
            btnParola.Text = "Parola Sıfırla";
            btnParola.Click += btnParola_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSil.Appearance.ForeColor = Color.FromArgb(180, 35, 24);
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Location = new Point(954, 34);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(80, 34);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // grdKullanicilar
            // 
            grdKullanicilar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvKullanicilar });
            grdKullanicilar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdKullanicilar.Location = new Point(20, 82);
            grdKullanicilar.MainView = gvKullanicilar;
            grdKullanicilar.Name = "grdKullanicilar";
            grdKullanicilar.Size = new Size(1014, 523);
            grdKullanicilar.TabIndex = 5;
            // 
            // gvKullanicilar
            // 
            gvKullanicilar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colKullaniciAdi, colRol, colGorunenAd, colDurum });
            gvKullanicilar.GridControl = grdKullanicilar;
            gvKullanicilar.Name = "gvKullanicilar";
            gvKullanicilar.OptionsBehavior.Editable = false;
            gvKullanicilar.OptionsFind.AlwaysVisible = true;
            gvKullanicilar.OptionsFind.FindDelay = 300;
            gvKullanicilar.OptionsFind.FindNullPrompt = "Listede ara (kullanıcı adı, ad veya rol)";
            gvKullanicilar.OptionsFind.ShowFindButton = false;
            gvKullanicilar.OptionsFind.ParserKind = DevExpress.Data.Filtering.FindPanelParserKind.Exact;
            gvKullanicilar.OptionsView.ShowGroupPanel = false;
            gvKullanicilar.DoubleClick += gvKullanicilar_DoubleClick;
            // 
            // colKullaniciAdi
            // 
            colKullaniciAdi.Caption = "Kullanıcı adı";
            colKullaniciAdi.FieldName = "KullaniciAdi";
            colKullaniciAdi.Name = "colKullaniciAdi";
            colKullaniciAdi.Visible = true;
            colKullaniciAdi.VisibleIndex = 0;
            colKullaniciAdi.Width = 274;
            // 
            // colRol
            // 
            colRol.Caption = "Rol";
            colRol.FieldName = "RolAdi";
            colRol.Name = "colRol";
            colRol.Visible = true;
            colRol.VisibleIndex = 1;
            colRol.Width = 192;
            // 
            // colGorunenAd
            // 
            colGorunenAd.Caption = "Ad";
            colGorunenAd.FieldName = "GorunenAd";
            colGorunenAd.Name = "colGorunenAd";
            colGorunenAd.Visible = true;
            colGorunenAd.VisibleIndex = 2;
            colGorunenAd.Width = 384;
            // 
            // colDurum
            // 
            colDurum.Caption = "Durum";
            colDurum.FieldName = "DurumAdi";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 3;
            colDurum.Width = 164;
            // 
            // FrmKullanicilar
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(lblBilgi);
            Controls.Add(btnYeni);
            Controls.Add(btnDuzenle);
            Controls.Add(btnParola);
            Controls.Add(btnSil);
            Controls.Add(grdKullanicilar);
            Name = "FrmKullanicilar";
            Text = "Kullanıcılar";
            ((System.ComponentModel.ISupportInitialize)grdKullanicilar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvKullanicilar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnParola;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraGrid.GridControl grdKullanicilar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvKullanicilar;
        private DevExpress.XtraGrid.Columns.GridColumn colKullaniciAdi;
        private DevExpress.XtraGrid.Columns.GridColumn colRol;
        private DevExpress.XtraGrid.Columns.GridColumn colGorunenAd;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
    }
}
