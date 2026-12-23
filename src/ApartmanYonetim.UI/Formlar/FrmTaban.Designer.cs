namespace ApartmanYonetim.UI.Formlar
{
    partial class FrmTaban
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
            components = new System.ComponentModel.Container();
            hataSaglayici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)hataSaglayici).BeginInit();
            SuspendLayout();
            // 
            // hataSaglayici
            // 
            hataSaglayici.ContainerControl = this;
            // 
            // FrmTaban
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(800, 450);
            Name = "FrmTaban";
            Text = "FrmTaban";
            ((System.ComponentModel.ISupportInitialize)hataSaglayici).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataSaglayici;
    }
}
