using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;
using DevExpress.Data;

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
        Tema.TabloyuHazirla(gvBorclar);
        Tema.TabloyuHazirla(gvMakbuzlar);

        dteTarih.Properties.MinValue = Donem.EnErkenTarih;
        dteTarih.Properties.MaxValue = DateTime.Today.AddDays(1).AddSeconds(-1);
        dteTarih.DateTime = DateTime.Today;
        cmbYontem.Doldur(EnumYardimcisi.Secenekler<OdemeYontemi>());
        lueDaire.Doldur(daireServisi.DaireleriListele());

        // Form, varsa borcu olan bir daireyle açılır.
        BorcSatiri? ilkBorc = aidatServisi.Listele(new AidatFiltresi { Odendi = false }, DateTime.Today).FirstOrDefault();
        if (ilkBorc is not null)
            DaireSec(ilkBorc.Aidat.DaireId);
    }

    protected override void VerileriYukle()
    {
        BorclariGoster();
        grdMakbuzlar.DataSource = _tahsilatServisi.SonOdemeler(MakbuzSayisi);
    }

    /// <summary>Dışarıdan belirli bir dairenin borçlarını açmak için kullanılır.</summary>
    public void DaireSec(int daireId) => lueDaire.EditValue = daireId;

    private void BorclariGoster()
    {
        List<BorcSatiri> borclar = lueDaire.SeciliId() is int daireId
            ? _aidatServisi.DaireninBorclari(daireId, dteTarih.DateTime)
            : [];
        grdBorclar.DataSource = borclar;
        VarsayilanlariIsaretle(borclar);
        grpBorclar.Text = borclar.Count == 0 ? "Bu dairenin borcu yok" : $"Ödenmemiş borçlar ({borclar.Count})";
        ToplamiGuncelle();
    }

    /// <summary>Tablo her dolduğunda birlikte tahsil edilebilecek borçlar işaretli gelir.</summary>
    private void VarsayilanlariIsaretle(List<BorcSatiri> borclar)
    {
        List<BorcSatiri> secilecekler = TahsilatServisi.VarsayilanSecim(borclar);
        gvBorclar.BeginSelection();
        gvBorclar.ClearSelection();
        for (int satir = 0; satir < gvBorclar.DataRowCount; satir++)
        {
            if (gvBorclar.GetRow(satir) is BorcSatiri borc && secilecekler.Contains(borc))
                gvBorclar.SelectRow(satir);
        }
        gvBorclar.EndSelection();
    }

    private List<BorcSatiri> SecilenBorclar() => gvBorclar.GetSelectedRows()
        .Select(satir => gvBorclar.GetRow(satir))
        .OfType<BorcSatiri>()
        .ToList();

    private void ToplamiGuncelle()
    {
        decimal toplam = SecilenBorclar().Sum(b => b.Toplam);
        lblToplam.Text = Bicim.Para(toplam);
        spnTutar.Value = toplam;
        btnTahsilEt.Enabled = toplam > 0;
    }

    private void lueDaire_EditValueChanged(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            Dene(BorclariGoster);
    }

    /// <summary>Gecikme bedeli ödeme tarihine bağlı olduğu için liste yeniden hesaplanır.</summary>
    private void dteTarih_EditValueChanged(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            Dene(BorclariGoster);
    }

    /// <summary>Satır başındaki onay kutuları değiştikçe seçilen toplam yeniden hesaplanır.</summary>
    private void gvBorclar_SelectionChanged(object sender, SelectionChangedEventArgs e) => ToplamiGuncelle();

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Ödeme tutarı" => spnTutar,
        "Tarih" => dteTarih,
        "Açıklama" => txtAciklama,
        _ => null
    };

    private void btnTahsilEt_Click(object sender, EventArgs e)
    {
        List<int> secilenler = SecilenBorclar().Select(b => b.AidatId).ToList();
        OdemeYontemi yontem = cmbYontem.SeciliDeger<OdemeYontemi>() ?? OdemeYontemi.Nakit;
        if (secilenler.Count > 0 && !Onayla($"{lueDaire.Text} için {Bicim.Para(spnTutar.Value)} tahsil edilsin mi?"))
            return;

        Odeme? odeme = null;
        bool basarili = Dene(() => odeme = _tahsilatServisi.TahsilatYap(
            secilenler, spnTutar.Value, yontem, dteTarih.DateTime, txtAciklama.Text));
        if (!basarili || odeme is null)
            return;

        txtAciklama.Text = "";
        Dene(VerileriYukle);
        if (Onayla($"{odeme.MakbuzNo} numaralı makbuz oluşturuldu.\n\nPDF olarak kaydedilsin mi?"))
            Dene(() => PdfKaydedici.KaydetVeAc(this, _raporServisi.MakbuzOlustur(odeme)));
    }

    private void btnMakbuzPdf_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(gvMakbuzlar, out Odeme? odeme))
            Dene(() => PdfKaydedici.KaydetVeAc(this, _raporServisi.MakbuzOlustur(odeme)));
    }
}
