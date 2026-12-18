# Kurumsal Teknik Servis ve Zimmet Takip Sistemi

> Şirket içi donanım zimmetleme, arıza kayıtları ve teknik servis süreçlerinin uçtan uca yönetilmesi amacıyla C# ve katmanlı mimari prensipleriyle geliştirilmiş masaüstü yönetim uygulaması.

---

## Temel Yetenekler

| Özellik | Açıklama |
| :--- | :--- |
| **Zimmet Yönetimi** | Personellere atanan bilgisayar, telefon ve çevre birimlerinin seri numarası bazlı takibini ve zimmet geçmişini yönetir. |
| **Arıza ve Servis Kayıtları** | Arızalanan cihazların **Servise Alındı**, **İşlemde**, **Parça Bekleniyor** ve **Teslim Edildi** aşamalarını kayıt altında tutar. |
| **Raporlama** | Departman bazlı cihaz dağılımını, zimmetli/boşta olan donanımları ve aktif arıza listesini görüntüler. |
| **Yetkilendirme** | **Yönetici** ve **Teknisyen** rolleri için ayrı erişim seviyeleri sunarak işlem güvenliğini sağlar. |

---

## Kullanılan Teknolojiler
- **Dil:** C# (.NET Framework / .NET Core)
- **Arayüz:** Windows Forms (WinForms)
- **Veritabanı:** Microsoft SQL Server (MSSQL / T-SQL)
- **Veri Erişim:** ADO.NET (`SqlConnection`, `SqlCommand`, Parametreli Sorgular)
- **Mimari:** Katmanlı Mimari (Entity, DataAccess, Business, UI)

---

## Mimari ve Klasör Yapısı
```text
kurumsal-teknik-servis-zimmet/
├── Entity/                  # Veritabanı tablolarına karşılık gelen model sınıfları (Cihaz, Personel, Arıza vb.)
├── DataAccess/              # MSSQL bağlantısı ve temel CRUD sorgularının yer aldığı katman
├── Business/                # Rol kontrolü, seri no doğrulama ve servis süreç kuralları
├── UI/                      # Windows Forms ekranları (Giriş, Zimmet, Servis Kayıt, Raporlama)
├── sql/
│   └── schema.sql           # MSSQL veritabanı, tablolar ve ilişkisel kısıtlamalar
├── TeknikServisZimmet.sln   # Visual Studio çözüm (solution) dosyası
└── README.md                # Proje dokümantasyonu
