using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Kullanıcı girişi.</summary>
public partial class FrmGiris : FrmTaban
{
    private readonly GirisServisi _girisServisi;

    /// <summary>Giriş başarılıysa oturum açan kullanıcı, pencere kapatıldıysa null.</summary>
    public Kullanici? GirisYapan { get; private set; }

    public FrmGiris(GirisServisi girisServisi)
    {
        InitializeComponent();
        _girisServisi = girisServisi;
    }

    private void btnGiris_Click(object sender, EventArgs e)
    {
        if (Dene(() => GirisYapan = _girisServisi.GirisYap(txtKullaniciAdi.Text, txtParola.Text)))
        {
            Close();
            return;
        }
        txtParola.Text = "";
        txtParola.Focus();
    }

    private void chkGoster_CheckedChanged(object sender, EventArgs e)
        => txtParola.Properties.UseSystemPasswordChar = !chkGoster.Checked;
}
