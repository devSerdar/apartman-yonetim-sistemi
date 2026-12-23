using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.UI.Yardimcilar;
using DevExpress.XtraGrid.Views.Base;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Blok ve dairelerin listelendiği, eklendiği, düzenlendiği ve silindiği form.</summary>
public partial class FrmDaireler : FrmTaban
{
    private readonly DaireServisi _daireServisi;

    public FrmDaireler(DaireServisi daireServisi)
    {
        InitializeComponent();
        _daireServisi = daireServisi;
        Tema.TabloyuHazirla(gvBloklar);
        Tema.TabloyuHazirla(gvDaireler);
    }

    private Blok? SeciliBlok => gvBloklar.GetFocusedRow() as Blok;

    protected override void VerileriYukle()
    {
        int seciliSatir = gvBloklar.FocusedRowHandle;
        List<Blok> bloklar = _daireServisi.BloklariListele();
        grdBloklar.DataSource = bloklar;
        if (seciliSatir >= 0 && seciliSatir < bloklar.Count)
            gvBloklar.FocusedRowHandle = seciliSatir;
        DaireleriGoster();
    }

    private void DaireleriGoster()
    {
        bool tumu = chkTumBloklar.Checked || SeciliBlok is null;
        grdDaireler.DataSource = _daireServisi.DaireleriListele(tumu ? null : SeciliBlok!.Id);
        // Grup başlığında tek "&" kısayol işareti sayıldığı için iki kez yazılır.
        grpDaireler.Text = tumu ? "Daireler - Tüm bloklar" : $"Daireler - {SeciliBlok!.Ad.Replace("&", "&&")}";
    }

    private void gvBloklar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) => Dene(DaireleriGoster);

    private void chkTumBloklar_CheckedChanged(object sender, EventArgs e) => Dene(DaireleriGoster);

    private void btnBlokEkle_Click(object sender, EventArgs e)
        => PencereAc(new FrmBlokDetay(_daireServisi, new Blok()));

    private void btnBlokDuzenle_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(gvBloklar, out Blok? blok))
            PencereAc(new FrmBlokDetay(_daireServisi, blok));
    }

    private void btnBlokSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(gvBloklar, out Blok? blok) && Onayla($"{blok.Ad} silinsin mi?")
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
        if (SeciliyiAl(gvDaireler, out Daire? daire))
            PencereAc(new FrmDaireDetay(_daireServisi, daire));
    }

    private void gvDaireler_DoubleClick(object sender, EventArgs e)
    {
        if (SatiraTiklandi(sender, e))
            btnDaireDuzenle_Click(sender, e);
    }

    private void btnDaireSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(gvDaireler, out Daire? daire) && Onayla($"{daire.Etiket} silinsin mi?")
            && Dene(() => _daireServisi.DaireSil(daire.Id)))
            Dene(VerileriYukle);
    }
}
