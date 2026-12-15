CREATE DATABASE KurumsalTeknikServisDB;
GO
USE KurumsalTeknikServisDB;
GO

CREATE TABLE Personeller (
    PersonelID INT PRIMARY KEY IDENTITY(1,1),
    AdSoyad NVARCHAR(100) NOT NULL,
    Departman NVARCHAR(50) NOT NULL,
    Unvan NVARCHAR(50),
    Eposta NVARCHAR(100) UNIQUE NOT NULL
);

CREATE TABLE Cihazlar (
    CihazID INT PRIMARY KEY IDENTITY(1,1),
    SeriNo NVARCHAR(50) UNIQUE NOT NULL,
    MarkaModel NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50) NOT NULL,
    Durum NVARCHAR(30) DEFAULT 'Depoda'
);

CREATE TABLE Zimmetler (
    ZimmetID INT PRIMARY KEY IDENTITY(1,1),
    CihazID INT FOREIGN KEY REFERENCES Cihazlar(CihazID),
    PersonelID INT FOREIGN KEY REFERENCES Personeller(PersonelID),
    ZimmetTarihi DATETIME DEFAULT GETDATE(),
    IadeTarihi DATETIME NULL,
    AktifMi BIT DEFAULT 1
);

CREATE TABLE ServisKayitlari (
    KayitID INT PRIMARY KEY IDENTITY(1,1),
    CihazID INT FOREIGN KEY REFERENCES Cihazlar(CihazID),
    ArizaAciklamasi NVARCHAR(500) NOT NULL,
    KayitTarihi DATETIME DEFAULT GETDATE(),
    TamamlanmaTarihi DATETIME NULL,
    ServisDurumu NVARCHAR(30) DEFAULT 'Beklemede',
    YapilanIslem NVARCHAR(500) NULL
);

INSERT INTO Personeller (AdSoyad, Departman, Unvan, Eposta) VALUES 
('Ahmet Yılmaz', 'Yazılım Geliştirme', 'Kıdemli Geliştirici', 'ahmet.yilmaz@kurum.com'),
('Zeynep Kaya', 'İnsan Kaynakları', 'İK Uzmanı', 'zeynep.kaya@kurum.com');

INSERT INTO Cihazlar (SeriNo, MarkaModel, Kategori, Durum) VALUES 
('SN-2026-001', 'Lenovo ThinkPad T14', 'Dizüstü Bilgisayar', 'Zimmetli'),
('SN-2026-002', 'Dell UltraSharp 27', 'Monitör', 'Depoda');
