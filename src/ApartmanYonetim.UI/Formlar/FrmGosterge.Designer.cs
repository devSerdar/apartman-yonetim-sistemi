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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tlpKartlar = new TableLayoutPanel();
            krtDaire = new Kontroller.BilgiKarti();
            krtSakin = new Kontroller.BilgiKarti();
            krtTahakkuk = new Kontroller.BilgiKarti();
            krtTahsilat = new Kontroller.BilgiKarti();
            krtBorc = new Kontroller.BilgiKarti();
            krtGider = new Kontroller.BilgiKarti();
            krtKasa = new Kontroller.BilgiKarti();
            krtTalep = new Kontroller.BilgiKarti();
            tlpListeler = new TableLayoutPanel();
            pnlDuyurular = new Panel();
            lblDuyurular = new Label();
            dgvDuyurular = new DataGridView();
            colDuyuruTarih = new DataGridViewTextBoxColumn();
            colDuyuruBaslik = new DataGridViewTextBoxColumn();
            colDuyuruOnem = new DataGridViewTextBoxColumn();
            pnlTalepler = new Panel();
            lblTalepler = new Label();
            dgvTalepler = new DataGridView();
            colTalepTarih = new DataGridViewTextBoxColumn();
            colTalepDaire = new DataGridViewTextBoxColumn();
            colTalepKonu = new DataGridViewTextBoxColumn();
            colTalepDurum = new DataGridViewTextBoxColumn();
            tlpKartlar.SuspendLayout();
            tlpListeler.SuspendLayout();
            pnlDuyurular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDuyurular).BeginInit();
            pnlTalepler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).BeginInit();
            SuspendLayout();
            // 
            // tlpKartlar
            // 
            tlpKartlar.Controls.Add(krtDaire, 0, 0);
            tlpKartlar.Controls.Add(krtSakin, 1, 0);
            tlpKartlar.Controls.Add(krtTahakkuk, 2, 0);
            tlpKartlar.Controls.Add(krtTahsilat, 3, 0);
            tlpKartlar.Controls.Add(krtBorc, 0, 1);
            tlpKartlar.Controls.Add(krtGider, 1, 1);
            tlpKartlar.Controls.Add(krtKasa, 2, 1);
            tlpKartlar.Controls.Add(krtTalep, 3, 1);
            tlpKartlar.ColumnCount = 4;
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.RowCount = 2;
            tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpKartlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpKartlar.Location = new Point(20, 18);
            tlpKartlar.Name = "tlpKartlar";
            tlpKartlar.Size = new Size(1014, 200);
            tlpKartlar.TabIndex = 0;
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
            // 
            // tlpListeler
            // 
            tlpListeler.Controls.Add(pnlDuyurular, 0, 0);
            tlpListeler.Controls.Add(pnlTalepler, 1, 0);
            tlpListeler.ColumnCount = 2;
            tlpListeler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpListeler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpListeler.RowCount = 1;
            tlpListeler.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpListeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlpListeler.Location = new Point(20, 222);
            tlpListeler.Name = "tlpListeler";
            tlpListeler.Size = new Size(1014, 384);
            tlpListeler.TabIndex = 1;
            // 
            // pnlDuyurular
            // 
            pnlDuyurular.Controls.Add(lblDuyurular);
            pnlDuyurular.Controls.Add(dgvDuyurular);
            pnlDuyurular.BackColor = Color.White;
            pnlDuyurular.Dock = DockStyle.Fill;
            pnlDuyurular.Location = new Point(0, 0);
            pnlDuyurular.Margin = new Padding(0, 0, 7, 0);
            pnlDuyurular.Name = "pnlDuyurular";
            pnlDuyurular.Size = new Size(500, 386);
            pnlDuyurular.TabIndex = 0;
            // 
            // lblDuyurular
            // 
            lblDuyurular.AutoSize = true;
            lblDuyurular.Font = new Font("Segoe UI Semibold", 11.25F);
            lblDuyurular.ForeColor = Color.FromArgb(31, 41, 55);
            lblDuyurular.Location = new Point(14, 12);
            lblDuyurular.Name = "lblDuyurular";
            lblDuyurular.TabIndex = 0;
            lblDuyurular.Text = "Son duyurular";
            // 
            // dgvDuyurular
            // 
            dgvDuyurular.AllowUserToAddRows = false;
            dgvDuyurular.AllowUserToDeleteRows = false;
            dgvDuyurular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDuyurular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDuyurular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDuyurular.Location = new Point(14, 42);
            dgvDuyurular.MultiSelect = false;
            dgvDuyurular.Name = "dgvDuyurular";
            dgvDuyurular.ReadOnly = true;
            dgvDuyurular.RowHeadersVisible = false;
            dgvDuyurular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDuyurular.Size = new Size(472, 328);
            dgvDuyurular.TabIndex = 1;
            dgvDuyurular.Columns.AddRange(new DataGridViewColumn[] { colDuyuruTarih, colDuyuruBaslik, colDuyuruOnem });
            // 
            // colDuyuruTarih
            // 
            colDuyuruTarih.DataPropertyName = "Tarih";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            colDuyuruTarih.DefaultCellStyle = dataGridViewCellStyle1;
            colDuyuruTarih.FillWeight = 55F;
            colDuyuruTarih.HeaderText = "Tarih";
            colDuyuruTarih.Name = "colDuyuruTarih";
            colDuyuruTarih.ReadOnly = true;
            // 
            // colDuyuruBaslik
            // 
            colDuyuruBaslik.DataPropertyName = "Baslik";
            colDuyuruBaslik.FillWeight = 145F;
            colDuyuruBaslik.HeaderText = "Başlık";
            colDuyuruBaslik.Name = "colDuyuruBaslik";
            colDuyuruBaslik.ReadOnly = true;
            // 
            // colDuyuruOnem
            // 
            colDuyuruOnem.DataPropertyName = "OnemAdi";
            colDuyuruOnem.FillWeight = 50F;
            colDuyuruOnem.HeaderText = "Önem";
            colDuyuruOnem.Name = "colDuyuruOnem";
            colDuyuruOnem.ReadOnly = true;
            // 
            // pnlTalepler
            // 
            pnlTalepler.Controls.Add(lblTalepler);
            pnlTalepler.Controls.Add(dgvTalepler);
            pnlTalepler.BackColor = Color.White;
            pnlTalepler.Dock = DockStyle.Fill;
            pnlTalepler.Location = new Point(0, 0);
            pnlTalepler.Margin = new Padding(7, 0, 0, 0);
            pnlTalepler.Name = "pnlTalepler";
            pnlTalepler.Size = new Size(500, 386);
            pnlTalepler.TabIndex = 1;
            // 
            // lblTalepler
            // 
            lblTalepler.AutoSize = true;
            lblTalepler.Font = new Font("Segoe UI Semibold", 11.25F);
            lblTalepler.ForeColor = Color.FromArgb(31, 41, 55);
            lblTalepler.Location = new Point(14, 12);
            lblTalepler.Name = "lblTalepler";
            lblTalepler.TabIndex = 0;
            lblTalepler.Text = "Bekleyen talepler";
            // 
            // dgvTalepler
            // 
            dgvTalepler.AllowUserToAddRows = false;
            dgvTalepler.AllowUserToDeleteRows = false;
            dgvTalepler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTalepler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTalepler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTalepler.Location = new Point(14, 42);
            dgvTalepler.MultiSelect = false;
            dgvTalepler.Name = "dgvTalepler";
            dgvTalepler.ReadOnly = true;
            dgvTalepler.RowHeadersVisible = false;
            dgvTalepler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTalepler.Size = new Size(472, 328);
            dgvTalepler.TabIndex = 1;
            dgvTalepler.Columns.AddRange(new DataGridViewColumn[] { colTalepTarih, colTalepDaire, colTalepKonu, colTalepDurum });
            // 
            // colTalepTarih
            // 
            colTalepTarih.DataPropertyName = "Tarih";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.Format = "dd.MM.yyyy";
            colTalepTarih.DefaultCellStyle = dataGridViewCellStyle2;
            colTalepTarih.FillWeight = 62F;
            colTalepTarih.HeaderText = "Tarih";
            colTalepTarih.Name = "colTalepTarih";
            colTalepTarih.ReadOnly = true;
            // 
            // colTalepDaire
            // 
            colTalepDaire.DataPropertyName = "DaireEtiketi";
            colTalepDaire.FillWeight = 65F;
            colTalepDaire.HeaderText = "Daire";
            colTalepDaire.Name = "colTalepDaire";
            colTalepDaire.ReadOnly = true;
            // 
            // colTalepKonu
            // 
            colTalepKonu.DataPropertyName = "Baslik";
            colTalepKonu.FillWeight = 130F;
            colTalepKonu.HeaderText = "Konu";
            colTalepKonu.Name = "colTalepKonu";
            colTalepKonu.ReadOnly = true;
            // 
            // colTalepDurum
            // 
            colTalepDurum.DataPropertyName = "DurumAdi";
            colTalepDurum.FillWeight = 55F;
            colTalepDurum.HeaderText = "Durum";
            colTalepDurum.Name = "colTalepDurum";
            colTalepDurum.ReadOnly = true;
            // 
            // FrmGosterge
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(tlpKartlar);
            Controls.Add(tlpListeler);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmGosterge";
            Text = "Ana Sayfa";
            tlpKartlar.ResumeLayout(false);
            tlpListeler.ResumeLayout(false);
            pnlDuyurular.ResumeLayout(false);
            pnlDuyurular.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDuyurular).EndInit();
            pnlTalepler.ResumeLayout(false);
            pnlTalepler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKartlar;
        private Kontroller.BilgiKarti krtDaire;
        private Kontroller.BilgiKarti krtSakin;
        private Kontroller.BilgiKarti krtTahakkuk;
        private Kontroller.BilgiKarti krtTahsilat;
        private Kontroller.BilgiKarti krtBorc;
        private Kontroller.BilgiKarti krtGider;
        private Kontroller.BilgiKarti krtKasa;
        private Kontroller.BilgiKarti krtTalep;
        private TableLayoutPanel tlpListeler;
        private Panel pnlDuyurular;
        private Label lblDuyurular;
        private DataGridView dgvDuyurular;
        private Panel pnlTalepler;
        private Label lblTalepler;
        private DataGridView dgvTalepler;
        private DataGridViewTextBoxColumn colDuyuruTarih;
        private DataGridViewTextBoxColumn colDuyuruBaslik;
        private DataGridViewTextBoxColumn colDuyuruOnem;
        private DataGridViewTextBoxColumn colTalepTarih;
        private DataGridViewTextBoxColumn colTalepDaire;
        private DataGridViewTextBoxColumn colTalepKonu;
        private DataGridViewTextBoxColumn colTalepDurum;
    }
}
