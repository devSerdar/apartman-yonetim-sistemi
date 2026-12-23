using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Gider ekleme ve düzenleme penceresi.</summary>
public partial class FrmGiderDetay : FrmTaban
{
    private readonly GiderServisi _giderServisi;
    private readonly Gider _gider;

    public FrmGiderDetay(GiderServisi giderServisi, Gider gider)
    {
        InitializeComponent();
        _giderServisi = giderServisi;
        _gider = gider;
        dteTarih.Properties.MinValue = Donem.EnErkenTarih;
        Text = gider.YeniMi ? "Yeni Gider" : "Gider Düzenle";
    }

    protected override void VerileriYukle()
    {
        cmbKategori.Doldur(EnumYardimcisi.Secenekler<GiderKategorisi>());
        cmbKategori.DegeriSec(_gider.Kategori);
        dteTarih.DateTime = _gider.Tarih;
        spnTutar.Value = _gider.Tutar;
        txtAciklama.Text = _gider.Aciklama;
    }

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Tarih" => dteTarih,
        "Tutar" => spnTutar,
        "Açıklama" => txtAciklama,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() =>
        {
            _gider.Kategori = cmbKategori.SeciliDeger<GiderKategorisi>() ?? GiderKategorisi.Diger;
            _gider.Tarih = dteTarih.DateTime;
            _gider.TutarBelirle(spnTutar.Value);
            _gider.Aciklama = txtAciklama.Text;
            _giderServisi.Kaydet(_gider);
        });
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
