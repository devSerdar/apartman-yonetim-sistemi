using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Ev sahibi veya kiracı ekleme ve düzenleme penceresi.</summary>
public partial class FrmSakinDetay : FrmTaban
{
    private readonly SakinServisi _sakinServisi;
    private readonly DaireServisi _daireServisi;
    private readonly Sakin? _mevcut;

    /// <param name="mevcut">Düzenlenecek sakin; yeni kayıt için null.</param>
    public FrmSakinDetay(SakinServisi sakinServisi, DaireServisi daireServisi, Sakin? mevcut)
    {
        InitializeComponent();
        _sakinServisi = sakinServisi;
        _daireServisi = daireServisi;
        _mevcut = mevcut;
        Text = mevcut is null ? "Yeni Sakin" : "Sakin Düzenle";
    }

    private SakinTipi SeciliTip => cmbTip.SeciliDeger<SakinTipi>() ?? SakinTipi.EvSahibi;

    protected override void VerileriYukle()
    {
        cmbTip.Doldur(EnumYardimcisi.Secenekler<SakinTipi>());
        lueDaire.Doldur(_daireServisi.DaireleriListele());
        dteGiris.DateTime = DateTime.Today;
        if (_mevcut is null)
            return;

        cmbTip.DegeriSec(_mevcut.Tip);
        cmbTip.Enabled = false; // Tip, nesnenin sınıfını belirlediği için sonradan değiştirilemez.
        lueDaire.EditValue = _mevcut.DaireId;
        txtAd.Text = _mevcut.Ad;
        txtSoyad.Text = _mevcut.Soyad;
        txtTelefon.Text = _mevcut.Telefon;
        txtEposta.Text = _mevcut.Eposta;
        dteGiris.DateTime = _mevcut.GirisTarihi;
        if (_mevcut is EvSahibi evSahibi)
            txtTapuNo.Text = evSahibi.TapuNo;
        else if (_mevcut is Kiraci kiraci)
            dteSozlesme.EditValue = kiraci.SozlesmeBitisTarihi;
    }

    /// <summary>Seçilen tipe göre tapu no veya sözleşme alanını gösterir.</summary>
    private void cmbTip_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool kiraci = SeciliTip == SakinTipi.Kiraci;
        lblSozlesme.Visible = dteSozlesme.Visible = kiraci;
        lblTapuNo.Visible = txtTapuNo.Visible = !kiraci;
    }

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Ad" => txtAd,
        "Soyad" => txtSoyad,
        "Telefon" => txtTelefon,
        "E-posta" => txtEposta,
        "Giriş tarihi" => dteGiris,
        "Tapu no" => txtTapuNo,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() =>
        {
            Sakin sakin = _mevcut ?? (SeciliTip == SakinTipi.Kiraci ? new Kiraci() : new EvSahibi());
            sakin.DaireId = lueDaire.SeciliId() ?? 0;
            sakin.Ad = txtAd.Text;
            sakin.Soyad = txtSoyad.Text;
            sakin.Telefon = txtTelefon.Text;
            sakin.Eposta = txtEposta.Text;
            sakin.GirisTarihi = dteGiris.DateTime;
            if (sakin is EvSahibi evSahibi)
                evSahibi.TapuNo = txtTapuNo.Text;
            else if (sakin is Kiraci kiraci)
                kiraci.SozlesmeBitisTarihi = (dteSozlesme.EditValue as DateTime?)?.Date;
            _sakinServisi.Kaydet(sakin);
        });
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
