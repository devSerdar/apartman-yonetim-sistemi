using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Sakin arama, ekleme, düzenleme, taşındı işaretleme, geri alma ve silme formu.</summary>
public partial class FrmSakinler : FrmTaban
{
    private readonly SakinServisi _sakinServisi;
    private readonly DaireServisi _daireServisi;

    public FrmSakinler(SakinServisi sakinServisi, DaireServisi daireServisi)
    {
        InitializeComponent();
        _sakinServisi = sakinServisi;
        _daireServisi = daireServisi;
        Tema.TabloyuHazirla(dgvSakinler);
        cmbTip.Doldur(EnumYardimcisi.Secenekler<SakinTipi>(), "Tümü");
        cmbDurum.Doldur([new Secenek<bool>(true, "Aktif"), new Secenek<bool>(false, "Taşındı")], "Tümü");
        cmbDurum.DegeriSec(true);
    }

    protected override void VerileriYukle()
    {
        List<Sakin> sakinler = _sakinServisi.Ara(txtAra.Text, cmbTip.SeciliDeger<SakinTipi>(), cmbDurum.SeciliDeger<bool>());
        dgvSakinler.DataSource = sakinler;
        lblOzet.Text = $"{sakinler.Count} kayıt";
    }

    private void Filtre_Degisti(object sender, EventArgs e)
    {
        // Kurucu metot listeleri doldururken de tetiklenir; form açılmadan veri okunmaz.
        if (IsHandleCreated)
            Dene(VerileriYukle);
    }

    private void btnYeni_Click(object sender, EventArgs e)
        => PencereAc(new FrmSakinDetay(_sakinServisi, _daireServisi, null));

    private void btnDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvSakinler, out Sakin? sakin))
            PencereAc(new FrmSakinDetay(_sakinServisi, _daireServisi, sakin));
    }

    private void dgvSakinler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            btnDuzenle_Click(sender, e);
    }

    private void btnTasindi_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvSakinler, out Sakin? sakin)
            && Onayla($"{sakin.AdSoyad} bugünün tarihiyle taşındı olarak işaretlensin mi?\n\nBorç ve ödeme geçmişi korunur.")
            && Dene(() => _sakinServisi.TasindiYap(sakin.Id, DateTime.Today)))
            Dene(VerileriYukle);
    }

    private void btnGeriAl_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvSakinler, out Sakin? sakin)
            && Onayla($"{sakin.AdSoyad} yeniden {sakin.DaireEtiketi} dairesinde oturuyor olarak işaretlensin mi?")
            && Dene(() => _sakinServisi.TasindiGeriAl(sakin.Id)))
            Dene(VerileriYukle);
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvSakinler, out Sakin? sakin) && Onayla($"{sakin.AdSoyad} kaydı silinsin mi?")
            && Dene(() => _sakinServisi.Sil(sakin.Id)))
            Dene(VerileriYukle);
    }
}
