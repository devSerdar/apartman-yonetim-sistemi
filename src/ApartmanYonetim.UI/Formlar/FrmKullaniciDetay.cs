using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Kullanıcı hesabı ekleme ve düzenleme penceresi.</summary>
public partial class FrmKullaniciDetay : FrmTaban
{
    private readonly KullaniciServisi _kullaniciServisi;
    private readonly SakinServisi _sakinServisi;
    private readonly Kullanici? _mevcut;

    /// <param name="mevcut">Düzenlenecek hesap; yeni kayıt için null.</param>
    public FrmKullaniciDetay(KullaniciServisi kullaniciServisi, SakinServisi sakinServisi, Kullanici? mevcut)
    {
        InitializeComponent();
        _kullaniciServisi = kullaniciServisi;
        _sakinServisi = sakinServisi;
        _mevcut = mevcut;
        Text = mevcut is null ? "Yeni Hesap" : "Hesap Düzenle";
    }

    protected override void VerileriYukle()
    {
        lueSakin.Doldur(_sakinServisi.Ara(null, null, null)
            .Where(s => s.Aktif || s.Id == _mevcut?.BagliSakinId)
            .ToList());
        cmbRol.Doldur(EnumYardimcisi.Secenekler<KullaniciRolu>());
        cmbRol.DegeriSec(_mevcut?.Rol ?? KullaniciRolu.Sakin);
        if (_mevcut is null)
            return;

        cmbRol.Enabled = false; // Rol, nesnenin sınıfını belirlediği için sonradan değiştirilemez.
        txtKullaniciAdi.Text = _mevcut.KullaniciAdi;
        chkAktif.Checked = _mevcut.Aktif;
        if (_mevcut.BagliSakinId is int sakinId)
            lueSakin.EditValue = sakinId;

        // Mevcut hesabın parolası "Parola Sıfırla" ile değiştirilir.
        txtParola.Enabled = false;
        lblParola.Text = "Parola (listeden \"Parola Sıfırla\" ile değişir)";
    }

    private bool SakinHesabiMi => cmbRol.SeciliDeger<KullaniciRolu>() == KullaniciRolu.Sakin;

    private void cmbRol_SelectedIndexChanged(object sender, EventArgs e) => lueSakin.Enabled = SakinHesabiMi;

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Kullanıcı adı" => txtKullaniciAdi,
        "Parola" => txtParola,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() =>
        {
            Kullanici kullanici = _mevcut ?? (SakinHesabiMi ? new SakinKullanici() : new YoneticiKullanici());
            kullanici.KullaniciAdi = txtKullaniciAdi.Text;
            kullanici.Aktif = chkAktif.Checked;
            if (kullanici is SakinKullanici sakinHesabi)
                sakinHesabi.SakinId = lueSakin.SeciliId() ?? 0;
            if (_mevcut is null)
                kullanici.ParolaBelirle(txtParola.Text);
            _kullaniciServisi.Kaydet(kullanici);
        });
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
