namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmTalepler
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
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            btnYeni = new Button();
            btnYanitla = new Button();
            dgvTalepler = new DataGridView();
            colTarih = new DataGridViewTextBoxColumn();
            colDaire = new DataGridViewTextBoxColumn();
            colSakin = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colKonu = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            tlpDetay = new TableLayoutPanel();
            pnlAciklama = new Panel();
            lblAciklama = new Label();
            rtbAciklama = new RichTextBox();
            pnlYanit = new Panel();
            lblYanit = new Label();
            rtbYanit = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).BeginInit();
            tlpDetay.SuspendLayout();
            pnlAciklama.SuspendLayout();
            pnlYanit.SuspendLayout();
            SuspendLayout();
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(18, 16);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 0;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(20, 38);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(160, 25);
            cmbDurum.TabIndex = 1;
            cmbDurum.SelectedIndexChanged += Filtre_Degisti;
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeni.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.FlatAppearance.BorderSize = 0;
            btnYeni.FlatStyle = FlatStyle.Flat;
            btnYeni.ForeColor = Color.White;
            btnYeni.Location = new Point(904, 34);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(130, 34);
            btnYeni.TabIndex = 2;
            btnYeni.Text = "Yeni Talep";
            btnYeni.UseVisualStyleBackColor = false;
            btnYeni.Click += btnYeni_Click;
            // 
            // btnYanitla
            // 
            btnYanitla.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYanitla.BackColor = Color.FromArgb(15, 118, 110);
            btnYanitla.FlatAppearance.BorderSize = 0;
            btnYanitla.FlatStyle = FlatStyle.Flat;
            btnYanitla.ForeColor = Color.White;
            btnYanitla.Location = new Point(904, 34);
            btnYanitla.Name = "btnYanitla";
            btnYanitla.Size = new Size(130, 34);
            btnYanitla.TabIndex = 3;
            btnYanitla.Text = "Durum ve Yanıt";
            btnYanitla.UseVisualStyleBackColor = false;
            btnYanitla.Click += btnYanitla_Click;
            // 
            // dgvTalepler
            // 
            dgvTalepler.AllowUserToAddRows = false;
            dgvTalepler.AllowUserToDeleteRows = false;
            dgvTalepler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTalepler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTalepler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTalepler.Location = new Point(20, 82);
            dgvTalepler.MultiSelect = false;
            dgvTalepler.Name = "dgvTalepler";
            dgvTalepler.ReadOnly = true;
            dgvTalepler.RowHeadersVisible = false;
            dgvTalepler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTalepler.Size = new Size(1014, 316);
            dgvTalepler.TabIndex = 4;
            dgvTalepler.Columns.AddRange(new DataGridViewColumn[] { colTarih, colDaire, colSakin, colTur, colKonu, colDurum });
            dgvTalepler.SelectionChanged += dgvTalepler_SelectionChanged;
            dgvTalepler.CellFormatting += dgvTalepler_CellFormatting;
            // 
            // colTarih
            // 
            colTarih.DataPropertyName = "Tarih";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Format = "dd.MM.yyyy HH:mm";
            colTarih.DefaultCellStyle = dataGridViewCellStyle1;
            colTarih.FillWeight = 80F;
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colDaire
            // 
            colDaire.DataPropertyName = "DaireEtiketi";
            colDaire.FillWeight = 70F;
            colDaire.HeaderText = "Daire";
            colDaire.Name = "colDaire";
            colDaire.ReadOnly = true;
            // 
            // colSakin
            // 
            colSakin.DataPropertyName = "SakinAdi";
            colSakin.FillWeight = 100F;
            colSakin.HeaderText = "Sakin";
            colSakin.Name = "colSakin";
            colSakin.ReadOnly = true;
            // 
            // colTur
            // 
            colTur.DataPropertyName = "TurAdi";
            colTur.FillWeight = 55F;
            colTur.HeaderText = "Tür";
            colTur.Name = "colTur";
            colTur.ReadOnly = true;
            // 
            // colKonu
            // 
            colKonu.DataPropertyName = "Baslik";
            colKonu.FillWeight = 190F;
            colKonu.HeaderText = "Konu";
            colKonu.Name = "colKonu";
            colKonu.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.DataPropertyName = "DurumAdi";
            colDurum.FillWeight = 62F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // tlpDetay
            // 
            tlpDetay.Controls.Add(pnlAciklama, 0, 0);
            tlpDetay.Controls.Add(pnlYanit, 1, 0);
            tlpDetay.ColumnCount = 2;
            tlpDetay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetay.RowCount = 1;
            tlpDetay.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDetay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlpDetay.Location = new Point(20, 410);
            tlpDetay.Name = "tlpDetay";
            tlpDetay.Size = new Size(1014, 195);
            tlpDetay.TabIndex = 5;
            // 
            // pnlAciklama
            // 
            pnlAciklama.Controls.Add(lblAciklama);
            pnlAciklama.Controls.Add(rtbAciklama);
            pnlAciklama.BackColor = Color.White;
            pnlAciklama.Dock = DockStyle.Fill;
            pnlAciklama.Location = new Point(0, 0);
            pnlAciklama.Margin = new Padding(0, 0, 7, 0);
            pnlAciklama.Name = "pnlAciklama";
            pnlAciklama.Size = new Size(500, 195);
            pnlAciklama.TabIndex = 0;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Font = new Font("Segoe UI Semibold", 11.25F);
            lblAciklama.ForeColor = Color.FromArgb(31, 41, 55);
            lblAciklama.Location = new Point(14, 12);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 0;
            lblAciklama.Text = "Talep açıklaması";
            // 
            // rtbAciklama
            // 
            rtbAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbAciklama.BackColor = Color.White;
            rtbAciklama.BorderStyle = BorderStyle.None;
            rtbAciklama.DetectUrls = false;
            rtbAciklama.Location = new Point(18, 42);
            rtbAciklama.Name = "rtbAciklama";
            rtbAciklama.ReadOnly = true;
            rtbAciklama.Size = new Size(466, 138);
            rtbAciklama.TabIndex = 1;
            // 
            // pnlYanit
            // 
            pnlYanit.Controls.Add(lblYanit);
            pnlYanit.Controls.Add(rtbYanit);
            pnlYanit.BackColor = Color.White;
            pnlYanit.Dock = DockStyle.Fill;
            pnlYanit.Location = new Point(0, 0);
            pnlYanit.Margin = new Padding(7, 0, 0, 0);
            pnlYanit.Name = "pnlYanit";
            pnlYanit.Size = new Size(500, 195);
            pnlYanit.TabIndex = 1;
            // 
            // lblYanit
            // 
            lblYanit.AutoSize = true;
            lblYanit.Font = new Font("Segoe UI Semibold", 11.25F);
            lblYanit.ForeColor = Color.FromArgb(31, 41, 55);
            lblYanit.Location = new Point(14, 12);
            lblYanit.Name = "lblYanit";
            lblYanit.TabIndex = 0;
            lblYanit.Text = "Yönetici yanıtı";
            // 
            // rtbYanit
            // 
            rtbYanit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbYanit.BackColor = Color.White;
            rtbYanit.BorderStyle = BorderStyle.None;
            rtbYanit.DetectUrls = false;
            rtbYanit.Location = new Point(18, 42);
            rtbYanit.Name = "rtbYanit";
            rtbYanit.ReadOnly = true;
            rtbYanit.Size = new Size(466, 138);
            rtbYanit.TabIndex = 1;
            // 
            // FrmTalepler
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(btnYeni);
            Controls.Add(btnYanitla);
            Controls.Add(dgvTalepler);
            Controls.Add(tlpDetay);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmTalepler";
            Text = "Talepler";
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).EndInit();
            tlpDetay.ResumeLayout(false);
            pnlAciklama.ResumeLayout(false);
            pnlAciklama.PerformLayout();
            pnlYanit.ResumeLayout(false);
            pnlYanit.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDurum;
        private ComboBox cmbDurum;
        private Button btnYeni;
        private Button btnYanitla;
        private DataGridView dgvTalepler;
        private TableLayoutPanel tlpDetay;
        private Panel pnlAciklama;
        private Label lblAciklama;
        private RichTextBox rtbAciklama;
        private Panel pnlYanit;
        private Label lblYanit;
        private RichTextBox rtbYanit;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colDaire;
        private DataGridViewTextBoxColumn colSakin;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colKonu;
        private DataGridViewTextBoxColumn colDurum;
    }
}
