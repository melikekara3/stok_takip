# Stok Takip API

ASP.NET Core Web API ile geliştirilmiş basit bir stok takip uygulaması. Ürün, kategori ve stok giriş/çıkış işlemlerini yönetir.

## Kullanılan teknolojiler

- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core (SQLite)
- Swagger
- JWT ile kimlik doğrulama

## Neler yapabiliyor?

- Ürün ve kategori ekleme, listeleme, güncelleme, silme
- Stok girişi ve çıkışı
- Stok miktarının hareketlerden hesaplanması (girişler − çıkışlar)
- Stoktan fazla çıkış yapılmasını engelleme
- Kritik seviyenin altına düşen ürünleri listeleme
- Kullanıcı kaydı ve girişi (şifreler hash'lenerek saklanır)
- Girişte JWT token üretimi (60 dakika geçerli)
- Ürün, kategori ve stok adreslerine sadece giriş yapmış kullanıcı erişebilir

## Proje yapısı

```
Controllers/   İstekleri karşılayan sınıflar
Services/      İş kuralları ve veritabanı işlemleri
models/        Veritabanı sınıfları ve DTO'lar
Data/          AppDbContext
Migrations/    Veritabanı değişiklik dosyaları
wwwroot/       Basit arayüz sayfası
```

## Çalıştırma

Gereken: [.NET 8 SDK](https://dotnet.microsoft.com/download)

```
git clone <bu deponun adresi>
cd stok_takip
dotnet user-secrets set "Jwt:Anahtar" "en-az-32-karakterlik-gizli-bir-metin-yaz"
dotnet run --launch-profile https
```

JWT'yi imzalayan gizli anahtar güvenlik için repoda tutulmuyor, [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) ile her bilgisayarda ayrıca verilmesi gerekiyor (en az 32 karakter). Visual Studio'da projeye sağ tıklayıp **Manage User Secrets** ile de eklenebilir:

```json
{
  "Jwt": {
    "Anahtar": "en-az-32-karakterlik-gizli-bir-metin-yaz"
  }
}
```

Uygulama ilk açılışta veritabanını (`stok.db`) kendisi oluşturur ve birkaç örnek kayıt ekler.

- Arayüz: https://localhost:7171
- Swagger: https://localhost:7171/swagger

Visual Studio kullanıyorsan anahtarı ekledikten sonra `stok_takip.sln` dosyasını açıp çalıştırman yeterli.

İlk kullanımda Swagger'dan `POST /api/auth/kayit` ile bir kullanıcı oluşturup arayüzden o bilgilerle giriş yapabilirsin. Swagger'da korumalı adresleri denemek için `POST /api/auth/giris` cevabındaki token'ı sağ üstteki **Authorize** butonuna yapıştır.

## API adresleri

`/api/auth` dışındaki tüm adresler giriş gerektirir (`Authorization: Bearer <token>` başlığı).

| İstek | Adres | Açıklama |
|---|---|---|
| POST | `/api/auth/kayit` | Kullanıcı kaydı |
| POST | `/api/auth/giris` | Giriş, JWT token döner |
| GET | `/api/urunler` | Tüm ürünler |
| GET | `/api/urunler/{id}` | Tek ürün |
| POST | `/api/urunler` | Ürün ekle |
| PUT | `/api/urunler/{id}` | Ürün güncelle |
| DELETE | `/api/urunler/{id}` | Ürün sil |
| GET | `/api/kategoriler` | Tüm kategoriler |
| POST | `/api/kategoriler` | Kategori ekle |
| PUT | `/api/kategoriler/{id}` | Kategori güncelle |
| DELETE | `/api/kategoriler/{id}` | Kategori sil |
| GET | `/api/stok/{urunId}` | Ürünün güncel stoğu |
| GET | `/api/stok/{urunId}/hareketler` | Ürünün hareket geçmişi |
| GET | `/api/stok/kritik` | Kritik seviyenin altındaki ürünler |
| POST | `/api/stok/giris` | Stok girişi |
| POST | `/api/stok/cikis` | Stok çıkışı |

## Not

Projenin odağı backend. `wwwroot/index.html` içindeki arayüz, API'yi tarayıcıdan deneyebilmek için yapay zekâ desteğiyle hazırlandı. Kimlik doğrulama kısmında, özellikle JWT'yi öğrenirken ve projeye eklerken de yapay zekâdan (Claude) destek aldım. Sayfanın altındaki "API günlüğü" bölümü, ekranda yapılan her işlemde backend'e hangi isteğin gittiğini ve ne cevap geldiğini gösterir.
