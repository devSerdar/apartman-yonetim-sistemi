using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Arayuzler;

/// <summary>Tüm varlıklar için ortak veri erişim işlemleri (generic arayüz).</summary>
public interface IRepository<T> where T : Varlik
{
    T? Getir(int id);
    List<T> TumunuGetir();

    /// <summary>Kaydı ekler ve oluşan kimliği nesneye yazar.</summary>
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(int id);
}
