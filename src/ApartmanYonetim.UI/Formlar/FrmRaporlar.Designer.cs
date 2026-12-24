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
            grpGelirGider = new DevExpress.XtraEditors.GroupControl();
            lblGelirGiderAciklama = new DevExpress.XtraEditors.LabelControl();
            lblDonem = new DevExpress.XtraEditors.LabelControl();
            cmbDonem = new DevExpress.XtraEditors.ComboBoxEdit();
            btnGelirGider = new DevExpress.XtraEditors.SimpleButton();
            grpBorclu = new DevExpress.XtraEditors.GroupControl();
            lblBorcluAciklama = new DevExpress.XtraEditors.LabelControl();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            dteTarih = new ApartmanYonetim.UI.Kontroller.TarihKutusu();
            btnBorclu = new DevExpress.XtraEditors.SimpleButton();
            grpMakbuz = new DevExpress.XtraEditors.GroupControl();
            lblMakbuzAciklama = new DevExpress.XtraEditors.LabelControl();
            lblMakbuzSec = new DevExpress.XtraEditors.LabelControl();
            lueMakbuz = new DevExpress.XtraEditors.LookUpEdit();
            btnMakbuz = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)grpGelirGider).BeginInit();
            grpGelirGider.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpBorclu).BeginInit();
            grpBorclu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpMakbuz).BeginInit();
            grpMakbuz.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lueMakbuz.Properties).BeginInit();
            SuspendLayout();
            // 
            // grpGelirGider
            // 
            grpGelirGider.Controls.Add(lblGelirGiderAciklama);
            grpGelirGider.Controls.Add(lblDonem);
            grpGelirGider.Controls.Add(cmbDonem);
            grpGelirGider.Controls.Add(btnGelirGider);
            grpGelirGider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpGelirGider.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpGelirGider.AppearanceCaption.Options.UseFont = true;
            grpGelirGider.Location = new Point(20, 18);
            grpGelirGider.Name = "grpGelirGider";
            grpGelirGider.Size = new Size(1014, 104);
            grpGelirGider.TabIndex = 0;
            grpGelirGider.Text = "Aylık gelir - gider raporu";
            // 
            // lblGelirGiderAciklama
            // 
            lblGelirGiderAciklama.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblGelirGiderAciklama.Appearance.Options.UseForeColor = true;
            lblGelirGiderAciklama.Appearance.Options.UseTextOptions = true;
            lblGelirGiderAciklama.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblGelirGiderAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblGelirGiderAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblGelirGiderAciklama.Location = new Point(14, 40);
            lblGelirGiderAciklama.Name = "lblGelirGiderAciklama";
            lblGelirGiderAciklama.Size = new Size(480, 50);
            lblGelirGiderAciklama.TabIndex = 1;
            lblGelirGiderAciklama.Text = "Seçilen ayın tahsilatları, giderleri, kategori dağılımı ve\r\nay sonu kasa bakiyesi.";
            // 
            // lblDonem
            // 
            lblDonem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDonem.Location = new Point(600, 37);
            lblDonem.Name = "lblDonem";
            lblDonem.TabIndex = 2;
            lblDonem.Text = "Dönem";
            // 
            // cmbDonem
            // 
            cmbDonem.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDonem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbDonem.Location = new Point(600, 58);
            cmbDonem.Name = "cmbDonem";
            cmbDonem.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDonem.Size = new Size(240, 25);
            cmbDonem.TabIndex = 3;
            // 
            // btnGelirGider
            // 
            btnGelirGider.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGelirGider.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnGelirGider.Appearance.ForeColor = Color.White;
            btnGelirGider.Appearance.Options.UseBackColor = true;
            btnGelirGider.Appearance.Options.UseForeColor = true;
            btnGelirGider.Location = new Point(858, 54);
            btnGelirGider.Name = "btnGelirGider";
            btnGelirGider.Size = new Size(138, 34);
            btnGelirGider.TabIndex = 4;
            btnGelirGider.Text = "Raporu Görüntüle";
            btnGelirGider.Click += btnGelirGider_Click;
            // 
            // grpBorclu
            // 
            grpBorclu.Controls.Add(lblBorcluAciklama);
            grpBorclu.Controls.Add(lblTarih);
            grpBorclu.Controls.Add(dteTarih);
            grpBorclu.Controls.Add(btnBorclu);
            grpBorclu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpBorclu.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpBorclu.AppearanceCaption.Options.UseFont = true;
            grpBorclu.Location = new Point(20, 136);
            grpBorclu.Name = "grpBorclu";
            grpBorclu.Size = new Size(1014, 104);
            grpBorclu.TabIndex = 1;
            grpBorclu.Text = "Borçlu daireler listesi";
            // 
            // lblBorcluAciklama
            // 
            lblBorcluAciklama.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblBorcluAciklama.Appearance.Options.UseForeColor = true;
            lblBorcluAciklama.Appearance.Options.UseTextOptions = true;
            lblBorcluAciklama.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblBorcluAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblBorcluAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblBorcluAciklama.Location = new Point(14, 40);
            lblBorcluAciklama.Name = "lblBorcluAciklama";
            lblBorcluAciklama.Size = new Size(480, 50);
            lblBorcluAciklama.TabIndex = 1;
            lblBorcluAciklama.Text = "Şu an borcu bulunan daireler, borçlu ay sayısı ve borç toplamları.\r\nGecikme bedeli, seçilen tarihe göre hesaplanır.";
            // 
            // lblTarih
            // 
            lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTarih.Location = new Point(600, 37);
            lblTarih.Name = "lblTarih";
            lblTarih.TabIndex = 2;
            lblTarih.Text = "Hesaplama tarihi";
            // 
            // dteTarih
            // 
            dteTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dteTarih.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.DateTimeMaskManager));
            dteTarih.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
            dteTarih.Properties.MaskSettings.Set("useAdvancingCaret", true);
            dteTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dteTarih.EditValue = null;
            dteTarih.Location = new Point(600, 58);
            dteTarih.Name = "dteTarih";
            dteTarih.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            dteTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            dteTarih.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteTarih.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            dteTarih.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dteTarih.Size = new Size(240, 25);
            dteTarih.TabIndex = 3;
            // 
            // btnBorclu
            // 
            btnBorclu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBorclu.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnBorclu.Appearance.ForeColor = Color.White;
            btnBorclu.Appearance.Options.UseBackColor = true;
            btnBorclu.Appearance.Options.UseForeColor = true;
            btnBorclu.Location = new Point(858, 54);
            btnBorclu.Name = "btnBorclu";
            btnBorclu.Size = new Size(138, 34);
            btnBorclu.TabIndex = 4;
            btnBorclu.Text = "Raporu Görüntüle";
            btnBorclu.Click += btnBorclu_Click;
            // 
            // grpMakbuz
            // 
            grpMakbuz.Controls.Add(lblMakbuzAciklama);
            grpMakbuz.Controls.Add(lblMakbuzSec);
            grpMakbuz.Controls.Add(lueMakbuz);
            grpMakbuz.Controls.Add(btnMakbuz);
            grpMakbuz.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpMakbuz.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpMakbuz.AppearanceCaption.Options.UseFont = true;
            grpMakbuz.Location = new Point(20, 254);
            grpMakbuz.Name = "grpMakbuz";
            grpMakbuz.Size = new Size(1014, 104);
            grpMakbuz.TabIndex = 2;
            grpMakbuz.Text = "Tahsilat makbuzu";
            // 
            // lblMakbuzAciklama
            // 
            lblMakbuzAciklama.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblMakbuzAciklama.Appearance.Options.UseForeColor = true;
            lblMakbuzAciklama.Appearance.Options.UseTextOptions = true;
            lblMakbuzAciklama.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblMakbuzAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblMakbuzAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblMakbuzAciklama.Location = new Point(14, 40);
            lblMakbuzAciklama.Name = "lblMakbuzAciklama";
            lblMakbuzAciklama.Size = new Size(480, 50);
            lblMakbuzAciklama.TabIndex = 1;
            lblMakbuzAciklama.Text = "Daha önce kesilmiş bir makbuzun önizlemesi, yazdırılması ve PDF çıktısı.";
            // 
            // lblMakbuzSec
            // 
            lblMakbuzSec.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMakbuzSec.Location = new Point(600, 37);
            lblMakbuzSec.Name = "lblMakbuzSec";
            lblMakbuzSec.TabIndex = 2;
            lblMakbuzSec.Text = "Makbuz";
            // 
            // lueMakbuz
            // 
            lueMakbuz.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lueMakbuz.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("MakbuzNo", "Makbuz no", 80, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Tarih", "Tarih", 75, DevExpress.Utils.FormatType.DateTime, "dd.MM.yyyy", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DaireEtiketi", "Daire", 75, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("SakinAdi", "Ödeyen", 120, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Tutar", "Tutar", 80, DevExpress.Utils.FormatType.Numeric, "#,##0.00 ₺", true, DevExpress.Utils.HorzAlignment.Far) });
            lueMakbuz.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lueMakbuz.Location = new Point(600, 58);
            lueMakbuz.Name = "lueMakbuz";
            lueMakbuz.Properties.DisplayMember = "MakbuzNo";
            lueMakbuz.Properties.NullText = "";
            lueMakbuz.Properties.PopupWidth = 520;
            lueMakbuz.Properties.ValueMember = "Id";
            lueMakbuz.Size = new Size(240, 25);
            lueMakbuz.TabIndex = 3;
            // 
            // btnMakbuz
            // 
            btnMakbuz.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMakbuz.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnMakbuz.Appearance.ForeColor = Color.White;
            btnMakbuz.Appearance.Options.UseBackColor = true;
            btnMakbuz.Appearance.Options.UseForeColor = true;
            btnMakbuz.Location = new Point(858, 54);
            btnMakbuz.Name = "btnMakbuz";
            btnMakbuz.Size = new Size(138, 34);
            btnMakbuz.TabIndex = 4;
            btnMakbuz.Text = "Makbuzu Görüntüle";
            btnMakbuz.Click += btnMakbuz_Click;
            // 
            // FrmRaporlar
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(grpGelirGider);
            Controls.Add(grpBorclu);
            Controls.Add(grpMakbuz);
            Name = "FrmRaporlar";
            Text = "Raporlar";
            ((System.ComponentModel.ISupportInitialize)grpGelirGider).EndInit();
            grpGelirGider.ResumeLayout(false);
            grpGelirGider.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpBorclu).EndInit();
            grpBorclu.ResumeLayout(false);
            grpBorclu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dteTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpMakbuz).EndInit();
            grpMakbuz.ResumeLayout(false);
            grpMakbuz.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)lueMakbuz.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpGelirGider;
        private DevExpress.XtraEditors.LabelControl lblGelirGiderAciklama;
        private DevExpress.XtraEditors.LabelControl lblDonem;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDonem;
        private DevExpress.XtraEditors.SimpleButton btnGelirGider;
        private DevExpress.XtraEditors.GroupControl grpBorclu;
        private DevExpress.XtraEditors.LabelControl lblBorcluAciklama;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private ApartmanYonetim.UI.Kontroller.TarihKutusu dteTarih;
        private DevExpress.XtraEditors.SimpleButton btnBorclu;
        private DevExpress.XtraEditors.GroupControl grpMakbuz;
        private DevExpress.XtraEditors.LabelControl lblMakbuzAciklama;
        private DevExpress.XtraEditors.LabelControl lblMakbuzSec;
        private DevExpress.XtraEditors.LookUpEdit lueMakbuz;
        private DevExpress.XtraEditors.SimpleButton btnMakbuz;
    }
}
