namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmAidatlar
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
            lblDonem = new Label();
            cmbDonem = new ComboBox();
            lblBlok = new Label();
            cmbBlok = new ComboBox();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            btnTahakkuk = new Button();
            btnAyarlar = new Button();
            btnSil = new Button();
            dgvAidatlar = new DataGridView();
            colDaire = new DataGridViewTextBoxColumn();
            colSakin = new DataGridViewTextBoxColumn();
            colDonem = new DataGridViewTextBoxColumn();
            colSonOdeme = new DataGridViewTextBoxColumn();
            colTutar = new DataGridViewTextBoxColumn();
            colOdenen = new DataGridViewTextBoxColumn();
            colKalan = new DataGridViewTextBoxColumn();
            colGecikme = new DataGridViewTextBoxColumn();
            colToplam = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            lblOzet = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAidatlar).BeginInit();
            SuspendLayout();
            // 
            // lblDonem
            // 
            lblDonem.AutoSize = true;
            lblDonem.Location = new Point(18, 16);
            lblDonem.Name = "lblDonem";
            lblDonem.TabIndex = 0;
            lblDonem.Text = "Dönem";
            // 
            // cmbDonem
            // 
            cmbDonem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDonem.FormattingEnabled = true;
            cmbDonem.Location = new Point(20, 38);
            cmbDonem.Name = "cmbDonem";
            cmbDonem.Size = new Size(150, 25);
            cmbDonem.TabIndex = 1;
            cmbDonem.SelectedIndexChanged += Filtre_Degisti;
            // 
            // lblBlok
            // 
            lblBlok.AutoSize = true;
            lblBlok.Location = new Point(180, 16);
            lblBlok.Name = "lblBlok";
            lblBlok.TabIndex = 2;
            lblBlok.Text = "Blok";
            // 
            // cmbBlok
            // 
            cmbBlok.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBlok.FormattingEnabled = true;
            cmbBlok.Location = new Point(182, 38);
            cmbBlok.Name = "cmbBlok";
            cmbBlok.Size = new Size(130, 25);
            cmbBlok.TabIndex = 3;
            cmbBlok.SelectedIndexChanged += Filtre_Degisti;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(322, 16);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Ödeme durumu";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(324, 38);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(140, 25);
            cmbDurum.TabIndex = 5;
            cmbDurum.SelectedIndexChanged += Filtre_Degisti;
            // 
            // btnTahakkuk
            // 
            btnTahakkuk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTahakkuk.BackColor = Color.FromArgb(15, 118, 110);
            btnTahakkuk.FlatAppearance.BorderSize = 0;
            btnTahakkuk.FlatStyle = FlatStyle.Flat;
            btnTahakkuk.ForeColor = Color.White;
            btnTahakkuk.Location = new Point(668, 34);
            btnTahakkuk.Name = "btnTahakkuk";
            btnTahakkuk.Size = new Size(130, 34);
            btnTahakkuk.TabIndex = 6;
            btnTahakkuk.Text = "Toplu Tahakkuk";
            btnTahakkuk.UseVisualStyleBackColor = false;
            btnTahakkuk.Click += btnTahakkuk_Click;
            // 
            // btnAyarlar
            // 
            btnAyarlar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAyarlar.BackColor = Color.White;
            btnAyarlar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnAyarlar.FlatStyle = FlatStyle.Flat;
            btnAyarlar.ForeColor = Color.FromArgb(31, 41, 55);
            btnAyarlar.Location = new Point(806, 34);
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Size = new Size(120, 34);
            btnAyarlar.TabIndex = 7;
            btnAyarlar.Text = "Aidat Ayarları";
            btnAyarlar.UseVisualStyleBackColor = false;
            btnAyarlar.Click += btnAyarlar_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSil.BackColor = Color.White;
            btnSil.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.FromArgb(180, 35, 24);
            btnSil.Location = new Point(934, 34);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 34);
            btnSil.TabIndex = 8;
            btnSil.Text = "Borcu Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // dgvAidatlar
            // 
            dgvAidatlar.AllowUserToAddRows = false;
            dgvAidatlar.AllowUserToDeleteRows = false;
            dgvAidatlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAidatlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAidatlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAidatlar.Location = new Point(20, 82);
            dgvAidatlar.MultiSelect = false;
            dgvAidatlar.Name = "dgvAidatlar";
            dgvAidatlar.ReadOnly = true;
            dgvAidatlar.RowHeadersVisible = false;
            dgvAidatlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAidatlar.Size = new Size(1014, 496);
            dgvAidatlar.TabIndex = 9;
            dgvAidatlar.Columns.AddRange(new DataGridViewColumn[] { colDaire, colSakin, colDonem, colSonOdeme, colTutar, colOdenen, colKalan, colGecikme, colToplam, colDurum });
            dgvAidatlar.CellFormatting += dgvAidatlar_CellFormatting;
            // 
            // colDaire
            // 
            colDaire.DataPropertyName = "DaireEtiketi";
            colDaire.FillWeight = 72F;
            colDaire.HeaderText = "Daire";
            colDaire.Name = "colDaire";
            colDaire.ReadOnly = true;
            // 
            // colSakin
            // 
            colSakin.DataPropertyName = "SakinAdi";
            colSakin.FillWeight = 105F;
            colSakin.HeaderText = "Sorumlu sakin";
            colSakin.Name = "colSakin";
            colSakin.ReadOnly = true;
            // 
            // colDonem
            // 
            colDonem.DataPropertyName = "DonemAdi";
            colDonem.FillWeight = 85F;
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
            colSonOdeme.FillWeight = 74F;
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
            colTutar.FillWeight = 74F;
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
            colOdenen.FillWeight = 74F;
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
            colKalan.FillWeight = 74F;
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
            colGecikme.FillWeight = 70F;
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
            colDurum.FillWeight = 138F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // lblOzet
            // 
            lblOzet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblOzet.AutoSize = true;
            lblOzet.ForeColor = Color.FromArgb(91, 103, 115);
            lblOzet.Location = new Point(18, 590);
            lblOzet.Name = "lblOzet";
            lblOzet.TabIndex = 10;
            lblOzet.Text = "0 kayıt";
            // 
            // FrmAidatlar
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(lblDonem);
            Controls.Add(cmbDonem);
            Controls.Add(lblBlok);
            Controls.Add(cmbBlok);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(btnTahakkuk);
            Controls.Add(btnAyarlar);
            Controls.Add(btnSil);
            Controls.Add(dgvAidatlar);
            Controls.Add(lblOzet);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmAidatlar";
            Text = "Aidatlar";
            ((System.ComponentModel.ISupportInitialize)dgvAidatlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDonem;
        private ComboBox cmbDonem;
        private Label lblBlok;
        private ComboBox cmbBlok;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Button btnTahakkuk;
        private Button btnAyarlar;
        private Button btnSil;
        private DataGridView dgvAidatlar;
        private Label lblOzet;
        private DataGridViewTextBoxColumn colDaire;
        private DataGridViewTextBoxColumn colSakin;
        private DataGridViewTextBoxColumn colDonem;
        private DataGridViewTextBoxColumn colSonOdeme;
        private DataGridViewTextBoxColumn colTutar;
        private DataGridViewTextBoxColumn colOdenen;
        private DataGridViewTextBoxColumn colKalan;
        private DataGridViewTextBoxColumn colGecikme;
        private DataGridViewTextBoxColumn colToplam;
        private DataGridViewTextBoxColumn colDurum;
    }
}
