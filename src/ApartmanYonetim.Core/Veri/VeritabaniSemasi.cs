namespace ApartmanYonetim.Core.Veri;

/// <summary>Tabloları oluşturan SQL komutlarını içerir.</summary>
public static class VeritabaniSemasi
{
    // SQLite'ta ondalık para tipi olmadığı için tutarlar kuruş cinsinden tamsayı saklanır (1.250,00 TL = 125000).
    // Tarihler "yyyy-MM-dd" veya "yyyy-MM-dd HH:mm:ss" metni olarak tutulur.
    private const string Sql = """
        CREATE TABLE IF NOT EXISTS Ayarlar (
            Id                 INTEGER PRIMARY KEY CHECK (Id = 1),
            ApartmanAdi        TEXT    NOT NULL,
            Adres              TEXT    NOT NULL DEFAULT '',
            AylikAidatKurus    INTEGER NOT NULL CHECK (AylikAidatKurus > 0),
            SonOdemeGunu       INTEGER NOT NULL CHECK (SonOdemeGunu BETWEEN 1 AND 28),
            AylikGecikmeOrani  REAL    NOT NULL CHECK (AylikGecikmeOrani BETWEEN 0 AND 5)
        );

        CREATE TABLE IF NOT EXISTS Bloklar (
            Id         INTEGER PRIMARY KEY AUTOINCREMENT,
            Ad         TEXT    NOT NULL UNIQUE,
            KatSayisi  INTEGER NOT NULL,
            Aciklama   TEXT    NOT NULL DEFAULT ''
        );

        CREATE TABLE IF NOT EXISTS Daireler (
            Id         INTEGER PRIMARY KEY AUTOINCREMENT,
            BlokId     INTEGER NOT NULL REFERENCES Bloklar(Id) ON DELETE RESTRICT,
            No         INTEGER NOT NULL,
            Kat        INTEGER NOT NULL,
            Tip        TEXT    NOT NULL,
            Metrekare  INTEGER NOT NULL,
            Durum      INTEGER NOT NULL DEFAULT 0,
            UNIQUE (BlokId, No)
        );

        CREATE TABLE IF NOT EXISTS Sakinler (
            Id                   INTEGER PRIMARY KEY AUTOINCREMENT,
            DaireId              INTEGER NOT NULL REFERENCES Daireler(Id) ON DELETE RESTRICT,
            Tip                  INTEGER NOT NULL,
            Ad                   TEXT    NOT NULL,
            Soyad                TEXT    NOT NULL,
            Telefon              TEXT    NOT NULL,
            Eposta               TEXT    NOT NULL DEFAULT '',
            GirisTarihi          TEXT    NOT NULL,
            CikisTarihi          TEXT    NULL,
            TapuNo               TEXT    NULL,
            SozlesmeBitisTarihi  TEXT    NULL
        );

        CREATE TABLE IF NOT EXISTS Kullanicilar (
            Id            INTEGER PRIMARY KEY AUTOINCREMENT,
            KullaniciAdi  TEXT    NOT NULL UNIQUE,
            ParolaHash    TEXT    NOT NULL,
            ParolaTuzu    TEXT    NOT NULL,
            Rol           INTEGER NOT NULL,
            SakinId       INTEGER NULL UNIQUE REFERENCES Sakinler(Id) ON DELETE RESTRICT,
            Aktif         INTEGER NOT NULL DEFAULT 1
        );

        CREATE TABLE IF NOT EXISTS Aidatlar (
            Id                    INTEGER PRIMARY KEY AUTOINCREMENT,
            DaireId               INTEGER NOT NULL REFERENCES Daireler(Id) ON DELETE RESTRICT,
            SakinId               INTEGER NOT NULL REFERENCES Sakinler(Id) ON DELETE RESTRICT,
            Donem                 TEXT    NOT NULL,
            TutarKurus            INTEGER NOT NULL CHECK (TutarKurus > 0),
            SonOdemeTarihi        TEXT    NOT NULL,
            OdenenAnaparaKurus    INTEGER NOT NULL DEFAULT 0,
            DevredenGecikmeKurus  INTEGER NOT NULL DEFAULT 0,
            SonIslemTarihi        TEXT    NULL,
            UNIQUE (DaireId, Donem)
        );

        CREATE TABLE IF NOT EXISTS Odemeler (
            Id        INTEGER PRIMARY KEY AUTOINCREMENT,
            MakbuzNo  TEXT    NOT NULL UNIQUE,
            DaireId   INTEGER NOT NULL REFERENCES Daireler(Id) ON DELETE RESTRICT,
            SakinId   INTEGER NOT NULL REFERENCES Sakinler(Id) ON DELETE RESTRICT,
            Tarih     TEXT    NOT NULL,
            Yontem    INTEGER NOT NULL,
            Aciklama  TEXT    NOT NULL DEFAULT ''
        );

        CREATE TABLE IF NOT EXISTS OdemeKalemleri (
            Id                INTEGER PRIMARY KEY AUTOINCREMENT,
            OdemeId           INTEGER NOT NULL REFERENCES Odemeler(Id) ON DELETE CASCADE,
            AidatId           INTEGER NOT NULL REFERENCES Aidatlar(Id) ON DELETE RESTRICT,
            AnaparaPayiKurus  INTEGER NOT NULL,
            GecikmePayiKurus  INTEGER NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Giderler (
            Id          INTEGER PRIMARY KEY AUTOINCREMENT,
            Kategori    INTEGER NOT NULL,
            Tarih       TEXT    NOT NULL,
            TutarKurus  INTEGER NOT NULL CHECK (TutarKurus > 0),
            Aciklama    TEXT    NOT NULL DEFAULT ''
        );

        CREATE TABLE IF NOT EXISTS Duyurular (
            Id      INTEGER PRIMARY KEY AUTOINCREMENT,
            Baslik  TEXT    NOT NULL,
            Icerik  TEXT    NOT NULL,
            Tarih   TEXT    NOT NULL,
            Onemli  INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS Talepler (
            Id           INTEGER PRIMARY KEY AUTOINCREMENT,
            SakinId      INTEGER NOT NULL REFERENCES Sakinler(Id) ON DELETE RESTRICT,
            Tur          INTEGER NOT NULL,
            Baslik       TEXT    NOT NULL,
            Aciklama     TEXT    NOT NULL,
            Tarih        TEXT    NOT NULL,
            Durum        INTEGER NOT NULL DEFAULT 0,
            Yanit        TEXT    NOT NULL DEFAULT '',
            YanitTarihi  TEXT    NULL
        );

        CREATE INDEX IF NOT EXISTS IX_Aidatlar_Donem ON Aidatlar(Donem);
        CREATE INDEX IF NOT EXISTS IX_Giderler_Tarih ON Giderler(Tarih);
        """;

    public static void Olustur(Veritabani veritabani) => veritabani.IslemYap(() => veritabani.Calistir(Sql));
}
