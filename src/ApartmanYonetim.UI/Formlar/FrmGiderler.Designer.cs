namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmGiderler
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
            lblDonem = new Label();
            cmbDonem = new ComboBox();
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            btnYeni = new Button();
            btnDuzenle = new Button();
            btnSil = new Button();
            dgvGiderler = new DataGridView();
            colTarih = new DataGridViewTextBoxColumn();
            colKategori = new DataGridViewTextBoxColumn();
            colAciklama = new DataGridViewTextBoxColumn();
            colTutar = new DataGridViewTextBoxColumn();
            lblOzet = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvGiderler).BeginInit();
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
            cmbDonem.Size = new Size(160, 25);
            cmbDonem.TabIndex = 1;
            cmbDonem.SelectedIndexChanged += Filtre_Degisti;
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(190, 16);
            lblKategori.Name = "lblKategori";
            lblKategori.TabIndex = 2;
            lblKategori.Text = "Kategori";
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(192, 38);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(160, 25);
            cmbKategori.TabIndex = 3;
            cmbKategori.SelectedIndexChanged += Filtre_Degisti;
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeni.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.FlatAppearance.BorderSize = 0;
            btnYeni.FlatStyle = FlatStyle.Flat;
            btnYeni.ForeColor = Color.White;
            btnYeni.Location = new Point(738, 34);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 34);
            btnYeni.TabIndex = 4;
            btnYeni.Text = "Yeni Gider";
            btnYeni.UseVisualStyleBackColor = false;
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDuzenle.BackColor = Color.White;
            btnDuzenle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.ForeColor = Color.FromArgb(31, 41, 55);
            btnDuzenle.Location = new Point(856, 34);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(90, 34);
            btnDuzenle.TabIndex = 5;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.UseVisualStyleBackColor = false;
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSil.BackColor = Color.White;
            btnSil.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.FromArgb(180, 35, 24);
            btnSil.Location = new Point(954, 34);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(80, 34);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // dgvGiderler
            // 
            dgvGiderler.AllowUserToAddRows = false;
            dgvGiderler.AllowUserToDeleteRows = false;
            dgvGiderler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGiderler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiderler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGiderler.Location = new Point(20, 82);
            dgvGiderler.MultiSelect = false;
            dgvGiderler.Name = "dgvGiderler";
            dgvGiderler.ReadOnly = true;
            dgvGiderler.RowHeadersVisible = false;
            dgvGiderler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiderler.Size = new Size(1014, 496);
            dgvGiderler.TabIndex = 7;
            dgvGiderler.Columns.AddRange(new DataGridViewColumn[] { colTarih, colKategori, colAciklama, colTutar });
            dgvGiderler.CellDoubleClick += dgvGiderler_CellDoubleClick;
            // 
            // colTarih
            // 
            colTarih.DataPropertyName = "Tarih";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            colTarih.DefaultCellStyle = dataGridViewCellStyle1;
            colTarih.FillWeight = 60F;
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colKategori
            // 
            colKategori.DataPropertyName = "KategoriAdi";
            colKategori.FillWeight = 80F;
            colKategori.HeaderText = "Kategori";
            colKategori.Name = "colKategori";
            colKategori.ReadOnly = true;
            // 
            // colAciklama
            // 
            colAciklama.DataPropertyName = "Aciklama";
            colAciklama.FillWeight = 240F;
            colAciklama.HeaderText = "Açıklama";
            colAciklama.Name = "colAciklama";
            colAciklama.ReadOnly = true;
            // 
            // colTutar
            // 
            colTutar.DataPropertyName = "Tutar";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "#,##0.00 ₺";
            colTutar.DefaultCellStyle = dataGridViewCellStyle2;
            colTutar.FillWeight = 80F;
            colTutar.HeaderText = "Tutar";
            colTutar.Name = "colTutar";
            colTutar.ReadOnly = true;
            // 
            // lblOzet
            // 
            lblOzet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblOzet.AutoSize = true;
            lblOzet.ForeColor = Color.FromArgb(91, 103, 115);
            lblOzet.Location = new Point(18, 590);
            lblOzet.Name = "lblOzet";
            lblOzet.TabIndex = 8;
            lblOzet.Text = "0 kayıt";
            // 
            // FrmGiderler
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(lblDonem);
            Controls.Add(cmbDonem);
            Controls.Add(lblKategori);
            Controls.Add(cmbKategori);
            Controls.Add(btnYeni);
            Controls.Add(btnDuzenle);
            Controls.Add(btnSil);
            Controls.Add(dgvGiderler);
            Controls.Add(lblOzet);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmGiderler";
            Text = "Giderler";
            ((System.ComponentModel.ISupportInitialize)dgvGiderler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDonem;
        private ComboBox cmbDonem;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Button btnYeni;
        private Button btnDuzenle;
        private Button btnSil;
        private DataGridView dgvGiderler;
        private Label lblOzet;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colKategori;
        private DataGridViewTextBoxColumn colAciklama;
        private DataGridViewTextBoxColumn colTutar;
    }
}
