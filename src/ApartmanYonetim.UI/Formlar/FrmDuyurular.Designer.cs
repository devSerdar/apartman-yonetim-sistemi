namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmDuyurular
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
            pnlListe = new Panel();
            lblListe = new Label();
            dgvDuyurular = new DataGridView();
            colTarih = new DataGridViewTextBoxColumn();
            colBaslik = new DataGridViewTextBoxColumn();
            colOnem = new DataGridViewTextBoxColumn();
            btnYeni = new Button();
            btnDuzenle = new Button();
            btnSil = new Button();
            pnlOku = new Panel();
            lblSeciliBaslik = new Label();
            lblSeciliTarih = new Label();
            rtbIcerik = new RichTextBox();
            pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDuyurular).BeginInit();
            pnlOku.SuspendLayout();
            SuspendLayout();
            // 
            // pnlListe
            // 
            pnlListe.Controls.Add(lblListe);
            pnlListe.Controls.Add(dgvDuyurular);
            pnlListe.Controls.Add(btnYeni);
            pnlListe.Controls.Add(btnDuzenle);
            pnlListe.Controls.Add(btnSil);
            pnlListe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlListe.BackColor = Color.White;
            pnlListe.Location = new Point(20, 18);
            pnlListe.Name = "pnlListe";
            pnlListe.Size = new Size(520, 587);
            pnlListe.TabIndex = 0;
            // 
            // lblListe
            // 
            lblListe.AutoSize = true;
            lblListe.Font = new Font("Segoe UI Semibold", 11.25F);
            lblListe.ForeColor = Color.FromArgb(31, 41, 55);
            lblListe.Location = new Point(14, 14);
            lblListe.Name = "lblListe";
            lblListe.TabIndex = 0;
            lblListe.Text = "Duyuru listesi";
            // 
            // dgvDuyurular
            // 
            dgvDuyurular.AllowUserToAddRows = false;
            dgvDuyurular.AllowUserToDeleteRows = false;
            dgvDuyurular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDuyurular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDuyurular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDuyurular.Location = new Point(14, 48);
            dgvDuyurular.MultiSelect = false;
            dgvDuyurular.Name = "dgvDuyurular";
            dgvDuyurular.ReadOnly = true;
            dgvDuyurular.RowHeadersVisible = false;
            dgvDuyurular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDuyurular.Size = new Size(492, 480);
            dgvDuyurular.TabIndex = 1;
            dgvDuyurular.Columns.AddRange(new DataGridViewColumn[] { colTarih, colBaslik, colOnem });
            dgvDuyurular.SelectionChanged += dgvDuyurular_SelectionChanged;
            // 
            // colTarih
            // 
            colTarih.DataPropertyName = "Tarih";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            colTarih.DefaultCellStyle = dataGridViewCellStyle1;
            colTarih.FillWeight = 62F;
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colBaslik
            // 
            colBaslik.DataPropertyName = "Baslik";
            colBaslik.FillWeight = 160F;
            colBaslik.HeaderText = "Başlık";
            colBaslik.Name = "colBaslik";
            colBaslik.ReadOnly = true;
            // 
            // colOnem
            // 
            colOnem.DataPropertyName = "OnemAdi";
            colOnem.FillWeight = 52F;
            colOnem.HeaderText = "Önem";
            colOnem.Name = "colOnem";
            colOnem.ReadOnly = true;
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYeni.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.FlatAppearance.BorderSize = 0;
            btnYeni.FlatStyle = FlatStyle.Flat;
            btnYeni.ForeColor = Color.White;
            btnYeni.Location = new Point(14, 540);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(120, 34);
            btnYeni.TabIndex = 2;
            btnYeni.Text = "Yeni Duyuru";
            btnYeni.UseVisualStyleBackColor = false;
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDuzenle.BackColor = Color.White;
            btnDuzenle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.ForeColor = Color.FromArgb(31, 41, 55);
            btnDuzenle.Location = new Point(142, 540);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(100, 34);
            btnDuzenle.TabIndex = 3;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.UseVisualStyleBackColor = false;
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSil.BackColor = Color.White;
            btnSil.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.FromArgb(180, 35, 24);
            btnSil.Location = new Point(250, 540);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 34);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // pnlOku
            // 
            pnlOku.Controls.Add(lblSeciliBaslik);
            pnlOku.Controls.Add(lblSeciliTarih);
            pnlOku.Controls.Add(rtbIcerik);
            pnlOku.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlOku.BackColor = Color.White;
            pnlOku.Location = new Point(554, 18);
            pnlOku.Name = "pnlOku";
            pnlOku.Size = new Size(480, 587);
            pnlOku.TabIndex = 1;
            // 
            // lblSeciliBaslik
            // 
            lblSeciliBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSeciliBaslik.Font = new Font("Segoe UI Semibold", 12.75F);
            lblSeciliBaslik.ForeColor = Color.FromArgb(31, 41, 55);
            lblSeciliBaslik.Location = new Point(14, 14);
            lblSeciliBaslik.Name = "lblSeciliBaslik";
            lblSeciliBaslik.Size = new Size(452, 52);
            lblSeciliBaslik.TabIndex = 0;
            lblSeciliBaslik.Text = "";
            // 
            // lblSeciliTarih
            // 
            lblSeciliTarih.AutoSize = true;
            lblSeciliTarih.ForeColor = Color.FromArgb(91, 103, 115);
            lblSeciliTarih.Location = new Point(15, 70);
            lblSeciliTarih.Name = "lblSeciliTarih";
            lblSeciliTarih.TabIndex = 1;
            lblSeciliTarih.Text = "";
            // 
            // rtbIcerik
            // 
            rtbIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbIcerik.BackColor = Color.White;
            rtbIcerik.BorderStyle = BorderStyle.None;
            rtbIcerik.DetectUrls = false;
            rtbIcerik.Location = new Point(18, 102);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.ReadOnly = true;
            rtbIcerik.Size = new Size(446, 466);
            rtbIcerik.TabIndex = 2;
            // 
            // FrmDuyurular
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(pnlListe);
            Controls.Add(pnlOku);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmDuyurular";
            Text = "Duyurular";
            pnlListe.ResumeLayout(false);
            pnlListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDuyurular).EndInit();
            pnlOku.ResumeLayout(false);
            pnlOku.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlListe;
        private Label lblListe;
        private DataGridView dgvDuyurular;
        private Button btnYeni;
        private Button btnDuzenle;
        private Button btnSil;
        private Panel pnlOku;
        private Label lblSeciliBaslik;
        private Label lblSeciliTarih;
        private RichTextBox rtbIcerik;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colBaslik;
        private DataGridViewTextBoxColumn colOnem;
    }
}
