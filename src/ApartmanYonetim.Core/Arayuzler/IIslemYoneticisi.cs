namespace ApartmanYonetim.Core.Arayuzler;

/// <summary>Birden fazla kaydın "ya hepsi ya hiçbiri" mantığıyla yazılmasını sağlar (transaction).</summary>
public interface IIslemYoneticisi
{
    void IslemYap(Action islem);
}
