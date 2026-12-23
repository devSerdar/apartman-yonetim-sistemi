using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Kullanıcı hesaplarının yönetildiği form.</summary>
public partial class FrmKullanicilar : FrmTaban
{
    private readonly KullaniciServisi _kullaniciServisi;
    private readonly SakinServisi _sakinServisi;
    private readonly Kullanici _oturumdaki;

    public FrmKullanicilar(KullaniciServisi kullaniciServisi, SakinServisi sakinServisi, Kullanici oturumdaki)
    {
        InitializeComponent();
        _kullaniciServisi = kullaniciServisi;
        _sakinServisi = sakinServisi;
        _oturumdaki = oturumdaki;
        Tema.TabloyuHazirla(dgvKullanicilar);
    }

    protected override void VerileriYukle() => dgvKullanicilar.DataSource = _kullaniciServisi.Listele();

    private void btnYeni_Click(object sender, EventArgs e)
        => PencereAc(new FrmKullaniciDetay(_kullaniciServisi, _sakinServisi, null));

    private void btnDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvKullanicilar, out Kullanici? kullanici))
            PencereAc(new FrmKullaniciDetay(_kullaniciServisi, _sakinServisi, kullanici));
    }

    private void dgvKullanicilar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            btnDuzenle_Click(sender, e);
    }

    private void btnParola_Click(object sender, EventArgs e)
    {
        if (!SeciliyiAl(dgvKullanicilar, out Kullanici? kullanici))
            return;
        using var pencere = new FrmParola(_kullaniciServisi, kullanici, eskiParolaIste: false);
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;
        Dene(VerileriYukle);
        Bilgilendir($"{kullanici.KullaniciAdi} hesabının parolası yenilendi.");
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvKullanicilar, out Kullanici? kullanici)
            && Onayla($"{kullanici.KullaniciAdi} hesabı silinsin mi?")
            && Dene(() => _kullaniciServisi.Sil(kullanici.Id, _oturumdaki.Id)))
            Dene(VerileriYukle);
    }
}
