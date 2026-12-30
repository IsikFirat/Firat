# Öğrenci Ders Notu ve Başarı Analiz Otomasyonu

BLI 1117 Programlama Temelleri dönem ödevi.  
Konu 2: vize/final notları, ağırlıklı ortalama, harf notu, arama, sıralama ve özyinelemeli sınıf raporu.

## Çalıştırma

Bu klasörde:

```bash
dotnet run
```

Visual Studio gerekmez. .NET 9 SDK yeterlidir.

## Menü

1. Öğrenci ekle  
2. Tüm öğrencileri listele  
3. Öğrenci ara  
4. Ortalamaya göre sırala  
5. Sınıf raporu  
0. Çıkış  

Program açılınca 5 örnek öğrenci yüklüdür.

## Hesap kuralları

- Ortalama = Vize × 0.40 + Final × 0.60
- Geçme notu = 60
- Harf notu `if-else if` ile belirlenir: AA, BA, BB, CB, CC, DC, DD, FD, FF

## Ders yapıları

| Yapı | Nerede |
|------|--------|
| Değişken kapsamı | `NotSistemi` içindeki sınıf değişkenleri ve metot içi yerel değişkenler |
| Operatörler | Ağırlıklı ortalama, karşılaştırma, geçti/kaldı |
| Karar / döngü | `switch`, `if-else if`, `while`, `for` |
| Diziler | `isimler[]` ve çok boyutlu `notlar[,]` |
| String işlemleri | `Trim`, `ToLower`, `Contains`, `IndexOf` |
| Metotlar | Ekleme, listeleme, arama, sıralama, rapor |
| Özyineleme | `ToplamOrtalamaRecursive`, `BasariSayaciRecursive` |
| Dizi metodu | `Array.Sort` |
