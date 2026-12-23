using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Arayuzler;

/// <summary>Eklendikten sonra değiştirilebilen ve silinebilen varlıklar için tam veri erişim arayüzü.</summary>
public interface IRepository<T> : IEklemeliRepository<T> where T : Varlik
{
    void Guncelle(T varlik);
    void Sil(int id);
}
