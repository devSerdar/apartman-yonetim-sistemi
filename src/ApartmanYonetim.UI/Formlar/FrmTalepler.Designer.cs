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
            lblDurum = new DevExpress.XtraEditors.LabelControl();
            cmbDurum = new DevExpress.XtraEditors.ComboBoxEdit();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnYanitla = new DevExpress.XtraEditors.SimpleButton();
            grdTalepler = new DevExpress.XtraGrid.GridControl();
            gvTalepler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colDaire = new DevExpress.XtraGrid.Columns.GridColumn();
            colSakin = new DevExpress.XtraGrid.Columns.GridColumn();
            colTur = new DevExpress.XtraGrid.Columns.GridColumn();
            colKonu = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            tblDetay = new DevExpress.Utils.Layout.TablePanel();
            grpAciklama = new DevExpress.XtraEditors.GroupControl();
            mmoAciklama = new DevExpress.XtraEditors.MemoEdit();
            grpYanit = new DevExpress.XtraEditors.GroupControl();
            mmoYanit = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdTalepler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvTalepler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tblDetay).BeginInit();
            tblDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpAciklama).BeginInit();
            grpAciklama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mmoAciklama.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpYanit).BeginInit();
            grpYanit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mmoYanit.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblDurum
            // 
            lblDurum.Location = new Point(20, 17);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 0;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDurum.Location = new Point(20, 38);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDurum.Size = new Size(160, 25);
            cmbDurum.TabIndex = 1;
            cmbDurum.SelectedIndexChanged += Filtre_Degisti;
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeni.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnYeni.Appearance.ForeColor = Color.White;
            btnYeni.Appearance.Options.UseBackColor = true;
            btnYeni.Appearance.Options.UseForeColor = true;
            btnYeni.Location = new Point(904, 34);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(130, 34);
            btnYeni.TabIndex = 2;
            btnYeni.Text = "Yeni Talep";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnYanitla
            // 
            btnYanitla.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYanitla.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnYanitla.Appearance.ForeColor = Color.White;
            btnYanitla.Appearance.Options.UseBackColor = true;
            btnYanitla.Appearance.Options.UseForeColor = true;
            btnYanitla.Location = new Point(904, 34);
            btnYanitla.Name = "btnYanitla";
            btnYanitla.Size = new Size(130, 34);
            btnYanitla.TabIndex = 3;
            btnYanitla.Text = "Durum ve Yanıt";
            btnYanitla.Click += btnYanitla_Click;
            // 
            // grdTalepler
            // 
            grdTalepler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvTalepler });
            grdTalepler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grdTalepler.Location = new Point(20, 82);
            grdTalepler.MainView = gvTalepler;
            grdTalepler.Name = "grdTalepler";
            grdTalepler.Size = new Size(1014, 316);
            grdTalepler.TabIndex = 4;
            // 
            // gvTalepler
            // 
            gvTalepler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colTarih, colDaire, colSakin, colTur, colKonu, colDurum });
            gvTalepler.GridControl = grdTalepler;
            gvTalepler.Name = "gvTalepler";
            gvTalepler.OptionsBehavior.Editable = false;
            gvTalepler.OptionsView.ShowGroupPanel = false;
            gvTalepler.FocusedRowChanged += gvTalepler_FocusedRowChanged;
            gvTalepler.RowCellStyle += gvTalepler_RowCellStyle;
            // 
            // colTarih
            // 
            colTarih.Caption = "Tarih";
            colTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTarih.FieldName = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.Visible = true;
            colTarih.VisibleIndex = 0;
            colTarih.Width = 146;
            // 
            // colDaire
            // 
            colDaire.Caption = "Daire";
            colDaire.FieldName = "DaireEtiketi";
            colDaire.Name = "colDaire";
            colDaire.Visible = true;
            colDaire.VisibleIndex = 1;
            colDaire.Width = 127;
            // 
            // colSakin
            // 
            colSakin.Caption = "Sakin";
            colSakin.FieldName = "SakinAdi";
            colSakin.Name = "colSakin";
            colSakin.Visible = true;
            colSakin.VisibleIndex = 2;
            colSakin.Width = 182;
            // 
            // colTur
            // 
            colTur.Caption = "Tür";
            colTur.FieldName = "TurAdi";
            colTur.Name = "colTur";
            colTur.Visible = true;
            colTur.VisibleIndex = 3;
            colTur.Width = 100;
            // 
            // colKonu
            // 
            colKonu.Caption = "Konu";
            colKonu.FieldName = "Baslik";
            colKonu.Name = "colKonu";
            colKonu.Visible = true;
            colKonu.VisibleIndex = 4;
            colKonu.Width = 346;
            // 
            // colDurum
            // 
            colDurum.Caption = "Durum";
            colDurum.FieldName = "DurumAdi";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 5;
            colDurum.Width = 113;
            // 
            // tblDetay
            // 
            tblDetay.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] { new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F) });
            tblDetay.Controls.Add(grpAciklama);
            tblDetay.Controls.Add(grpYanit);
            tblDetay.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] { new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 100F) });
            tblDetay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tblDetay.Location = new Point(20, 410);
            tblDetay.Name = "tblDetay";
            tblDetay.Size = new Size(1014, 195);
            tblDetay.TabIndex = 5;
            // 
            // grpAciklama
            // 
            grpAciklama.Controls.Add(mmoAciklama);
            grpAciklama.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpAciklama.AppearanceCaption.Options.UseFont = true;
            grpAciklama.Dock = DockStyle.Fill;
            grpAciklama.Location = new Point(0, 0);
            grpAciklama.Margin = new Padding(0, 0, 7, 0);
            grpAciklama.Name = "grpAciklama";
            grpAciklama.Size = new Size(500, 195);
            grpAciklama.TabIndex = 0;
            grpAciklama.Text = "Talep açıklaması";
            tblDetay.SetColumn(grpAciklama, 0);
            tblDetay.SetRow(grpAciklama, 0);
            // 
            // mmoAciklama
            // 
            mmoAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mmoAciklama.Location = new Point(14, 34);
            mmoAciklama.Name = "mmoAciklama";
            mmoAciklama.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            mmoAciklama.Properties.ReadOnly = true;
            mmoAciklama.Size = new Size(472, 148);
            mmoAciklama.TabIndex = 1;
            // 
            // grpYanit
            // 
            grpYanit.Controls.Add(mmoYanit);
            grpYanit.AppearanceCaption.Font = new Font("Segoe UI Semibold", 11.25F);
            grpYanit.AppearanceCaption.Options.UseFont = true;
            grpYanit.Dock = DockStyle.Fill;
            grpYanit.Location = new Point(0, 0);
            grpYanit.Margin = new Padding(7, 0, 0, 0);
            grpYanit.Name = "grpYanit";
            grpYanit.Size = new Size(500, 195);
            grpYanit.TabIndex = 1;
            grpYanit.Text = "Yönetici yanıtı";
            tblDetay.SetColumn(grpYanit, 1);
            tblDetay.SetRow(grpYanit, 0);
            // 
            // mmoYanit
            // 
            mmoYanit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mmoYanit.Location = new Point(14, 34);
            mmoYanit.Name = "mmoYanit";
            mmoYanit.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            mmoYanit.Properties.ReadOnly = true;
            mmoYanit.Size = new Size(472, 148);
            mmoYanit.TabIndex = 1;
            // 
            // FrmTalepler
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Appearance.BackColor = Color.FromArgb(243, 246, 247);
            Appearance.Options.UseBackColor = true;
            ClientSize = new Size(1054, 625);
            Controls.Add(lblDurum);
            Controls.Add(cmbDurum);
            Controls.Add(btnYeni);
            Controls.Add(btnYanitla);
            Controls.Add(grdTalepler);
            Controls.Add(tblDetay);
            Name = "FrmTalepler";
            Text = "Talepler";
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdTalepler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvTalepler).EndInit();
            ((System.ComponentModel.ISupportInitialize)tblDetay).EndInit();
            tblDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpAciklama).EndInit();
            grpAciklama.ResumeLayout(false);
            grpAciklama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)mmoAciklama.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpYanit).EndInit();
            grpYanit.ResumeLayout(false);
            grpYanit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)mmoYanit.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnYanitla;
        private DevExpress.XtraGrid.GridControl grdTalepler;
        private DevExpress.XtraGrid.Views.Grid.GridView gvTalepler;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colDaire;
        private DevExpress.XtraGrid.Columns.GridColumn colSakin;
        private DevExpress.XtraGrid.Columns.GridColumn colTur;
        private DevExpress.XtraGrid.Columns.GridColumn colKonu;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.Utils.Layout.TablePanel tblDetay;
        private DevExpress.XtraEditors.GroupControl grpAciklama;
        private DevExpress.XtraEditors.MemoEdit mmoAciklama;
        private DevExpress.XtraEditors.GroupControl grpYanit;
        private DevExpress.XtraEditors.MemoEdit mmoYanit;
    }
}
