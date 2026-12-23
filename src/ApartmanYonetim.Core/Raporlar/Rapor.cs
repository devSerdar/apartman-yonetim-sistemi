using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ApartmanYonetim.Core.Raporlar;

/// <summary>
/// Tüm PDF raporlarının soyut atası. Sayfa düzeni, üst ve alt bilgi burada bir kez yazılır;
/// her rapor yalnızca kendi içeriğini çizer.
/// </summary>
public abstract class Rapor : IRapor
{
    protected const string AnaRenk = "#0F766E";
    protected const string AcikZemin = "#F0F5F4";
    protected const string CizgiRengi = "#D5DDDC";
    protected const string SolukYazi = "#5B6766";

    private readonly ApartmanAyari _ayar;

    static Rapor()
    {
        // QuestPDF'in ücretsiz Community lisansı.
        QuestPDF.Settings.License = LicenseType.Community;
    }

    protected Rapor(ApartmanAyari ayar)
    {
        _ayar = ayar;
    }

    public abstract string Baslik { get; }
    public abstract string OnerilenDosyaAdi { get; }

    /// <summary>Başlığın altında görünen açıklama (dönem, tarih vb.).</summary>
    protected abstract string AltBaslik { get; }

    /// <summary>Raporların çoğu A4'tür; farklı boyut isteyen alt sınıf bunu ezer.</summary>
    protected virtual PageSize SayfaBoyutu => PageSizes.A4;

    /// <summary>Raporun gövdesini çizer.</summary>
    protected abstract void IcerikCiz(ColumnDescriptor sutun);

    public void PdfKaydet(string dosyaYolu)
    {
        Document.Create(belge => belge.Page(sayfa =>
        {
            sayfa.Size(SayfaBoyutu);
            sayfa.Margin(36);
            sayfa.DefaultTextStyle(s => s.FontFamily("Lato").FontSize(9.5f));
            sayfa.Header().Element(UstBilgiCiz);
            sayfa.Content().PaddingVertical(14).Column(sutun =>
            {
                sutun.Spacing(12);
                IcerikCiz(sutun);
            });
            sayfa.Footer().Element(AltBilgiCiz);
        })).GeneratePdf(dosyaYolu);
    }

    private void UstBilgiCiz(IContainer alan)
    {
        alan.BorderBottom(1.5f).BorderColor(AnaRenk).PaddingBottom(8).Row(satir =>
        {
            satir.RelativeItem().Column(sutun =>
            {
                sutun.Item().Text(_ayar.ApartmanAdi).FontSize(13).Bold().FontColor(AnaRenk);
                if (_ayar.Adres.Length > 0)
                    sutun.Item().Text(_ayar.Adres).FontSize(8.5f).FontColor(SolukYazi);
            });
            satir.RelativeItem().AlignRight().Column(sutun =>
            {
                sutun.Item().AlignRight().Text(Baslik).FontSize(13).Bold();
                sutun.Item().AlignRight().Text(AltBaslik).FontSize(8.5f).FontColor(SolukYazi);
            });
        });
    }

    private static void AltBilgiCiz(IContainer alan)
    {
        alan.BorderTop(0.5f).BorderColor(CizgiRengi).PaddingTop(5).Row(satir =>
        {
            satir.RelativeItem().Text($"Oluşturma: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(8).FontColor(SolukYazi);
            satir.RelativeItem().AlignRight().Text(metin =>
            {
                metin.DefaultTextStyle(s => s.FontSize(8).FontColor(SolukYazi));
                metin.Span("Sayfa ");
                metin.CurrentPageNumber();
                metin.Span(" / ");
                metin.TotalPages();
            });
        });
    }

    // Alt sınıfların tablolarında ortak kullandığı hücre biçimleri.
    protected static IContainer BaslikHucresi(IContainer hucre)
        => hucre.Background(AnaRenk).PaddingVertical(5).PaddingHorizontal(6)
            .DefaultTextStyle(s => s.FontColor(Colors.White).SemiBold());

    protected static IContainer Hucre(IContainer hucre)
        => hucre.BorderBottom(0.5f).BorderColor(CizgiRengi).PaddingVertical(4).PaddingHorizontal(6);

    protected static IContainer ToplamHucresi(IContainer hucre)
        => hucre.Background(AcikZemin).PaddingVertical(5).PaddingHorizontal(6).DefaultTextStyle(s => s.Bold());

    /// <summary>Etiket ve tutardan oluşan özet kutusu çizer.</summary>
    protected static void OzetKutusu(RowDescriptor satir, string etiket, decimal tutar)
    {
        satir.RelativeItem().Background(AcikZemin).Padding(8).Column(sutun =>
        {
            sutun.Item().Text(etiket).FontSize(8.5f).FontColor(SolukYazi);
            sutun.Item().Text(Bicim.Para(tutar)).FontSize(12).Bold();
        });
    }
}
