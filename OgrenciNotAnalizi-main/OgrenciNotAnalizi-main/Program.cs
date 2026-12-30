// BLI 1117 - Konu 2: Öğrenci Ders Notu ve Başarı Analiz Otomasyonu
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

NotSistemi.OrnekKayitlariYukle();

bool devam = true;
while (devam)
{
    MenuYaz();
    Console.Write("Seçiminiz: ");
    string secim = (Console.ReadLine() ?? "").Trim();

    Console.WriteLine();
    switch (secim)
    {
        case "1":
            NotSistemi.OgrenciEkle();
            break;
        case "2":
            NotSistemi.TumunuListele();
            break;
        case "3":
            NotSistemi.OgrenciAra();
            break;
        case "4":
            NotSistemi.OrtalamayaGoreSirala();
            break;
        case "5":
            NotSistemi.RaporGoster();
            break;
        case "0":
            devam = false;
            Console.WriteLine("Program kapatıldı.");
            break;
        default:
            Console.WriteLine("Geçersiz seçim. Menüdeki numaralardan birini girin.");
            break;
    }

    Console.WriteLine();
}

static void MenuYaz()
{
    Console.WriteLine("===== ÖĞRENCİ NOT ANALİZİ =====");
    Console.WriteLine("1) Öğrenci ekle");
    Console.WriteLine("2) Tüm öğrencileri listele");
    Console.WriteLine("3) Öğrenci ara");
    Console.WriteLine("4) Ortalamaya göre sırala");
    Console.WriteLine("5) Sınıf raporu");
    Console.WriteLine("0) Çıkış");
}
