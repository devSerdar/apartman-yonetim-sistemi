using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace EkranGoruntusu;

/// <summary>Bir formun başlık çubuğu dahil görüntüsünü PNG olarak kaydeder.</summary>
internal static class PencereYakalayici
{
    private const int TamIcerik = 2;          // PW_RENDERFULLCONTENT
    private const int GorunenCerceve = 9;     // DWMWA_EXTENDED_FRAME_BOUNDS

    [StructLayout(LayoutKind.Sequential)]
    private struct Dikdortgen { public int Sol, Ust, Sag, Alt; }

    [DllImport("user32.dll")]
    private static extern bool PrintWindow(IntPtr pencere, IntPtr hdc, int secenek);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr pencere, out Dikdortgen alan);

    [DllImport("dwmapi.dll")]
    private static extern int DwmGetWindowAttribute(IntPtr pencere, int ozellik, out Dikdortgen deger, int boyut);

    public static void Kaydet(Form form, string dosyaYolu)
    {
        GetWindowRect(form.Handle, out Dikdortgen pencere);
        DwmGetWindowAttribute(form.Handle, GorunenCerceve, out Dikdortgen gorunen, Marshal.SizeOf<Dikdortgen>());

        using var tamGoruntu = new Bitmap(pencere.Sag - pencere.Sol, pencere.Alt - pencere.Ust);
        using (Graphics grafik = Graphics.FromImage(tamGoruntu))
        {
            IntPtr hdc = grafik.GetHdc();
            PrintWindow(form.Handle, hdc, TamIcerik);
            grafik.ReleaseHdc(hdc);
        }

        // Pencerenin çevresindeki görünmez gölge payı ile bir piksellik çerçeve kırpılır.
        var kirpma = Rectangle.FromLTRB(gorunen.Sol - pencere.Sol, gorunen.Ust - pencere.Ust,
            gorunen.Sag - pencere.Sol, gorunen.Alt - pencere.Ust);
        kirpma.Inflate(-1, -1);
        using Bitmap sonuc = tamGoruntu.Clone(kirpma, PixelFormat.Format24bppRgb);
        sonuc.Save(dosyaYolu, ImageFormat.Png);
    }
}
