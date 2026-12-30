// Öğrenci notlarını dizilerde tutar, hesaplar, arar ve sıralar.
class NotSistemi
{
    // Sınıf düzeyinde değişkenler: bütün metotlar bunları görür.
    const int Kapasite = 50;
    const double VizeAgirlik = 0.40;
    const double FinalAgirlik = 0.60;
    const double GecmeNotu = 60.0;

    static string[] isimler = new string[Kapasite];
    // Çok boyutlu dizi: [öğrenci, 0] = vize, [öğrenci, 1] = final
    static double[,] notlar = new double[Kapasite, 2];
    static int ogrenciSayisi = 0;

    public static void OrnekKayitlariYukle()
    {
        EkleKayit("Ayşe Yılmaz", 70, 80);
        EkleKayit("Mehmet Demir", 45, 50);
        EkleKayit("Zeynep Kara", 90, 95);
        EkleKayit("Ali Çelik", 60, 55);
        EkleKayit("Elif Şahin", 30, 40);
    }

    public static void OgrenciEkle()
    {
        if (ogrenciSayisi >= Kapasite)
        {
            Console.WriteLine("Liste dolu. Daha fazla öğrenci eklenemez.");
            return;
        }

        Console.Write("Öğrenci adı: ");
        string ad = (Console.ReadLine() ?? "").Trim();
        if (ad.Length < 2)
        {
            Console.WriteLine("Ad en az 2 karakter olmalıdır.");
            return;
        }

        double vize = NotOku("Vize notu (0-100): ");
        double final = NotOku("Final notu (0-100): ");
        EkleKayit(ad, vize, final);
        Console.WriteLine("Kayıt eklendi.");
        YazdirOgrenci(ogrenciSayisi - 1);
    }

    public static void TumunuListele()
    {
        if (ListeBosMu()) return;

        Console.WriteLine();
        Console.WriteLine("No  Ad Soyad              Vize   Final  Ort    Harf  Durum");
        Console.WriteLine("--------------------------------------------------------------");
        for (int i = 0; i < ogrenciSayisi; i++)
        {
            YazdirOgrenci(i);
        }
    }

    public static void OgrenciAra()
    {
        if (ListeBosMu()) return;

        Console.Write("Aranacak ad veya parça: ");
        string aranan = (Console.ReadLine() ?? "").Trim();
        if (aranan.Length == 0)
        {
            Console.WriteLine("Arama metni boş olamaz.");
            return;
        }

        // String işlemleri: büyük/küçük harf farkını kaldırıp içinde ara.
        string arananKucuk = aranan.ToLower();
        int bulunan = 0;

        for (int i = 0; i < ogrenciSayisi; i++)
        {
            string adKucuk = isimler[i].ToLower();
            if (adKucuk.Contains(arananKucuk) || adKucuk.IndexOf(arananKucuk) >= 0)
            {
                YazdirOgrenci(i);
                bulunan++;
            }
        }

        if (bulunan == 0)
        {
            Console.WriteLine("Eşleşen öğrenci bulunamadı.");
        }
        else
        {
            Console.WriteLine(bulunan + " kayıt bulundu.");
        }
    }

    public static void OrtalamayaGoreSirala()
    {
        if (ListeBosMu()) return;

        // Array.Sort iki diziyi birlikte sıralar: ortalama + öğrenci sırası
        double[] ortalamalar = new double[ogrenciSayisi];
        int[] siralar = new int[ogrenciSayisi];

        for (int i = 0; i < ogrenciSayisi; i++)
        {
            ortalamalar[i] = OrtalamaHesapla(i);
            siralar[i] = i;
        }

        Array.Sort(ortalamalar, siralar);

        Console.WriteLine();
        Console.WriteLine("Ortalamaya göre sıralı liste (yüksekten düşüğe):");
        Console.WriteLine("No  Ad Soyad              Vize   Final  Ort    Harf  Durum");
        Console.WriteLine("--------------------------------------------------------------");

        for (int i = ogrenciSayisi - 1; i >= 0; i--)
        {
            YazdirOgrenci(siralar[i]);
        }
    }

