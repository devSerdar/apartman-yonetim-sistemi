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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblAra = new Label();
            txtAra = new TextBox();
            lblTip = new Label();
            cmbTip = new ComboBox();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            btnYeni = new Button();
            btnDuzenle = new Button();
            btnTasindi = new Button();
            btnGeriAl = new Button();
            btnSil = new Button();
            dgvSakinler = new DataGridView();
            colDaire = new DataGridViewTextBoxColumn();
            colAdSoyad = new DataGridViewTextBoxColumn();
            colUnvan = new DataGridViewTextBoxColumn();
            colTelefon = new DataGridViewTextBoxColumn();
            colEposta = new DataGridViewTextBoxColumn();
            colGiris = new DataGridViewTextBoxColumn();
            colEkBilgi = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            lblOzet = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSakinler).BeginInit();
            SuspendLayout();
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(18, 16);
            lblAra.Name = "lblAra";
            lblAra.TabIndex = 0;
            lblAra.Text = "Ara (ad, telefon, daire)";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(20, 38);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(220, 25);
            txtAra.TabIndex = 1;
            txtAra.TextChanged += Filtre_Degisti;
            // 
            // lblTip
            // 
            lblTip.AutoSize = true;
            lblTip.Location = new Point(250, 16);
            lblTip.Name = "lblTip";
            lblTip.TabIndex = 2;
            lblTip.Text = "Tip";
            // 
            // cmbTip
            // 
            cmbTip.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTip.FormattingEnabled = true;
            cmbTip.Location = new Point(252, 38);
            cmbTip.Name = "cmbTip";
            cmbTip.Size = new Size(120, 25);
            cmbTip.TabIndex = 3;
            cmbTip.SelectedIndexChanged += Filtre_Degisti;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(382, 16);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(384, 38);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(120, 25);
            cmbDurum.TabIndex = 5;
            cmbDurum.SelectedIndexChanged += Filtre_Degisti;
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeni.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.FlatAppearance.BorderSize = 0;
            btnYeni.FlatStyle = FlatStyle.Flat;
            btnYeni.ForeColor = Color.White;
            btnYeni.Location = new Point(640, 34);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 34);
            btnYeni.TabIndex = 6;
            btnYeni.Text = "Yeni Sakin";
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
            btnDuzenle.Location = new Point(758, 34);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(90, 34);
            btnDuzenle.TabIndex = 7;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.UseVisualStyleBackColor = false;
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnTasindi
            // 
            btnTasindi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTasindi.BackColor = Color.White;
            btnTasindi.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnTasindi.FlatStyle = FlatStyle.Flat;
            btnTasindi.ForeColor = Color.FromArgb(31, 41, 55);
            btnTasindi.Location = new Point(856, 34);
            btnTasindi.Name = "btnTasindi";
            btnTasindi.Size = new Size(90, 34);
            btnTasindi.TabIndex = 8;
            btnTasindi.Text = "Taşındı";
            btnTasindi.UseVisualStyleBackColor = false;
            btnTasindi.Click += btnTasindi_Click;
            // 
            // btnGeriAl
            // 
            btnGeriAl.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGeriAl.BackColor = Color.White;
            btnGeriAl.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnGeriAl.FlatStyle = FlatStyle.Flat;
            btnGeriAl.ForeColor = Color.FromArgb(31, 41, 55);
            btnGeriAl.Location = new Point(904, 585);
            btnGeriAl.Name = "btnGeriAl";
            btnGeriAl.Size = new Size(130, 32);
            btnGeriAl.TabIndex = 12;
            btnGeriAl.Text = "Taşındı Geri Al";
            btnGeriAl.UseVisualStyleBackColor = false;
            btnGeriAl.Click += btnGeriAl_Click;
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
            btnSil.TabIndex = 9;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // dgvSakinler
            // 
            dgvSakinler.AllowUserToAddRows = false;
            dgvSakinler.AllowUserToDeleteRows = false;
            dgvSakinler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSakinler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSakinler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSakinler.Location = new Point(20, 82);
            dgvSakinler.MultiSelect = false;
            dgvSakinler.Name = "dgvSakinler";
            dgvSakinler.ReadOnly = true;
            dgvSakinler.RowHeadersVisible = false;
            dgvSakinler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSakinler.Size = new Size(1014, 496);
            dgvSakinler.TabIndex = 10;
            dgvSakinler.Columns.AddRange(new DataGridViewColumn[] { colDaire, colAdSoyad, colUnvan, colTelefon, colEposta, colGiris, colEkBilgi, colDurum });
            dgvSakinler.CellDoubleClick += dgvSakinler_CellDoubleClick;
            // 
            // colDaire
            // 
            colDaire.DataPropertyName = "DaireEtiketi";
            colDaire.FillWeight = 70F;
            colDaire.HeaderText = "Daire";
            colDaire.Name = "colDaire";
            colDaire.ReadOnly = true;
            // 
            // colAdSoyad
            // 
            colAdSoyad.DataPropertyName = "AdSoyad";
            colAdSoyad.FillWeight = 110F;
            colAdSoyad.HeaderText = "Ad soyad";
            colAdSoyad.Name = "colAdSoyad";
            colAdSoyad.ReadOnly = true;
            // 
            // colUnvan
            // 
            colUnvan.DataPropertyName = "Unvan";
            colUnvan.FillWeight = 62F;
            colUnvan.HeaderText = "Tip";
            colUnvan.Name = "colUnvan";
            colUnvan.ReadOnly = true;
            // 
            // colTelefon
            // 
            colTelefon.DataPropertyName = "Telefon";
            colTelefon.FillWeight = 88F;
            colTelefon.HeaderText = "Telefon";
            colTelefon.Name = "colTelefon";
            colTelefon.ReadOnly = true;
            // 
            // colEposta
            // 
            colEposta.DataPropertyName = "Eposta";
            colEposta.FillWeight = 145F;
            colEposta.HeaderText = "E-posta";
            colEposta.Name = "colEposta";
            colEposta.ReadOnly = true;
            // 
            // colGiris
            // 
            colGiris.DataPropertyName = "GirisTarihi";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            colGiris.DefaultCellStyle = dataGridViewCellStyle1;
            colGiris.FillWeight = 72F;
            colGiris.HeaderText = "Giriş tarihi";
            colGiris.Name = "colGiris";
            colGiris.ReadOnly = true;
            // 
            // colEkBilgi
            // 
            colEkBilgi.DataPropertyName = "EkBilgi";
            colEkBilgi.FillWeight = 115F;
            colEkBilgi.HeaderText = "Ek bilgi";
            colEkBilgi.Name = "colEkBilgi";
            colEkBilgi.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.DataPropertyName = "DurumAdi";
            colDurum.FillWeight = 55F;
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
            lblOzet.TabIndex = 11;
            lblOzet.Text = "0 kayıt";
            // 
            // FrmSakinler
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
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
            Controls.Add(dgvSakinler);
            Controls.Add(lblOzet);
            Controls.Add(btnGeriAl);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmSakinler";
            Text = "Sakinler";
            ((System.ComponentModel.ISupportInitialize)dgvSakinler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAra;
        private TextBox txtAra;
        private Label lblTip;
        private ComboBox cmbTip;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Button btnYeni;
        private Button btnDuzenle;
        private Button btnTasindi;
        private Button btnGeriAl;
        private Button btnSil;
        private DataGridView dgvSakinler;
        private Label lblOzet;
        private DataGridViewTextBoxColumn colDaire;
        private DataGridViewTextBoxColumn colAdSoyad;
        private DataGridViewTextBoxColumn colUnvan;
        private DataGridViewTextBoxColumn colTelefon;
        private DataGridViewTextBoxColumn colEposta;
        private DataGridViewTextBoxColumn colGiris;
        private DataGridViewTextBoxColumn colEkBilgi;
        private DataGridViewTextBoxColumn colDurum;
    }
}
