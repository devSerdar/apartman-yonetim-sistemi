using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.UI.Yardimcilar;

/// <summary>ComboBox'ları <see cref="Secenek{T}"/> nesneleriyle doldurup okumak için uzantı metotları.</summary>
public static class ComboBoxUzantilari
{
    /// <summary>Listeyi doldurur. "tumu" verilirse en üste seçim yapılmadığını belirten satır ekler.</summary>
    public static void Doldur<T>(this ComboBox liste, IEnumerable<Secenek<T>> secenekler, string? tumu = null)
    {
        liste.BeginUpdate();
        liste.Items.Clear();
        if (tumu is not null)
            liste.Items.Add(tumu);
        foreach (Secenek<T> secenek in secenekler)
            liste.Items.Add(secenek);
        liste.EndUpdate();
        if (liste.Items.Count > 0)
            liste.SelectedIndex = 0;
    }

    /// <summary>Seçili değeri verir; "Tümü" satırı seçiliyse veya liste boşsa null döner.</summary>
    public static T? SeciliDeger<T>(this ComboBox liste) where T : struct
        => liste.SelectedItem is Secenek<T> secenek ? secenek.Deger : null;

    /// <summary>Verilen değere sahip satırı seçer; bulunamazsa seçim değişmez.</summary>
    public static void DegeriSec<T>(this ComboBox liste, T deger)
    {
        foreach (object oge in liste.Items)
        {
            if (oge is Secenek<T> secenek && Equals(secenek.Deger, deger))
            {
                liste.SelectedItem = oge;
                return;
            }
        }
    }
}
