"""PlantUML'de karşılığı olmayan (veya daha okunaklı olması istenen) üç diyagramı SVG olarak üretir:
09-katmanli-mimari, 17-iletisim-talep, 19-gantt.
Çalıştırma: python svg_diyagramlar.py   (SVG dosyaları bu klasöre yazılır; tarayıcı veya Inkscape ile açılabilir.)"""
from datetime import date
from html import escape
from math import atan2, cos, sin
from pathlib import Path

KLASOR = Path(__file__).parent
TEAL, ACIK, LACI, LACIACIK, YAZI, CIZGI = "#0F766E", "#DCEFEC", "#1E3A5F", "#E2E8F4", "#0F172A", "#334155"


class Svg:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.p = [f'<rect width="{w}" height="{h}" fill="white"/>']

    def kutu(self, x, y, w, h, dolgu="white", cizgi=TEAL, r=6, kalin=1.4, ek=""):
        self.p.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="{dolgu}" stroke="{cizgi}" stroke-width="{kalin}" {ek}/>')

    def yazi(self, x, y, metin, boy=15, hiza="middle", kalin=400, renk=YAZI, ek=""):
        for i, satir in enumerate(metin.split("\n")):
            self.p.append(f'<text x="{x}" y="{y + i * boy * 1.3:.1f}" font-size="{boy}" text-anchor="{hiza}" font-weight="{kalin}" fill="{renk}" {ek}>{escape(satir)}</text>')

    def cizgi(self, x1, y1, x2, y2, renk=CIZGI, kalin=1.5, kesik=False):
        d = ' stroke-dasharray="7 5"' if kesik else ""
        self.p.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{renk}" stroke-width="{kalin}"{d}/>')

    def uc(self, x, y, aci, bos=False, b=11):
        """Ok ucu; bos=True ise UML gerçekleştirme (içi boş üçgen)."""
        n = [(x - b * cos(aci) + s * b * .5 * sin(aci), y - b * sin(aci) - s * b * .5 * cos(aci)) for s in (1, -1)]
        nok = " ".join(f"{a:.1f},{c:.1f}" for a, c in [(x, y), *n])
        self.p.append(f'<polygon points="{nok}" fill="{"white" if bos else CIZGI}" stroke="{CIZGI}" stroke-width="1.4"/>')

    def ok(self, x1, y1, x2, y2, kesik=False, bos=False):
        self.cizgi(x1, y1, x2, y2, kesik=kesik)
        self.uc(x2, y2, atan2(y2 - y1, x2 - x1), bos, 15 if bos else 11)

    def kaydet(self, ad):
        (KLASOR / ad).write_text(
            f'<svg xmlns="http://www.w3.org/2000/svg" width="{self.w}" height="{self.h}" viewBox="0 0 {self.w} {self.h}" '
            f'font-family="Segoe UI, Arial, sans-serif">\n' + "\n".join(self.p) + "\n</svg>\n", encoding="utf-8")


