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
            pnlIcerik = new Panel();
            pnlUst = new Panel();
            lblBaslik = new Label();
            lblKullanici = new Label();
            pnlMenu = new Panel();
            flpMenu = new FlowLayoutPanel();
            btnGosterge = new Button();
            btnBorclarim = new Button();
            btnDaireler = new Button();
            btnSakinler = new Button();
            btnAidatlar = new Button();
            btnTahsilat = new Button();
            btnGiderler = new Button();
            btnDuyurular = new Button();
            btnTalepler = new Button();
            btnRaporlar = new Button();
            btnKullanicilar = new Button();
            btnParola = new Button();
            btnCikis = new Button();
            pnlLogo = new Panel();
            lblLogo = new Label();
            lblApartman = new Label();
            pnlUst.SuspendLayout();
            pnlMenu.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlLogo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlIcerik
            // 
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
            pnlUst.BackColor = Color.White;
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(210, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1054, 56);
            pnlUst.TabIndex = 1;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 14.25F);
            lblBaslik.ForeColor = Color.FromArgb(31, 41, 55);
            lblBaslik.Location = new Point(20, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Ana Sayfa";
            // 
            // lblKullanici
            // 
            lblKullanici.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKullanici.ForeColor = Color.FromArgb(91, 103, 115);
            lblKullanici.Location = new Point(594, 10);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(440, 36);
            lblKullanici.TabIndex = 1;
            lblKullanici.Text = "Kullanıcı";
            lblKullanici.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlMenu
            // 
            pnlMenu.Controls.Add(flpMenu);
            pnlMenu.Controls.Add(btnParola);
            pnlMenu.Controls.Add(btnCikis);
            pnlMenu.Controls.Add(pnlLogo);
            pnlMenu.BackColor = Color.FromArgb(17, 42, 51);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(210, 681);
            pnlMenu.TabIndex = 2;
            // 
            // flpMenu
            // 
            flpMenu.Controls.Add(btnGosterge);
            flpMenu.Controls.Add(btnBorclarim);
            flpMenu.Controls.Add(btnDaireler);
            flpMenu.Controls.Add(btnSakinler);
            flpMenu.Controls.Add(btnAidatlar);
            flpMenu.Controls.Add(btnTahsilat);
            flpMenu.Controls.Add(btnGiderler);
            flpMenu.Controls.Add(btnDuyurular);
            flpMenu.Controls.Add(btnTalepler);
            flpMenu.Controls.Add(btnRaporlar);
            flpMenu.Controls.Add(btnKullanicilar);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 72);
            flpMenu.Name = "flpMenu";
            flpMenu.Size = new Size(210, 529);
            flpMenu.TabIndex = 0;
            flpMenu.WrapContents = false;
            // 
            // btnGosterge
            // 
            btnGosterge.BackColor = Color.FromArgb(17, 42, 51);
            btnGosterge.FlatAppearance.BorderSize = 0;
            btnGosterge.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnGosterge.FlatStyle = FlatStyle.Flat;
            btnGosterge.ForeColor = Color.FromArgb(214, 226, 230);
            btnGosterge.Location = new Point(0, 0);
            btnGosterge.Margin = new Padding(0);
            btnGosterge.Name = "btnGosterge";
            btnGosterge.Padding = new Padding(18, 0, 0, 0);
            btnGosterge.Size = new Size(210, 40);
            btnGosterge.TabIndex = 0;
            btnGosterge.Text = "Ana Sayfa";
            btnGosterge.TextAlign = ContentAlignment.MiddleLeft;
            btnGosterge.UseVisualStyleBackColor = false;
            btnGosterge.Click += btnMenu_Click;
            // 
            // btnBorclarim
            // 
            btnBorclarim.BackColor = Color.FromArgb(17, 42, 51);
            btnBorclarim.FlatAppearance.BorderSize = 0;
            btnBorclarim.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnBorclarim.FlatStyle = FlatStyle.Flat;
            btnBorclarim.ForeColor = Color.FromArgb(214, 226, 230);
            btnBorclarim.Location = new Point(0, 0);
            btnBorclarim.Margin = new Padding(0);
            btnBorclarim.Name = "btnBorclarim";
            btnBorclarim.Padding = new Padding(18, 0, 0, 0);
            btnBorclarim.Size = new Size(210, 40);
            btnBorclarim.TabIndex = 1;
            btnBorclarim.Text = "Borçlarım ve Ödemelerim";
            btnBorclarim.TextAlign = ContentAlignment.MiddleLeft;
            btnBorclarim.UseVisualStyleBackColor = false;
            btnBorclarim.Click += btnMenu_Click;
            // 
            // btnDaireler
            // 
            btnDaireler.BackColor = Color.FromArgb(17, 42, 51);
            btnDaireler.FlatAppearance.BorderSize = 0;
            btnDaireler.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnDaireler.FlatStyle = FlatStyle.Flat;
            btnDaireler.ForeColor = Color.FromArgb(214, 226, 230);
            btnDaireler.Location = new Point(0, 0);
            btnDaireler.Margin = new Padding(0);
            btnDaireler.Name = "btnDaireler";
            btnDaireler.Padding = new Padding(18, 0, 0, 0);
            btnDaireler.Size = new Size(210, 40);
            btnDaireler.TabIndex = 2;
            btnDaireler.Text = "Blok ve Daireler";
            btnDaireler.TextAlign = ContentAlignment.MiddleLeft;
            btnDaireler.UseVisualStyleBackColor = false;
            btnDaireler.Click += btnMenu_Click;
            // 
            // btnSakinler
            // 
            btnSakinler.BackColor = Color.FromArgb(17, 42, 51);
            btnSakinler.FlatAppearance.BorderSize = 0;
            btnSakinler.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnSakinler.FlatStyle = FlatStyle.Flat;
            btnSakinler.ForeColor = Color.FromArgb(214, 226, 230);
            btnSakinler.Location = new Point(0, 0);
            btnSakinler.Margin = new Padding(0);
            btnSakinler.Name = "btnSakinler";
            btnSakinler.Padding = new Padding(18, 0, 0, 0);
            btnSakinler.Size = new Size(210, 40);
            btnSakinler.TabIndex = 3;
            btnSakinler.Text = "Sakinler";
            btnSakinler.TextAlign = ContentAlignment.MiddleLeft;
            btnSakinler.UseVisualStyleBackColor = false;
            btnSakinler.Click += btnMenu_Click;
            // 
            // btnAidatlar
            // 
            btnAidatlar.BackColor = Color.FromArgb(17, 42, 51);
            btnAidatlar.FlatAppearance.BorderSize = 0;
            btnAidatlar.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnAidatlar.FlatStyle = FlatStyle.Flat;
            btnAidatlar.ForeColor = Color.FromArgb(214, 226, 230);
            btnAidatlar.Location = new Point(0, 0);
            btnAidatlar.Margin = new Padding(0);
            btnAidatlar.Name = "btnAidatlar";
            btnAidatlar.Padding = new Padding(18, 0, 0, 0);
            btnAidatlar.Size = new Size(210, 40);
            btnAidatlar.TabIndex = 4;
            btnAidatlar.Text = "Aidatlar";
            btnAidatlar.TextAlign = ContentAlignment.MiddleLeft;
            btnAidatlar.UseVisualStyleBackColor = false;
            btnAidatlar.Click += btnMenu_Click;
            // 
            // btnTahsilat
            // 
            btnTahsilat.BackColor = Color.FromArgb(17, 42, 51);
            btnTahsilat.FlatAppearance.BorderSize = 0;
            btnTahsilat.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnTahsilat.FlatStyle = FlatStyle.Flat;
            btnTahsilat.ForeColor = Color.FromArgb(214, 226, 230);
            btnTahsilat.Location = new Point(0, 0);
            btnTahsilat.Margin = new Padding(0);
            btnTahsilat.Name = "btnTahsilat";
            btnTahsilat.Padding = new Padding(18, 0, 0, 0);
            btnTahsilat.Size = new Size(210, 40);
            btnTahsilat.TabIndex = 5;
            btnTahsilat.Text = "Tahsilat";
            btnTahsilat.TextAlign = ContentAlignment.MiddleLeft;
            btnTahsilat.UseVisualStyleBackColor = false;
            btnTahsilat.Click += btnMenu_Click;
            // 
            // btnGiderler
            // 
            btnGiderler.BackColor = Color.FromArgb(17, 42, 51);
            btnGiderler.FlatAppearance.BorderSize = 0;
            btnGiderler.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnGiderler.FlatStyle = FlatStyle.Flat;
            btnGiderler.ForeColor = Color.FromArgb(214, 226, 230);
            btnGiderler.Location = new Point(0, 0);
            btnGiderler.Margin = new Padding(0);
            btnGiderler.Name = "btnGiderler";
            btnGiderler.Padding = new Padding(18, 0, 0, 0);
            btnGiderler.Size = new Size(210, 40);
            btnGiderler.TabIndex = 6;
            btnGiderler.Text = "Giderler";
            btnGiderler.TextAlign = ContentAlignment.MiddleLeft;
            btnGiderler.UseVisualStyleBackColor = false;
            btnGiderler.Click += btnMenu_Click;
            // 
            // btnDuyurular
            // 
            btnDuyurular.BackColor = Color.FromArgb(17, 42, 51);
            btnDuyurular.FlatAppearance.BorderSize = 0;
            btnDuyurular.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnDuyurular.FlatStyle = FlatStyle.Flat;
            btnDuyurular.ForeColor = Color.FromArgb(214, 226, 230);
            btnDuyurular.Location = new Point(0, 0);
            btnDuyurular.Margin = new Padding(0);
            btnDuyurular.Name = "btnDuyurular";
            btnDuyurular.Padding = new Padding(18, 0, 0, 0);
            btnDuyurular.Size = new Size(210, 40);
            btnDuyurular.TabIndex = 7;
            btnDuyurular.Text = "Duyurular";
            btnDuyurular.TextAlign = ContentAlignment.MiddleLeft;
            btnDuyurular.UseVisualStyleBackColor = false;
            btnDuyurular.Click += btnMenu_Click;
            // 
            // btnTalepler
            // 
            btnTalepler.BackColor = Color.FromArgb(17, 42, 51);
            btnTalepler.FlatAppearance.BorderSize = 0;
            btnTalepler.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnTalepler.FlatStyle = FlatStyle.Flat;
            btnTalepler.ForeColor = Color.FromArgb(214, 226, 230);
            btnTalepler.Location = new Point(0, 0);
            btnTalepler.Margin = new Padding(0);
            btnTalepler.Name = "btnTalepler";
            btnTalepler.Padding = new Padding(18, 0, 0, 0);
            btnTalepler.Size = new Size(210, 40);
            btnTalepler.TabIndex = 8;
            btnTalepler.Text = "Talepler";
            btnTalepler.TextAlign = ContentAlignment.MiddleLeft;
            btnTalepler.UseVisualStyleBackColor = false;
            btnTalepler.Click += btnMenu_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.BackColor = Color.FromArgb(17, 42, 51);
            btnRaporlar.FlatAppearance.BorderSize = 0;
            btnRaporlar.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnRaporlar.FlatStyle = FlatStyle.Flat;
            btnRaporlar.ForeColor = Color.FromArgb(214, 226, 230);
            btnRaporlar.Location = new Point(0, 0);
            btnRaporlar.Margin = new Padding(0);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Padding = new Padding(18, 0, 0, 0);
            btnRaporlar.Size = new Size(210, 40);
            btnRaporlar.TabIndex = 9;
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.TextAlign = ContentAlignment.MiddleLeft;
            btnRaporlar.UseVisualStyleBackColor = false;
            btnRaporlar.Click += btnMenu_Click;
            // 
            // btnKullanicilar
            // 
            btnKullanicilar.BackColor = Color.FromArgb(17, 42, 51);
            btnKullanicilar.FlatAppearance.BorderSize = 0;
            btnKullanicilar.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnKullanicilar.FlatStyle = FlatStyle.Flat;
            btnKullanicilar.ForeColor = Color.FromArgb(214, 226, 230);
            btnKullanicilar.Location = new Point(0, 0);
            btnKullanicilar.Margin = new Padding(0);
            btnKullanicilar.Name = "btnKullanicilar";
            btnKullanicilar.Padding = new Padding(18, 0, 0, 0);
            btnKullanicilar.Size = new Size(210, 40);
            btnKullanicilar.TabIndex = 10;
            btnKullanicilar.Text = "Kullanıcılar";
            btnKullanicilar.TextAlign = ContentAlignment.MiddleLeft;
            btnKullanicilar.UseVisualStyleBackColor = false;
            btnKullanicilar.Click += btnMenu_Click;
            // 
            // btnParola
            // 
            btnParola.BackColor = Color.FromArgb(17, 42, 51);
            btnParola.Dock = DockStyle.Bottom;
            btnParola.FlatAppearance.BorderSize = 0;
            btnParola.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnParola.FlatStyle = FlatStyle.Flat;
            btnParola.ForeColor = Color.FromArgb(214, 226, 230);
            btnParola.Location = new Point(0, 601);
            btnParola.Margin = new Padding(0);
            btnParola.Name = "btnParola";
            btnParola.Padding = new Padding(18, 0, 0, 0);
            btnParola.Size = new Size(210, 40);
            btnParola.TabIndex = 1;
            btnParola.Text = "Parola Değiştir";
            btnParola.TextAlign = ContentAlignment.MiddleLeft;
            btnParola.UseVisualStyleBackColor = false;
            btnParola.Click += btnParola_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(17, 42, 51);
            btnCikis.Dock = DockStyle.Bottom;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 63, 74);
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.ForeColor = Color.FromArgb(214, 226, 230);
            btnCikis.Location = new Point(0, 641);
            btnCikis.Margin = new Padding(0);
            btnCikis.Name = "btnCikis";
            btnCikis.Padding = new Padding(18, 0, 0, 0);
            btnCikis.Size = new Size(210, 40);
            btnCikis.TabIndex = 2;
            btnCikis.Text = "Oturumu Kapat";
            btnCikis.TextAlign = ContentAlignment.MiddleLeft;
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(lblLogo);
            pnlLogo.Controls.Add(lblApartman);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(210, 72);
            pnlLogo.TabIndex = 3;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI Semibold", 12F);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(18, 16);
            lblLogo.Name = "lblLogo";
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Apartman Yönetimi";
            // 
            // lblApartman
            // 
            lblApartman.AutoEllipsis = true;
            lblApartman.Font = new Font("Segoe UI", 8.25F);
            lblApartman.ForeColor = Color.FromArgb(159, 183, 190);
            lblApartman.Location = new Point(19, 40);
            lblApartman.Name = "lblApartman";
            lblApartman.Size = new Size(185, 18);
            lblApartman.TabIndex = 1;
            lblApartman.Text = "Apartman";
            // 
            // FrmAna
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1264, 681);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlUst);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(1180, 700);
            Name = "FrmAna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Apartman Yönetim Sistemi";
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlMenu.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlIcerik;
        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblKullanici;
        private Panel pnlMenu;
        private FlowLayoutPanel flpMenu;
        private Button btnGosterge;
        private Button btnBorclarim;
        private Button btnDaireler;
        private Button btnSakinler;
        private Button btnAidatlar;
        private Button btnTahsilat;
        private Button btnGiderler;
        private Button btnDuyurular;
        private Button btnTalepler;
        private Button btnRaporlar;
        private Button btnKullanicilar;
        private Button btnParola;
        private Button btnCikis;
        private Panel pnlLogo;
        private Label lblLogo;
        private Label lblApartman;
    }
}
