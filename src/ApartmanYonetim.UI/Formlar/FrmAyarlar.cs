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
        nudAidat.Value = ayar.AylikAidat;
        nudGun.Value = ayar.SonOdemeGunu;
        nudOran.Value = ayar.AylikGecikmeOrani;
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() => _aidatServisi.AyarKaydet(new ApartmanAyari
        {
            ApartmanAdi = txtApartmanAdi.Text,
            Adres = txtAdres.Text,
            AylikAidat = nudAidat.Value,
            SonOdemeGunu = (int)nudGun.Value,
            AylikGecikmeOrani = nudOran.Value
        }));
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
