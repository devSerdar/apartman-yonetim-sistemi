using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Sakinin yeni arıza, şikayet veya öneri bildirdiği pencere.</summary>
public partial class FrmTalepDetay : FrmTaban
{
    private readonly TalepServisi _talepServisi;
    private readonly int _sakinId;

    public FrmTalepDetay(TalepServisi talepServisi, int sakinId)
    {
        InitializeComponent();
        _talepServisi = talepServisi;
        _sakinId = sakinId;
    }

    protected override void VerileriYukle() => cmbTur.Doldur(EnumYardimcisi.Secenekler<TalepTuru>());

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Konu" => txtBaslik,
        "Açıklama" => txtAciklama,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() => _talepServisi.Olustur(new Talep
        {
            SakinId = _sakinId,
            Tur = cmbTur.SeciliDeger<TalepTuru>() ?? TalepTuru.Ariza,
            Baslik = txtBaslik.Text,
            Aciklama = txtAciklama.Text
        }));
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
