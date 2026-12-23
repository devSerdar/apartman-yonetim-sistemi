namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmDaireler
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
            pnlBloklar = new Panel();
            lblBloklar = new Label();
            dgvBloklar = new DataGridView();
            colBlokAd = new DataGridViewTextBoxColumn();
            colBlokKat = new DataGridViewTextBoxColumn();
            btnBlokEkle = new Button();
            btnBlokDuzenle = new Button();
            btnBlokSil = new Button();
            pnlDaireler = new Panel();
            lblDaireler = new Label();
            chkTumBloklar = new CheckBox();
            dgvDaireler = new DataGridView();
            colBlok = new DataGridViewTextBoxColumn();
            colNo = new DataGridViewTextBoxColumn();
            colKat = new DataGridViewTextBoxColumn();
            colTip = new DataGridViewTextBoxColumn();
            colMetrekare = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            btnDaireEkle = new Button();
            btnDaireDuzenle = new Button();
            btnDaireSil = new Button();
            pnlBloklar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBloklar).BeginInit();
            pnlDaireler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDaireler).BeginInit();
            SuspendLayout();
            // 
            // pnlBloklar
            // 
            pnlBloklar.Controls.Add(lblBloklar);
            pnlBloklar.Controls.Add(dgvBloklar);
            pnlBloklar.Controls.Add(btnBlokEkle);
            pnlBloklar.Controls.Add(btnBlokDuzenle);
            pnlBloklar.Controls.Add(btnBlokSil);
            pnlBloklar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlBloklar.BackColor = Color.White;
            pnlBloklar.Location = new Point(20, 18);
            pnlBloklar.Name = "pnlBloklar";
            pnlBloklar.Size = new Size(330, 587);
            pnlBloklar.TabIndex = 0;
            // 
            // lblBloklar
            // 
            lblBloklar.AutoSize = true;
            lblBloklar.Font = new Font("Segoe UI Semibold", 11.25F);
            lblBloklar.ForeColor = Color.FromArgb(31, 41, 55);
            lblBloklar.Location = new Point(14, 14);
            lblBloklar.Name = "lblBloklar";
            lblBloklar.TabIndex = 0;
            lblBloklar.Text = "Bloklar";
            // 
            // dgvBloklar
            // 
            dgvBloklar.AllowUserToAddRows = false;
            dgvBloklar.AllowUserToDeleteRows = false;
            dgvBloklar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBloklar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBloklar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBloklar.Location = new Point(14, 48);
            dgvBloklar.MultiSelect = false;
            dgvBloklar.Name = "dgvBloklar";
            dgvBloklar.ReadOnly = true;
            dgvBloklar.RowHeadersVisible = false;
            dgvBloklar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBloklar.Size = new Size(302, 480);
            dgvBloklar.TabIndex = 1;
            dgvBloklar.Columns.AddRange(new DataGridViewColumn[] { colBlokAd, colBlokKat });
            dgvBloklar.SelectionChanged += dgvBloklar_SelectionChanged;
            // 
            // colBlokAd
            // 
            colBlokAd.DataPropertyName = "Ad";
            colBlokAd.FillWeight = 80F;
            colBlokAd.HeaderText = "Blok";
            colBlokAd.Name = "colBlokAd";
            colBlokAd.ReadOnly = true;
            // 
            // colBlokKat
            // 
            colBlokKat.DataPropertyName = "KatSayisi";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBlokKat.DefaultCellStyle = dataGridViewCellStyle1;
            colBlokKat.FillWeight = 60F;
            colBlokKat.HeaderText = "Kat sayısı";
            colBlokKat.Name = "colBlokKat";
            colBlokKat.ReadOnly = true;
            // 
            // btnBlokEkle
            // 
            btnBlokEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBlokEkle.BackColor = Color.FromArgb(15, 118, 110);
            btnBlokEkle.FlatAppearance.BorderSize = 0;
            btnBlokEkle.FlatStyle = FlatStyle.Flat;
            btnBlokEkle.ForeColor = Color.White;
            btnBlokEkle.Location = new Point(14, 540);
            btnBlokEkle.Name = "btnBlokEkle";
            btnBlokEkle.Size = new Size(98, 34);
            btnBlokEkle.TabIndex = 2;
            btnBlokEkle.Text = "Yeni Blok";
            btnBlokEkle.UseVisualStyleBackColor = false;
            btnBlokEkle.Click += btnBlokEkle_Click;
            // 
            // btnBlokDuzenle
            // 
            btnBlokDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBlokDuzenle.BackColor = Color.White;
            btnBlokDuzenle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnBlokDuzenle.FlatStyle = FlatStyle.Flat;
            btnBlokDuzenle.ForeColor = Color.FromArgb(31, 41, 55);
            btnBlokDuzenle.Location = new Point(118, 540);
            btnBlokDuzenle.Name = "btnBlokDuzenle";
            btnBlokDuzenle.Size = new Size(96, 34);
            btnBlokDuzenle.TabIndex = 3;
            btnBlokDuzenle.Text = "Düzenle";
            btnBlokDuzenle.UseVisualStyleBackColor = false;
            btnBlokDuzenle.Click += btnBlokDuzenle_Click;
            // 
            // btnBlokSil
            // 
            btnBlokSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBlokSil.BackColor = Color.White;
            btnBlokSil.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnBlokSil.FlatStyle = FlatStyle.Flat;
            btnBlokSil.ForeColor = Color.FromArgb(180, 35, 24);
            btnBlokSil.Location = new Point(220, 540);
            btnBlokSil.Name = "btnBlokSil";
            btnBlokSil.Size = new Size(96, 34);
            btnBlokSil.TabIndex = 4;
            btnBlokSil.Text = "Sil";
            btnBlokSil.UseVisualStyleBackColor = false;
            btnBlokSil.Click += btnBlokSil_Click;
            // 
            // pnlDaireler
            // 
            pnlDaireler.Controls.Add(lblDaireler);
            pnlDaireler.Controls.Add(chkTumBloklar);
            pnlDaireler.Controls.Add(dgvDaireler);
            pnlDaireler.Controls.Add(btnDaireEkle);
            pnlDaireler.Controls.Add(btnDaireDuzenle);
            pnlDaireler.Controls.Add(btnDaireSil);
            pnlDaireler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDaireler.BackColor = Color.White;
            pnlDaireler.Location = new Point(364, 18);
            pnlDaireler.Name = "pnlDaireler";
            pnlDaireler.Size = new Size(670, 587);
            pnlDaireler.TabIndex = 1;
            // 
            // lblDaireler
            // 
            lblDaireler.AutoSize = true;
            lblDaireler.Font = new Font("Segoe UI Semibold", 11.25F);
            lblDaireler.ForeColor = Color.FromArgb(31, 41, 55);
            lblDaireler.Location = new Point(14, 14);
            lblDaireler.Name = "lblDaireler";
            lblDaireler.TabIndex = 0;
            lblDaireler.Text = "Daireler";
            // 
            // chkTumBloklar
            // 
            chkTumBloklar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkTumBloklar.AutoSize = true;
            chkTumBloklar.Location = new Point(428, 16);
            chkTumBloklar.Name = "chkTumBloklar";
            chkTumBloklar.TabIndex = 1;
            chkTumBloklar.Text = "Tüm blokların dairelerini göster";
            chkTumBloklar.UseVisualStyleBackColor = true;
            chkTumBloklar.CheckedChanged += chkTumBloklar_CheckedChanged;
            // 
            // dgvDaireler
            // 
            dgvDaireler.AllowUserToAddRows = false;
            dgvDaireler.AllowUserToDeleteRows = false;
            dgvDaireler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDaireler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDaireler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDaireler.Location = new Point(14, 48);
            dgvDaireler.MultiSelect = false;
            dgvDaireler.Name = "dgvDaireler";
            dgvDaireler.ReadOnly = true;
            dgvDaireler.RowHeadersVisible = false;
            dgvDaireler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDaireler.Size = new Size(642, 480);
            dgvDaireler.TabIndex = 2;
            dgvDaireler.Columns.AddRange(new DataGridViewColumn[] { colBlok, colNo, colKat, colTip, colMetrekare, colDurum });
            dgvDaireler.CellDoubleClick += dgvDaireler_CellDoubleClick;
            // 
            // colBlok
            // 
            colBlok.DataPropertyName = "BlokAdi";
            colBlok.FillWeight = 100F;
            colBlok.HeaderText = "Blok";
            colBlok.Name = "colBlok";
            colBlok.ReadOnly = true;
            // 
            // colNo
            // 
            colNo.DataPropertyName = "No";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colNo.DefaultCellStyle = dataGridViewCellStyle2;
            colNo.FillWeight = 70F;
            colNo.HeaderText = "Daire no";
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            // 
            // colKat
            // 
            colKat.DataPropertyName = "Kat";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            colKat.DefaultCellStyle = dataGridViewCellStyle3;
            colKat.FillWeight = 60F;
            colKat.HeaderText = "Kat";
            colKat.Name = "colKat";
            colKat.ReadOnly = true;
            // 
            // colTip
            // 
            colTip.DataPropertyName = "Tip";
            colTip.FillWeight = 70F;
            colTip.HeaderText = "Tip";
            colTip.Name = "colTip";
            colTip.ReadOnly = true;
            // 
            // colMetrekare
            // 
            colMetrekare.DataPropertyName = "Metrekare";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            colMetrekare.DefaultCellStyle = dataGridViewCellStyle4;
            colMetrekare.FillWeight = 80F;
            colMetrekare.HeaderText = "Metrekare";
            colMetrekare.Name = "colMetrekare";
            colMetrekare.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.DataPropertyName = "DurumAdi";
            colDurum.FillWeight = 90F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // btnDaireEkle
            // 
            btnDaireEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDaireEkle.BackColor = Color.FromArgb(15, 118, 110);
            btnDaireEkle.FlatAppearance.BorderSize = 0;
            btnDaireEkle.FlatStyle = FlatStyle.Flat;
            btnDaireEkle.ForeColor = Color.White;
            btnDaireEkle.Location = new Point(14, 540);
            btnDaireEkle.Name = "btnDaireEkle";
            btnDaireEkle.Size = new Size(110, 34);
            btnDaireEkle.TabIndex = 3;
            btnDaireEkle.Text = "Yeni Daire";
            btnDaireEkle.UseVisualStyleBackColor = false;
            btnDaireEkle.Click += btnDaireEkle_Click;
            // 
            // btnDaireDuzenle
            // 
            btnDaireDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDaireDuzenle.BackColor = Color.White;
            btnDaireDuzenle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnDaireDuzenle.FlatStyle = FlatStyle.Flat;
            btnDaireDuzenle.ForeColor = Color.FromArgb(31, 41, 55);
            btnDaireDuzenle.Location = new Point(130, 540);
            btnDaireDuzenle.Name = "btnDaireDuzenle";
            btnDaireDuzenle.Size = new Size(100, 34);
            btnDaireDuzenle.TabIndex = 4;
            btnDaireDuzenle.Text = "Düzenle";
            btnDaireDuzenle.UseVisualStyleBackColor = false;
            btnDaireDuzenle.Click += btnDaireDuzenle_Click;
            // 
            // btnDaireSil
            // 
            btnDaireSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDaireSil.BackColor = Color.White;
            btnDaireSil.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnDaireSil.FlatStyle = FlatStyle.Flat;
            btnDaireSil.ForeColor = Color.FromArgb(180, 35, 24);
            btnDaireSil.Location = new Point(236, 540);
            btnDaireSil.Name = "btnDaireSil";
            btnDaireSil.Size = new Size(100, 34);
            btnDaireSil.TabIndex = 5;
            btnDaireSil.Text = "Sil";
            btnDaireSil.UseVisualStyleBackColor = false;
            btnDaireSil.Click += btnDaireSil_Click;
            // 
            // FrmDaireler
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(pnlBloklar);
            Controls.Add(pnlDaireler);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmDaireler";
            Text = "Blok ve Daireler";
            pnlBloklar.ResumeLayout(false);
            pnlBloklar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBloklar).EndInit();
            pnlDaireler.ResumeLayout(false);
            pnlDaireler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDaireler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBloklar;
        private Label lblBloklar;
        private DataGridView dgvBloklar;
        private Button btnBlokEkle;
        private Button btnBlokDuzenle;
        private Button btnBlokSil;
        private Panel pnlDaireler;
        private Label lblDaireler;
        private CheckBox chkTumBloklar;
        private DataGridView dgvDaireler;
        private Button btnDaireEkle;
        private Button btnDaireDuzenle;
        private Button btnDaireSil;
        private DataGridViewTextBoxColumn colBlokAd;
        private DataGridViewTextBoxColumn colBlokKat;
        private DataGridViewTextBoxColumn colBlok;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colKat;
        private DataGridViewTextBoxColumn colTip;
        private DataGridViewTextBoxColumn colMetrekare;
        private DataGridViewTextBoxColumn colDurum;
    }
}
