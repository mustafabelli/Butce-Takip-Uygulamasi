# Bütçe Takip Uygulaması

Bu proje, C# Windows Forms kullanılarak geliştirilmiş basit bir kişisel bütçe takip uygulamasıdır. Kullanıcı gelir ve gider kayıtları ekleyebilir, eklenen kayıtları listeleyebilir, seçilen kayıtları silebilir ve toplam gelir, toplam gider ile genel bakiye bilgisini görüntüleyebilir.

## Projenin Amacı

Bu uygulamanın amacı, temel C# programlama mantığını ve Windows Forms arayüz geliştirme yapısını kullanarak gelir-gider takibi yapılabilen bir masaüstü uygulaması geliştirmektir.

## Özellikler

* Gelir kaydı ekleme
* Gider kaydı ekleme
* Gelir ve giderleri ayrı listelerde görüntüleme
* Seçilen gelir veya gider kaydını silme
* Toplam gelir hesaplama
* Toplam gider hesaplama
* Genel bakiye hesaplama
* Kullanıcıdan eksik bilgi alınması durumunda uyarı mesajı gösterme

## Kullanılan Teknolojiler

* C#
* Windows Forms
* .NET Framework 4.7.2
* Visual Studio

## Uygulama Mantığı

Kullanıcı başlık ve tutar bilgisi girerek ilgili kaydı gelir veya gider olarak ekler. Uygulama eklenen tutarları listeler üzerinden hesaplar ve ekranda toplam gelir, toplam gider ve genel bakiye değerlerini günceller.

Genel bakiye şu formüle göre hesaplanır:

```text
Genel Bakiye = Toplam Gelir - Toplam Gider
```

## Kurulum ve Çalıştırma

1. Projeyi bilgisayarınıza indirin veya klonlayın.
2. Visual Studio ile `butce.sln` dosyasını açın.
3. Projeyi derleyin.
4. Uygulamayı çalıştırın.

## Proje Yapısı

```text
Butce-Takip-Uygulamasi/
└── butce/
    ├── butce.sln
    └── butce/
        ├── Form1.cs
        ├── Form1.Designer.cs
        ├── Program.cs
        └── butce.csproj
```

## Geliştirme Fikirleri

* Kayıtların dosyaya veya veritabanına kaydedilmesi
* Kategori bazlı gelir-gider takibi
* Tarih bilgisi ekleme
* Aylık raporlama ekranı
* Grafiklerle gelir-gider analizi
* Daha modern bir kullanıcı arayüzü tasarımı

## Geliştirici

Mustafa Belli
