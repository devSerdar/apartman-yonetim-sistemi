using System.ComponentModel;
using DevExpress.XtraEditors;

namespace ApartmanYonetim.UI.Kontroller;

/// <summary>Başlık, büyük bir değer ve kısa açıklama gösteren gösterge kartı.</summary>
public partial class BilgiKarti : XtraUserControl
{
    public BilgiKarti()
    {
        InitializeComponent();
    }

    [Category("Kart"), DefaultValue("Başlık")]
    public string Baslik
    {
        get => lblBaslik.Text;
        set => lblBaslik.Text = value;
    }

    [Category("Kart"), DefaultValue("0")]
    public string Deger
    {
        get => lblDeger.Text;
        set => lblDeger.Text = value;
    }

    [Category("Kart"), DefaultValue("Açıklama")]
    public string Aciklama
    {
        get => lblAciklama.Text;
        set => lblAciklama.Text = value;
    }

    /// <summary>Kartın değerini ve açıklamasını birlikte günceller.</summary>
    public void Goster(string deger, string aciklama)
    {
        Deger = deger;
        Aciklama = aciklama;
    }
}
