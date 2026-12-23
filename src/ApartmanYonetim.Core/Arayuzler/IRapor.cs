namespace ApartmanYonetim.Core.Arayuzler;

/// <summary>PDF olarak kaydedilebilen her rapor bu arayüzü uygular.</summary>
public interface IRapor
{
    string Baslik { get; }

    /// <summary>Kaydetme penceresinde önerilen dosya adı.</summary>
    string OnerilenDosyaAdi { get; }

    void PdfKaydet(string dosyaYolu);
}