    public static void RaporGoster()
    {
        if (ListeBosMu()) return;

        // Özyinelemeli metotlar: döngü yerine kendini çağırarak hesaplar.
        double toplam = ToplamOrtalamaRecursive(0);
        double sinifOrt = toplam / ogrenciSayisi;
        int basarili = BasariSayaciRecursive(0);
        int kalan = ogrenciSayisi - basarili;

        Console.WriteLine();
        Console.WriteLine("===== SINIF RAPORU =====");
        Console.WriteLine("Öğrenci sayısı     : " + ogrenciSayisi);
        Console.WriteLine("Sınıf ortalaması   : " + sinifOrt.ToString("0.00"));
        Console.WriteLine("Sınıf harf notu    : " + HarfNotu(sinifOrt));
        Console.WriteLine("Geçen öğrenci      : " + basarili);
        Console.WriteLine("Kalan öğrenci      : " + kalan);
        Console.WriteLine("Geçme notu         : " + GecmeNotu);
        Console.WriteLine("Ağırlık            : Vize %" + (VizeAgirlik * 100) + " + Final %" + (FinalAgirlik * 100));
    }

    // Özyineleme: son öğrenciye gelince durur, geri dönerken notları toplar.
    static double ToplamOrtalamaRecursive(int index)
    {
        if (index >= ogrenciSayisi)
        {
            return 0;
        }

        return OrtalamaHesapla(index) + ToplamOrtalamaRecursive(index + 1);
    }

    // Özyineleme: her öğrencinin geçip geçmediğini sayar.
    static int BasariSayaciRecursive(int index)
    {
        if (index >= ogrenciSayisi)
        {
            return 0;
        }

        int buOgrenci = OrtalamaHesapla(index) >= GecmeNotu ? 1 : 0;
        return buOgrenci + BasariSayaciRecursive(index + 1);
    }

    static void EkleKayit(string ad, double vize, double final)
    {
        isimler[ogrenciSayisi] = ad;
        notlar[ogrenciSayisi, 0] = vize;
        notlar[ogrenciSayisi, 1] = final;
        ogrenciSayisi++;
    }

    static double OrtalamaHesapla(int index)
    {
        double vize = notlar[index, 0];
        double final = notlar[index, 1];
        return (vize * VizeAgirlik) + (final * FinalAgirlik);
    }

    static string HarfNotu(double ortalama)
    {
        if (ortalama >= 90) return "AA";
        else if (ortalama >= 85) return "BA";
        else if (ortalama >= 80) return "BB";
        else if (ortalama >= 75) return "CB";
        else if (ortalama >= 70) return "CC";
        else if (ortalama >= 65) return "DC";
        else if (ortalama >= 60) return "DD";
        else if (ortalama >= 50) return "FD";
        else return "FF";
    }

    static string DurumYazisi(double ortalama)
    {
        if (ortalama >= GecmeNotu) return "Geçti";
        else return "Kaldı";
    }

    static void YazdirOgrenci(int index)
    {
        double ort = OrtalamaHesapla(index);
        string satir =
            (index + 1).ToString().PadRight(4) +
            isimler[index].PadRight(22) +
            notlar[index, 0].ToString("0.0").PadRight(7) +
            notlar[index, 1].ToString("0.0").PadRight(7) +
            ort.ToString("0.00").PadRight(7) +
            HarfNotu(ort).PadRight(6) +
            DurumYazisi(ort);
        Console.WriteLine(satir);
    }

    static double NotOku(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string giris = Console.ReadLine() ?? "";
            double not;
            bool sayiMi = double.TryParse(giris, out not);
            if (sayiMi && not >= 0 && not <= 100)
            {
                return not;
            }

            Console.WriteLine("Geçersiz not. 0 ile 100 arasında bir sayı girin.");
        }
    }

    static bool ListeBosMu()
    {
        if (ogrenciSayisi == 0)
        {
            Console.WriteLine("Listede öğrenci yok.");
            return true;
        }

        return false;
    }
}
