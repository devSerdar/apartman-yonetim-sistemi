using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Blok ekleme ve düzenleme penceresi.</summary>
public partial class FrmBlokDetay : FrmTaban
{
    private readonly DaireServisi _daireServisi;
    private readonly Blok _blok;

    public FrmBlokDetay(DaireServisi daireServisi, Blok blok)
    {
        InitializeComponent();
        _daireServisi = daireServisi;
        _blok = blok;
        Text = blok.YeniMi ? "Yeni Blok" : "Blok Düzenle";
    }

    protected override void VerileriYukle()
    {
        if (_blok.YeniMi)
            return;
        txtAd.Text = _blok.Ad;
        spnKatSayisi.Value = _blok.KatSayisi;
        txtAciklama.Text = _blok.Aciklama;
    }

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Blok adı" => txtAd,
        "Kat sayısı" => spnKatSayisi,
        "Açıklama" => txtAciklama,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() =>
        {
            _blok.Ad = txtAd.Text;
            _blok.KatSayisi = (int)spnKatSayisi.Value;
            _blok.Aciklama = txtAciklama.Text;
            _daireServisi.BlokKaydet(_blok);
        });
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
