namespace ApartmanYonetim.Core.Istisnalar;

/// <summary>Uygulamaya özgü tüm hataların ortak atası. Mesajı kullanıcıya doğrudan gösterilebilir.</summary>
public abstract class ApartmanIstisnasi : Exception
{
    protected ApartmanIstisnasi(string mesaj) : base(mesaj) { }
}
