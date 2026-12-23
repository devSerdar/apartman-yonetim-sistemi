using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using ApartmanYonetim.Core.Yardimcilar;
using DevExpress.Data.Mask;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;

namespace ApartmanYonetim.UI.Kontroller;

/// <summary>
/// Para girişi için SpinEdit. DevExpress'in sayı maskesi yazılan noktayı da ondalık ayırıcı sayar ve
/// "1.250" girişini 1,25 yapar; bu kutuda nokta binlik ayırıcıdır, kuruş virgülle yazılır.
/// </summary>
[ToolboxItem(true)]
public class ParaKutusu : SpinEdit
{
    /// <summary>Yüzde gibi küçük sayılarda "2.5" ile "2,5" aynı sayılsın diye true yapılır.</summary>
    [Category("Para"), DefaultValue(false)]
    public bool NoktaOndalik { get; set; }

    protected override MaskManager CreateMaskManager(MaskProperties mask) => new ParaMaskesi(this, Bicim.Turkce);

    private sealed class ParaMaskesi : NumericMaskManager
    {
        private readonly ParaKutusu _kutu;

        public ParaMaskesi(ParaKutusu kutu, CultureInfo kultur) : base("n2", kultur, allowNull: false)
        {
            _kutu = kutu;
        }

        /// <summary>Hem klavyeden yazılan karakterler hem de yapıştırılan metin buraya gelir.</summary>
        public override bool Insert(string eklenen)
        {
            if (_kutu.NoktaOndalik)
                eklenen = eklenen.Replace('.', ',');
            if (eklenen.Length <= 1)
                return eklenen != "." && base.Insert(eklenen); // Binlik ayırıcıyı maske kendisi koyar.

            // Yapıştırılan tutar kutudaki değerin yerine geçer; 1250 - 1250,5 - 1.250 - 1.250,00
            // biçimlerinden birine uymayan metin alınmaz.
            string tutar = eklenen.Replace("₺", "").Trim();
            if (!Regex.IsMatch(tutar, @"^(\d+|\d{1,3}(\.\d{3})+)(,\d{1,2})?$"))
                return false;
            SelectAll();
            return base.Insert(tutar.Replace(".", ""));
        }
    }
}
