using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Yöneticinin talebin durumunu değiştirip yanıt yazdığı pencere.</summary>
public partial class FrmTalepYanit : FrmTaban
{
    private readonly TalepServisi _talepServisi;
    private readonly Talep _talep;

    public FrmTalepYanit(TalepServisi talepServisi, Talep talep)
    {
        InitializeComponent();
        _talepServisi = talepServisi;
        _talep = talep;
    }

    protected override void VerileriYukle()
    {
        lblKonu.Text = _talep.Baslik;
        lblGonderen.Text = $"{_talep.SakinAdi}, {_talep.DaireEtiketi}  |  {Bicim.Tarih(_talep.Tarih)}  |  {_talep.TurAdi}";
        mmoTalep.Text = _talep.Aciklama;
        cmbDurum.Doldur(EnumYardimcisi.Secenekler<TalepDurumu>());
        cmbDurum.DegeriSec(_talep.Durum);
        txtYanit.Text = _talep.Yanit;
    }

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Yanıt" => txtYanit,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        TalepDurumu durum = cmbDurum.SeciliDeger<TalepDurumu>() ?? _talep.Durum;
        if (Dene(() => _talepServisi.Yanitla(_talep.Id, durum, txtYanit.Text, DateTime.Now)))
            DialogResult = DialogResult.OK;
    }
}
