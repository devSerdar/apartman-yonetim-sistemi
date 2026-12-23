namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmKullanicilar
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
            lblBilgi = new Label();
            btnYeni = new Button();
            btnDuzenle = new Button();
            btnParola = new Button();
            btnSil = new Button();
            dgvKullanicilar = new DataGridView();
            colKullaniciAdi = new DataGridViewTextBoxColumn();
            colRol = new DataGridViewTextBoxColumn();
            colGorunenAd = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).BeginInit();
            SuspendLayout();
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = true;
            lblBilgi.ForeColor = Color.FromArgb(91, 103, 115);
            lblBilgi.Location = new Point(18, 42);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.TabIndex = 0;
            lblBilgi.Text = "Programa giriş yapabilen hesaplar. Sakin hesapları yalnızca kendi bilgilerini görür.";
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeni.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.FlatAppearance.BorderSize = 0;
            btnYeni.FlatStyle = FlatStyle.Flat;
            btnYeni.ForeColor = Color.White;
            btnYeni.Location = new Point(610, 34);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 34);
            btnYeni.TabIndex = 1;
            btnYeni.Text = "Yeni Hesap";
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
            btnDuzenle.Location = new Point(728, 34);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(90, 34);
            btnDuzenle.TabIndex = 2;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.UseVisualStyleBackColor = false;
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnParola
            // 
            btnParola.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnParola.BackColor = Color.White;
            btnParola.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnParola.FlatStyle = FlatStyle.Flat;
            btnParola.ForeColor = Color.FromArgb(31, 41, 55);
            btnParola.Location = new Point(826, 34);
            btnParola.Name = "btnParola";
            btnParola.Size = new Size(120, 34);
            btnParola.TabIndex = 3;
            btnParola.Text = "Parola Sıfırla";
            btnParola.UseVisualStyleBackColor = false;
            btnParola.Click += btnParola_Click;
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
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // dgvKullanicilar
            // 
            dgvKullanicilar.AllowUserToAddRows = false;
            dgvKullanicilar.AllowUserToDeleteRows = false;
            dgvKullanicilar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKullanicilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKullanicilar.Location = new Point(20, 82);
            dgvKullanicilar.MultiSelect = false;
            dgvKullanicilar.Name = "dgvKullanicilar";
            dgvKullanicilar.ReadOnly = true;
            dgvKullanicilar.RowHeadersVisible = false;
            dgvKullanicilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKullanicilar.Size = new Size(1014, 523);
            dgvKullanicilar.TabIndex = 5;
            dgvKullanicilar.Columns.AddRange(new DataGridViewColumn[] { colKullaniciAdi, colRol, colGorunenAd, colDurum });
            dgvKullanicilar.CellDoubleClick += dgvKullanicilar_CellDoubleClick;
            // 
            // colKullaniciAdi
            // 
            colKullaniciAdi.DataPropertyName = "KullaniciAdi";
            colKullaniciAdi.FillWeight = 100F;
            colKullaniciAdi.HeaderText = "Kullanıcı adı";
            colKullaniciAdi.Name = "colKullaniciAdi";
            colKullaniciAdi.ReadOnly = true;
            // 
            // colRol
            // 
            colRol.DataPropertyName = "RolAdi";
            colRol.FillWeight = 70F;
            colRol.HeaderText = "Rol";
            colRol.Name = "colRol";
            colRol.ReadOnly = true;
            // 
            // colGorunenAd
            // 
            colGorunenAd.DataPropertyName = "GorunenAd";
            colGorunenAd.FillWeight = 140F;
            colGorunenAd.HeaderText = "Ad";
            colGorunenAd.Name = "colGorunenAd";
            colGorunenAd.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.DataPropertyName = "DurumAdi";
            colDurum.FillWeight = 60F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // FrmKullanicilar
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(lblBilgi);
            Controls.Add(btnYeni);
            Controls.Add(btnDuzenle);
            Controls.Add(btnParola);
            Controls.Add(btnSil);
            Controls.Add(dgvKullanicilar);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmKullanicilar";
            Text = "Kullanıcılar";
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBilgi;
        private Button btnYeni;
        private Button btnDuzenle;
        private Button btnParola;
        private Button btnSil;
        private DataGridView dgvKullanicilar;
        private DataGridViewTextBoxColumn colKullaniciAdi;
        private DataGridViewTextBoxColumn colRol;
        private DataGridViewTextBoxColumn colGorunenAd;
        private DataGridViewTextBoxColumn colDurum;
    }
}
