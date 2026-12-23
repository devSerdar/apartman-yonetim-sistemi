using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Arayuzler;

// Ortak işlemlere ek olarak varlığa özel sorgular isteyen repository arayüzleri.

public interface IDaireRepository : IRepository<Daire>
{
    List<Daire> BlogaGoreGetir(int blokId);
}

public interface ISakinRepository : IRepository<Sakin>
{
    /// <summary>Taşınmamış sakinler.</summary>
    List<Sakin> AktifleriGetir();
    List<Sakin> DaireyeGoreGetir(int daireId);
}

public interface IKullaniciRepository : IRepository<Kullanici>
{
    Kullanici? AdaGoreGetir(string kullaniciAdi);
}

public interface IAidatRepository : IRepository<Aidat>
{
    List<Aidat> DonemeGoreGetir(Donem donem);
    List<Aidat> DaireyeGoreGetir(int daireId);
    List<Aidat> SakineGoreGetir(int sakinId);
}

/// <summary>Kesilmiş makbuz değiştirilemediği ve silinemediği için güncelleme ve silme içermez.</summary>
public interface IOdemeRepository : IEklemeliRepository<Odeme>
{
    List<Odeme> SakineGoreGetir(int sakinId);
    string SonrakiMakbuzNo(int yil);
}

public interface ITalepRepository : IRepository<Talep>
{
    List<Talep> SakineGoreGetir(int sakinId);
}

/// <summary>Ayarlar tek satır olduğu için genel CRUD yerine sadece okuma ve yazma sunar.</summary>
public interface IAyarRepository
{
    ApartmanAyari Getir();
    void Kaydet(ApartmanAyari ayar);
}
