# Stok Takip API

ASP.NET Core Web API ile geliştirilmiş basit bir stok takip uygulaması. Ürün, kategori ve stok giriş/çıkış işlemlerini yönetir.

## Kullanılan teknolojiler

- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core (SQLite)
- Swagger

## Neler yapabiliyor?

- Ürün ve kategori ekleme, listeleme, güncelleme, silme
- Stok girişi ve çıkışı
- Stok miktarının hareketlerden hesaplanması (girişler − çıkışlar)
- Stoktan fazla çıkış yapılmasını engelleme
- Kritik seviyenin altına düşen ürünleri listeleme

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
dotnet run --launch-profile https
```

Uygulama ilk açılışta veritabanını (`stok.db`) kendisi oluşturur ve birkaç örnek kayıt ekler.

- Arayüz: https://localhost:7171
- Swagger: https://localhost:7171/swagger

Visual Studio kullanıyorsan `stok_takip.sln` dosyasını açıp çalıştırman yeterli.

## API adresleri

| İstek | Adres | Açıklama |
|---|---|---|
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

Projenin odağı backend. `wwwroot/index.html` içindeki arayüz, API'yi tarayıcıdan deneyebilmek için yapay zekâ desteğiyle hazırlandı. Sayfanın altındaki "API günlüğü" bölümü, ekranda yapılan her işlemde backend'e hangi isteğin gittiğini ve ne cevap geldiğini gösterir.
