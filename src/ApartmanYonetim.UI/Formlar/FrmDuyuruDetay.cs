using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Duyuru yazma ve düzenleme penceresi.</summary>
public partial class FrmDuyuruDetay : FrmTaban
{
    private readonly DuyuruServisi _duyuruServisi;
    private readonly Duyuru _duyuru;

    public FrmDuyuruDetay(DuyuruServisi duyuruServisi, Duyuru duyuru)
    {
        InitializeComponent();
        _duyuruServisi = duyuruServisi;
        _duyuru = duyuru;
        Text = duyuru.YeniMi ? "Yeni Duyuru" : "Duyuru Düzenle";
    }

    protected override void VerileriYukle()
    {
        txtBaslik.Text = _duyuru.Baslik;
        txtIcerik.Text = _duyuru.Icerik;
        chkOnemli.Checked = _duyuru.Onemli;
    }

    protected override Control? AlanKontrolu(string alanAdi) => alanAdi switch
    {
        "Başlık" => txtBaslik,
        "İçerik" => txtIcerik,
        _ => null
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool kaydedildi = Dene(() =>
        {
            _duyuru.Baslik = txtBaslik.Text;
            _duyuru.Icerik = txtIcerik.Text;
            _duyuru.Onemli = chkOnemli.Checked;
            _duyuruServisi.Kaydet(_duyuru);
        });
        if (kaydedildi)
            DialogResult = DialogResult.OK;
    }
}
