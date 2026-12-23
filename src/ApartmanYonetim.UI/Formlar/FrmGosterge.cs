using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Yöneticinin ana sayfası: özet kartları, son duyurular ve bekleyen talepler.</summary>
public partial class FrmGosterge : FrmTaban
{
    private const int DuyuruSayisi = 8;

    private readonly OzetServisi _ozetServisi;
    private readonly DuyuruServisi _duyuruServisi;
    private readonly TalepServisi _talepServisi;

    public FrmGosterge(OzetServisi ozetServisi, DuyuruServisi duyuruServisi, TalepServisi talepServisi)
    {
        InitializeComponent();
        _ozetServisi = ozetServisi;
        _duyuruServisi = duyuruServisi;
        _talepServisi = talepServisi;
        Tema.TabloyuHazirla(dgvDuyurular);
        Tema.TabloyuHazirla(dgvTalepler);
    }

    protected override void VerileriYukle()
    {
        GostergeOzeti ozet = _ozetServisi.OzetGetir(DateTime.Today);
        string ay = Donem.TarihtenOlustur(DateTime.Today).ToString();
        decimal oran = ozet.AyTahakkuk == 0 ? 0 : ozet.AyTahsilat / ozet.AyTahakkuk * 100;

        krtDaire.Goster(ozet.DaireSayisi.ToString(), $"{ozet.DoluDaire} dolu, {ozet.BosDaire} boş veya tadilatta");
        krtSakin.Goster(ozet.SakinSayisi.ToString(), "Ev sahibi ve kiracılar");
        krtTahakkuk.Goster(Bicim.Para(ozet.AyTahakkuk), ay);
        krtTahsilat.Goster(Bicim.Para(ozet.AyTahsilat), $"Tahsilat oranı: %{oran:0}");
        krtBorc.Goster(Bicim.Para(ozet.ToplamBorc), "Gecikme bedelleri dahil");
        krtGider.Goster(Bicim.Para(ozet.AyGider), ay);
        krtKasa.Goster(Bicim.Para(ozet.KasaBakiyesi), "Tüm tahsilatlar eksi giderler");
        krtTalep.Goster(ozet.AcikTalep.ToString(), "Açık veya işlemde");

        dgvDuyurular.DataSource = _duyuruServisi.Listele().Take(DuyuruSayisi).ToList();
        dgvTalepler.DataSource = _talepServisi.Listele().Where(t => t.Durum != TalepDurumu.Cozuldu).ToList();
    }
}
