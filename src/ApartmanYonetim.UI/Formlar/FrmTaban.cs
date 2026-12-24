using System.Diagnostics.CodeAnalysis;
using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.UI.Yardimcilar;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraSplashScreen;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>
/// Tüm formların atası: ortak görünüm, mesaj kutuları ve hata yakalama burada toplanır.
/// Tasarımcıda açılabilmesi için abstract yapılmamıştır.
/// </summary>
public partial class FrmTaban : XtraForm
{
    private const string MesajBasligi = "Apartman Yönetim Sistemi";

    public FrmTaban()
    {
        InitializeComponent();
        Icon = Tema.ProgramSimgesi;
    }

    /// <summary>Formdaki listeleri doldurur. Her form kendi verisini yüklemek için ezer.</summary>
    protected virtual void VerileriYukle() { }

    /// <summary>
    /// Doğrulama hatasındaki alan adına karşılık gelen kontrolü verir; hata simgesi onun üzerinde gösterilir.
    /// Kayıt formları kendi alanları için ezer.
    /// </summary>
    protected virtual Control? AlanKontrolu(string alanAdi) => null;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            Dene(VerileriYukle);
    }

    /// <summary>
    /// Verilen işi çalıştırır; hata olursa kullanıcıya anlaşılır bir mesaj gösterir.
    /// İş başarıyla bittiyse true döner.
    /// </summary>
    protected bool Dene(Action islem)
    {
        hataSaglayici.ClearErrors();
        try
        {
            islem();
            return true;
        }
        catch (DogrulamaIstisnasi hata)
        {
            // Hatalı alanın yanında simge çıkar, adı da pencere başlığında gösterilir.
            if (AlanKontrolu(hata.AlanAdi) is Control kontrol)
                HatayiGoster(kontrol, hata.Message);
            Uyar(hata.Message, $"{hata.AlanAdi} alanını kontrol ediniz");
        }
        catch (ApartmanIstisnasi hata)
        {
            Uyar(hata.Message);
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, $"İşlem tamamlanamadı:\n\n{hata.Message}", MesajBasligi,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }

    /// <summary>Kontrolün içine kırmızı hata simgesi koyar ve imleci oraya taşır (DXErrorProvider).</summary>
    protected void HatayiGoster(Control kontrol, string mesaj)
    {
        hataSaglayici.SetError(kontrol, mesaj);
        kontrol.Focus();
    }

    protected void Bilgilendir(string mesaj)
        => XtraMessageBox.Show(this, mesaj, MesajBasligi, MessageBoxButtons.OK, MessageBoxIcon.Information);

    protected void Uyar(string mesaj, string baslik = MesajBasligi)
        => XtraMessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    protected bool Onayla(string soru)
        => XtraMessageBox.Show(this, soru, MesajBasligi, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    /// <summary>Tablodaki seçili satırın nesnesini verir; seçim yoksa kullanıcıyı uyarır.</summary>
    protected bool SeciliyiAl<T>(GridView tablo, [NotNullWhen(true)] out T? secili) where T : class
    {
        secili = tablo.GetFocusedRow() as T;
        if (secili is null)
            Uyar("Lütfen listeden bir kayıt seçiniz.");
        return secili is not null;
    }

    /// <summary>Çift tıklamanın başlığa veya boş alana değil, bir kayıt satırına yapılıp yapılmadığını söyler.</summary>
    protected static bool SatiraTiklandi(object sender, EventArgs e)
        => sender is GridView tablo && e is DXMouseEventArgs fare && tablo.CalcHitInfo(fare.Location).InDataRow;

    /// <summary>Kayıt penceresini açar; kapandıktan sonra listeyi yeniler ve kaydedildiyse köşede bildirim gösterir.</summary>
    protected void PencereAc(Form pencere)
    {
        bool kaydedildi;
        string baslik;
        using (pencere)
        {
            kaydedildi = pencere.ShowDialog(this) == DialogResult.OK;
            baslik = pencere.Text;
        }
        Dene(VerileriYukle);
        if (kaydedildi && TopLevelControl is FrmAna anaForm)
            anaForm.BildirimGoster(baslik, "Kaydedildi.");
    }

    /// <summary>
    /// Hangi rapor olduğuna bakmadan, IRapor arayüzü üzerinden önizleme penceresini açar.
    /// Rapor hazırlanırken pencerenin üstünde bekleme animasyonu gösterilir.
    /// </summary>
    protected void RaporGoster(Func<IRapor> raporUret) => Dene(() =>
    {
        FrmRaporOnizleme onizleme;
        IOverlaySplashScreenHandle bekleme = SplashScreenManager.ShowOverlayForm(
            TopLevelControl ?? this, foreColor: Tema.Vurgu, backColor: Color.White);
        try
        {
            onizleme = new FrmRaporOnizleme(raporUret());
        }
        finally
        {
            SplashScreenManager.CloseOverlayForm(bekleme);
        }
        using (onizleme)
            onizleme.ShowDialog(this);
    });
}
