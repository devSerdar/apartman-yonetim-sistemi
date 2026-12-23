namespace ApartmanYonetim.Core.Istisnalar;

/// <summary>Değerler tek başına geçerli olsa da bir iş kuralı bozulduğunda fırlatılır.</summary>
public class IsKuraliIstisnasi : ApartmanIstisnasi
{
    public IsKuraliIstisnasi(string mesaj) : base(mesaj) { }
}
