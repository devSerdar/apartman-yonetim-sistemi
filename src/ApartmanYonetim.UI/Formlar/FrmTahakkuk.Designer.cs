namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmTahakkuk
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
            lblAy = new DevExpress.XtraEditors.LabelControl();
            cmbAy = new DevExpress.XtraEditors.ComboBoxEdit();
            lblYil = new DevExpress.XtraEditors.LabelControl();
            spnYil = new DevExpress.XtraEditors.SpinEdit();
            lblBilgi = new DevExpress.XtraEditors.LabelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)cmbAy.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnYil.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblAy
            // 
            lblAy.Location = new Point(20, 19);
            lblAy.Name = "lblAy";
            lblAy.TabIndex = 0;
            lblAy.Text = "Ay";
            // 
            // cmbAy
            // 
            cmbAy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbAy.Location = new Point(20, 40);
            cmbAy.Name = "cmbAy";
            cmbAy.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbAy.Size = new Size(212, 25);
            cmbAy.TabIndex = 1;
            // 
            // lblYil
            // 
            lblYil.Location = new Point(248, 19);
            lblYil.Name = "lblYil";
            lblYil.TabIndex = 2;
            lblYil.Text = "Yıl";
            // 
            // spnYil
            // 
            spnYil.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnYil.Properties.MaskSettings.Set("mask", "f0");
            spnYil.EditValue = new decimal(new int[] { 2026, 0, 0, 0 });
            spnYil.Location = new Point(248, 40);
            spnYil.Name = "spnYil";
            spnYil.Properties.Appearance.Options.UseTextOptions = true;
            spnYil.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            spnYil.Properties.IsFloatValue = false;
            spnYil.Properties.MaxValue = new decimal(new int[] { 2100, 0, 0, 0 });
            spnYil.Properties.MinValue = new decimal(new int[] { 2000, 0, 0, 0 });
            spnYil.Properties.UseMaskAsDisplayFormat = true;
            spnYil.Size = new Size(152, 25);
            spnYil.TabIndex = 3;
            // 
            // lblBilgi
            // 
            lblBilgi.Appearance.ForeColor = Color.FromArgb(91, 103, 115);
            lblBilgi.Appearance.Options.UseForeColor = true;
            lblBilgi.Appearance.Options.UseTextOptions = true;
            lblBilgi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblBilgi.Location = new Point(20, 85);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(382, 96);
            lblBilgi.TabIndex = 4;
            lblBilgi.Text = "Bilgi";
            // 
            // btnKaydet
            // 
            btnKaydet.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new Point(176, 198);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Tahakkuk Ettir";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(300, 198);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 6;
            btnVazgec.Text = "Vazgeç";
            // 
            // FrmTahakkuk
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            CancelButton = btnVazgec;
            ClientSize = new Size(420, 250);
            Controls.Add(lblAy);
            Controls.Add(cmbAy);
            Controls.Add(lblYil);
            Controls.Add(spnYil);
            Controls.Add(lblBilgi);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTahakkuk";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Toplu Aidat Tahakkuku";
            ((System.ComponentModel.ISupportInitialize)cmbAy.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnYil.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAy;
        private DevExpress.XtraEditors.ComboBoxEdit cmbAy;
        private DevExpress.XtraEditors.LabelControl lblYil;
        private DevExpress.XtraEditors.SpinEdit spnYil;
        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
