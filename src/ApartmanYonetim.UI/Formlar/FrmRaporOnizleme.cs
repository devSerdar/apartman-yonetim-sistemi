using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.UI.Yardimcilar;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Raporu DevExpress DocumentViewer ile gösterir; buradan PDF olarak kaydedilir veya yazdırılır.</summary>
public partial class FrmRaporOnizleme : FrmTaban
{
    private readonly IRapor _rapor;
    private readonly XtraReport _belge;

    public FrmRaporOnizleme(IRapor rapor)
    {
        InitializeComponent();
        _rapor = rapor;
        _belge = rapor.BelgeOlustur();
        _belge.CreateDocument();
        dvBelge.DocumentSource = _belge;
        Text = $"Rapor Önizleme - {Path.GetFileNameWithoutExtension(rapor.OnerilenDosyaAdi)}";
        SayfaBilgisiniYaz();
    }

    /// <summary>
    /// DocumentViewer, formun Load olayında pencere henüz çizilmeden onu öne getirir ve bu sırada çizim hatası
    /// oluşur. Bu yüzden tasarımda gizlidir ve form ekrana geldikten sonra görünür yapılır.
    /// </summary>
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        dvBelge.Visible = true;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        dvBelge.DocumentSource = null;
        _belge.Dispose();
    }

    private void SayfaBilgisiniYaz()
    {
        int sayfa = dvBelge.SelectedPageIndex + 1;
        int toplam = _belge.Pages.Count;
        lblSayfa.Text = $"Sayfa {sayfa} / {toplam}";
        btnOnceki.Enabled = sayfa > 1;
        btnSonraki.Enabled = sayfa < toplam;
    }

    private void dvBelge_SelectedPageChanged(object sender, EventArgs e) => SayfaBilgisiniYaz();

    private void btnPdfKaydet_Click(object sender, EventArgs e) => Dene(() => PdfKaydedici.KaydetVeAc(this, _rapor));

    /// <summary>Yazıcı seçme penceresini açar; kullanıcı onaylamadan hiçbir şey yazdırılmaz.</summary>
    private void btnYazdir_Click(object sender, EventArgs e) => Dene(() =>
    {
        using var yazdirma = new PrintTool(_belge.PrintingSystem);
        yazdirma.PrintDialog(this);
    });

    private void btnOnceki_Click(object sender, EventArgs e) => dvBelge.SelectPrevPage();

    private void btnSonraki_Click(object sender, EventArgs e) => dvBelge.SelectNextPage();

    private void btnUzaklastir_Click(object sender, EventArgs e) => dvBelge.ExecCommand(PrintingSystemCommand.ZoomOut);

    private void btnYakinlastir_Click(object sender, EventArgs e) => dvBelge.ExecCommand(PrintingSystemCommand.ZoomIn);
}
