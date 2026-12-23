using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Daire ekleme ve düzenleme penceresi.</summary>
public partial class FrmDaireDetay : FrmTaban
{
    private readonly DaireServisi _daireServisi;
    private readonly Daire _daire;

    public FrmDaireDetay(DaireServisi daireServisi, Daire daire)
    {
        InitializeComponent();
        _daireServisi = daireServisi;
        _daire = daire;
        Text = daire.YeniMi ? "Yeni Daire" : "Daire Düzenle";
    }

    protected override void VerileriYukle()
    {
        lueBlok.Doldur(_daireServisi.BloklariListele());
        cmbTip.Properties.Items.AddRange(Daire.Tipler.ToArray());

        // "Dolu" durumu sakin kaydıyla belirlenir; elle yalnızca Boş / Tadilatta seçilebilir.
        bool dolu = _daire.Durum == DaireDurumu.Dolu;
        cmbDurum.Doldur(EnumYardimcisi.Secenekler<DaireDurumu>()
            .Where(s => dolu == (s.Deger == DaireDurumu.Dolu)));
        cmbDurum.Enabled = !dolu;

        lueBlok.EditValue = _daire.BlokId;
        cmbTip.SelectedItem = _daire.Tip;
        cmbDurum.DegeriSec(_daire.Durum);
        spnNo.Value = _daire.No;
        spnKat.Value = _daire.Kat;
        spnMetrekare.Value = _daire.Metrekare;
    }

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Daire no" => spnNo,
        "Kat" => spnKat,
        "Daire tipi" => cmbTip,
        "Metrekare" => spnMetrekare,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() =>
        {
            _daire.BlokId = lueBlok.SeciliId() ?? 0;
            _daire.No = (int)spnNo.Value;
            _daire.Kat = (int)spnKat.Value;
            _daire.Tip = cmbTip.Text;
            _daire.Metrekare = (int)spnMetrekare.Value;
            if (cmbDurum.Enabled) // Dolu dairede durum seçilemez.
                _daire.TadilatBelirle(cmbDurum.SeciliDeger<DaireDurumu>() == DaireDurumu.Tadilatta);
            _daireServisi.DaireKaydet(_daire);
        });
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
