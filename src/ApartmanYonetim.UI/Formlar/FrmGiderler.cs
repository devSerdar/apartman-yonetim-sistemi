using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Apartman giderlerinin listelendiği ve düzenlendiği form.</summary>
public partial class FrmGiderler : FrmTaban
{
    private readonly GiderServisi _giderServisi;

    public FrmGiderler(GiderServisi giderServisi)
    {
        InitializeComponent();
        _giderServisi = giderServisi;
        Tema.TabloyuHazirla(dgvGiderler);
        cmbDonem.Doldur(giderServisi.DonemleriListele().Select(d => new Secenek<Donem>(d, d.ToString())), "Tümü");
        cmbKategori.Doldur(EnumYardimcisi.Secenekler<GiderKategorisi>(), "Tümü");
    }

    protected override void VerileriYukle()
    {
        List<Gider> giderler = _giderServisi.Listele(cmbDonem.SeciliDeger<Donem>(), cmbKategori.SeciliDeger<GiderKategorisi>());
        dgvGiderler.DataSource = giderler;
        lblOzet.Text = $"{giderler.Count} kayıt   |   Toplam: {Bicim.Para(giderler.Sum(g => g.Tutar))}";
    }

    private void Filtre_Degisti(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            Dene(VerileriYukle);
    }

    private void btnYeni_Click(object sender, EventArgs e) => PencereAc(new FrmGiderDetay(_giderServisi, new Gider()));

    private void btnDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvGiderler, out Gider? gider))
            PencereAc(new FrmGiderDetay(_giderServisi, gider));
    }

    private void dgvGiderler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            btnDuzenle_Click(sender, e);
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvGiderler, out Gider? gider)
            && Onayla($"{Bicim.Tarih(gider.Tarih)} tarihli {Bicim.Para(gider.Tutar)} tutarındaki gider silinsin mi?")
            && Dene(() => _giderServisi.Sil(gider.Id)))
            Dene(VerileriYukle);
    }
}
