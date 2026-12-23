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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlBorclar = new Panel();
            lblBorclar = new Label();
            lblDaire = new Label();
            cmbDaire = new ComboBox();
            dgvBorclar = new DataGridView();
            colSec = new DataGridViewCheckBoxColumn();
            colDonem = new DataGridViewTextBoxColumn();
            colSorumlu = new DataGridViewTextBoxColumn();
            colSonOdeme = new DataGridViewTextBoxColumn();
            colKalan = new DataGridViewTextBoxColumn();
            colGecikme = new DataGridViewTextBoxColumn();
            colToplam = new DataGridViewTextBoxColumn();
            pnlOdeme = new Panel();
            lblOdeme = new Label();
            lblSecilen = new Label();
            lblToplam = new Label();
            lblTutar = new Label();
            nudTutar = new NumericUpDown();
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            lblYontem = new Label();
            cmbYontem = new ComboBox();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            btnTahsilEt = new Button();
            pnlMakbuzlar = new Panel();
            lblMakbuzlar = new Label();
            btnMakbuzPdf = new Button();
            dgvMakbuzlar = new DataGridView();
            colMakbuzNo = new DataGridViewTextBoxColumn();
            colMakbuzTarih = new DataGridViewTextBoxColumn();
            colMakbuzDaire = new DataGridViewTextBoxColumn();
            colMakbuzSakin = new DataGridViewTextBoxColumn();
            colMakbuzDonem = new DataGridViewTextBoxColumn();
            colMakbuzYontem = new DataGridViewTextBoxColumn();
            colMakbuzTutar = new DataGridViewTextBoxColumn();
            pnlBorclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorclar).BeginInit();
            pnlOdeme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTutar).BeginInit();
            pnlMakbuzlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMakbuzlar).BeginInit();
            SuspendLayout();
            // 
            // pnlBorclar
            // 
            pnlBorclar.Controls.Add(lblBorclar);
            pnlBorclar.Controls.Add(lblDaire);
            pnlBorclar.Controls.Add(cmbDaire);
            pnlBorclar.Controls.Add(dgvBorclar);
            pnlBorclar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlBorclar.BackColor = Color.White;
            pnlBorclar.Location = new Point(20, 18);
            pnlBorclar.Name = "pnlBorclar";
            pnlBorclar.Size = new Size(690, 316);
            pnlBorclar.TabIndex = 0;
            // 
            // lblBorclar
            // 
            lblBorclar.AutoSize = true;
            lblBorclar.Font = new Font("Segoe UI Semibold", 11.25F);
            lblBorclar.ForeColor = Color.FromArgb(31, 41, 55);
            lblBorclar.Location = new Point(14, 14);
            lblBorclar.Name = "lblBorclar";
            lblBorclar.TabIndex = 0;
            lblBorclar.Text = "Ödenmemiş borçlar";
            // 
            // lblDaire
            // 
            lblDaire.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDaire.AutoSize = true;
            lblDaire.Location = new Point(300, 17);
            lblDaire.Name = "lblDaire";
            lblDaire.TabIndex = 1;
            lblDaire.Text = "Daire";
            // 
            // cmbDaire
            // 
            cmbDaire.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbDaire.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDaire.FormattingEnabled = true;
            cmbDaire.Location = new Point(344, 14);
            cmbDaire.Name = "cmbDaire";
            cmbDaire.Size = new Size(332, 25);
            cmbDaire.TabIndex = 2;
            cmbDaire.SelectedIndexChanged += cmbDaire_SelectedIndexChanged;
            // 
            // dgvBorclar
            // 
            dgvBorclar.AllowUserToAddRows = false;
            dgvBorclar.AllowUserToDeleteRows = false;
            dgvBorclar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBorclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBorclar.Location = new Point(14, 52);
            dgvBorclar.MultiSelect = false;
            dgvBorclar.Name = "dgvBorclar";
            dgvBorclar.RowHeadersVisible = false;
            dgvBorclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorclar.Size = new Size(662, 250);
            dgvBorclar.TabIndex = 3;
            dgvBorclar.Columns.AddRange(new DataGridViewColumn[] { colSec, colDonem, colSorumlu, colSonOdeme, colKalan, colGecikme, colToplam });
            dgvBorclar.CurrentCellDirtyStateChanged += dgvBorclar_CurrentCellDirtyStateChanged;
            dgvBorclar.CellValueChanged += dgvBorclar_CellValueChanged;
            dgvBorclar.DataBindingComplete += dgvBorclar_DataBindingComplete;
            // 
            // colSec
            // 
            colSec.FillWeight = 36F;
            colSec.HeaderText = "Seç";
            colSec.Name = "colSec";
            // 
            // colDonem
            // 
            colDonem.DataPropertyName = "DonemAdi";
            colDonem.FillWeight = 85F;
            colDonem.HeaderText = "Dönem";
            colDonem.Name = "colDonem";
            colDonem.ReadOnly = true;
            // 
            // colSorumlu
            // 
            colSorumlu.DataPropertyName = "SakinAdi";
            colSorumlu.FillWeight = 105F;
            colSorumlu.HeaderText = "Sorumlu sakin";
            colSorumlu.Name = "colSorumlu";
            colSorumlu.ReadOnly = true;
            // 
            // colSonOdeme
            // 
            colSonOdeme.DataPropertyName = "SonOdemeTarihi";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            colSonOdeme.DefaultCellStyle = dataGridViewCellStyle1;
            colSonOdeme.FillWeight = 78F;
            colSonOdeme.HeaderText = "Son ödeme";
            colSonOdeme.Name = "colSonOdeme";
            colSonOdeme.ReadOnly = true;
            // 
            // colKalan
            // 
            colKalan.DataPropertyName = "Kalan";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "#,##0.00 ₺";
            colKalan.DefaultCellStyle = dataGridViewCellStyle2;
            colKalan.FillWeight = 82F;
            colKalan.HeaderText = "Kalan aidat";
            colKalan.Name = "colKalan";
            colKalan.ReadOnly = true;
            // 
            // colGecikme
            // 
            colGecikme.DataPropertyName = "Gecikme";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "#,##0.00 ₺";
            colGecikme.DefaultCellStyle = dataGridViewCellStyle3;
            colGecikme.FillWeight = 72F;
            colGecikme.HeaderText = "Gecikme";
            colGecikme.Name = "colGecikme";
            colGecikme.ReadOnly = true;
            // 
            // colToplam
            // 
            colToplam.DataPropertyName = "Toplam";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "#,##0.00 ₺";
            colToplam.DefaultCellStyle = dataGridViewCellStyle4;
            colToplam.FillWeight = 82F;
            colToplam.HeaderText = "Toplam";
            colToplam.Name = "colToplam";
            colToplam.ReadOnly = true;
            // 
            // pnlOdeme
            // 
            pnlOdeme.Controls.Add(lblOdeme);
            pnlOdeme.Controls.Add(lblSecilen);
            pnlOdeme.Controls.Add(lblToplam);
            pnlOdeme.Controls.Add(lblTutar);
            pnlOdeme.Controls.Add(nudTutar);
            pnlOdeme.Controls.Add(lblTarih);
            pnlOdeme.Controls.Add(dtpTarih);
            pnlOdeme.Controls.Add(lblYontem);
            pnlOdeme.Controls.Add(cmbYontem);
            pnlOdeme.Controls.Add(lblAciklama);
            pnlOdeme.Controls.Add(txtAciklama);
            pnlOdeme.Controls.Add(btnTahsilEt);
            pnlOdeme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlOdeme.BackColor = Color.White;
            pnlOdeme.Location = new Point(724, 18);
            pnlOdeme.Name = "pnlOdeme";
            pnlOdeme.Size = new Size(310, 316);
            pnlOdeme.TabIndex = 1;
            // 
            // lblOdeme
            // 
            lblOdeme.AutoSize = true;
            lblOdeme.Font = new Font("Segoe UI Semibold", 11.25F);
            lblOdeme.ForeColor = Color.FromArgb(31, 41, 55);
            lblOdeme.Location = new Point(14, 14);
            lblOdeme.Name = "lblOdeme";
            lblOdeme.TabIndex = 0;
            lblOdeme.Text = "Ödeme bilgileri";
            // 
            // lblSecilen
            // 
            lblSecilen.AutoSize = true;
            lblSecilen.ForeColor = Color.FromArgb(91, 103, 115);
            lblSecilen.Location = new Point(14, 46);
            lblSecilen.Name = "lblSecilen";
            lblSecilen.TabIndex = 1;
            lblSecilen.Text = "Seçilen borç toplamı";
            // 
            // lblToplam
            // 
            lblToplam.Font = new Font("Segoe UI Semibold", 15.75F);
            lblToplam.ForeColor = Color.FromArgb(15, 118, 110);
            lblToplam.Location = new Point(13, 64);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(280, 30);
            lblToplam.TabIndex = 2;
            lblToplam.Text = "0,00 ₺";
            // 
            // lblTutar
            // 
            lblTutar.AutoSize = true;
            lblTutar.Location = new Point(14, 102);
            lblTutar.Name = "lblTutar";
            lblTutar.TabIndex = 3;
            lblTutar.Text = "Ödenen tutar (₺)";
            // 
            // nudTutar
            // 
            nudTutar.DecimalPlaces = 2;
            nudTutar.Location = new Point(16, 123);
            nudTutar.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudTutar.Name = "nudTutar";
            nudTutar.Size = new Size(134, 25);
            nudTutar.TabIndex = 4;
            nudTutar.TextAlign = HorizontalAlignment.Right;
            nudTutar.ThousandsSeparator = true;
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(158, 102);
            lblTarih.Name = "lblTarih";
            lblTarih.TabIndex = 5;
            lblTarih.Text = "Ödeme tarihi";
            // 
            // dtpTarih
            // 
            dtpTarih.CustomFormat = "dd.MM.yyyy";
            dtpTarih.Format = DateTimePickerFormat.Custom;
            dtpTarih.Location = new Point(160, 123);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(134, 25);
            dtpTarih.TabIndex = 6;
            dtpTarih.ValueChanged += dtpTarih_ValueChanged;
            // 
            // lblYontem
            // 
            lblYontem.AutoSize = true;
            lblYontem.Location = new Point(14, 156);
            lblYontem.Name = "lblYontem";
            lblYontem.TabIndex = 7;
            lblYontem.Text = "Ödeme yöntemi";
            // 
            // cmbYontem
            // 
            cmbYontem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYontem.FormattingEnabled = true;
            cmbYontem.Location = new Point(16, 177);
            cmbYontem.Name = "cmbYontem";
            cmbYontem.Size = new Size(278, 25);
            cmbYontem.TabIndex = 8;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(14, 210);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 9;
            lblAciklama.Text = "Açıklama (isteğe bağlı)";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(16, 231);
            txtAciklama.MaxLength = 200;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(278, 25);
            txtAciklama.TabIndex = 10;
            // 
            // btnTahsilEt
            // 
            btnTahsilEt.BackColor = Color.FromArgb(15, 118, 110);
            btnTahsilEt.FlatAppearance.BorderSize = 0;
            btnTahsilEt.FlatStyle = FlatStyle.Flat;
            btnTahsilEt.ForeColor = Color.White;
            btnTahsilEt.Location = new Point(16, 268);
            btnTahsilEt.Name = "btnTahsilEt";
            btnTahsilEt.Size = new Size(278, 36);
            btnTahsilEt.TabIndex = 11;
            btnTahsilEt.Text = "Tahsil Et ve Makbuz Kes";
            btnTahsilEt.UseVisualStyleBackColor = false;
            btnTahsilEt.Click += btnTahsilEt_Click;
            // 
            // pnlMakbuzlar
            // 
            pnlMakbuzlar.Controls.Add(lblMakbuzlar);
            pnlMakbuzlar.Controls.Add(btnMakbuzPdf);
            pnlMakbuzlar.Controls.Add(dgvMakbuzlar);
            pnlMakbuzlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMakbuzlar.BackColor = Color.White;
            pnlMakbuzlar.Location = new Point(20, 348);
            pnlMakbuzlar.Name = "pnlMakbuzlar";
            pnlMakbuzlar.Size = new Size(1014, 257);
            pnlMakbuzlar.TabIndex = 2;
            // 
            // lblMakbuzlar
            // 
            lblMakbuzlar.AutoSize = true;
            lblMakbuzlar.Font = new Font("Segoe UI Semibold", 11.25F);
            lblMakbuzlar.ForeColor = Color.FromArgb(31, 41, 55);
            lblMakbuzlar.Location = new Point(14, 14);
            lblMakbuzlar.Name = "lblMakbuzlar";
            lblMakbuzlar.TabIndex = 0;
            lblMakbuzlar.Text = "Son makbuzlar";
            // 
            // btnMakbuzPdf
            // 
            btnMakbuzPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMakbuzPdf.BackColor = Color.White;
            btnMakbuzPdf.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnMakbuzPdf.FlatStyle = FlatStyle.Flat;
            btnMakbuzPdf.ForeColor = Color.FromArgb(31, 41, 55);
            btnMakbuzPdf.Location = new Point(840, 10);
            btnMakbuzPdf.Name = "btnMakbuzPdf";
            btnMakbuzPdf.Size = new Size(160, 34);
            btnMakbuzPdf.TabIndex = 1;
            btnMakbuzPdf.Text = "Makbuzu PDF Kaydet";
            btnMakbuzPdf.UseVisualStyleBackColor = false;
            btnMakbuzPdf.Click += btnMakbuzPdf_Click;
            // 
            // dgvMakbuzlar
            // 
            dgvMakbuzlar.AllowUserToAddRows = false;
            dgvMakbuzlar.AllowUserToDeleteRows = false;
            dgvMakbuzlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMakbuzlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMakbuzlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMakbuzlar.Location = new Point(14, 54);
            dgvMakbuzlar.MultiSelect = false;
            dgvMakbuzlar.Name = "dgvMakbuzlar";
            dgvMakbuzlar.ReadOnly = true;
            dgvMakbuzlar.RowHeadersVisible = false;
            dgvMakbuzlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMakbuzlar.Size = new Size(986, 189);
            dgvMakbuzlar.TabIndex = 2;
            dgvMakbuzlar.Columns.AddRange(new DataGridViewColumn[] { colMakbuzNo, colMakbuzTarih, colMakbuzDaire, colMakbuzSakin, colMakbuzDonem, colMakbuzYontem, colMakbuzTutar });
            // 
            // colMakbuzNo
            // 
            colMakbuzNo.DataPropertyName = "MakbuzNo";
            colMakbuzNo.FillWeight = 75F;
            colMakbuzNo.HeaderText = "Makbuz no";
            colMakbuzNo.Name = "colMakbuzNo";
            colMakbuzNo.ReadOnly = true;
            // 
            // colMakbuzTarih
            // 
            colMakbuzTarih.DataPropertyName = "Tarih";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.Format = "dd.MM.yyyy";
            colMakbuzTarih.DefaultCellStyle = dataGridViewCellStyle5;
            colMakbuzTarih.FillWeight = 70F;
            colMakbuzTarih.HeaderText = "Tarih";
            colMakbuzTarih.Name = "colMakbuzTarih";
            colMakbuzTarih.ReadOnly = true;
            // 
            // colMakbuzDaire
            // 
            colMakbuzDaire.DataPropertyName = "DaireEtiketi";
            colMakbuzDaire.FillWeight = 75F;
            colMakbuzDaire.HeaderText = "Daire";
            colMakbuzDaire.Name = "colMakbuzDaire";
            colMakbuzDaire.ReadOnly = true;
            // 
            // colMakbuzSakin
            // 
            colMakbuzSakin.DataPropertyName = "SakinAdi";
            colMakbuzSakin.FillWeight = 110F;
            colMakbuzSakin.HeaderText = "Ödeyen";
            colMakbuzSakin.Name = "colMakbuzSakin";
            colMakbuzSakin.ReadOnly = true;
            // 
            // colMakbuzDonem
            // 
            colMakbuzDonem.DataPropertyName = "DonemOzeti";
            colMakbuzDonem.FillWeight = 180F;
            colMakbuzDonem.HeaderText = "Dönemler";
            colMakbuzDonem.Name = "colMakbuzDonem";
            colMakbuzDonem.ReadOnly = true;
            // 
            // colMakbuzYontem
            // 
            colMakbuzYontem.DataPropertyName = "YontemAdi";
            colMakbuzYontem.FillWeight = 85F;
            colMakbuzYontem.HeaderText = "Yöntem";
            colMakbuzYontem.Name = "colMakbuzYontem";
            colMakbuzYontem.ReadOnly = true;
            // 
            // colMakbuzTutar
            // 
            colMakbuzTutar.DataPropertyName = "Tutar";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "#,##0.00 ₺";
            colMakbuzTutar.DefaultCellStyle = dataGridViewCellStyle6;
            colMakbuzTutar.FillWeight = 80F;
            colMakbuzTutar.HeaderText = "Tutar";
            colMakbuzTutar.Name = "colMakbuzTutar";
            colMakbuzTutar.ReadOnly = true;
            // 
            // FrmTahsilat
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(pnlBorclar);
            Controls.Add(pnlOdeme);
            Controls.Add(pnlMakbuzlar);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmTahsilat";
            Text = "Tahsilat";
            pnlBorclar.ResumeLayout(false);
            pnlBorclar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorclar).EndInit();
            pnlOdeme.ResumeLayout(false);
            pnlOdeme.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTutar).EndInit();
            pnlMakbuzlar.ResumeLayout(false);
            pnlMakbuzlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMakbuzlar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBorclar;
        private Label lblBorclar;
        private Label lblDaire;
        private ComboBox cmbDaire;
        private DataGridView dgvBorclar;
        private Panel pnlOdeme;
        private Label lblOdeme;
        private Label lblSecilen;
        private Label lblToplam;
        private Label lblTutar;
        private NumericUpDown nudTutar;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Label lblYontem;
        private ComboBox cmbYontem;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Button btnTahsilEt;
        private Panel pnlMakbuzlar;
        private Label lblMakbuzlar;
        private Button btnMakbuzPdf;
        private DataGridView dgvMakbuzlar;
        private DataGridViewCheckBoxColumn colSec;
        private DataGridViewTextBoxColumn colDonem;
        private DataGridViewTextBoxColumn colSorumlu;
        private DataGridViewTextBoxColumn colSonOdeme;
        private DataGridViewTextBoxColumn colKalan;
        private DataGridViewTextBoxColumn colGecikme;
        private DataGridViewTextBoxColumn colToplam;
        private DataGridViewTextBoxColumn colMakbuzNo;
        private DataGridViewTextBoxColumn colMakbuzTarih;
        private DataGridViewTextBoxColumn colMakbuzDaire;
        private DataGridViewTextBoxColumn colMakbuzSakin;
        private DataGridViewTextBoxColumn colMakbuzDonem;
        private DataGridViewTextBoxColumn colMakbuzYontem;
        private DataGridViewTextBoxColumn colMakbuzTutar;
    }
}
