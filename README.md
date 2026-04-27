# 🧾 Mini Stok Sistemi

Bu proje, C# Console Application kullanılarak geliştirilmiş ve SQL Server ile entegre edilmiş basit bir stok yönetim sistemidir.

## 🚀 Özellikler

- ➕ Ürün ekleme (SQL INSERT)
- 📋 Ürün listeleme (SQL SELECT)
- ❌ Ürün silme (SQL DELETE)
- 🔄 Ürün güncelleme (SQL UPDATE)
- 🔍 ID bazlı işlem yapma
- ⚠️ Hatalı girişlere karşı validation (TryParse)

## 🛠️ Kullanılan Teknolojiler

- C#
- .NET Console Application
- SQL Server (SQLEXPRESS)
- ADO.NET (SqlConnection, SqlCommand)
- Parametreli sorgular (@param)

## 🗄️ Veritabanı Yapısı

**Database:** MiniStokDb  
**Table:** Urunler

| Alan | Tip |
|-----|-----|
| Id | int (Primary Key, Identity) |
| UrunAdi | nvarchar(100) |
| Fiyat | decimal(18,2) |
| Stok | int |

## 🎯 Amaç

Bu proje, C# ve SQL Server kullanarak veri tabanı ile çalışan bir uygulama geliştirme mantığını öğrenmek amacıyla yapılmıştır.

## 📌 Öğrendiklerim

- C# ile SQL Server bağlantısı kurma
- ADO.NET kullanımı
- CRUD işlemlerini veritabanı üzerinden gerçekleştirme
- Parametreli sorgular ile güvenli veri işlemleri
- Kullanıcı girişlerini doğrulama (validation)



## ▶️ Nasıl Çalıştırılır

1. Projeyi klonlayın:
## ▶️ Nasıl Çalıştırılır

1. Projeyi klonlayın:

```bash
git clone https://github.com/mehmet-ali-turkmen/mini-stok-sistemi.git
```
2. SQL Server'da MiniStokDb veritabanını oluşturun
3. Urunler tablosunu oluşturun
4. Connection string'i kontrol edin
5. Visual Studio ile çalıştırın (F5)

## 💻 Geliştirici

Mehmet Ali Türkmen