def mimari():
    s = Svg(970, 790)

    def paket(x, y, w, ad, alt, dolgu=ACIK, cizgi=TEAL):
        s.kutu(x, y, min(74, w / 2), 14, dolgu, cizgi, 3)
        s.kutu(x, y + 14, w, 70, dolgu, cizgi, 3)
        s.yazi(x + w / 2, y + 43, ad, 16, kalin=700)
        s.yazi(x + w / 2, y + 65, alt, 13, renk="#475569")

    def katman(y, ad, w=500):
        s.kutu(200, y, w, 140, "#FBFDFD", "#94A3B8", 8, 1.2)
        s.yazi(216, y + 25, ad, 15, "start", 700, LACI)

    def kutuphane(y, ad, alt):
        """Dış kütüphane kutusu ve onu kullanan katmandan gelen ok."""
        s.kutu(15, y, 165, 62, "#FFF7E6", "#B45309", 4, 1.4)
        s.yazi(97, y + 26, ad, 14 if len(ad) > 12 else 16, kalin=700)
        s.yazi(97, y + 47, alt, 12 if len(alt) > 21 else 13, renk="#475569")
        s.cizgi(200, y + 31, 180, y + 31); s.uc(180, y + 31, 3.14159265)

    s.yazi(97, 34, "Dış kütüphaneler", 14, kalin=700, renk="#B45309")
    katman(20, "Sunum katmanı: ApartmanYonetim.UI (Windows Forms + DevExpress bileşenleri)", 750)
    paket(216, 56, 100, "Program", "başlangıç")
    paket(338, 56, 160, "Formlar", "FrmTaban + 25 form")
    paket(520, 56, 236, "Kontroller", "BilgiKarti, ParaKutusu, TarihKutusu")
    paket(776, 56, 158, "Yardimcilar", "Tema, PdfKaydedici")
    katman(210, "İş katmanı: ApartmanYonetim.Core")
    paket(216, 246, 240, "Servisler", "AidatServisi, TahsilatServisi …")
    paket(476, 246, 208, "Raporlar", "Rapor, MakbuzRaporu …")
    katman(400, "Sözleşmeler: ApartmanYonetim.Core")
    paket(216, 436, 468, "Arayuzler", "IRepository<T>, IAidatRepository, IIslemYoneticisi, IRapor …", LACIACIK, LACI)
    katman(590, "Veri erişim katmanı: ApartmanYonetim.Core")
    paket(216, 626, 468, "Veri", "Veritabani, SqliteRepository<T>, AidatRepository …")
    kutuphane(72, "DevExpress WinForms", "DevExpress.Win.Grid")
    kutuphane(262, "DevExpress Reporting", "DevExpress.Reporting.Core")
    # FrmRaporOnizleme ve IRapor da XtraReport tipini kullanır.
    s.p.append(f'<path d="M200 150 H97 V262 M200 470 H97 V324" fill="none" stroke="{CIZGI}" stroke-width="1.5" stroke-dasharray="7 5"/>')
    s.uc(97, 262, 1.5707963); s.uc(97, 324, -1.5707963)
    kutuphane(642, "SQLite", "Microsoft.Data.Sqlite")
    s.kutu(770, 210, 180, 330, "#FBFDFD", "#94A3B8", 8, 1.2)
    s.yazi(860, 235, "Ortak: Core", 15, kalin=700, renk=LACI)
    paket(785, 246, 150, "Varliklar", "Aidat, Daire …")
    paket(785, 342, 150, "Istisnalar", "hata sınıfları")
    paket(785, 438, 150, "Yardimcilar", "Dogrulama, Bicim")
    # Veritabanı silindiri
    s.p.append(f'<path d="M785 645 v70 a75 13 0 0 0 150 0 v-70" fill="{LACIACIK}" stroke="{LACI}" stroke-width="1.4"/>'
               f'<ellipse cx="860" cy="645" rx="75" ry="13" fill="{LACIACIK}" stroke="{LACI}" stroke-width="1.4"/>')
    s.yazi(860, 684, "apartman.db", 16, kalin=700)
    s.yazi(860, 705, "veritabanı dosyası", 13, renk="#475569")
    s.ok(450, 160, 450, 210, True); s.yazi(460, 190, "kullanır", 14, "start")
    s.ok(860, 160, 860, 210, True); s.yazi(870, 190, "kullanır", 14, "start")
    s.ok(300, 350, 300, 400, True); s.yazi(310, 380, "arayüze bağımlı", 14, "start")
    s.ok(550, 350, 550, 400, True, True); s.yazi(563, 380, "IRapor'u uygular", 14, "start")
    s.ok(450, 590, 450, 540, True, True); s.yazi(463, 570, "arayüzleri uygular", 14, "start")
    s.ok(700, 280, 770, 280, True); s.yazi(735, 270, "kullanır", 14)
    s.ok(700, 460, 770, 460, True)
    s.p.append(f'<path d="M700 640 H735 V500 H770" fill="none" stroke="{CIZGI}" stroke-width="1.5" stroke-dasharray="7 5"/>')
    s.uc(770, 500, 0)
    s.ok(700, 676, 785, 676); s.yazi(742, 696, "SQL", 14)
    s.yazi(15, 749, "Program sınıfı, uygulama açılırken Veri katmanındaki repository nesnelerini oluşturup servislere kurucu metotla verir.", 13, "start", renk="#475569")
    s.yazi(15, 766, "Servisler somut repository sınıflarını tanımaz; veri erişimi için yalnızca Arayuzler paketini kullanır.", 13, "start", renk="#475569")
    s.yazi(15, 783, "Rapor önizleme formu da raporun somut sınıfını bilmez, IRapor arayüzü üzerinden çalışır.", 13, "start", renk="#475569")
    s.kaydet("09-katmanli-mimari.svg")


