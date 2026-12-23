namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmAna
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
            components = new System.ComponentModel.Container();
            pnlIcerik = new DevExpress.XtraEditors.PanelControl();
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblKullanici = new DevExpress.XtraEditors.LabelControl();
            pnlMenu = new DevExpress.XtraEditors.PanelControl();
            accMenu = new DevExpress.XtraBars.Navigation.AccordionControl();
            mnuGosterge = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuBorclarim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuDaireler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuSakinler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuAidatlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuTahsilat = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuGiderler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuDuyurular = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuTalepler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuRaporlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuKullanicilar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            accOturum = new DevExpress.XtraBars.Navigation.AccordionControl();
            mnuParola = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            mnuCikis = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            pnlLogo = new DevExpress.XtraEditors.PanelControl();
            lblLogo = new DevExpress.XtraEditors.LabelControl();
            lblApartman = new DevExpress.XtraEditors.LabelControl();
            bildirim = new DevExpress.XtraBars.Alerter.AlertControl(components);
            ((System.ComponentModel.ISupportInitialize)pnlIcerik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlMenu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)accMenu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)accOturum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlLogo).BeginInit();
            pnlUst.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlLogo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlIcerik
            // 
            pnlIcerik.Appearance.BackColor = Color.FromArgb(243, 246, 247);
            pnlIcerik.Appearance.Options.UseBackColor = true;
            pnlIcerik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Location = new Point(210, 56);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Size = new Size(1054, 625);
            pnlIcerik.TabIndex = 0;
            // 
            // pnlUst
            // 
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblKullanici);
            pnlUst.Appearance.BackColor = Color.FromArgb(255, 255, 255);
            pnlUst.Appearance.Options.UseBackColor = true;
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(210, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1054, 56);
            pnlUst.TabIndex = 1;
            // 
            // lblBaslik
            // 
            lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 14.25F);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Appearance.ForeColor = Color.FromArgb(31, 41, 55);
            lblBaslik.Appearance.Options.UseForeColor = true;
            lblBaslik.Location = new Point(20, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Ana Sayfa";
            // 
            // lblKullanici
            // 
            lblKullanici.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKullanici.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblKullanici.Appearance.Options.UseForeColor = true;
            lblKullanici.Appearance.Options.UseTextOptions = true;
            lblKullanici.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lblKullanici.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKullanici.Location = new Point(594, 10);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.UseMnemonic = false;
            lblKullanici.Size = new Size(440, 36);
            lblKullanici.TabIndex = 1;
            lblKullanici.Text = "Kullanıcı";
            // 
            // pnlMenu
            // 
            pnlMenu.Controls.Add(accMenu);
            pnlMenu.Controls.Add(accOturum);
            pnlMenu.Controls.Add(pnlLogo);
            pnlMenu.Appearance.BackColor = Color.FromArgb(17, 42, 51);
            pnlMenu.Appearance.Options.UseBackColor = true;
            pnlMenu.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(210, 681);
            pnlMenu.TabIndex = 2;
            // 
            // accMenu
            // 
            accMenu.AllowItemSelection = true;
            accMenu.AnimationType = DevExpress.XtraBars.Navigation.AnimationType.None;
            accMenu.Appearance.AccordionControl.BackColor = Color.FromArgb(17, 42, 51);
            accMenu.Appearance.AccordionControl.Options.UseBackColor = true;
            accMenu.Appearance.Item.Normal.BackColor = Color.FromArgb(17, 42, 51);
            accMenu.Appearance.Item.Normal.ForeColor = Color.FromArgb(214, 226, 230);
            accMenu.Appearance.Item.Normal.Options.UseBackColor = true;
            accMenu.Appearance.Item.Normal.Options.UseForeColor = true;
            accMenu.Appearance.Item.Hovered.BackColor = Color.FromArgb(29, 63, 74);
            accMenu.Appearance.Item.Hovered.ForeColor = Color.FromArgb(255, 255, 255);
            accMenu.Appearance.Item.Hovered.Options.UseBackColor = true;
            accMenu.Appearance.Item.Hovered.Options.UseForeColor = true;
            accMenu.Appearance.Item.Pressed.BackColor = Color.FromArgb(15, 118, 110);
            accMenu.Appearance.Item.Pressed.ForeColor = Color.FromArgb(255, 255, 255);
            accMenu.Appearance.Item.Pressed.Options.UseBackColor = true;
            accMenu.Appearance.Item.Pressed.Options.UseForeColor = true;
            accMenu.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            accMenu.DistanceBetweenRootGroups = 0;
            accMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            accMenu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { mnuGosterge, mnuBorclarim, mnuDaireler, mnuSakinler, mnuAidatlar, mnuTahsilat, mnuGiderler, mnuDuyurular, mnuTalepler, mnuRaporlar, mnuKullanicilar });
            accMenu.ItemHeight = 40;
            accMenu.Location = new Point(0, 72);
            accMenu.Name = "accMenu";
            accMenu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
            accMenu.Size = new Size(228, 529);
            accMenu.TabIndex = 0;
            accMenu.ElementClick += accMenu_ElementClick;
            // 
            // mnuGosterge
            // 
            mnuGosterge.Name = "mnuGosterge";
            mnuGosterge.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuGosterge.Text = "Ana Sayfa";
            // 
            // mnuBorclarim
            // 
            mnuBorclarim.Name = "mnuBorclarim";
            mnuBorclarim.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuBorclarim.Text = "Borçlarım ve Ödemelerim";
            // 
            // mnuDaireler
            // 
            mnuDaireler.Name = "mnuDaireler";
            mnuDaireler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuDaireler.Text = "Blok ve Daireler";
            // 
            // mnuSakinler
            // 
            mnuSakinler.Name = "mnuSakinler";
            mnuSakinler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuSakinler.Text = "Sakinler";
            // 
            // mnuAidatlar
            // 
            mnuAidatlar.Name = "mnuAidatlar";
            mnuAidatlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuAidatlar.Text = "Aidatlar";
            // 
            // mnuTahsilat
            // 
            mnuTahsilat.Name = "mnuTahsilat";
            mnuTahsilat.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuTahsilat.Text = "Tahsilat";
            // 
            // mnuGiderler
            // 
            mnuGiderler.Name = "mnuGiderler";
            mnuGiderler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuGiderler.Text = "Giderler";
            // 
            // mnuDuyurular
            // 
            mnuDuyurular.Name = "mnuDuyurular";
            mnuDuyurular.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuDuyurular.Text = "Duyurular";
            // 
            // mnuTalepler
            // 
            mnuTalepler.Name = "mnuTalepler";
            mnuTalepler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuTalepler.Text = "Talepler";
            // 
            // mnuRaporlar
            // 
            mnuRaporlar.Name = "mnuRaporlar";
            mnuRaporlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuRaporlar.Text = "Raporlar";
            // 
            // mnuKullanicilar
            // 
            mnuKullanicilar.Name = "mnuKullanicilar";
            mnuKullanicilar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuKullanicilar.Text = "Kullanıcılar";
            // 
            // accOturum
            // 
            accOturum.AllowItemSelection = false;
            accOturum.AnimationType = DevExpress.XtraBars.Navigation.AnimationType.None;
            accOturum.Appearance.AccordionControl.BackColor = Color.FromArgb(17, 42, 51);
            accOturum.Appearance.AccordionControl.Options.UseBackColor = true;
            accOturum.Appearance.Item.Normal.BackColor = Color.FromArgb(17, 42, 51);
            accOturum.Appearance.Item.Normal.ForeColor = Color.FromArgb(214, 226, 230);
            accOturum.Appearance.Item.Normal.Options.UseBackColor = true;
            accOturum.Appearance.Item.Normal.Options.UseForeColor = true;
            accOturum.Appearance.Item.Hovered.BackColor = Color.FromArgb(29, 63, 74);
            accOturum.Appearance.Item.Hovered.ForeColor = Color.FromArgb(255, 255, 255);
            accOturum.Appearance.Item.Hovered.Options.UseBackColor = true;
            accOturum.Appearance.Item.Hovered.Options.UseForeColor = true;
            accOturum.Appearance.Item.Pressed.BackColor = Color.FromArgb(15, 118, 110);
            accOturum.Appearance.Item.Pressed.ForeColor = Color.FromArgb(255, 255, 255);
            accOturum.Appearance.Item.Pressed.Options.UseBackColor = true;
            accOturum.Appearance.Item.Pressed.Options.UseForeColor = true;
            accOturum.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            accOturum.DistanceBetweenRootGroups = 0;
            accOturum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            accOturum.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { mnuParola, mnuCikis });
            accOturum.ItemHeight = 40;
            accOturum.Location = new Point(0, 601);
            accOturum.Name = "accOturum";
            accOturum.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
            accOturum.Size = new Size(228, 80);
            accOturum.TabIndex = 1;
            // 
            // mnuParola
            // 
            mnuParola.Name = "mnuParola";
            mnuParola.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuParola.Text = "Parola Değiştir";
            mnuParola.Click += mnuParola_Click;
            // 
            // mnuCikis
            // 
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            mnuCikis.Text = "Oturumu Kapat";
            mnuCikis.Click += mnuCikis_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(lblLogo);
            pnlLogo.Controls.Add(lblApartman);
            pnlLogo.Appearance.BackColor = Color.FromArgb(17, 42, 51);
            pnlLogo.Appearance.Options.UseBackColor = true;
            pnlLogo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(210, 72);
            pnlLogo.TabIndex = 2;
            // 
            // lblLogo
            // 
            lblLogo.Appearance.Font = new Font("Segoe UI Semibold", 12F);
            lblLogo.Appearance.Options.UseFont = true;
            lblLogo.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
            lblLogo.Appearance.Options.UseForeColor = true;
            lblLogo.Location = new Point(12, 16);
            lblLogo.Name = "lblLogo";
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Apartman Yönetimi";
            // 
            // lblApartman
            // 
            lblApartman.Appearance.Font = new Font("Segoe UI", 8.25F);
            lblApartman.Appearance.Options.UseFont = true;
            lblApartman.Appearance.ForeColor = Color.FromArgb(159, 183, 190);
            lblApartman.Appearance.Options.UseForeColor = true;
            lblApartman.AutoEllipsis = true;
            lblApartman.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblApartman.Location = new Point(12, 40);
            lblApartman.Name = "lblApartman";
            lblApartman.UseMnemonic = false;
            lblApartman.Size = new Size(183, 18);
            lblApartman.TabIndex = 1;
            lblApartman.Text = "Apartman";
            // 
            // bildirim
            // 
            bildirim.AutoFormDelay = 3000;
            // 
            // FrmAna
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1264, 681);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlUst);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(1180, 700);
            Name = "FrmAna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Apartman Yönetim Sistemi";
            ((System.ComponentModel.ISupportInitialize)pnlIcerik).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlMenu).EndInit();
            ((System.ComponentModel.ISupportInitialize)accMenu).EndInit();
            ((System.ComponentModel.ISupportInitialize)accOturum).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlLogo).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlMenu.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlIcerik;
        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblKullanici;
        private DevExpress.XtraEditors.PanelControl pnlMenu;
        private DevExpress.XtraBars.Navigation.AccordionControl accMenu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuGosterge;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuBorclarim;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuDaireler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuSakinler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuAidatlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuTahsilat;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuGiderler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuDuyurular;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuTalepler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuRaporlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuKullanicilar;
        private DevExpress.XtraBars.Navigation.AccordionControl accOturum;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuParola;
        private DevExpress.XtraBars.Navigation.AccordionControlElement mnuCikis;
        private DevExpress.XtraEditors.PanelControl pnlLogo;
        private DevExpress.XtraEditors.LabelControl lblLogo;
        private DevExpress.XtraEditors.LabelControl lblApartman;
        private DevExpress.XtraBars.Alerter.AlertControl bildirim;
    }
}
