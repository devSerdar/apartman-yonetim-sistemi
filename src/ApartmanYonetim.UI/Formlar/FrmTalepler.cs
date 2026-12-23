using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace ApartmanYonetim.UI.Formlar;

/// <summary>Talepler. Sakin kendi taleplerini görür ve yenisini açar; yönetici hepsini görür ve yanıtlar.</summary>
public partial class FrmTalepler : FrmTaban
{
    private readonly TalepServisi _talepServisi;
    private readonly int? _sakinId; // Yönetici için null: tüm talepler listelenir.

    public FrmTalepler(TalepServisi talepServisi, Kullanici kullanici)
    {
        InitializeComponent();
        _talepServisi = talepServisi;
        _sakinId = kullanici.BagliSakinId;

        bool yalnizKendisi = _sakinId is not null;
        btnYeni.Visible = yalnizKendisi;
        btnYanitla.Visible = kullanici.TalepYanitlayabilir;
        colDaire.Visible = colSakin.Visible = !yalnizKendisi;
        Tema.TabloyuHazirla(gvTalepler);
        cmbDurum.Doldur(EnumYardimcisi.Secenekler<TalepDurumu>(), "Tümü");
    }

    protected override void VerileriYukle()
    {
        grdTalepler.DataSource = _talepServisi.Listele(_sakinId, cmbDurum.SeciliDeger<TalepDurumu>());
        SeciliyiGoster();
    }

    private void SeciliyiGoster()
    {
        var talep = gvTalepler.GetFocusedRow() as Talep;
        mmoAciklama.Text = talep?.Aciklama ?? "";
        mmoYanit.Text = talep is null ? "" : talep.Yanit.Length > 0 ? talep.Yanit : "Henüz yanıt verilmedi.";
        grpYanit.Text = talep?.YanitTarihi is DateTime tarih ? $"Yönetici yanıtı ({Bicim.Tarih(tarih)})" : "Yönetici yanıtı";
    }

    private void Filtre_Degisti(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            Dene(VerileriYukle);
    }

    private void gvTalepler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) => SeciliyiGoster();

    private void btnYeni_Click(object sender, EventArgs e)
    {
        if (_sakinId is int sakinId)
            PencereAc(new FrmTalepDetay(_talepServisi, sakinId));
    }

    private void btnYanitla_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(gvTalepler, out Talep? talep))
            PencereAc(new FrmTalepYanit(_talepServisi, talep));
    }

    private void gvTalepler_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column != colDurum || gvTalepler.GetRow(e.RowHandle) is not Talep talep)
            return;
        e.Appearance.ForeColor = talep.Durum switch
        {
            TalepDurumu.Acik => Tema.Uyari,
            TalepDurumu.Islemde => Tema.Bekliyor,
            _ => Tema.Vurgu
        };
    }
}
