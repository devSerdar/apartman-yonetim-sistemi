using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Aidat borçlarının listelendiği form; toplu tahakkuk ve ayarlar da buradan açılır.</summary>
public partial class FrmAidatlar : FrmTaban
{
    private readonly AidatServisi _aidatServisi;

    public FrmAidatlar(AidatServisi aidatServisi, DaireServisi daireServisi)
    {
        InitializeComponent();
        _aidatServisi = aidatServisi;
        Tema.TabloyuHazirla(dgvAidatlar);
        cmbBlok.Doldur(daireServisi.BloklariListele().Select(b => new Secenek<int>(b.Id, b.Ad)), "Tümü");
        cmbDurum.Doldur([new Secenek<bool>(false, "Borcu kalan"), new Secenek<bool>(true, "Ödenmiş")], "Tümü");
        DonemleriDoldur();
    }

    private void DonemleriDoldur()
        => cmbDonem.Doldur(_aidatServisi.DonemleriListele().Select(d => new Secenek<Donem>(d, d.ToString())), "Tümü");

    protected override void VerileriYukle()
    {
        var filtre = new AidatFiltresi
        {
            Donem = cmbDonem.SeciliDeger<Donem>(),
            BlokId = cmbBlok.SeciliDeger<int>(),
            Odendi = cmbDurum.SeciliDeger<bool>()
        };
        List<BorcSatiri> satirlar = _aidatServisi.Listele(filtre, DateTime.Today);
        dgvAidatlar.DataSource = satirlar;
        lblOzet.Text = $"{satirlar.Count} kayıt   |   Aidat: {Bicim.Para(satirlar.Sum(s => s.Tutar))}   |   " +
            $"Ödenen: {Bicim.Para(satirlar.Sum(s => s.Odenen))}   |   Gecikme: {Bicim.Para(satirlar.Sum(s => s.Gecikme))}   |   " +
            $"Toplam borç: {Bicim.Para(satirlar.Sum(s => s.Toplam))}";
    }

    private void Filtre_Degisti(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            Dene(VerileriYukle);
    }

    private void btnTahakkuk_Click(object sender, EventArgs e)
    {
        using var pencere = new FrmTahakkuk(_aidatServisi);
        if (pencere.ShowDialog(this) != DialogResult.OK || pencere.Sonuc is not TahakkukSonucu sonuc)
            return;

        DonemleriDoldur();
        cmbDonem.DegeriSec(sonuc.Donem);
        string atlanan = sonuc.Atlanan > 0 ? $"\n{sonuc.Atlanan} dairenin bu döneme ait borcu zaten vardı, atlandı." : "";
        Bilgilendir($"{sonuc.Donem} için {sonuc.Eklenen} daireye toplam {Bicim.Para(sonuc.ToplamTutar)} aidat yazıldı.{atlanan}");
    }

    private void btnAyarlar_Click(object sender, EventArgs e) => PencereAc(new FrmAyarlar(_aidatServisi));

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvAidatlar, out BorcSatiri? satir)
            && Onayla($"{satir.DaireEtiketi} dairesinin {satir.DonemAdi} aidat borcu silinsin mi?")
            && Dene(() => _aidatServisi.Sil(satir.AidatId)))
            Dene(VerileriYukle);
    }

    private void dgvAidatlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == colDurum.Index && dgvAidatlar.Rows[e.RowIndex].DataBoundItem is BorcSatiri satir)
            e.CellStyle!.ForeColor = e.CellStyle.SelectionForeColor = DurumRengi(satir);
    }

    /// <summary>Ödenmiş yeşil, gecikmiş kırmızı, bekleyen turuncu gösterilir.</summary>
    internal static Color DurumRengi(BorcSatiri satir)
    {
        if (satir.Aidat.Durum == OdemeDurumu.Odendi)
            return Tema.Vurgu;
        return satir.Gecikti ? Tema.Uyari : Tema.Bekliyor;
    }
}
