using System.Diagnostics;
using ApartmanYonetim.Core.Arayuzler;
using DevExpress.XtraEditors;

namespace ApartmanYonetim.UI.Yardimcilar;

/// <summary>Raporu kullanıcının seçtiği yere kaydeder ve varsayılan PDF programında açar.</summary>
public static class PdfKaydedici
{
    public static void KaydetVeAc(IWin32Window sahip, IRapor rapor)
    {
        if (Kaydet(sahip, rapor) is string dosyaYolu)
            Ac(sahip, dosyaYolu);
    }

    /// <summary>Kaydedilen dosyanın yolunu verir; vazgeçilirse veya kaydedilemezse null döner.</summary>
    private static string? Kaydet(IWin32Window sahip, IRapor rapor)
    {
        using var pencere = new SaveFileDialog
        {
            Title = "PDF olarak kaydet",
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            FileName = rapor.OnerilenDosyaAdi,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (pencere.ShowDialog(sahip) != DialogResult.OK)
            return null;

        try
        {
            rapor.PdfKaydet(pencere.FileName);
            return pencere.FileName;
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            XtraMessageBox.Show(sahip, "PDF kaydedilemedi. Dosya başka bir programda açık olabilir veya klasöre yazma izniniz olmayabilir.",
                "PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
    }

    private static void Ac(IWin32Window sahip, string dosyaYolu)
    {
        try
        {
            Process.Start(new ProcessStartInfo(dosyaYolu) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            XtraMessageBox.Show(sahip, $"PDF kaydedildi ancak açacak bir program bulunamadı:\n{dosyaYolu}",
                "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
