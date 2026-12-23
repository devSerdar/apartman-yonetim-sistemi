using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

/// <summary>
/// SQLite bağlantısını yönetir. Program tek kullanıcılı olduğu için bağlantı
/// program boyunca açık kalır ve tüm repository sınıfları tarafından paylaşılır.
/// </summary>
public sealed class Veritabani : IIslemYoneticisi, IDisposable
{
    private const int KisitlamaHatasi = 19; // SQLITE_CONSTRAINT

    private readonly SqliteConnection _baglanti;
    private SqliteTransaction? _aktifIslem;

    /// <summary>Program Files'a yazılamadığı için veritabanı kullanıcının LocalAppData klasöründe durur.</summary>
    public static string VarsayilanYol => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ApartmanYonetim", "apartman.db");

    public Veritabani(string dosyaYolu)
    {
        string? klasor = Path.GetDirectoryName(dosyaYolu);
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);

        var ayarlar = new SqliteConnectionStringBuilder
        {
            DataSource = dosyaYolu,
            ForeignKeys = true, // SQLite'ta yabancı anahtar kontrolü varsayılan olarak kapalıdır.
            Pooling = false
        };
        _baglanti = new SqliteConnection(ayarlar.ToString());
        _baglanti.Open();
    }

    /// <summary>Parametreleri eklenmiş, varsa etkin transaction'a bağlı bir komut hazırlar.</summary>
    internal SqliteCommand KomutOlustur(string sql, IEnumerable<KeyValuePair<string, object?>>? parametreler = null)
    {
        SqliteCommand komut = _baglanti.CreateCommand();
        komut.CommandText = sql;
        komut.Transaction = _aktifIslem;
        foreach (var (ad, deger) in parametreler ?? [])
            komut.Parameters.AddWithValue("$" + ad, deger ?? DBNull.Value);
        return komut;
    }

    /// <summary>Sonuç döndürmeyen bir komutu çalıştırır.</summary>
    internal void Calistir(string sql, IEnumerable<KeyValuePair<string, object?>>? parametreler = null)
    {
        using SqliteCommand komut = KomutOlustur(sql, parametreler);
        KisitlamaKontroluyle(() => komut.ExecuteNonQuery());
    }

    /// <summary>Tek değer döndüren bir komutu çalıştırır.</summary>
    internal object? TekDeger(string sql, IEnumerable<KeyValuePair<string, object?>>? parametreler = null)
    {
        using SqliteCommand komut = KomutOlustur(sql, parametreler);
        return KisitlamaKontroluyle(() => komut.ExecuteScalar());
    }

    /// <summary>Verilen işi tek transaction içinde yapar; hata olursa tüm değişiklikler geri alınır.</summary>
    public void IslemYap(Action islem)
    {
        if (_aktifIslem is not null)
        {
            islem(); // Zaten bir transaction içindeyiz, ona dahil ol.
            return;
        }

        using SqliteTransaction yeniIslem = _baglanti.BeginTransaction();
        _aktifIslem = yeniIslem;
        try
        {
            islem();
            yeniIslem.Commit();
        }
        catch
        {
            yeniIslem.Rollback();
            throw;
        }
        finally
        {
            _aktifIslem = null;
        }
    }

    /// <summary>Veritabanı kısıtlaması (UNIQUE, FOREIGN KEY...) ihlallerini anlaşılır bir hataya çevirir.</summary>
    private static TSonuc KisitlamaKontroluyle<TSonuc>(Func<TSonuc> komut)
    {
        try
        {
            return komut();
        }
        catch (SqliteException hata) when (hata.SqliteErrorCode == KisitlamaHatasi)
        {
            throw new IsKuraliIstisnasi(hata.Message.Contains("UNIQUE")
                ? "Aynı bilgilere sahip bir kayıt zaten var."
                : "Kayıt başka kayıtlarla bağlantılı olduğu için bu işlem yapılamaz.");
        }
    }

    public void Dispose() => _baglanti.Dispose();
}
