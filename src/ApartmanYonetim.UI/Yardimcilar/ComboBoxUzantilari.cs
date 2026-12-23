using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using DevExpress.XtraEditors;

namespace ApartmanYonetim.UI.Yardimcilar;

/// <summary>
/// Açılır listeleri doldurup okumak için uzantı metotları: ComboBoxEdit sabit seçenekleri
/// (<see cref="Secenek{T}"/>), LookUpEdit ise veritabanı kayıtlarını gösterir.
/// </summary>
public static class ComboBoxUzantilari
{
    /// <summary>Listeyi doldurur. "tumu" verilirse en üste seçim yapılmadığını belirten satır ekler.</summary>
    public static void Doldur<T>(this ComboBoxEdit liste, IEnumerable<Secenek<T>> secenekler, string? tumu = null)
    {
        liste.Properties.Items.BeginUpdate();
        liste.Properties.Items.Clear();
        if (tumu is not null)
            liste.Properties.Items.Add(tumu);
        foreach (Secenek<T> secenek in secenekler)
            liste.Properties.Items.Add(secenek);
        liste.Properties.Items.EndUpdate();
        liste.SelectedIndex = liste.Properties.Items.Count > 0 ? 0 : -1;
    }

    /// <summary>Seçili değeri verir; "Tümü" satırı seçiliyse veya liste boşsa null döner.</summary>
    public static T? SeciliDeger<T>(this ComboBoxEdit liste) where T : struct
        => liste.SelectedItem is Secenek<T> secenek ? secenek.Deger : null;

    /// <summary>Verilen değere sahip satırı seçer; bulunamazsa seçim değişmez.</summary>
    public static void DegeriSec<T>(this ComboBoxEdit liste, T deger)
    {
        foreach (object oge in liste.Properties.Items)
        {
            if (oge is Secenek<T> secenek && Equals(secenek.Deger, deger))
            {
                liste.SelectedItem = oge;
                return;
            }
        }
    }

    /// <summary>LookUpEdit'e kayıtları bağlar ve ilk kaydı seçer. ValueMember tüm formlarda "Id"dir.</summary>
    public static void Doldur<T>(this LookUpEdit liste, List<T> kayitlar) where T : Varlik
    {
        liste.Properties.DataSource = kayitlar;
        liste.EditValue = kayitlar.Count > 0 ? kayitlar[0].Id : null;
    }

    /// <summary>LookUpEdit'te seçili kaydın kimliği; seçim yoksa null.</summary>
    public static int? SeciliId(this LookUpEdit liste) => liste.EditValue as int?;
}
