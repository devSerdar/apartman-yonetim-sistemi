using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Arayuzler;

/// <summary>
/// Tüm varlıklar için ortak okuma ve ekleme işlemleri (generic arayüz). Makbuz gibi kaydedildikten sonra
/// değiştirilemeyen varlıklar yalnızca bunu kullanır; böylece desteklemedikleri bir işlemi vaat etmezler.
/// </summary>
public interface IEklemeliRepository<T> where T : Varlik
{
    T? Getir(int id);
    List<T> TumunuGetir();

    /// <summary>Kaydı ekler ve oluşan kimliği nesneye yazar.</summary>
    void Ekle(T varlik);
}
