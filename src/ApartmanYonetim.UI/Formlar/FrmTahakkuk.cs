using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Seçilen ayda oturulan tüm dairelere aidat borcu yazma penceresi.</summary>
public partial class FrmTahakkuk : FrmTaban
{
    private readonly AidatServisi _aidatServisi;

    /// <summary>İşlem başarılıysa sonucu taşır.</summary>
    public TahakkukSonucu? Sonuc { get; private set; }

    public FrmTahakkuk(AidatServisi aidatServisi)
    {
        InitializeComponent();
        _aidatServisi = aidatServisi;
    }

    protected override void VerileriYukle()
    {
        cmbAy.Doldur(Enumerable.Range(1, 12)
            .Select(ay => new Secenek<int>(ay, Bicim.Turkce.DateTimeFormat.GetMonthName(ay))));

        // Tahakkuk yapılmış son dönemden bir sonraki ay önerilir.
        List<Donem> donemler = _aidatServisi.DonemleriListele();
        Donem oneri = donemler.Count > 0 ? donemler[0].AyEkle(1) : Donem.TarihtenOlustur(DateTime.Today);
        cmbAy.DegeriSec(oneri.Ay);
        spnYil.Value = oneri.Yil;

        ApartmanAyari ayar = _aidatServisi.AyarGetir();
        lblBilgi.Text = $"Seçilen ayda oturulan her daireye {Bicim.Para(ayar.AylikAidat)} aidat yazılır. " +
            $"Son ödeme günü ayın {ayar.SonOdemeGunu}. günüdür.\r\n\r\n" +
            "Bu döneme ait borcu bulunan daireler atlanır.";
    }

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Ay" => cmbAy,
        "Yıl" => spnYil,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        var donem = new Donem((int)spnYil.Value, cmbAy.SeciliDeger<int>() ?? 1);
        if (Dene(() => Sonuc = _aidatServisi.TopluTahakkuk(donem)))
            DialogResult = DialogResult.OK;
    }
}
