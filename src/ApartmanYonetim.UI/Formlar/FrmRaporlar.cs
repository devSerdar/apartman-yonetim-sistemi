using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>PDF raporlarının oluşturulduğu form.</summary>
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
        dtpTarih.MinDate = DateTime.Today;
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

        cmbMakbuz.Items.Clear();
        cmbMakbuz.Items.AddRange(_tahsilatServisi.SonOdemeler(MakbuzSayisi)
            .Select(o => new Secenek<Odeme>(o, $"{o.MakbuzNo}  {o.DaireEtiketi}, {o.SakinAdi}  {Bicim.Para(o.Tutar)}"))
            .ToArray());
        if (cmbMakbuz.Items.Count > 0)
            cmbMakbuz.SelectedIndex = 0;
        btnMakbuz.Enabled = cmbMakbuz.Items.Count > 0;
    }

    /// <summary>Hangi rapor olduğuna bakmadan, IRapor arayüzü üzerinden kaydeder.</summary>
    private void Kaydet(Func<IRapor> raporUret) => Dene(() => PdfKaydedici.KaydetVeAc(this, raporUret()));

    private void btnGelirGider_Click(object sender, EventArgs e)
    {
        if (cmbDonem.SeciliDeger<Donem>() is Donem donem)
            Kaydet(() => _raporServisi.GelirGiderOlustur(donem));
    }

    private void btnBorclu_Click(object sender, EventArgs e)
        => Kaydet(() => _raporServisi.BorcluListesiOlustur(dtpTarih.Value.Date));

    private void btnMakbuz_Click(object sender, EventArgs e)
    {
        if (cmbMakbuz.SelectedItem is Secenek<Odeme> secenek)
            Kaydet(() => _raporServisi.MakbuzOlustur(secenek.Deger));
    }
}
