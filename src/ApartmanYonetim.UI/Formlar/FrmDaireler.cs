using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Blok ve dairelerin listelendiği, eklendiği, düzenlendiği ve silindiği form.</summary>
public partial class FrmDaireler : FrmTaban
{
    private readonly DaireServisi _daireServisi;

    public FrmDaireler(DaireServisi daireServisi)
    {
        InitializeComponent();
        _daireServisi = daireServisi;
        Tema.TabloyuHazirla(dgvBloklar);
        Tema.TabloyuHazirla(dgvDaireler);
    }

    private Blok? SeciliBlok => dgvBloklar.CurrentRow?.DataBoundItem as Blok;

    protected override void VerileriYukle()
    {
        int seciliSatir = dgvBloklar.CurrentRow?.Index ?? 0;
        List<Blok> bloklar = _daireServisi.BloklariListele();
        dgvBloklar.DataSource = bloklar;
        if (seciliSatir < bloklar.Count)
            dgvBloklar.CurrentCell = dgvBloklar.Rows[seciliSatir].Cells[0];
        DaireleriGoster();
    }

    private void DaireleriGoster()
    {
        bool tumu = chkTumBloklar.Checked || SeciliBlok is null;
        dgvDaireler.DataSource = _daireServisi.DaireleriListele(tumu ? null : SeciliBlok!.Id);
        lblDaireler.Text = tumu ? "Daireler - Tüm bloklar" : $"Daireler - {SeciliBlok!.Ad}";
    }

    private void dgvBloklar_SelectionChanged(object sender, EventArgs e) => Dene(DaireleriGoster);

    private void chkTumBloklar_CheckedChanged(object sender, EventArgs e) => Dene(DaireleriGoster);

    private void btnBlokEkle_Click(object sender, EventArgs e)
        => PencereAc(new FrmBlokDetay(_daireServisi, new Blok()));

    private void btnBlokDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvBloklar, out Blok? blok))
            PencereAc(new FrmBlokDetay(_daireServisi, blok));
    }

    private void btnBlokSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvBloklar, out Blok? blok) && Onayla($"{blok.Ad} silinsin mi?")
            && Dene(() => _daireServisi.BlokSil(blok.Id)))
            Dene(VerileriYukle);
    }

    private void btnDaireEkle_Click(object sender, EventArgs e)
    {
        if (SeciliBlok is null)
            Uyar("Önce bir blok ekleyiniz.");
        else
            PencereAc(new FrmDaireDetay(_daireServisi, new Daire { BlokId = SeciliBlok.Id }));
    }

    private void btnDaireDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvDaireler, out Daire? daire))
            PencereAc(new FrmDaireDetay(_daireServisi, daire));
    }

    private void dgvDaireler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            btnDaireDuzenle_Click(sender, e);
    }

    private void btnDaireSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvDaireler, out Daire? daire) && Onayla($"{daire.Etiket} silinsin mi?")
            && Dene(() => _daireServisi.DaireSil(daire.Id)))
            Dene(VerileriYukle);
    }
}
