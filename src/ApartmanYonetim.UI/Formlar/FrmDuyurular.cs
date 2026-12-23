using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;
using DevExpress.XtraGrid.Views.Base;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Duyuru listesi. Yönetici düzenleyebilir, sakin yalnızca okur.</summary>
public partial class FrmDuyurular : FrmTaban
{
    private readonly DuyuruServisi _duyuruServisi;

    public FrmDuyurular(DuyuruServisi duyuruServisi, Kullanici kullanici)
    {
        InitializeComponent();
        _duyuruServisi = duyuruServisi;
        Tema.TabloyuHazirla(gvDuyurular);

        if (!kullanici.DuyuruYonetebilir)
        {
            btnYeni.Visible = btnDuzenle.Visible = btnSil.Visible = false;
            grdDuyurular.Height = btnYeni.Bottom - grdDuyurular.Top;
        }
    }

    protected override void VerileriYukle()
    {
        grdDuyurular.DataSource = _duyuruServisi.Listele();
        SeciliyiGoster();
    }

    private void SeciliyiGoster()
    {
        var duyuru = gvDuyurular.GetFocusedRow() as Duyuru;
        lblSeciliBaslik.Text = duyuru?.Baslik ?? "Henüz duyuru yok";
        lblSeciliTarih.Text = duyuru is null ? "" : Bicim.Tarih(duyuru.Tarih) + (duyuru.Onemli ? "  |  Önemli" : "");
        mmoIcerik.Text = duyuru?.Icerik ?? "";
    }

    private void gvDuyurular_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) => SeciliyiGoster();

    private void btnYeni_Click(object sender, EventArgs e) => PencereAc(new FrmDuyuruDetay(_duyuruServisi, new Duyuru()));

    private void btnDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(gvDuyurular, out Duyuru? duyuru))
            PencereAc(new FrmDuyuruDetay(_duyuruServisi, duyuru));
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(gvDuyurular, out Duyuru? duyuru) && Onayla($"\"{duyuru.Baslik}\" duyurusu silinsin mi?")
            && Dene(() => _duyuruServisi.Sil(duyuru.Id)))
            Dene(VerileriYukle);
    }
}
