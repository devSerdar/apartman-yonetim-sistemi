using System.Security.Cryptography;

namespace ApartmanYonetim.Core.Yardimcilar;

/// <summary>Parolaları PBKDF2 (tuz + tekrarlı hash) ile saklamak ve doğrulamak için statik yardımcı.</summary>
public static class ParolaYardimcisi
{
    private const int TuzBoyutu = 16;
    private const int HashBoyutu = 32;
    private const int TekrarSayisi = 100_000;

    public static string TuzUret() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(TuzBoyutu));

    public static string Hashle(string parola, string tuz)
    {
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            parola, Convert.FromBase64String(tuz), TekrarSayisi, HashAlgorithmName.SHA256, HashBoyutu);
        return Convert.ToBase64String(hash);
    }

    public static bool Dogrula(string parola, string tuz, string beklenenHash)
    {
        byte[] hesaplanan = Convert.FromBase64String(Hashle(parola, tuz));
        // Zamanlama saldırılarına karşı sabit süreli karşılaştırma.
        return CryptographicOperations.FixedTimeEquals(hesaplanan, Convert.FromBase64String(beklenenHash));
    }
}
