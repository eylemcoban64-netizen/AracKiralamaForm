# 🚗 AracKiralamaForm — Araç Kiralama Otomasyonu

**AracKiralamaForm**, bir araç kiralama işletmesinin günlük süreçlerini dijital ortamda kolayca yönetebilmesi için **C# Windows Forms (.NET Framework)** ve **Microsoft SQL Server** kullanılarak geliştirilmiş masaüstü otomasyon uygulamasıdır.

Proje; kullanıcıların güvenli bir giriş ekranı (`GirisForm`) üzerinden sisteme erişmesini, ana yönetim paneline (`Form1`) yönlendirilmesini ve araç kiralama işlemlerini düzenli bir arayüz üzerinden gerçekleştirmesini amaçlar.

---

## 🎯 Projenin Amacı
- Kağıt üzerinde veya dağınık dosyalarda takip edilen araç kiralama süreçlerini tek bir masaüstü uygulamasında toplamak.
- Kullanıcı dostu bir arayüz ile hızlı işlem yapılmasını sağlamak.
- İlişkisel veritabanı yapısı sayesinde verileri düzenli, güvenli ve tutarlı biçimde saklamak.

## ✨ Öne Çıkan Özellikler
- 🔐 **Giriş Ekranı (`GirisForm`):** Uygulama açılışında kullanıcıyı karşılayan giriş arayüzü ve ana panele güvenli geçiş (`btnGiris_Click`).
- 🖥️ **Ana Yönetim Paneli (`Form1`):** Araç kiralama işlemlerinin yürütüldüğü merkezi kontrol ekranı.
- 🗄️ **Veritabanı Entegrasyonu:** `App.config` üzerinden yönetilen SQL Server bağlantı altyapısı.
- 🧩 **Modüler Form Yapısı:** Her formun tasarım, kod ve kaynak dosyalarının ayrıldığı düzenli mimari.

## 🛠️ Kullanılan Teknolojiler
- **Programlama Dili:** C#
- **Arayüz Çatısı:** Windows Forms (.NET Framework)
- **Veritabanı:** Microsoft SQL Server (SSMS)
- **Geliştirme Ortamı:** Microsoft Visual Studio
- **Sürüm Kontrolü:** Git & GitHub

## 📁 Proje Yapısı
```text
AracKiralamaForm/
├── GirisForm.cs              # Giriş ekranı iş mantığı ve yönlendirme kodları
├── GirisForm.Designer.cs     # Giriş ekranı tasarım bileşenleri
├── GirisForm.resx            # Giriş ekranı kaynak dosyaları
├── Form1.cs                  # Ana yönetim ekranı iş mantığı
├── Form1.Designer.cs         # Ana ekran tasarım bileşenleri
├── Form1.resx                # Ana ekran kaynak dosyaları
├── Program.cs                # Uygulamanın başlangıç noktası
├── App.config                # Uygulama ve veritabanı bağlantı ayarları
└── AracKiralamaForm.csproj   # Visual Studio proje dosyası
