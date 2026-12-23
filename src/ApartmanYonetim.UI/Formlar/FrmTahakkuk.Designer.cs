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
            lblAy = new Label();
            cmbAy = new ComboBox();
            lblYil = new Label();
            nudYil = new NumericUpDown();
            lblBilgi = new Label();
            btnKaydet = new Button();
            btnVazgec = new Button();
            ((System.ComponentModel.ISupportInitialize)nudYil).BeginInit();
            SuspendLayout();
            // 
            // lblAy
            // 
            lblAy.AutoSize = true;
            lblAy.Location = new Point(18, 18);
            lblAy.Name = "lblAy";
            lblAy.TabIndex = 0;
            lblAy.Text = "Ay";
            // 
            // cmbAy
            // 
            cmbAy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAy.FormattingEnabled = true;
            cmbAy.Location = new Point(20, 40);
            cmbAy.Name = "cmbAy";
            cmbAy.Size = new Size(212, 25);
            cmbAy.TabIndex = 1;
            // 
            // lblYil
            // 
            lblYil.AutoSize = true;
            lblYil.Location = new Point(246, 18);
            lblYil.Name = "lblYil";
            lblYil.TabIndex = 2;
            lblYil.Text = "Yıl";
            // 
            // nudYil
            // 
            nudYil.Location = new Point(248, 40);
            nudYil.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudYil.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudYil.Name = "nudYil";
            nudYil.Size = new Size(152, 25);
            nudYil.TabIndex = 3;
            nudYil.TextAlign = HorizontalAlignment.Right;
            nudYil.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // lblBilgi
            // 
            lblBilgi.ForeColor = Color.FromArgb(91, 103, 115);
            lblBilgi.Location = new Point(18, 84);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(382, 96);
            lblBilgi.TabIndex = 4;
            lblBilgi.Text = "Bilgi";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(176, 198);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(116, 34);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Tahakkuk Ettir";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnVazgec
            // 
            btnVazgec.BackColor = Color.White;
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 218);
            btnVazgec.FlatStyle = FlatStyle.Flat;
            btnVazgec.ForeColor = Color.FromArgb(31, 41, 55);
            btnVazgec.Location = new Point(300, 198);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(100, 34);
            btnVazgec.TabIndex = 6;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = false;
            // 
            // FrmTahakkuk
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 247);
            CancelButton = btnVazgec;
            ClientSize = new Size(420, 250);
            Controls.Add(lblAy);
            Controls.Add(cmbAy);
            Controls.Add(lblYil);
            Controls.Add(nudYil);
            Controls.Add(lblBilgi);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTahakkuk";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Toplu Aidat Tahakkuku";
            ((System.ComponentModel.ISupportInitialize)nudYil).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAy;
        private ComboBox cmbAy;
        private Label lblYil;
        private NumericUpDown nudYil;
        private Label lblBilgi;
        private Button btnKaydet;
        private Button btnVazgec;
    }
}
