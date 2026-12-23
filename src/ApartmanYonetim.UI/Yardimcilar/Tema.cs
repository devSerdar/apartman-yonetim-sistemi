namespace ApartmanYonetim.UI.Yardimcilar;

/// <summary>Formlarda ortak kullanılan renkler ve tablo görünümü.</summary>
public static class Tema
{
    public static readonly Color Vurgu = Color.FromArgb(15, 118, 110);
    public static readonly Color VurguAcik = Color.FromArgb(213, 236, 233);
    public static readonly Color Metin = Color.FromArgb(31, 41, 55);
    public static readonly Color SolukMetin = Color.FromArgb(91, 103, 115);
    public static readonly Color Uyari = Color.FromArgb(180, 35, 24);
    public static readonly Color Bekliyor = Color.FromArgb(161, 92, 7);
    public static readonly Color MenuZemin = Color.FromArgb(17, 42, 51);
    public static readonly Color MenuYazi = Color.FromArgb(214, 226, 230);

    /// <summary>Pencerelerin sol üstündeki simge (projeye gömülü apartman.ico).</summary>
    public static readonly Icon ProgramSimgesi = new(typeof(Tema), "apartman.ico");

    /// <summary>Tüm DataGridView'lara aynı sade görünümü verir.</summary>
    public static void TabloyuHazirla(DataGridView tablo)
    {
        tablo.AutoGenerateColumns = false;
        tablo.BackgroundColor = Color.White;
        tablo.BorderStyle = BorderStyle.None;
        tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tablo.GridColor = Color.FromArgb(226, 232, 235);
        tablo.AllowUserToResizeRows = false;
        tablo.RowTemplate.Height = 30;

        tablo.EnableHeadersVisualStyles = false;
        tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        tablo.ColumnHeadersHeight = 34;
        DataGridViewCellStyle baslik = tablo.ColumnHeadersDefaultCellStyle;
        baslik.BackColor = Color.FromArgb(232, 238, 240);
        baslik.ForeColor = Metin;
        baslik.SelectionBackColor = baslik.BackColor;
        baslik.SelectionForeColor = baslik.ForeColor;
        baslik.Padding = new Padding(2, 0, 2, 0);
        baslik.Font = new Font("Segoe UI Semibold", 9F);

        tablo.DefaultCellStyle.ForeColor = Metin;
        tablo.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        tablo.DefaultCellStyle.SelectionBackColor = VurguAcik;
        tablo.DefaultCellStyle.SelectionForeColor = Metin;

        // Sağa yaslı kolonların başlığı da sağa yaslanır.
        foreach (DataGridViewColumn kolon in tablo.Columns)
        {
            kolon.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (kolon.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight)
                kolon.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }
}
