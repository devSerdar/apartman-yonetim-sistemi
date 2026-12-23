using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Apartman giderlerinin listelendiği ve düzenlendiği form.</summary>
public partial class FrmGiderler : FrmTaban
{
    private readonly GiderServisi _giderServisi;
    private bool _donemlerDolduruluyor;

    public FrmGiderler(GiderServisi giderServisi)
    {
        InitializeComponent();
        _giderServisi = giderServisi;
        Tema.TabloyuHazirla(gvGiderler);
        cmbKategori.Doldur(EnumYardimcisi.Secenekler<GiderKategorisi>(), "Tümü");
    }

    protected override void VerileriYukle()
    {
        DonemleriDoldur();
        GiderleriGoster();
    }

    /// <summary>Ay listesini kayıtlara göre yeniler; seçili ay hâlâ varsa seçim korunur, yoksa "Tümü"ne dönülür.</summary>
    private void DonemleriDoldur()
    {
        Donem? secili = cmbDonem.SeciliDeger<Donem>();
        _donemlerDolduruluyor = true;
        try
        {
            cmbDonem.Doldur(_giderServisi.DonemleriListele().Select(d => new Secenek<Donem>(d, d.ToString())), "Tümü");
            if (secili is Donem donem)
                cmbDonem.DegeriSec(donem);
        }
        finally
        {
            _donemlerDolduruluyor = false;
        }
    }

    private void GiderleriGoster()
    {
        // Kayıt sayısı ve toplam tutar tablonun alt satırında (footer) hesaplanır.
        grdGiderler.DataSource = _giderServisi.Listele(cmbDonem.SeciliDeger<Donem>(), cmbKategori.SeciliDeger<GiderKategorisi>());
    }

    private void Filtre_Degisti(object sender, EventArgs e)
    {
        if (IsHandleCreated && !_donemlerDolduruluyor)
            Dene(GiderleriGoster);
    }

    private void btnYeni_Click(object sender, EventArgs e) => PencereAc(new FrmGiderDetay(_giderServisi, new Gider()));

    private void btnDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(gvGiderler, out Gider? gider))
            PencereAc(new FrmGiderDetay(_giderServisi, gider));
    }

    private void gvGiderler_DoubleClick(object sender, EventArgs e)
    {
        if (SatiraTiklandi(sender, e))
            btnDuzenle_Click(sender, e);
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(gvGiderler, out Gider? gider)
            && Onayla($"{Bicim.Tarih(gider.Tarih)} tarihli {Bicim.Para(gider.Tutar)} tutarındaki gider silinsin mi?")
            && Dene(() => _giderServisi.Sil(gider.Id)))
            Dene(VerileriYukle);
    }
}
