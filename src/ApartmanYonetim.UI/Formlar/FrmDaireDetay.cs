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
        cmbBlok.Doldur(_daireServisi.BloklariListele().Select(b => new Secenek<int>(b.Id, b.Ad)));
        cmbTip.Items.AddRange(Daire.Tipler.ToArray());

        // "Dolu" durumu sakin kaydıyla belirlenir; elle yalnızca Boş / Tadilatta seçilebilir.
        bool dolu = _daire.Durum == DaireDurumu.Dolu;
        cmbDurum.Doldur(EnumYardimcisi.Secenekler<DaireDurumu>()
            .Where(s => dolu == (s.Deger == DaireDurumu.Dolu)));
        cmbDurum.Enabled = !dolu;

        cmbBlok.DegeriSec(_daire.BlokId);
        cmbTip.SelectedItem = _daire.Tip;
        cmbDurum.DegeriSec(_daire.Durum);
        nudNo.Value = _daire.No;
        nudKat.Value = _daire.Kat;
        nudMetrekare.Value = _daire.Metrekare;
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() =>
        {
            _daire.BlokId = cmbBlok.SeciliDeger<int>() ?? 0;
            _daire.No = (int)nudNo.Value;
            _daire.Kat = (int)nudKat.Value;
            _daire.Tip = cmbTip.Text;
            _daire.Metrekare = (int)nudMetrekare.Value;
            if (cmbDurum.Enabled) // Dolu dairede durum seçilemez.
                _daire.TadilatBelirle(cmbDurum.SeciliDeger<DaireDurumu>() == DaireDurumu.Tadilatta);
            _daireServisi.DaireKaydet(_daire);
        });
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
