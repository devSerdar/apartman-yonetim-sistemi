namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmRaporlar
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
            pnlGelirGider = new Panel();
            lblGelirGider = new Label();
            lblGelirGiderAciklama = new Label();
            lblDonem = new Label();
            cmbDonem = new ComboBox();
            btnGelirGider = new Button();
            pnlBorclu = new Panel();
            lblBorclu = new Label();
            lblBorcluAciklama = new Label();
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            btnBorclu = new Button();
            pnlMakbuz = new Panel();
            lblMakbuz = new Label();
            lblMakbuzAciklama = new Label();
            lblMakbuzSec = new Label();
            cmbMakbuz = new ComboBox();
            btnMakbuz = new Button();
            pnlGelirGider.SuspendLayout();
            pnlBorclu.SuspendLayout();
            pnlMakbuz.SuspendLayout();
            SuspendLayout();
            // 
            // pnlGelirGider
            // 
            pnlGelirGider.Controls.Add(lblGelirGider);
            pnlGelirGider.Controls.Add(lblGelirGiderAciklama);
            pnlGelirGider.Controls.Add(lblDonem);
            pnlGelirGider.Controls.Add(cmbDonem);
            pnlGelirGider.Controls.Add(btnGelirGider);
            pnlGelirGider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlGelirGider.BackColor = Color.White;
            pnlGelirGider.Location = new Point(20, 18);
            pnlGelirGider.Name = "pnlGelirGider";
            pnlGelirGider.Size = new Size(1014, 132);
            pnlGelirGider.TabIndex = 0;
            // 
            // lblGelirGider
            // 
            lblGelirGider.AutoSize = true;
            lblGelirGider.Font = new Font("Segoe UI Semibold", 11.25F);
            lblGelirGider.ForeColor = Color.FromArgb(31, 41, 55);
            lblGelirGider.Location = new Point(18, 16);
            lblGelirGider.Name = "lblGelirGider";
            lblGelirGider.TabIndex = 0;
            lblGelirGider.Text = "Aylık gelir - gider raporu";
            // 
            // lblGelirGiderAciklama
            // 
            lblGelirGiderAciklama.ForeColor = Color.FromArgb(91, 103, 115);
            lblGelirGiderAciklama.Location = new Point(19, 44);
            lblGelirGiderAciklama.Name = "lblGelirGiderAciklama";
            lblGelirGiderAciklama.Size = new Size(560, 66);
            lblGelirGiderAciklama.TabIndex = 1;
            lblGelirGiderAciklama.Text = "Seçilen ayın tahsilatları, giderleri, kategori dağılımı ve\r\nay sonu kasa bakiyesi.";
            // 
            // lblDonem
            // 
            lblDonem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDonem.AutoSize = true;
            lblDonem.Location = new Point(598, 30);
            lblDonem.Name = "lblDonem";
            lblDonem.TabIndex = 2;
            lblDonem.Text = "Dönem";
            // 
            // cmbDonem
            // 
            cmbDonem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbDonem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDonem.FormattingEnabled = true;
            cmbDonem.Location = new Point(600, 52);
            cmbDonem.Name = "cmbDonem";
            cmbDonem.Size = new Size(240, 25);
            cmbDonem.TabIndex = 3;
            // 
            // btnGelirGider
            // 
            btnGelirGider.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGelirGider.BackColor = Color.FromArgb(15, 118, 110);
            btnGelirGider.FlatAppearance.BorderSize = 0;
            btnGelirGider.FlatStyle = FlatStyle.Flat;
            btnGelirGider.ForeColor = Color.White;
            btnGelirGider.Location = new Point(858, 48);
            btnGelirGider.Name = "btnGelirGider";
            btnGelirGider.Size = new Size(138, 34);
            btnGelirGider.TabIndex = 4;
            btnGelirGider.Text = "PDF Oluştur";
            btnGelirGider.UseVisualStyleBackColor = false;
            btnGelirGider.Click += btnGelirGider_Click;
            // 
            // pnlBorclu
            // 
            pnlBorclu.Controls.Add(lblBorclu);
            pnlBorclu.Controls.Add(lblBorcluAciklama);
            pnlBorclu.Controls.Add(lblTarih);
            pnlBorclu.Controls.Add(dtpTarih);
            pnlBorclu.Controls.Add(btnBorclu);
            pnlBorclu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlBorclu.BackColor = Color.White;
            pnlBorclu.Location = new Point(20, 164);
            pnlBorclu.Name = "pnlBorclu";
            pnlBorclu.Size = new Size(1014, 132);
            pnlBorclu.TabIndex = 1;
            // 
            // lblBorclu
            // 
            lblBorclu.AutoSize = true;
            lblBorclu.Font = new Font("Segoe UI Semibold", 11.25F);
            lblBorclu.ForeColor = Color.FromArgb(31, 41, 55);
            lblBorclu.Location = new Point(18, 16);
            lblBorclu.Name = "lblBorclu";
            lblBorclu.TabIndex = 0;
            lblBorclu.Text = "Borçlu daireler listesi";
            // 
            // lblBorcluAciklama
            // 
            lblBorcluAciklama.ForeColor = Color.FromArgb(91, 103, 115);
            lblBorcluAciklama.Location = new Point(19, 44);
            lblBorcluAciklama.Name = "lblBorcluAciklama";
            lblBorcluAciklama.Size = new Size(560, 66);
            lblBorcluAciklama.TabIndex = 1;
            lblBorcluAciklama.Text = "Şu an borcu bulunan daireler, borçlu ay sayısı ve borç toplamları.\r\nGecikme bedeli, seçilen tarihe göre hesaplanır.";
            // 
            // lblTarih
            // 
            lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(598, 30);
            lblTarih.Name = "lblTarih";
            lblTarih.TabIndex = 2;
            lblTarih.Text = "Hesaplama tarihi";
            // 
            // dtpTarih
            // 
            dtpTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpTarih.CustomFormat = "dd.MM.yyyy";
            dtpTarih.Format = DateTimePickerFormat.Custom;
            dtpTarih.Location = new Point(600, 52);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(240, 25);
            dtpTarih.TabIndex = 3;
            // 
            // btnBorclu
            // 
            btnBorclu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBorclu.BackColor = Color.FromArgb(15, 118, 110);
            btnBorclu.FlatAppearance.BorderSize = 0;
            btnBorclu.FlatStyle = FlatStyle.Flat;
            btnBorclu.ForeColor = Color.White;
            btnBorclu.Location = new Point(858, 48);
            btnBorclu.Name = "btnBorclu";
            btnBorclu.Size = new Size(138, 34);
            btnBorclu.TabIndex = 4;
            btnBorclu.Text = "PDF Oluştur";
            btnBorclu.UseVisualStyleBackColor = false;
            btnBorclu.Click += btnBorclu_Click;
            // 
            // pnlMakbuz
            // 
            pnlMakbuz.Controls.Add(lblMakbuz);
            pnlMakbuz.Controls.Add(lblMakbuzAciklama);
            pnlMakbuz.Controls.Add(lblMakbuzSec);
            pnlMakbuz.Controls.Add(cmbMakbuz);
            pnlMakbuz.Controls.Add(btnMakbuz);
            pnlMakbuz.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMakbuz.BackColor = Color.White;
            pnlMakbuz.Location = new Point(20, 310);
            pnlMakbuz.Name = "pnlMakbuz";
            pnlMakbuz.Size = new Size(1014, 132);
            pnlMakbuz.TabIndex = 2;
            // 
            // lblMakbuz
            // 
            lblMakbuz.AutoSize = true;
            lblMakbuz.Font = new Font("Segoe UI Semibold", 11.25F);
            lblMakbuz.ForeColor = Color.FromArgb(31, 41, 55);
            lblMakbuz.Location = new Point(18, 16);
            lblMakbuz.Name = "lblMakbuz";
            lblMakbuz.TabIndex = 0;
            lblMakbuz.Text = "Tahsilat makbuzu";
            // 
            // lblMakbuzAciklama
            // 
            lblMakbuzAciklama.ForeColor = Color.FromArgb(91, 103, 115);
            lblMakbuzAciklama.Location = new Point(19, 44);
            lblMakbuzAciklama.Name = "lblMakbuzAciklama";
            lblMakbuzAciklama.Size = new Size(560, 66);
            lblMakbuzAciklama.TabIndex = 1;
            lblMakbuzAciklama.Text = "Daha önce kesilmiş bir makbuzun PDF çıktısı.";
            // 
            // lblMakbuzSec
            // 
            lblMakbuzSec.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMakbuzSec.AutoSize = true;
            lblMakbuzSec.Location = new Point(598, 30);
            lblMakbuzSec.Name = "lblMakbuzSec";
            lblMakbuzSec.TabIndex = 2;
            lblMakbuzSec.Text = "Makbuz";
            // 
            // cmbMakbuz
            // 
            cmbMakbuz.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbMakbuz.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMakbuz.DropDownWidth = 380;
            cmbMakbuz.FormattingEnabled = true;
            cmbMakbuz.Location = new Point(600, 52);
            cmbMakbuz.Name = "cmbMakbuz";
            cmbMakbuz.Size = new Size(240, 25);
            cmbMakbuz.TabIndex = 3;
            // 
            // btnMakbuz
            // 
            btnMakbuz.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMakbuz.BackColor = Color.FromArgb(15, 118, 110);
            btnMakbuz.FlatAppearance.BorderSize = 0;
            btnMakbuz.FlatStyle = FlatStyle.Flat;
            btnMakbuz.ForeColor = Color.White;
            btnMakbuz.Location = new Point(858, 48);
            btnMakbuz.Name = "btnMakbuz";
            btnMakbuz.Size = new Size(138, 34);
            btnMakbuz.TabIndex = 4;
            btnMakbuz.Text = "PDF Oluştur";
            btnMakbuz.UseVisualStyleBackColor = false;
            btnMakbuz.Click += btnMakbuz_Click;
            // 
            // FrmRaporlar
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            ClientSize = new Size(1054, 625);
            Controls.Add(pnlGelirGider);
            Controls.Add(pnlBorclu);
            Controls.Add(pnlMakbuz);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FrmRaporlar";
            Text = "Raporlar";
            pnlGelirGider.ResumeLayout(false);
            pnlGelirGider.PerformLayout();
            pnlBorclu.ResumeLayout(false);
            pnlBorclu.PerformLayout();
            pnlMakbuz.ResumeLayout(false);
            pnlMakbuz.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGelirGider;
        private Label lblGelirGider;
        private Label lblGelirGiderAciklama;
        private Label lblDonem;
        private ComboBox cmbDonem;
        private Button btnGelirGider;
        private Panel pnlBorclu;
        private Label lblBorclu;
        private Label lblBorcluAciklama;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Button btnBorclu;
        private Panel pnlMakbuz;
        private Label lblMakbuz;
        private Label lblMakbuzAciklama;
        private Label lblMakbuzSec;
        private ComboBox cmbMakbuz;
        private Button btnMakbuz;
    }
}
