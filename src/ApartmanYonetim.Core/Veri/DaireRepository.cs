using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

public class DaireRepository : SqliteRepository<Daire>, IDaireRepository
{
    public DaireRepository(Veritabani veritabani) : base(veritabani) { }

    protected override string Tablo => "Daireler";
    protected override string SecimSorgusu =>
        "SELECT t.*, b.Ad AS BlokAdi FROM Daireler t JOIN Bloklar b ON b.Id = t.BlokId";
    protected override string Siralama => "b.Ad, t.No";

    public List<Daire> BlogaGoreGetir(int blokId)
        => Sorgula("t.BlokId = $blok", new() { ["blok"] = blokId });

    protected override Daire Donustur(SqliteDataReader o)
    {
        var daire = new Daire
        {
            BlokId = o.Sayi("BlokId"),
            BlokAdi = o.Metin("BlokAdi"),
            No = o.Sayi("No"),
            Kat = o.Sayi("Kat"),
            Tip = o.Metin("Tip"),
            Metrekare = o.Sayi("Metrekare")
        };
        daire.DurumYukle((DaireDurumu)o.Sayi("Durum"));
        return daire;
    }

    protected override Dictionary<string, object?> KolonDegerleri(Daire d) => new()
    {
        ["BlokId"] = d.BlokId,
        ["No"] = d.No,
        ["Kat"] = d.Kat,
        ["Tip"] = d.Tip,
        ["Metrekare"] = d.Metrekare,
        ["Durum"] = (int)d.Durum
    };
}
