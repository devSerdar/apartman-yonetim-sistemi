using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Apartman bilgileri, aylık aidat ve gecikme oranı ayarları.</summary>
public partial class FrmAyarlar : FrmTaban
{
    private readonly AidatServisi _aidatServisi;

    public FrmAyarlar(AidatServisi aidatServisi)
    {
        InitializeComponent();
        _aidatServisi = aidatServisi;
    }

    protected override void VerileriYukle()
    {
        ApartmanAyari ayar = _aidatServisi.AyarGetir();
        txtApartmanAdi.Text = ayar.ApartmanAdi;
        txtAdres.Text = ayar.Adres;
        spnAidat.Value = ayar.AylikAidat;
        spnGun.Value = ayar.SonOdemeGunu;
        spnOran.Value = ayar.AylikGecikmeOrani;
    }

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Apartman adı" => txtApartmanAdi,
        "Adres" => txtAdres,
        "Aylık aidat" => spnAidat,
        "Son ödeme günü" => spnGun,
        "Gecikme oranı" => spnOran,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() => _aidatServisi.AyarKaydet(new ApartmanAyari
        {
            ApartmanAdi = txtApartmanAdi.Text,
            Adres = txtAdres.Text,
            AylikAidat = spnAidat.Value,
            SonOdemeGunu = (int)spnGun.Value,
            AylikGecikmeOrani = spnOran.Value
        }));
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
