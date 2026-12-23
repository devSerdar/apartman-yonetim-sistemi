using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Duyuru listesi. Yönetici düzenleyebilir, sakin yalnızca okur.</summary>
public partial class FrmDuyurular : FrmTaban
{
    private readonly DuyuruServisi _duyuruServisi;

    public FrmDuyurular(DuyuruServisi duyuruServisi, Kullanici kullanici)
    {
        InitializeComponent();
        _duyuruServisi = duyuruServisi;
        Tema.TabloyuHazirla(dgvDuyurular);

        if (kullanici.Rol != KullaniciRolu.Yonetici)
        {
            btnYeni.Visible = btnDuzenle.Visible = btnSil.Visible = false;
            dgvDuyurular.Height = btnYeni.Bottom - dgvDuyurular.Top;
        }
    }

    protected override void VerileriYukle()
    {
        dgvDuyurular.DataSource = _duyuruServisi.Listele();
        SeciliyiGoster();
    }

    private void SeciliyiGoster()
    {
        var duyuru = dgvDuyurular.CurrentRow?.DataBoundItem as Duyuru;
        lblSeciliBaslik.Text = duyuru?.Baslik ?? "Henüz duyuru yok";
        lblSeciliTarih.Text = duyuru is null ? "" : Bicim.Tarih(duyuru.Tarih) + (duyuru.Onemli ? "  |  Önemli" : "");
        rtbIcerik.Text = duyuru?.Icerik ?? "";
    }

    private void dgvDuyurular_SelectionChanged(object sender, EventArgs e) => SeciliyiGoster();

    private void btnYeni_Click(object sender, EventArgs e) => PencereAc(new FrmDuyuruDetay(_duyuruServisi, new Duyuru()));

    private void btnDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvDuyurular, out Duyuru? duyuru))
            PencereAc(new FrmDuyuruDetay(_duyuruServisi, duyuru));
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvDuyurular, out Duyuru? duyuru) && Onayla($"\"{duyuru.Baslik}\" duyurusu silinsin mi?")
            && Dene(() => _duyuruServisi.Sil(duyuru.Id)))
            Dene(VerileriYukle);
    }
}
