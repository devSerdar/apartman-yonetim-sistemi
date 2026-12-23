namespace ApartmanYonetim.Core.Istisnalar;

/// <summary>Bir alana geçersiz değer verildiğinde (boş ad, negatif tutar vb.) fırlatılır.</summary>
public class DogrulamaIstisnasi : ApartmanIstisnasi
{
    /// <summary>Hatalı alanın ekrandaki adı; uyarı penceresinin başlığında gösterilir.</summary>
    public string AlanAdi { get; }

    public DogrulamaIstisnasi(string alanAdi, string mesaj) : base(mesaj)
    {
        AlanAdi = alanAdi;
    }
}
