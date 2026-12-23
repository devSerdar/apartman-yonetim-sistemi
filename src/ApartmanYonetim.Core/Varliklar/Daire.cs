using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Bir bloktaki bağımsız bölüm.</summary>
public class Daire : Varlik
{
    /// <summary>Seçilebilecek daire tipleri.</summary>
    public static readonly IReadOnlyList<string> Tipler = ["1+0", "1+1", "2+1", "3+1", "4+1", "5+1"];

    private int _no = 1;
    private int _kat;
    private string _tip = "2+1";
    private int _metrekare = 100;

    public int BlokId { get; set; }

    /// <summary>Listelerde göstermek için sorguyla birlikte okunan blok adı.</summary>
    public string BlokAdi { get; internal set; } = string.Empty;

    public int No
    {
        get => _no;
        set => _no = Dogrulama.Aralik(value, 1, 999, "Daire no");
    }

    public int Kat
    {
        get => _kat;
        set => _kat = Dogrulama.Aralik(value, 0, 60, "Kat");
    }

    public string Tip
    {
        get => _tip;
        set
        {
            if (!Tipler.Contains(value))
                throw new DogrulamaIstisnasi("Daire tipi", "Geçerli bir daire tipi seçiniz.");
            _tip = value;
        }
    }

    public int Metrekare
    {
        get => _metrekare;
        set => _metrekare = Dogrulama.Aralik(value, 10, 1000, "Metrekare");
    }

    /// <summary>
    /// Dışarıdan doğrudan değiştirilemez: "Dolu" bilgisi <see cref="DoluluguGuncelle"/> ile sakinlerden,
    /// "Tadilatta" bilgisi <see cref="TadilatBelirle"/> ile yöneticiden gelir.
    /// </summary>
    public DaireDurumu Durum { get; private set; } = DaireDurumu.Bos;

    public string DurumAdi => Durum.Aciklama();
    public string Etiket => $"{BlokAdi} - {No}";

    /// <summary>Dairede oturan varsa "Dolu" yapar; son oturan da çıktıysa "Boş"a döndürür, tadilat bilgisine dokunmaz.</summary>
    /// <param name="sakinler">Dairenin taşınmış olanlar dahil tüm sakinleri.</param>
    public void DoluluguGuncelle(IEnumerable<Sakin> sakinler)
    {
        if (sakinler.Any(s => s.Aktif))
            Durum = DaireDurumu.Dolu;
        else if (Durum == DaireDurumu.Dolu)
            Durum = DaireDurumu.Bos;
    }

    /// <summary>Oturulmayan daireyi tadilatta veya boş olarak işaretler.</summary>
    public void TadilatBelirle(bool tadilatta)
    {
        if (Durum == DaireDurumu.Dolu)
            throw new IsKuraliIstisnasi("Dolu bir dairenin durumu elle değiştirilemez.");
        Durum = tadilatta ? DaireDurumu.Tadilatta : DaireDurumu.Bos;
    }

    /// <summary>Kayıtlı durum bilgisini veritabanından geri yükler.</summary>
    internal void DurumYukle(DaireDurumu durum) => Durum = durum;

    public override string ToString() => Etiket;
}
