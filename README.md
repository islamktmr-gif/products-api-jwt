# Web API Production - N-Tier Architecture & JWT

Bu proje, C# ve ASP.NET Core kullanılarak geliştirilmiş, N-Tier (Çok Katmanlı) mimari prensiplerine sadık kalınarak oluşturulmuş bir RESTful Web API projesidir. Sistemde güvenli erişim için JWT (JSON Web Token) tabanlı kimlik doğrulama kullanılmıştır.

## 🚀 Teknolojiler
* C# & .NET Core
* Entity Framework Core
* JWT (JSON Web Token)
* [Kullandığın Veritabanı: örn. MS SQL Server / PostgreSQL]

## 🏗️ Mimari Yapı (N-Tier)
Proje, bağımlılıkları (dependency) en aza indirmek ve temiz kod (clean code) prensiplerini uygulamak amacıyla katmanlara ayrılmıştır:

* **Core:** Projenin kalbidir. Evrensel kurallar, interfaceler ve tüm projede kullanılabilecek ortak (cross-cutting) özellikler burada yer alır.
* **Entities:** Veritabanı tablolarına karşılık gelen temel model ve nesnelerimizin bulunduğu katmandır.
* **Data Access:** Veritabanı işlemlerinin (CRUD) yapıldığı, Entity Framework Core yapılandırmalarının bulunduğu katmandır.
* **Business:** İş kurallarının uygulandığı katmandır. Veri tabanından gelen veriler burada mantıksal süzgeçten geçer.
* **ProductApi:** İstemcilere (Client) sunulan son noktadır. Controller'lar ve JWT Authorization ayarları bu katmanda bulunur.

## 🔐 Özellikler
* Çok katmanlı mimari ile sürdürülebilir ve ölçeklenebilir kod yapısı.
* Bağımlılık Enjeksiyonu (Dependency Injection) kullanımı.
* JWT ile güvenli endpoint yönetimi.

## 💻 Kurulum
Projeyi bilgisayarınıza indirip çalıştırmak için:
1. Repoyu klonlayın: `git clone https://github.com/KULLANICI_ADIN/REPOSUNUN_ADI.git`
2. Veritabanı bağlantı cümlenizi `appsettings.json` içerisine ekleyin.
3. Package Manager Console üzerinden `Update-Database` komutunu çalıştırarak veritabanını oluşturun.
4. Projeyi ayağa kaldırın.
