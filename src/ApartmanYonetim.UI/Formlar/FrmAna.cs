using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Ana pencere: solda menü, sağda seçilen bölümün formu.</summary>
public partial class FrmAna : FrmTaban
{
    /// <summary>Menüdeki bir bölümün düğmesi ve o bölümün formunu üreten fonksiyon.</summary>
    private record MenuOgesi(Button Dugme, Func<FrmTaban> FormUret);

    private readonly UygulamaServisleri _servisler;
    private readonly Kullanici _kullanici;
    private readonly Dictionary<Modul, MenuOgesi> _menu;

    /// <summary>Kullanıcı programı kapatmak yerine oturumu kapattıysa true.</summary>
    public bool OturumKapatildi { get; private set; }

    public FrmAna(UygulamaServisleri servisler, Kullanici kullanici)
    {
        InitializeComponent();
        _servisler = servisler;
        _kullanici = kullanici;
        _menu = MenuyuOlustur();
        lblKullanici.Text = $"{kullanici.GorunenAd}  |  {kullanici.RolAdi}";

        // Servis bu formdan uzun yaşadığı için (oturum kapatma) form yok edilirken abonelik bırakılır.
        servisler.Aidatlar.AyarlarDegisti += AyarlarDegisti;
        Disposed += (_, _) => servisler.Aidatlar.AyarlarDegisti -= AyarlarDegisti;
    }

    private void AyarlarDegisti(object? sender, EventArgs e) => ApartmanAdiniGoster();

    private void ApartmanAdiniGoster() => lblApartman.Text = _servisler.Aidatlar.AyarGetir().ApartmanAdi;

    private Dictionary<Modul, MenuOgesi> MenuyuOlustur() => new()
    {
        [Modul.Gosterge] = new(btnGosterge, () => new FrmGosterge(_servisler.Ozet, _servisler.Duyurular, _servisler.Talepler)),
        [Modul.Borclarim] = new(btnBorclarim, () => new FrmBorclarim(_servisler.Aidatlar, _servisler.Tahsilat, _servisler.Raporlar, (SakinKullanici)_kullanici)),
        [Modul.Daireler] = new(btnDaireler, () => new FrmDaireler(_servisler.Daireler)),
        [Modul.Sakinler] = new(btnSakinler, () => new FrmSakinler(_servisler.Sakinler, _servisler.Daireler)),
        [Modul.Aidatlar] = new(btnAidatlar, () => new FrmAidatlar(_servisler.Aidatlar, _servisler.Daireler)),
        [Modul.Tahsilat] = new(btnTahsilat, () => new FrmTahsilat(_servisler.Tahsilat, _servisler.Aidatlar, _servisler.Daireler, _servisler.Raporlar)),
        [Modul.Giderler] = new(btnGiderler, () => new FrmGiderler(_servisler.Giderler)),
        [Modul.Duyurular] = new(btnDuyurular, () => new FrmDuyurular(_servisler.Duyurular, _kullanici)),
        [Modul.Talepler] = new(btnTalepler, () => new FrmTalepler(_servisler.Talepler, _kullanici)),
        [Modul.Raporlar] = new(btnRaporlar, () => new FrmRaporlar(_servisler.Raporlar, _servisler.Aidatlar, _servisler.Giderler, _servisler.Tahsilat)),
        [Modul.Kullanicilar] = new(btnKullanicilar, () => new FrmKullanicilar(_servisler.Kullanicilar, _servisler.Sakinler, _kullanici))
    };

    protected override void VerileriYukle()
    {
        ApartmanAdiniGoster();

        // Hangi bölümlerin görüneceğine kullanıcı nesnesi karar verir (çok biçimlilik).
        foreach (var (modul, oge) in _menu)
            oge.Dugme.Visible = _kullanici.YetkisiVarMi(modul);

        SayfaAc(_kullanici.YetkisiVarMi(Modul.Gosterge) ? Modul.Gosterge : Modul.Borclarim);
    }

    /// <summary>Seçilen bölümün formunu sağdaki alana yerleştirir.</summary>
    public void SayfaAc(Modul modul)
    {
        if (!_kullanici.YetkisiVarMi(modul))
            return;

        // Önce yeni sayfa üretilir; üretilemezse açık olan sayfa yerinde kalır.
        FrmTaban sayfa = _menu[modul].FormUret();
        foreach (Control eski in pnlIcerik.Controls.Cast<Control>().ToList())
            eski.Dispose();

        sayfa.TopLevel = false;
        sayfa.FormBorderStyle = FormBorderStyle.None;
        sayfa.Dock = DockStyle.Fill;
        pnlIcerik.Controls.Add(sayfa);
        sayfa.Show();
        sayfa.SelectNextControl(null, forward: true, tabStopOnly: true, nested: true, wrap: false);

        lblBaslik.Text = sayfa.Text;
        foreach (MenuOgesi oge in _menu.Values)
        {
            bool secili = oge == _menu[modul];
            oge.Dugme.BackColor = secili ? Tema.Vurgu : Tema.MenuZemin;
            oge.Dugme.ForeColor = secili ? Color.White : Tema.MenuYazi;
        }
    }

    private void btnMenu_Click(object sender, EventArgs e)
        => SayfaAc(_menu.First(o => o.Value.Dugme == sender).Key);

    private void btnParola_Click(object sender, EventArgs e)
    {
        using var pencere = new FrmParola(_servisler.Kullanicilar, _kullanici, eskiParolaIste: true);
        if (pencere.ShowDialog(this) == DialogResult.OK)
            Bilgilendir("Parolanız değiştirildi.");
    }

    private void btnCikis_Click(object sender, EventArgs e)
    {
        OturumKapatildi = true;
        Close();
    }
}
