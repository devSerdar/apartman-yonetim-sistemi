using System.Diagnostics;
using ApartmanYonetim.Core.Arayuzler;

namespace ApartmanYonetim.UI.Yardimcilar;

/// <summary>Raporu kullanıcının seçtiği yere kaydeder ve varsayılan PDF programında açar.</summary>
public static class PdfKaydedici
{
    public static void KaydetVeAc(IWin32Window sahip, IRapor rapor)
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
            return;

        try
        {
            rapor.PdfKaydet(pencere.FileName);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(sahip, "PDF kaydedilemedi. Dosya başka bir programda açık olabilir veya klasöre yazma izniniz olmayabilir.",
                "PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            MessageBox.Show(sahip, $"PDF kaydedildi ancak açacak bir program bulunamadı:\n{pencere.FileName}",
                "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
