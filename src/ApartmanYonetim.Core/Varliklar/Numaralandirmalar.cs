using System.ComponentModel;

namespace ApartmanYonetim.Core.Varliklar;

public enum DaireDurumu
{
    [Description("Boş")] Bos = 0,
    [Description("Dolu")] Dolu = 1,
    [Description("Tadilatta")] Tadilatta = 2
}

public enum SakinTipi
{
    [Description("Ev Sahibi")] EvSahibi = 0,
    [Description("Kiracı")] Kiraci = 1
}

public enum OdemeDurumu
{
    [Description("Ödenmedi")] Odenmedi = 0,
    [Description("Kısmi Ödendi")] Kismi = 1,
    [Description("Ödendi")] Odendi = 2
}

public enum OdemeYontemi
{
    [Description("Nakit")] Nakit = 0,
    [Description("Havale / EFT")] Havale = 1,
    [Description("Kredi Kartı")] KrediKarti = 2
}

public enum GiderKategorisi
{
    [Description("Elektrik")] Elektrik = 0,
    [Description("Su")] Su = 1,
    [Description("Doğalgaz")] Dogalgaz = 2,
    [Description("Asansör Bakım")] AsansorBakim = 3,
    [Description("Temizlik")] Temizlik = 4,
    [Description("Personel")] Personel = 5,
    [Description("Onarım")] Onarim = 6,
    [Description("Diğer")] Diger = 7
}

public enum TalepTuru
{
    [Description("Arıza")] Ariza = 0,
    [Description("Şikayet")] Sikayet = 1,
    [Description("Öneri")] Oneri = 2
}

public enum TalepDurumu
{
    [Description("Açık")] Acik = 0,
    [Description("İşlemde")] Islemde = 1,
    [Description("Çözüldü")] Cozuldu = 2
}

public enum KullaniciRolu
{
    [Description("Yönetici")] Yonetici = 0,
    [Description("Sakin")] Sakin = 1
}

/// <summary>Ana menüdeki bölümler; yetki kontrolü bu değerler üzerinden yapılır.</summary>
public enum Modul
{
    Gosterge,
    Daireler,
    Sakinler,
    Aidatlar,
    Tahsilat,
    Giderler,
    Raporlar,
    Kullanicilar,
    Borclarim,
    Duyurular,
    Talepler
}
