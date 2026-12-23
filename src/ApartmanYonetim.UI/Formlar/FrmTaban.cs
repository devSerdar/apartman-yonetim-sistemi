using System.Diagnostics.CodeAnalysis;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.UI.Yardimcilar;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>
/// Tüm formların atası: ortak görünüm, mesaj kutuları ve hata yakalama burada toplanır.
/// Tasarımcıda açılabilmesi için abstract yapılmamıştır.
/// </summary>
public partial class FrmTaban : Form
{
    private const string MesajBasligi = "Apartman Yönetim Sistemi";

    public FrmTaban()
    {
        InitializeComponent();
        Icon = Tema.ProgramSimgesi;
    }

    /// <summary>Formdaki listeleri doldurur. Her form kendi verisini yüklemek için ezer.</summary>
    protected virtual void VerileriYukle() { }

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
        try
        {
            islem();
            return true;
        }
        catch (DogrulamaIstisnasi hata)
        {
            // Hatalı alanın adı pencere başlığında gösterilir.
            Uyar(hata.Message, $"{hata.AlanAdi} alanını kontrol ediniz");
        }
        catch (ApartmanIstisnasi hata)
        {
            Uyar(hata.Message);
        }
        catch (Exception hata)
        {
            MessageBox.Show(this, $"İşlem tamamlanamadı:\n\n{hata.Message}", MesajBasligi,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }

    protected void Bilgilendir(string mesaj)
        => MessageBox.Show(this, mesaj, MesajBasligi, MessageBoxButtons.OK, MessageBoxIcon.Information);

    protected void Uyar(string mesaj, string baslik = MesajBasligi)
        => MessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    protected bool Onayla(string soru)
        => MessageBox.Show(this, soru, MesajBasligi, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    /// <summary>Tablodaki seçili satırın nesnesini verir; seçim yoksa kullanıcıyı uyarır.</summary>
    protected bool SeciliyiAl<T>(DataGridView tablo, [NotNullWhen(true)] out T? secili) where T : class
    {
        secili = tablo.CurrentRow?.DataBoundItem as T;
        if (secili is null)
            Uyar("Lütfen listeden bir kayıt seçiniz.");
        return secili is not null;
    }

    /// <summary>Kayıt penceresini açar; kapandıktan sonra listeyi yeniler.</summary>
    protected void PencereAc(Form pencere)
    {
        using (pencere)
            pencere.ShowDialog(this);
        Dene(VerileriYukle);
    }
}
