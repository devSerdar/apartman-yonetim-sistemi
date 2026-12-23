namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmTalepYanit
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
            lblKonu = new DevExpress.XtraEditors.LabelControl();
            lblGonderen = new DevExpress.XtraEditors.LabelControl();
            mmoTalep = new DevExpress.XtraEditors.MemoEdit();
            lblDurum = new DevExpress.XtraEditors.LabelControl();
            cmbDurum = new DevExpress.XtraEditors.ComboBoxEdit();
            lblYanit = new DevExpress.XtraEditors.LabelControl();
            txtYanit = new DevExpress.XtraEditors.MemoEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)mmoTalep.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtYanit.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblKonu
            // 
            lblKonu.Appearance.Font = new Font("Segoe UI Semibold", 11.25F);
            lblKonu.Appearance.ForeColor = Color.FromArgb(31, 41, 55);
            lblKonu.Appearance.Options.UseFont = true;
            lblKonu.Appearance.Options.UseForeColor = true;
            lblKonu.AutoEllipsis = true;
            lblKonu.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKonu.Location = new Point(20, 17);
            lblKonu.Name = "lblKonu";
            lblKonu.UseMnemonic = false;
            lblKonu.Size = new Size(442, 24);
            lblKonu.TabIndex = 0;
            lblKonu.Text = "Konu";
            // 
            // lblGonderen
            // 
            lblGonderen.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblGonderen.Appearance.Options.UseForeColor = true;
            lblGonderen.Appearance.Options.UseTextOptions = true;
            lblGonderen.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblGonderen.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblGonderen.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblGonderen.Location = new Point(20, 43);
            lblGonderen.Name = "lblGonderen";
            lblGonderen.UseMnemonic = false;
            lblGonderen.Size = new Size(442, 20);
            lblGonderen.TabIndex = 1;
            lblGonderen.Text = "Gönderen";
            // 
            // mmoTalep
            // 
            mmoTalep.Location = new Point(20, 70);
            mmoTalep.Name = "mmoTalep";
            mmoTalep.Properties.ReadOnly = true;
            mmoTalep.Size = new Size(440, 96);
            mmoTalep.TabIndex = 2;
            mmoTalep.TabStop = false;
            // 
            // lblDurum
            // 
            lblDurum.Location = new Point(20, 181);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 3;
            lblDurum.Text = "Yeni durum";
            // 
            // cmbDurum
            // 
            cmbDurum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDurum.Location = new Point(20, 202);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDurum.Size = new Size(200, 25);
            cmbDurum.TabIndex = 4;
            // 
            // lblYanit
            // 
            lblYanit.Location = new Point(20, 241);
            lblYanit.Name = "lblYanit";
            lblYanit.TabIndex = 5;
            lblYanit.Text = "Yanıt";
            // 
            // txtYanit
            // 
            txtYanit.Location = new Point(20, 262);
            txtYanit.Name = "txtYanit";
            txtYanit.Properties.MaxLength = 1000;
            txtYanit.Size = new Size(440, 108);
            txtYanit.TabIndex = 6;
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(236, 388);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(360, 388);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 8;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmTalepYanit
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(480, 440);
            Controls.Add(lblKonu);
            Controls.Add(lblGonderen);
            Controls.Add(mmoTalep);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(lblYanit);
            Controls.Add(txtYanit);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTalepYanit";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Talebi Yanıtla";
            ((System.ComponentModel.ISupportInitialize)mmoTalep.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtYanit.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblKonu;
        private DevExpress.XtraEditors.LabelControl lblGonderen;
        private DevExpress.XtraEditors.MemoEdit mmoTalep;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.LabelControl lblYanit;
        private DevExpress.XtraEditors.MemoEdit txtYanit;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
