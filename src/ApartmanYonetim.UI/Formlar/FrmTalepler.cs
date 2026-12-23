using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Yardimcilar;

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
        Tema.TabloyuHazirla(dgvTalepler);
        cmbDurum.Doldur(EnumYardimcisi.Secenekler<TalepDurumu>(), "Tümü");
    }

    protected override void VerileriYukle()
    {
        dgvTalepler.DataSource = _talepServisi.Listele(_sakinId, cmbDurum.SeciliDeger<TalepDurumu>());
        SeciliyiGoster();
    }

    private void SeciliyiGoster()
    {
        var talep = dgvTalepler.CurrentRow?.DataBoundItem as Talep;
        rtbAciklama.Text = talep?.Aciklama ?? "";
        rtbYanit.Text = talep is null ? "" : talep.Yanit.Length > 0 ? talep.Yanit : "Henüz yanıt verilmedi.";
        lblYanit.Text = talep?.YanitTarihi is DateTime tarih ? $"Yönetici yanıtı ({Bicim.Tarih(tarih)})" : "Yönetici yanıtı";
    }

    private void Filtre_Degisti(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            Dene(VerileriYukle);
    }

    private void dgvTalepler_SelectionChanged(object sender, EventArgs e) => SeciliyiGoster();

    private void btnYeni_Click(object sender, EventArgs e)
    {
        if (_sakinId is int sakinId)
            PencereAc(new FrmTalepDetay(_talepServisi, sakinId));
    }

    private void btnYanitla_Click(object sender, EventArgs e)
    {
        if (SeciliyiAl(dgvTalepler, out Talep? talep))
            PencereAc(new FrmTalepYanit(_talepServisi, talep));
    }

    private void dgvTalepler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex != colDurum.Index || dgvTalepler.Rows[e.RowIndex].DataBoundItem is not Talep talep)
            return;
        e.CellStyle!.ForeColor = e.CellStyle.SelectionForeColor = talep.Durum switch
        {
            TalepDurumu.Acik => Tema.Uyari,
            TalepDurumu.Islemde => Tema.Bekliyor,
            _ => Tema.Vurgu
        };
    }
}
