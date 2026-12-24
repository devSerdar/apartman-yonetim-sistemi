using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace ApartmanYonetim.Core.Raporlar;

/// <summary>Tek bir tahsilatın makbuzu (yatay A5).</summary>
public class MakbuzRaporu : Rapor
{
    private readonly Odeme _odeme;

    public MakbuzRaporu(ApartmanAyari ayar, Odeme odeme) : base(ayar)
    {
        _odeme = odeme;
    }

    public override string Baslik => "TAHSİLAT MAKBUZU";
    public override string OnerilenDosyaAdi => $"Makbuz-{_odeme.MakbuzNo}.pdf";
    protected override string AltBaslik => $"Makbuz No: {_odeme.MakbuzNo}";
    protected override DXPaperKind SayfaBoyutu => DXPaperKind.A5;
    protected override bool Yatay => true;

    protected override void IcerikCiz(XtraReport belge)
    {
        XRTable bilgiler = TabloOlustur(belge);
        SatirEkle(bilgiler, 18, [.. Bilgi("Ödeyen", _odeme.SakinAdi, 0.7f), .. Bilgi("Ödeme tarihi", Bicim.Tarih(_odeme.Tarih), 1.1f)]);
        SatirEkle(bilgiler, 18, [.. Bilgi("Daire", _odeme.DaireEtiketi, 0.7f), .. Bilgi("Ödeme yöntemi", _odeme.YontemAdi, 1.1f)]);
        KontrolEkle(belge, bilgiler);

        var tablo = new RaporTablosu(belge,
            new RaporKolonu("Dönem", 3),
            new RaporKolonu("Aidat", 2, Saga: true),
            new RaporKolonu("Gecikme bedeli", 2, Saga: true),
            new RaporKolonu("Ödenen", 2, Saga: true));
        foreach (OdemeKalemi kalem in _odeme.Kalemler)
        {
            tablo.SatirEkle(kalem.Donem.ToString(), Bicim.Para(kalem.AnaparaPayi),
                Bicim.Para(kalem.GecikmePayi), Bicim.Para(kalem.Toplam));
        }
        tablo.ToplamEkle("TOPLAM TAHSİL EDİLEN", Bicim.Para(_odeme.Tutar));

        if (_odeme.Aciklama.Length > 0)
        {
            XRTable aciklama = TabloOlustur(belge);
            SatirEkle(aciklama, 18, Bilgi("Açıklama", _odeme.Aciklama, 0.7f, toplam: 7.27f));
            KontrolEkle(belge, aciklama);
        }

        ImzaAlaniCiz(belge);
    }

    /// <summary>Kalın etiket ve değerden oluşan iki hücre; genişlikler toplam alan içindeki paylardır.</summary>
    private static XRTableCell[] Bilgi(string etiket, string deger, float etiketPayi, float toplam = 3.6f)
    {
        XRTableCell etiketHucresi = Yazi(etiket + ":", kalin: true);
        etiketHucresi.Weight = etiketPayi;
        XRTableCell degerHucresi = Yazi(deger);
        degerHucresi.Weight = toplam - etiketPayi;
        return [etiketHucresi, degerHucresi];
    }

    private static void ImzaAlaniCiz(XtraReport belge)
    {
        const float genislik = 236;
        XRTable imza = TabloOlustur(belge);
        imza.WidthF = genislik;
        imza.LeftF = IcerikGenisligi(belge) - genislik;
        XRTableCell tahsilEden = Yazi("Tahsil eden", kalin: true);
        XRTableCell imzaYeri = Yazi("Apartman Yönetimi / İmza", 8.5f, renk: SolukYazi);
        tahsilEden.TextAlignment = TextAlignment.TopCenter;
        imzaYeri.TextAlignment = TextAlignment.MiddleCenter;
        SatirEkle(imza, 44, tahsilEden);
        SatirEkle(imza, 22, imzaYeri).Borders = BorderSide.Top;
        KontrolEkle(belge, imza, altBosluk: 0);
    }
}
