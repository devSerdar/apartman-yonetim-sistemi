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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            tlpKartlar = new TableLayoutPanel();
            krtBorc = new Kontroller.BilgiKarti();
            krtGecikme = new Kontroller.BilgiKarti();
            krtSonOdeme = new Kontroller.BilgiKarti();
            pnlAidatlar = new Panel();
            lblAidatlar = new Label();
            chkSadeceBorc = new CheckBox();
            dgvAidatlar = new DataGridView();
            colDonem = new DataGridViewTextBoxColumn();
            colSonOdeme = new DataGridViewTextBoxColumn();
            colTutar = new DataGridViewTextBoxColumn();
            colOdenen = new DataGridViewTextBoxColumn();
            colKalan = new DataGridViewTextBoxColumn();
            colGecikme = new DataGridViewTextBoxColumn();
            colToplam = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            pnlOdemeler = new Panel();
            lblOdemeler = new Label();
            btnMakbuzPdf = new Button();
            dgvOdemeler = new DataGridView();
            colMakbuzNo = new DataGridViewTextBoxColumn();
            colTarih = new DataGridViewTextBoxColumn();
            colDonemler = new DataGridViewTextBoxColumn();
            colYontem = new DataGridViewTextBoxColumn();
            colOdemeTutar = new DataGridViewTextBoxColumn();
            tlpKartlar.SuspendLayout();
            pnlAidatlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAidatlar).BeginInit();
            pnlOdemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).BeginInit();
            SuspendLayout();
            // 
            // tlpKartlar
            // 
            tlpKartlar.Controls.Add(krtBorc, 0, 0);
            tlpKartlar.Controls.Add(krtGecikme, 1, 0);
            tlpKartlar.Controls.Add(krtSonOdeme, 2, 0);
            tlpKartlar.ColumnCount = 3;
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpKartlar.RowCount = 1;
            tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKartlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpKartlar.Location = new Point(20, 18);
            tlpKartlar.Name = "tlpKartlar";
            tlpKartlar.Size = new Size(1014, 100);
            tlpKartlar.TabIndex = 0;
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
            // 
            // pnlAidatlar
            // 
            pnlAidatlar.Controls.Add(lblAidatlar);
            pnlAidatlar.Controls.Add(chkSadeceBorc);
            pnlAidatlar.Controls.Add(dgvAidatlar);
            pnlAidatlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlAidatlar.BackColor = Color.White;
            pnlAidatlar.Location = new Point(20, 122);
            pnlAidatlar.Name = "pnlAidatlar";
            pnlAidatlar.Size = new Size(1014, 254);
            pnlAidatlar.TabIndex = 1;
            // 
            // lblAidatlar
            // 
            lblAidatlar.AutoSize = true;
            lblAidatlar.Font = new Font("Segoe UI Semibold", 11.25F);
            lblAidatlar.ForeColor = Color.FromArgb(31, 41, 55);
            lblAidatlar.Location = new Point(14, 12);
            lblAidatlar.Name = "lblAidatlar";
            lblAidatlar.TabIndex = 0;
            lblAidatlar.Text = "Aidatlarım";
            // 
            // chkSadeceBorc
            // 
            chkSadeceBorc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkSadeceBorc.AutoSize = true;
            chkSadeceBorc.Location = new Point(800, 14);
            chkSadeceBorc.Name = "chkSadeceBorc";
            chkSadeceBorc.TabIndex = 1;
            chkSadeceBorc.Text = "Yalnızca ödenmemişleri göster";
            chkSadeceBorc.UseVisualStyleBackColor = true;
            chkSadeceBorc.CheckedChanged += chkSadeceBorc_CheckedChanged;
            // 
            // dgvAidatlar
            // 
            dgvAidatlar.AllowUserToAddRows = false;
            dgvAidatlar.AllowUserToDeleteRows = false;
            dgvAidatlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAidatlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAidatlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAidatlar.Location = new Point(14, 44);
            dgvAidatlar.MultiSelect = false;
            dgvAidatlar.Name = "dgvAidatlar";
            dgvAidatlar.ReadOnly = true;
            dgvAidatlar.RowHeadersVisible = false;
            dgvAidatlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAidatlar.Size = new Size(986, 196);
            dgvAidatlar.TabIndex = 2;
            dgvAidatlar.Columns.AddRange(new DataGridViewColumn[] { colDonem, colSonOdeme, colTutar, colOdenen, colKalan, colGecikme, colToplam, colDurum });
            dgvAidatlar.CellFormatting += dgvAidatlar_CellFormatting;
            // 
            // colDonem
            // 
            colDonem.DataPropertyName = "DonemAdi";
            colDonem.FillWeight = 100F;
            colDonem.HeaderText = "Dönem";
            colDonem.Name = "colDonem";
            colDonem.ReadOnly = true;
            // 
            // colSonOdeme
            // 
            colSonOdeme.DataPropertyName = "SonOdemeTarihi";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            colSonOdeme.DefaultCellStyle = dataGridViewCellStyle1;
            colSonOdeme.FillWeight = 80F;
            colSonOdeme.HeaderText = "Son ödeme";
            colSonOdeme.Name = "colSonOdeme";
            colSonOdeme.ReadOnly = true;
            // 
            // colTutar
            // 
            colTutar.DataPropertyName = "Tutar";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "#,##0.00 ₺";
            colTutar.DefaultCellStyle = dataGridViewCellStyle2;
            colTutar.FillWeight = 80F;
            colTutar.HeaderText = "Aidat";
            colTutar.Name = "colTutar";
            colTutar.ReadOnly = true;
            // 
            // colOdenen
            // 
            colOdenen.DataPropertyName = "Odenen";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "#,##0.00 ₺";
            colOdenen.DefaultCellStyle = dataGridViewCellStyle3;
            colOdenen.FillWeight = 80F;
            colOdenen.HeaderText = "Ödenen";
            colOdenen.Name = "colOdenen";
            colOdenen.ReadOnly = true;
            // 
            // colKalan
            // 
            colKalan.DataPropertyName = "Kalan";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "#,##0.00 ₺";
            colKalan.DefaultCellStyle = dataGridViewCellStyle4;
            colKalan.FillWeight = 80F;
            colKalan.HeaderText = "Kalan";
            colKalan.Name = "colKalan";
            colKalan.ReadOnly = true;
            // 
            // colGecikme
            // 
            colGecikme.DataPropertyName = "Gecikme";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "#,##0.00 ₺";
            colGecikme.DefaultCellStyle = dataGridViewCellStyle5;
            colGecikme.FillWeight = 80F;
            colGecikme.HeaderText = "Gecikme";
            colGecikme.Name = "colGecikme";
            colGecikme.ReadOnly = true;
            // 
            // colToplam
            // 
            colToplam.DataPropertyName = "Toplam";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "#,##0.00 ₺";
            colToplam.DefaultCellStyle = dataGridViewCellStyle6;
            colToplam.FillWeight = 80F;
            colToplam.HeaderText = "Toplam borç";
            colToplam.Name = "colToplam";
            colToplam.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.DataPropertyName = "DurumAdi";
            colDurum.FillWeight = 130F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // pnlOdemeler
            // 
            pnlOdemeler.Controls.Add(lblOdemeler);
            pnlOdemeler.Controls.Add(btnMakbuzPdf);
            pnlOdemeler.Controls.Add(dgvOdemeler);
            pnlOdemeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlOdemeler.BackColor = Color.White;
            pnlOdemeler.Location = new Point(20, 390);
            pnlOdemeler.Name = "pnlOdemeler";
            pnlOdemeler.Size = new Size(1014, 215);
            pnlOdemeler.TabIndex = 2;
            // 
            // lblOdemeler
            // 
            lblOdemeler.AutoSize = true;
            lblOdemeler.Font = new Font("Segoe UI Semibold", 11.25F);
            lblOdemeler.ForeColor = Color.FromArgb(31, 41, 55);
            lblOdemeler.Location = new Point(14, 14);
            lblOdemeler.Name = "lblOdemeler";
            lblOdemeler.TabIndex = 0;
            lblOdemeler.Text = "Ödeme geçmişim";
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
            // dgvOdemeler
            // 
            dgvOdemeler.AllowUserToAddRows = false;
            dgvOdemeler.AllowUserToDeleteRows = false;
            dgvOdemeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOdemeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOdemeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvOdemeler.Location = new Point(14, 52);
            dgvOdemeler.MultiSelect = false;
            dgvOdemeler.Name = "dgvOdemeler";
            dgvOdemeler.ReadOnly = true;
            dgvOdemeler.RowHeadersVisible = false;
            dgvOdemeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOdemeler.Size = new Size(986, 149);
            dgvOdemeler.TabIndex = 2;
            dgvOdemeler.Columns.AddRange(new DataGridViewColumn[] { colMakbuzNo, colTarih, colDonemler, colYontem, colOdemeTutar });
            // 
            // colMakbuzNo
            // 
            colMakbuzNo.DataPropertyName = "MakbuzNo";
            colMakbuzNo.FillWeight = 75F;
            colMakbuzNo.HeaderText = "Makbuz no";
            colMakbuzNo.Name = "colMakbuzNo";
            colMakbuzNo.ReadOnly = true;
            // 
            // colTarih
            // 
            colTarih.DataPropertyName = "Tarih";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.Format = "dd.MM.yyyy";
            colTarih.DefaultCellStyle = dataGridViewCellStyle7;
            colTarih.FillWeight = 70F;
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colDonemler
            // 
            colDonemler.DataPropertyName = "DonemOzeti";
            colDonemler.FillWeight = 180F;
            colDonemler.HeaderText = "Dönemler";
            colDonemler.Name = "colDonemler";
            colDonemler.ReadOnly = true;
            // 
            // colYontem
            // 
            colYontem.DataPropertyName = "YontemAdi";
            colYontem.FillWeight = 85F;
            colYontem.HeaderText = "Yöntem";
            colYontem.Name = "colYontem";
            colYontem.ReadOnly = true;
            // 
            // colOdemeTutar
            // 
            colOdemeTutar.DataPropertyName = "Tutar";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "#,##0.00 ₺";
            colOdemeTutar.DefaultCellStyle = dataGridViewCellStyle8;
            colOdemeTutar.FillWeight = 80F;
            colOdemeTutar.HeaderText = "Tutar";
            colOdemeTutar.Name = "colOdemeTutar";
            colOdemeTutar.ReadOnly = true;
            // 
            // FrmBorclarim
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(tlpKartlar);
            Controls.Add(pnlAidatlar);
            Controls.Add(pnlOdemeler);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmBorclarim";
            Text = "Borçlarım ve Ödemelerim";
            tlpKartlar.ResumeLayout(false);
            pnlAidatlar.ResumeLayout(false);
            pnlAidatlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAidatlar).EndInit();
            pnlOdemeler.ResumeLayout(false);
            pnlOdemeler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKartlar;
        private Kontroller.BilgiKarti krtBorc;
        private Kontroller.BilgiKarti krtGecikme;
        private Kontroller.BilgiKarti krtSonOdeme;
        private Panel pnlAidatlar;
        private Label lblAidatlar;
        private CheckBox chkSadeceBorc;
        private DataGridView dgvAidatlar;
        private Panel pnlOdemeler;
        private Label lblOdemeler;
        private Button btnMakbuzPdf;
        private DataGridView dgvOdemeler;
        private DataGridViewTextBoxColumn colDonem;
        private DataGridViewTextBoxColumn colSonOdeme;
        private DataGridViewTextBoxColumn colTutar;
        private DataGridViewTextBoxColumn colOdenen;
        private DataGridViewTextBoxColumn colKalan;
        private DataGridViewTextBoxColumn colGecikme;
        private DataGridViewTextBoxColumn colToplam;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colMakbuzNo;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colDonemler;
        private DataGridViewTextBoxColumn colYontem;
        private DataGridViewTextBoxColumn colOdemeTutar;
    }
}
