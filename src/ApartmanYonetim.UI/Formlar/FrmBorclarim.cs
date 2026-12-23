using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Sakinin ana sayfası: kendi borçları, ödeme geçmişi ve makbuzları.</summary>
public partial class FrmBorclarim : FrmTaban
{
    private readonly AidatServisi _aidatServisi;
    private readonly TahsilatServisi _tahsilatServisi;
    private readonly RaporServisi _raporServisi;
    private readonly int _sakinId;

    public FrmBorclarim(AidatServisi aidatServisi, TahsilatServisi tahsilatServisi,
        RaporServisi raporServisi, SakinKullanici kullanici)
    {
        InitializeComponent();
        _aidatServisi = aidatServisi;
        _tahsilatServisi = tahsilatServisi;
        _raporServisi = raporServisi;
        _sakinId = kullanici.SakinId;
        Tema.TabloyuHazirla(dgvAidatlar);
        Tema.TabloyuHazirla(dgvOdemeler);
    }

    protected override void VerileriYukle()
    {
        List<BorcSatiri> aidatlar = _aidatServisi.Listele(new AidatFiltresi { SakinId = _sakinId }, DateTime.Today);
        List<BorcSatiri> borclar = aidatlar.Where(a => a.Aidat.Durum != OdemeDurumu.Odendi).ToList();
        List<Odeme> odemeler = _tahsilatServisi.SakininOdemeleri(_sakinId);

        krtBorc.Goster(Bicim.Para(borclar.Sum(b => b.Toplam)),
            borclar.Count == 0 ? "Ödenmemiş aidatınız yok" : $"{borclar.Count} aya ait borç");
        krtGecikme.Goster(Bicim.Para(borclar.Sum(b => b.Gecikme)),
            $"{borclar.Count(b => b.Gecikti)} gecikmiş aidat");
        if (odemeler.Count > 0)
            krtSonOdeme.Goster(Bicim.Para(odemeler[0].Tutar), $"{Bicim.Tarih(odemeler[0].Tarih)}, {odemeler[0].YontemAdi}");
        else
            krtSonOdeme.Goster("-", "Henüz ödeme yok");

        dgvAidatlar.DataSource = chkSadeceBorc.Checked ? borclar : aidatlar;
        dgvOdemeler.DataSource = odemeler;
    }

    private void chkSadeceBorc_CheckedChanged(object sender, EventArgs e) => Dene(VerileriYukle);

    private void dgvAidatlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == colDurum.Index && dgvAidatlar.Rows[e.RowIndex].DataBoundItem is BorcSatiri satir)
            e.CellStyle!.ForeColor = e.CellStyle.SelectionForeColor = FrmAidatlar.DurumRengi(satir);
    }

    private void btnMakbuzPdf_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvOdemeler, out Odeme? odeme))
            Dene(() => PdfKaydedici.KaydetVeAc(this, _raporServisi.MakbuzOlustur(odeme)));
    }
}
