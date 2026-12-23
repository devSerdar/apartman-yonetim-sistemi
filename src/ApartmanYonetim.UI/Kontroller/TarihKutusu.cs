using System.ComponentModel;
using System.Globalization;
using ApartmanYonetim.Core.Yardimcilar;
using DevExpress.Data.Mask;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;

namespace ApartmanYonetim.UI.Kontroller;

/// <summary>
/// Tarih girişi için DateEdit. Standart maskede silme tuşları günü veya ayı fark ettirmeden 1 yapar,
/// günden sonra yazılan nokta da ay bölümünü atlatır. Bu kutuda silme tuşları zorunlu tarihi değiştirmez,
/// isteğe bağlı tarihi tamamen boşaltır; tarih noktalı veya noktasız yazılabilir.
/// </summary>
[ToolboxItem(true)]
public class TarihKutusu : DateEdit
{
    protected override MaskManager CreateMaskManager(MaskProperties mask) => new TarihMaskesi(this, Bicim.Turkce);

    private bool BosOlabilir => Properties.AllowNullInput == DefaultBoolean.True;

    private sealed class TarihMaskesi : DateTimeMaskManager
    {
        private static readonly string[] Bicimler = ["d.M.yyyy", "d/M/yyyy", "d-M-yyyy", "yyyy-M-d"];

        private readonly TarihKutusu _kutu;
        private bool _bolumDegisti;

        public TarihMaskesi(TarihKutusu kutu, CultureInfo kultur)
            : base("dd.MM.yyyy", true, kultur, allowNull: true)
        {
            _kutu = kutu;
        }

        public override bool Delete() => Bosalt();

        public override bool Backspace() => Bosalt();

        /// <summary>Hem klavyeden yazılan karakterler hem de yapıştırılan metin buraya gelir.</summary>
        public override bool Insert(string eklenen)
        {
            if (eklenen.Length > 1)
            {
                // Yapıştırılan metin tam bir tarih değilse alınmaz.
                if (!DateTime.TryParseExact(eklenen.Trim(), Bicimler, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tarih))
                    return false;
                eklenen = tarih.ToString("ddMMyyyy", CultureInfo.InvariantCulture);
                SelectAll();
                return eklenen.All(rakam => Insert(rakam.ToString()));
            }

            if (eklenen is "." or "/" or "-")
            {
                // Bölüm dolunca imleç kendiliğinden ilerler; ardından yazılan ayırıcı ikinci kez ilerletmez.
                bool ilerledi = _bolumDegisti;
                _bolumDegisti = false;
                return ilerledi || base.Insert(".");
            }

            int onceki = Bolum;
            bool sonuc = base.Insert(eklenen);
            _bolumDegisti = Bolum > onceki;
            return sonuc;
        }

        /// <summary>İmlecin bulunduğu bölüm: 0 gün, 1 ay, 2 yıl.</summary>
        private int Bolum => IsSelection && DisplaySelectionLength > 4 ? 0 : Math.Min(DisplaySelectionStart / 3, 2);

        private bool Bosalt()
        {
            if (!_kutu.BosOlabilir)
                return false;
            SelectAll();
            return base.Delete();
        }
    }
}
