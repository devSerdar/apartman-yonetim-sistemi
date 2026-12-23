using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Seçilen dairenin borçlarını tahsil etme ve makbuz oluşturma formu.</summary>
public partial class FrmTahsilat : FrmTaban
{
    private const int MakbuzSayisi = 50;

    private readonly TahsilatServisi _tahsilatServisi;
    private readonly AidatServisi _aidatServisi;
    private readonly RaporServisi _raporServisi;

    public FrmTahsilat(TahsilatServisi tahsilatServisi, AidatServisi aidatServisi,
        DaireServisi daireServisi, RaporServisi raporServisi)
    {
        InitializeComponent();
        _tahsilatServisi = tahsilatServisi;
        _aidatServisi = aidatServisi;
        _raporServisi = raporServisi;
        Tema.TabloyuHazirla(dgvBorclar);
        Tema.TabloyuHazirla(dgvMakbuzlar);

        dtpTarih.MinDate = Donem.EnErkenTarih;
        dtpTarih.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
        cmbYontem.Doldur(EnumYardimcisi.Secenekler<OdemeYontemi>());
        cmbDaire.Doldur(daireServisi.DaireleriListele().Select(d => new Secenek<int>(d.Id, d.Etiket)));

        // Form, varsa borcu olan bir daireyle açılır.
        BorcSatiri? ilkBorc = aidatServisi.Listele(new AidatFiltresi { Odendi = false }, DateTime.Today).FirstOrDefault();
        if (ilkBorc is not null)
            DaireSec(ilkBorc.Aidat.DaireId);
    }

    protected override void VerileriYukle()
    {
        BorclariGoster();
        dgvMakbuzlar.DataSource = _tahsilatServisi.SonOdemeler(MakbuzSayisi);
    }

    /// <summary>Dışarıdan belirli bir dairenin borçlarını açmak için kullanılır.</summary>
    public void DaireSec(int daireId) => cmbDaire.DegeriSec(daireId);

    private void BorclariGoster()
    {
        List<BorcSatiri> borclar = cmbDaire.SeciliDeger<int>() is int daireId
            ? _aidatServisi.DaireninBorclari(daireId, dtpTarih.Value)
            : [];
        dgvBorclar.DataSource = borclar;
        lblBorclar.Text = borclar.Count == 0 ? "Bu dairenin borcu yok" : $"Ödenmemiş borçlar ({borclar.Count})";
        ToplamiGuncelle();
    }

    /// <summary>Tablo her bağlandığında birlikte tahsil edilebilecek borçlar seçili gelir.</summary>
    private void dgvBorclar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        List<BorcSatiri> secilecekler = TahsilatServisi.VarsayilanSecim(
            dgvBorclar.DataSource as List<BorcSatiri> ?? []);
        foreach (DataGridViewRow satir in dgvBorclar.Rows)
            satir.Cells[colSec.Index].Value = secilecekler.Contains(satir.DataBoundItem);
        ToplamiGuncelle();
    }

    private List<BorcSatiri> SecilenBorclar() => dgvBorclar.Rows.Cast<DataGridViewRow>()
        .Where(satir => satir.Cells[colSec.Index].Value is true)
        .Select(satir => (BorcSatiri)satir.DataBoundItem!)
        .ToList();

    private void ToplamiGuncelle()
    {
        decimal toplam = SecilenBorclar().Sum(b => b.Toplam);
        lblToplam.Text = Bicim.Para(toplam);
        nudTutar.Value = toplam;
        btnTahsilEt.Enabled = toplam > 0;
    }

    private void cmbDaire_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            Dene(BorclariGoster);
    }

    /// <summary>Gecikme bedeli ödeme tarihine bağlı olduğu için liste yeniden hesaplanır.</summary>
    private void dtpTarih_ValueChanged(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            Dene(BorclariGoster);
    }

    /// <summary>Onay kutusu değişikliğinin hücreden çıkmayı beklemeden işlenmesini sağlar.</summary>
    private void dgvBorclar_CurrentCellDirtyStateChanged(object sender, EventArgs e)
    {
        if (dgvBorclar.IsCurrentCellDirty)
            dgvBorclar.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void dgvBorclar_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex == colSec.Index)
            ToplamiGuncelle();
    }

    private void btnTahsilEt_Click(object sender, EventArgs e)
    {
        List<int> secilenler = SecilenBorclar().Select(b => b.AidatId).ToList();
        OdemeYontemi yontem = cmbYontem.SeciliDeger<OdemeYontemi>() ?? OdemeYontemi.Nakit;
        if (secilenler.Count > 0 && !Onayla($"{cmbDaire.Text} için {Bicim.Para(nudTutar.Value)} tahsil edilsin mi?"))
            return;

        Odeme? odeme = null;
        bool basarili = Dene(() => odeme = _tahsilatServisi.TahsilatYap(
            secilenler, nudTutar.Value, yontem, dtpTarih.Value, txtAciklama.Text));
        if (!basarili || odeme is null)
            return;

        txtAciklama.Clear();
        Dene(VerileriYukle);
        if (Onayla($"{odeme.MakbuzNo} numaralı makbuz oluşturuldu.\n\nPDF olarak kaydedilsin mi?"))
            Dene(() => PdfKaydedici.KaydetVeAc(this, _raporServisi.MakbuzOlustur(odeme)));
    }

    private void btnMakbuzPdf_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvMakbuzlar, out Odeme? odeme))
            Dene(() => PdfKaydedici.KaydetVeAc(this, _raporServisi.MakbuzOlustur(odeme)));
    }
}
