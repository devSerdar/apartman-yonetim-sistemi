using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Kendi parolasını değiştirme veya (yönetici için) başka hesabın parolasını sıfırlama penceresi.</summary>
public partial class FrmParola : FrmTaban
{
    private readonly KullaniciServisi _kullaniciServisi;
    private readonly Kullanici _kullanici;
    private readonly bool _eskiParolaIste;

    public FrmParola(KullaniciServisi kullaniciServisi, Kullanici kullanici, bool eskiParolaIste)
    {
        InitializeComponent();
        _kullaniciServisi = kullaniciServisi;
        _kullanici = kullanici;
        _eskiParolaIste = eskiParolaIste;
        Text = eskiParolaIste ? "Parola Değiştir" : "Parola Sıfırla";
        lblHesap.Text = $"Hesap: {kullanici.KullaniciAdi}";
        txtEski.Enabled = eskiParolaIste;
        if (!eskiParolaIste)
            lblEski.Text = "Mevcut parola (sıfırlamada gerekmez)";
    }

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Parola" => txtYeni,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        if (txtYeni.Text != txtTekrar.Text)
        {
            HatayiGoster(txtTekrar, "Yeni parolalar birbiriyle aynı değil.");
            Uyar("Yeni parolalar birbiriyle aynı değil.");
            return;
        }

        bool kaydedildi = Dene(() =>
        {
            if (_eskiParolaIste)
                _kullaniciServisi.ParolaDegistir(_kullanici.Id, txtEski.Text, txtYeni.Text);
            else
                _kullaniciServisi.ParolaSifirla(_kullanici.Id, txtYeni.Text);
        });
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
