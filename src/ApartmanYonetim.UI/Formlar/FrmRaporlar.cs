using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Raporların seçilip önizlemesinin açıldığı form.</summary>
public partial class FrmRaporlar : FrmTaban
{
    private const int MakbuzSayisi = 100;

    private readonly RaporServisi _raporServisi;
    private readonly AidatServisi _aidatServisi;
    private readonly GiderServisi _giderServisi;
    private readonly TahsilatServisi _tahsilatServisi;

    public FrmRaporlar(RaporServisi raporServisi, AidatServisi aidatServisi,
        GiderServisi giderServisi, TahsilatServisi tahsilatServisi)
    {
        InitializeComponent();
        _raporServisi = raporServisi;
        _aidatServisi = aidatServisi;
        _giderServisi = giderServisi;
        _tahsilatServisi = tahsilatServisi;
        dteTarih.Properties.MinValue = DateTime.Today;
        dteTarih.DateTime = DateTime.Today;
    }

    protected override void VerileriYukle()
    {
        // Bu ay ile aidat veya gider kaydı bulunan tüm aylar seçilebilir.
        cmbDonem.Doldur(_aidatServisi.DonemleriListele()
            .Union(_giderServisi.DonemleriListele())
            .Append(Donem.TarihtenOlustur(DateTime.Today))
            .Distinct()
            .OrderDescending()
            .Select(d => new Secenek<Donem>(d, d.ToString())));
        cmbDonem.DegeriSec(Donem.TarihtenOlustur(DateTime.Today));

        List<Odeme> makbuzlar = _tahsilatServisi.SonOdemeler(MakbuzSayisi);
        lueMakbuz.Doldur(makbuzlar);
        btnMakbuz.Enabled = makbuzlar.Count > 0;
    }

    private void btnGelirGider_Click(object sender, EventArgs e)
    {
        if (cmbDonem.SeciliDeger<Donem>() is Donem donem)
            RaporGoster(() => _raporServisi.GelirGiderOlustur(donem));
    }

    private void btnBorclu_Click(object sender, EventArgs e)
        => RaporGoster(() => _raporServisi.BorcluListesiOlustur(dteTarih.DateTime.Date));

    private void btnMakbuz_Click(object sender, EventArgs e)
    {
        if (lueMakbuz.GetSelectedDataRow() is Odeme odeme)
            RaporGoster(() => _raporServisi.MakbuzOlustur(odeme));
    }
}
