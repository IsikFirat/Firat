using System.Net;

var app = WebApplication.CreateBuilder(args).Build();
const string Dosya = "veri.txt";
string[] gunler = { "", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma" };
var okul = new OgrenciListesi();
Yukle();

app.MapGet("/", (string? no) => Sayfa(no, ""));

app.MapPost("/ogrenci", async (HttpRequest istek) =>
{
    var f = await istek.ReadFormAsync();
    string no = Temizle(f["no"]), ad = Temizle(f["ad"]);
    if (no == "" || !no.All(char.IsDigit) || ad == "") return Sayfa(null, "Öğrenci numarası (rakam) ve ad soyad zorunlu.");
    if (no.Length > 12) return Sayfa(null, "Öğrenci numarası en fazla 12 karakter olabilir.");
    if (ad.Any(char.IsDigit)) return Sayfa(null, "Ad soyadda rakam olamaz.");
    if (!okul.Ekle(no, ad)) return Sayfa(null, "Bu numara zaten kayıtlı.");
    Kaydet();
    return Git(no);
});

app.MapPost("/ogrenci-sil", async (HttpRequest istek) =>
{
    var f = await istek.ReadFormAsync();
    okul.Sil(f["no"].ToString());
    Kaydet();
    return Results.Redirect("/");
});

app.MapPost("/ekle", async (HttpRequest istek) =>
{
    var f = await istek.ReadFormAsync();
    var o = okul.Bul(f["no"].ToString());
    if (o == null) return Sayfa(null, "Önce bir öğrenci seç.");
    string kod = Temizle(f["kod"]).ToUpperInvariant(), ad = Temizle(f["ad"]);
    if (kod == "" || ad == "") return Sayfa(o.No, "Ders kodu ve adı boş bırakılamaz.");
    if (ad.Any(char.IsDigit)) return Sayfa(o.No, "Ders adında rakam olamaz.");
    if (!int.TryParse(f["gun"], out int gun) || gun < 1 || gun > 5) return Sayfa(o.No, "Gün seçmelisin.");
    if (!int.TryParse(f["bas"], out int bas) || !int.TryParse(f["bit"], out int bit)
        || bas < 8 || bas > 20 || bit > 21 || bit <= bas || bit - bas > 4)
        return Sayfa(o.No, "Saatler 8-21 arasında olmalı; ders en az 1, en fazla 4 saat sürebilir.");
    string? hata = o.Dersler.Ekle(new Ders { Kod = kod, Ad = ad, Gun = gun, Baslangic = bas, Bitis = bit });
    if (hata != null) return Sayfa(o.No, hata);
    Kaydet();
    return Git(o.No);
});

app.MapPost("/birak", async (HttpRequest istek) =>
{
    var f = await istek.ReadFormAsync();
    var o = okul.Bul(f["no"].ToString());
    if (o == null) return Results.Redirect("/");
    o.Dersler.Birak(f["kod"].ToString());
    Kaydet();
    return Git(o.No);
});

app.Run();

string Temizle(string? s) => (s ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ').Trim();
string H(string s) => WebUtility.HtmlEncode(s);
IResult Git(string no) => Results.Redirect("/?no=" + Uri.EscapeDataString(no));

// Listeleri dosyaya yazar: O = öğrenci, D = o öğrencinin dersi
void Kaydet()
{
    var satirlar = new List<string>();
    for (Ogrenci? o = okul.Bas; o != null; o = o.Sonraki)
    {
        satirlar.Add($"O\t{o.No}\t{o.Ad}");
        for (Ders? d = o.Dersler.Bas; d != null; d = d.Sonraki)
            satirlar.Add($"D\t{d.Kod}\t{d.Ad}\t{d.Gun}\t{d.Baslangic}\t{d.Bitis}");
    }
    File.WriteAllLines(Dosya, satirlar);
}

void Yukle()
{
    if (!File.Exists(Dosya)) return;
    Ogrenci? son = null;
    foreach (var satir in File.ReadAllLines(Dosya))
    {
        var p = satir.Split('\t');
        if (p[0] == "O" && p.Length == 3)
        {
            okul.Ekle(p[1], p[2]);
            son = okul.Bul(p[1]);
        }
        else if (p[0] == "D" && p.Length == 6 && son != null)
            son.Dersler.Ekle(new Ders { Kod = p[1], Ad = p[2], Gun = int.Parse(p[3]),
                Baslangic = int.Parse(p[4]), Bitis = int.Parse(p[5]) });
    }
}

IResult Sayfa(string? no, string mesaj)
{
    string ogrenciler = "";
    for (Ogrenci? x = okul.Bas; x != null; x = x.Sonraki)
        ogrenciler += $"<a href='/?no={x.No}'>{x.No} - {H(x.Ad)}</a> ";

    string panel = "<p>Ders işlemleri için bir öğrenci ekle veya seç.</p>";
    var o = no == null ? null : okul.Bul(no);
    if (o != null)
    {
        string satirlar = "";
        int ders = 0, saat = 0;
        for (Ders? d = o.Dersler.Bas; d != null; d = d.Sonraki)
        {
            ders++;
            saat += d.Bitis - d.Baslangic;
            satirlar += $"""
                <tr><td>{gunler[d.Gun]}</td><td>{d.Baslangic:00}:00-{d.Bitis:00}:00</td><td>{H(d.Kod)}</td><td>{H(d.Ad)}</td>
                <td><form method="post" action="/birak"><input type="hidden" name="no" value="{o.No}">
                <input type="hidden" name="kod" value="{H(d.Kod)}"><button>Bırak</button></form></td></tr>
                """;
        }
        string secenekler = "";
        for (int i = 1; i <= 5; i++) secenekler += $"<option value='{i}'>{gunler[i]}</option>";

        string baslar = "";
        for (int s = 8; s <= 20; s++) baslar += $"<option value='{s}'>{s:00}:00</option>";

        panel = $"""
            <h2>{H(o.Ad)} ({o.No})</h2>
            <form method="post" action="/ekle">
              <input type="hidden" name="no" value="{o.No}">
              <input name="kod" placeholder="Ders kodu *" required pattern=".*\S.*">
              <input name="ad" placeholder="Ders adı *" required pattern="[^0-9]*[^0-9\s][^0-9]*" title="Rakam yazılamaz" oninput="this.value=this.value.replace(/[0-9]/g,'')">
              <select name="gun" required><option value="">Gün seç *</option>{secenekler}</select>
              <select name="bas" required onchange="bitisDoldur(this)"><option value="">Başlangıç *</option>{baslar}</select>
              <select name="bit" required><option value="">Bitiş *</option></select>
              <button>Ders ekle</button>
            </form>
            <table><tr><th>Gün</th><th>Saat</th><th>Kod</th><th>Ders</th><th></th></tr>{satirlar}</table>
            <p>Toplam: {ders} ders, haftada {saat} saat</p>
            <form method="post" action="/ogrenci-sil" onsubmit="return confirm('Öğrenci silinsin mi?')">
              <input type="hidden" name="no" value="{o.No}"><button>Öğrenciyi sil</button></form>
            """;
    }

    string html = $$"""
        <!doctype html>
        <html lang="tr"><head><meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>Ders Kayıt</title>
        <style>
          body { font-family: sans-serif; max-width: 800px; margin: 30px auto; padding: 0 16px; }
          input, select, button { padding: 8px; margin: 4px 0; }
          table { width: 100%; border-collapse: collapse; margin-top: 20px; }
          th, td { border-bottom: 1px solid #ccc; padding: 8px; text-align: left; }
          a { display: inline-block; margin: 4px 8px 4px 0; }
          .hata { color: #c00; font-weight: bold; }
        </style></head><body>
        <h1>Ders Kayıt ve Programı</h1>
        <p class="hata">{{H(mesaj)}}</p>
        <form method="post" action="/ogrenci">
          <input name="no" placeholder="Öğrenci no *" required pattern="[0-9]{1,12}" maxlength="12" inputmode="numeric" oninput="this.value=this.value.replace(/[^0-9]/g,'')">
          <input name="ad" placeholder="Ad soyad *" required pattern="[^0-9]*[^0-9\s][^0-9]*" title="Rakam yazılamaz" oninput="this.value=this.value.replace(/[0-9]/g,'')">
          <button>Öğrenci ekle</button>
        </form>
        <p>{{ogrenciler}}</p>
        {{panel}}
        <script>
          // Bitiş listesinde yalnızca başlangıçtan 1-4 saat sonrası görünür
          function bitisDoldur(bas) {
            const bit = bas.form.bit;
            bit.length = 1;
            if (!bas.value) return;
            for (let s = +bas.value + 1; s <= Math.min(+bas.value + 4, 21); s++)
              bit.add(new Option(String(s).padStart(2, "0") + ":00", s));
          }
        </script>
        </body></html>
        """;
    return Results.Content(html, "text/html; charset=utf-8");
}

class Ders
{
    public string Kod = "", Ad = "";
    public int Gun, Baslangic, Bitis;
    public Ders? Sonraki;
}

// Tek yönlü bağlı liste: bir öğrencinin dersleri (gün ve saate göre sıralı)
class DersListesi
{
    public Ders? Bas { get; private set; }

    static bool Once(Ders a, Ders b) => a.Gun < b.Gun || (a.Gun == b.Gun && a.Baslangic < b.Baslangic);

    public string? Ekle(Ders yeni)
    {
        for (Ders? d = Bas; d != null; d = d.Sonraki)
            if (d.Kod == yeni.Kod || (d.Gun == yeni.Gun && yeni.Baslangic < d.Bitis && d.Baslangic < yeni.Bitis))
                return $"Eklenemedi: {d.Kod} dersiyle aynı kod veya saat çakışması.";

        if (Bas == null || Once(yeni, Bas))
        {
            yeni.Sonraki = Bas;
            Bas = yeni;
            return null;
        }
        Ders onceki = Bas;
        while (onceki.Sonraki != null && Once(onceki.Sonraki, yeni)) onceki = onceki.Sonraki;
        yeni.Sonraki = onceki.Sonraki;
        onceki.Sonraki = yeni;
        return null;
    }

    public void Birak(string kod)
    {
        Ders? onceki = null;
        for (Ders? d = Bas; d != null; onceki = d, d = d.Sonraki)
        {
            if (d.Kod != kod) continue;
            if (onceki == null) Bas = d.Sonraki;
            else onceki.Sonraki = d.Sonraki;
            return;
        }
    }
}

class Ogrenci
{
    public string No = "", Ad = "";
    public DersListesi Dersler = new();
    public Ogrenci? Sonraki;
}

// İkinci bağlı liste: öğrenciler
class OgrenciListesi
{
    public Ogrenci? Bas { get; private set; }

    public Ogrenci? Bul(string no)
    {
        for (Ogrenci? o = Bas; o != null; o = o.Sonraki)
            if (o.No == no) return o;
        return null;
    }

    public bool Ekle(string no, string ad)
    {
        if (Bul(no) != null) return false;
        var yeni = new Ogrenci { No = no, Ad = ad };
        if (Bas == null) { Bas = yeni; return true; }
        var son = Bas;
        while (son.Sonraki != null) son = son.Sonraki;
        son.Sonraki = yeni;
        return true;
    }

    public void Sil(string no)
    {
        Ogrenci? onceki = null;
        for (Ogrenci? o = Bas; o != null; onceki = o, o = o.Sonraki)
        {
            if (o.No != no) continue;
            if (onceki == null) Bas = o.Sonraki;
            else onceki.Sonraki = o.Sonraki;
            return;
        }
    }
}
