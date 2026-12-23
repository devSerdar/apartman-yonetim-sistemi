namespace ApartmanYonetim.Core.Istisnalar;

/// <summary>Kullanıcı adı / parola doğrulanamadığında fırlatılır.</summary>
public class GirisIstisnasi : ApartmanIstisnasi
{
    public GirisIstisnasi(string mesaj) : base(mesaj) { }
}
