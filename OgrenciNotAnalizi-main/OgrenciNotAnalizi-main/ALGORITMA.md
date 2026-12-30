# Algoritma ve sözde kod

## Doğal dil

Program açılınca 5 örnek öğrenci yüklenir. Kullanıcı menüden işlem seçer. Öğrenci eklenirken ad, vize ve final alınır. Not 0-100 dışında ise tekrar sorulur. Ortalama, vizenin yüzde 40'ı ile finalin yüzde 60'ı toplanarak bulunur. Ortalamaya göre harf notu ve geçti/kaldı yazılır. Arama, adda geçen metne göre yapılır. Sıralama ortalamaya göre yapılır. Sınıf ortalaması ve geçen öğrenci sayısı özyinelemeli metotlarla hesaplanır.

## Sözde kod

```
BAŞLA
  örnek öğrencileri yükle
  devam = doğru
  devam doğru olduğu sürece
    menüyü yaz
    seçim oku
    seçim 1 ise öğrenci ekle
    seçim 2 ise tümünü listele
    seçim 3 ise öğrenci ara
    seçim 4 ise ortalamaya göre sırala
    seçim 5 ise sınıf raporu göster
    seçim 0 ise devam = yanlış
    değilse geçersiz seçim yaz
  DÖNGÜ SONU
BİTİR

FONKSİYON OrtalamaHesapla(index)
  vize = notlar[index, 0]
  final = notlar[index, 1]
  DÖNDÜR vize * 0.40 + final * 0.60

FONKSİYON HarfNotu(ortalama)
  ortalama >= 90 ise AA
  değilse ortalama >= 85 ise BA
  değilse ortalama >= 80 ise BB
  değilse ortalama >= 75 ise CB
  değilse ortalama >= 70 ise CC
  değilse ortalama >= 65 ise DC
  değilse ortalama >= 60 ise DD
  değilse ortalama >= 50 ise FD
  değilse FF

FONKSİYON ToplamOrtalamaRecursive(index)
  index >= öğrenci sayısı ise DÖNDÜR 0
  DÖNDÜR OrtalamaHesapla(index) + ToplamOrtalamaRecursive(index + 1)

FONKSİYON BasariSayaciRecursive(index)
  index >= öğrenci sayısı ise DÖNDÜR 0
  bu öğrenci geçtiyse 1, kaldiysa 0
  DÖNDÜR sonuç + BasariSayaciRecursive(index + 1)
```
