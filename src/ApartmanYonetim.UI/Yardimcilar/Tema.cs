using System.Globalization;
using ApartmanYonetim.Core.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace ApartmanYonetim.UI.Yardimcilar;

/// <summary>DevExpress temasının (skin), ortak renklerin ve tablo görünümünün ayarlandığı tek yer.</summary>
public static class Tema
{
    public static readonly Color Vurgu = Color.FromArgb(15, 118, 110);
    public static readonly Color VurguAcik = Color.FromArgb(213, 236, 233);
    public static readonly Color Metin = Color.FromArgb(31, 41, 55);
    public static readonly Color Uyari = Color.FromArgb(180, 35, 24);
    public static readonly Color Bekliyor = Color.FromArgb(161, 92, 7);

    /// <summary>Pencerelerin sol üstündeki simge (projeye gömülü apartman.ico).</summary>
    public static readonly Icon ProgramSimgesi = new(typeof(Tema), "apartman.ico");

    /// <summary>Tüm DevExpress kontrollerinin temasını, vurgu rengini ve yazı tipini belirler; program açılırken bir kez çağrılır.</summary>
    public static void Uygula()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);
        WindowsFormsSettings.SetAccentColor(Vurgu);
        WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Fluent;
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXICompact);
    }

    /// <summary>Tüm GridView'lara aynı sade görünümü verir: salt okunur, satır seçimli, sıralanabilir.</summary>
    public static void TabloyuHazirla(GridView tablo)
    {
        tablo.OptionsView.ShowIndicator = false;
        tablo.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;
        tablo.OptionsSelection.EnableAppearanceFocusedCell = false;
        tablo.OptionsSelection.EnableAppearanceHideSelection = false;
        tablo.FocusRectStyle = DrawFocusRectStyle.None;
        tablo.OptionsCustomization.AllowGroup = false;
        tablo.OptionsCustomization.AllowFilter = false;
        tablo.OptionsCustomization.AllowColumnMoving = false;
        tablo.OptionsMenu.EnableColumnMenu = false;
        tablo.OptionsMenu.EnableFooterMenu = false;

        tablo.RowHeight = 30;
        tablo.ColumnPanelRowHeight = 34;
        tablo.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9F);
        tablo.Appearance.HeaderPanel.Options.UseFont = true;
        foreach (AppearanceObject satir in new[] { tablo.Appearance.FocusedRow, tablo.Appearance.SelectedRow })
        {
            satir.BackColor = VurguAcik;
            satir.ForeColor = Metin;
            satir.Options.UseBackColor = satir.Options.UseForeColor = true;
        }

        // "A Blok - 10" dairesi "A Blok - 2"den sonra gelsin diye daire kolonu içindeki sayıya göre sıralanır.
        if (tablo.Columns["DaireEtiketi"] is GridColumn daire)
        {
            daire.SortMode = ColumnSortMode.Custom;
            tablo.CustomColumnSort += DaireyeGoreSirala;
        }
    }

    private static void DaireyeGoreSirala(object sender, CustomColumnSortEventArgs e)
    {
        e.Result = Bicim.Turkce.CompareInfo.Compare(e.Value1 as string, e.Value2 as string, CompareOptions.NumericOrdering);
        e.Handled = true;
    }
}
