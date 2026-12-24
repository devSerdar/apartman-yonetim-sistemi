using DevExpress.XtraReports.UI;

namespace ApartmanYonetim.Core.Arayuzler;

/// <summary>Önizlenebilen ve PDF olarak kaydedilebilen her rapor bu arayüzü uygular.</summary>
public interface IRapor
{
    string Baslik { get; }

    /// <summary>Kaydetme penceresinde önerilen dosya adı.</summary>
    string OnerilenDosyaAdi { get; }

    /// <summary>Raporun DevExpress belgesini üretir. Belgeyi çağıran taraf Dispose eder.</summary>
    XtraReport BelgeOlustur();

    void PdfKaydet(string dosyaYolu);
}