def iletisim():
    s = Svg(980, 800)
    BW, BH = 190, 50

    def nesne(cx, cy, ad, alt=None, arayuz=False):
        h = BH + (18 if alt else 0)
        s.kutu(cx - BW / 2, cy - h / 2, BW, h, LACIACIK if arayuz else ACIK, LACI if arayuz else TEAL, 4)
        y = cy + 5 - (9 if alt else 0)
        s.yazi(cx, y, ad, 15, kalin=600, ek='text-decoration="underline"')
        if alt:
            s.yazi(cx, y + 20, alt, 13, renk="#475569")

    def aktor(cx, cy, ad):
        s.p.append(f'<circle cx="{cx}" cy="{cy - 34}" r="11" fill="#1E293B"/>'
                   f'<path d="M{cx} {cy - 23} V{cy + 8} M{cx - 18} {cy - 12} H{cx + 18} M{cx} {cy + 8} L{cx - 15} {cy + 30} M{cx} {cy + 8} L{cx + 15} {cy + 30}" '
                   f'stroke="#1E293B" stroke-width="1.8" fill="none"/>')
        s.yazi(cx, cy + 50, ad, 16, kalin=700)

    def mesaj(x, y, metin, aci, hiza="start"):
        """Bağlantının yanına küçük yön oku ve numaralı mesaj yazar (aci: derece, 0 = sağa, 90 = aşağı)."""
        a = aci * 3.14159265 / 180
        dx, dy = 13 * cos(a), 13 * sin(a)
        s.cizgi(x - dx, y - 5 - dy, x + dx, y - 5 + dy, TEAL, 2)
        n = [(x + dx - 9 * cos(a) + k * 5 * sin(a), y - 5 + dy - 9 * sin(a) - k * 5 * cos(a)) for k in (1, -1)]
        s.p.append(f'<polygon points="{x + dx:.1f},{y - 5 + dy:.1f} ' + " ".join(f"{p:.1f},{q:.1f}" for p, q in n) + f'" fill="{TEAL}"/>')
        s.yazi(x + (20 if hiza == "start" else -20), y, metin, 15, hiza)

    # Bağlantılar
    s.cizgi(90, 85, 235, 85); s.cizgi(890, 85, 745, 85)
    s.cizgi(75, 150, 235, 300); s.cizgi(905, 150, 745, 300)
    s.cizgi(330, 119, 330, 295); s.cizgi(650, 119, 650, 295)
    s.cizgi(370, 345, 470, 495); s.cizgi(610, 345, 510, 495)
    s.cizgi(260, 345, 160, 495)
    s.cizgi(225, 520, 395, 520); s.cizgi(490, 545, 490, 705)

    aktor(60, 90, "Sakin"); aktor(920, 90, "Yönetici")
    nesne(330, 85, ":FrmTalepler", "sakin oturumu"); nesne(650, 85, ":FrmTalepler", "yönetici oturumu")
    nesne(330, 320, ":FrmTalepDetay"); nesne(650, 320, ":FrmTalepYanit")
    nesne(130, 520, "talep :Talep"); nesne(490, 520, ":TalepServisi"); nesne(490, 730, ":ITalepRepository", None, True)

    s.yazi(163, 66, "1: btnYeni_Click()", 15); mesaj(163, 107, "", 0)
    s.yazi(817, 66, "3: btnYanitla_Click()", 15); mesaj(817, 107, "", 180)
    mesaj(350, 180, "1.1: new FrmTalepDetay(…)", 90)
    mesaj(630, 240, "3.1: new FrmTalepYanit(…)", 90, "end")
    mesaj(120, 245, "", 43); s.yazi(100, 275, "2: btnKaydet_\nClick()", 15)
    mesaj(860, 245, "", 137); s.yazi(884, 275, "4: btnKaydet_\nClick()", 15)
    mesaj(180, 425, "2.1: new Talep", 124, "end")
    mesaj(400, 420, "", 56); s.yazi(390, 445, "2.2: Olustur(talep)", 15, "end")
    mesaj(582, 420, "4.1: Yanitla(talepId, durum, yanit, tarih)", 124)
    mesaj(310, 510, "", 180); s.yazi(310, 548, "4.1.2: Yanitla(durum,\nyanit, tarih)", 15)
    mesaj(515, 595, "2.2.1: Ekle(talep)", 90)
    mesaj(515, 632, "4.1.1: Getir(talepId)", 90)
    mesaj(515, 669, "4.1.3: Guncelle(talep)", 90)
    s.kaydet("17-iletisim-talep.svg")


def gantt():
    isler = [
        ("Konu seçimi ve gereksinim analizi", (10, 12), (10, 23), 0),
        ("UML diyagramlarının tasarımı", (10, 19), (10, 30), 0),
        ("Veritabanı (ER) tasarımı", (10, 26), (11, 6), 0),
        ("Varlık sınıfları", (11, 2), (11, 13), 1),
        ("Veri erişim katmanı", (11, 9), (11, 20), 1),
        ("İş servisleri", (11, 16), (12, 4), 1),
        ("Formlar ve arayüz", (11, 23), (12, 11), 1),
        ("PDF raporları", (12, 7), (12, 16), 1),
        ("Birim testleri ve hata düzeltme", (11, 23), (12, 18), 2),
        ("Kurulum paketi (setup)", (12, 16), (12, 18), 2),
        ("Rapor ve sunum hazırlığı", (12, 14), (12, 25), 2),
    ]
    taslar = [("Tasarım tamam", (11, 6), 2), ("Çekirdek hazır", (12, 4), 5), ("Teslim", (12, 25), 10)]
    renk = [LACI, TEAL, "#B45309"]
    X0, KOL, SAT, Y0 = 285, 63, 40, 80
    s = Svg(X0 + 11 * KOL + 20, Y0 + len(isler) * SAT + 60)
    bas = date(2026, 10, 12)
    alt = Y0 + len(isler) * SAT

    def x(ay, gun, son=False):
        g = (date(2026, ay, gun) - bas).days + (1 if son else 0)
        hafta, kalan = divmod(g, 7)
        return X0 + (hafta + min(kalan, 5) / 5) * KOL  # iş günleri

    for ad, a, b in [("Ekim 2026", 0, 3), ("Kasım 2026", 3, 7), ("Aralık 2026", 7, 11)]:
        s.kutu(X0 + a * KOL, 12, (b - a) * KOL, 30, LACI, "white", 0)
        s.yazi(X0 + (a + b) / 2 * KOL, 33, ad, 15, kalin=700, renk="white")
    for i in range(11):
        t = date.fromordinal(bas.toordinal() + 7 * i)
        s.kutu(X0 + i * KOL, 42, KOL, 30, LACIACIK, "white", 0)
        s.yazi(X0 + (i + .5) * KOL, 62, f"{t.day:02}.{t.month:02}", 14)
    s.yazi(20, 62, "İş paketi  /  hafta başlangıcı", 14, "start", 700)
    for i, (ad, b, e, f) in enumerate(isler):
        y = Y0 + i * SAT
        if i % 2 == 0:
            s.p.append(f'<rect x="10" y="{y}" width="{s.w - 20}" height="{SAT}" fill="#F5F8FA"/>')
    for i in range(12):
        s.cizgi(X0 + i * KOL, Y0 - 8, X0 + i * KOL, alt, "#D5DDE5", 1)
    for i, (ad, b, e, f) in enumerate(isler):
        y = Y0 + i * SAT
        s.yazi(20, y + 26, f"{i + 1}. {ad}", 15, "start")
        a, c = x(*b), x(*e, True)
        s.kutu(a + 1, y + 9, c - a - 2, 22, renk[f], renk[f], 4)
    for ad, g, i in taslar:
        cx, cy = x(*g, True), Y0 + i * SAT + 20
        s.p.append(f'<polygon points="{cx},{cy-10} {cx+10},{cy} {cx},{cy+10} {cx-10},{cy}" fill="#FACC15" stroke="{YAZI}" stroke-width="1.3"/>')
        if ad != "Teslim":
            s.yazi(cx + 16, cy + 5, ad, 14, "start", 600)
        else:
            s.yazi(x(12, 14) - 8, cy + 5, ad + " 25.12", 14, "end", 600)
    lx = 20
    for ad, r in [("Analiz ve tasarım", renk[0]), ("Geliştirme", renk[1]), ("Test ve teslim", renk[2])]:
        s.kutu(lx, alt + 24, 24, 14, r, r, 3); s.yazi(lx + 32, alt + 36, ad, 14, "start"); lx += 185
    s.p.append(f'<polygon points="{lx+10},{alt+21} {lx+20},{alt+31} {lx+10},{alt+41} {lx},{alt+31}" fill="#FACC15" stroke="{YAZI}"/>')
    s.yazi(lx + 28, alt + 36, "Kilometre taşı", 14, "start")
    s.kaydet("19-gantt.svg")


if __name__ == "__main__":
    mimari(); iletisim(); gantt()
