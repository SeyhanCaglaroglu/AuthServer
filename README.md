## AuthServer - Katmanlı Mimari Üyelik ve Yetkilendirme Sistemi

Bu proje, .NET 8 tabanlı, JWT ile kimlik doğrulama ve yetkilendirme sağlayan, çok katmanlı (API, Service, Data, Core, Shared) bir üyelik ve ürün yönetimi altyapısıdır.

---

### Çalışma Alanı ve Katmanlar

- **AuthServer.API**: Kullanıcıya token hizmeti sağlama, kullanıcı işlemleri ve ürün işlemleri
- **AuthServer.Service**: Business kuralları
- **AuthServer.Data**: DB ile ilgili kısımlar
- **AuthServer.Core**: Domain katmanı; entity'ler, DTO'lar, arayüzler, temel sözleşmeler.
- **SharedLibrary**: Katmanlar arası paylaşılan altyapı; response yapıları, exception/handler, token ayarları, giriş servisleri.

---

## AuthServer.Core

Domain sözleşmeleri, entity/DTO modelleri ve servis arayüzleri.

### Klasör Yapısı ve Sınıflar

- `Configuration`
  - `Client.cs`: Client kimlik bilgileri ve kapsam/izin tanımlarının tutulduğu model.

- `Dtos`
  - `ClientLoginDto.cs`: Client kimlik doğrulama için giriş DTO'su (clientId, secret vb.).
  - `ClientTokenDto.cs`: Client için üretilen erişim/yenileme token bilgileri DTO'su.
  - `CreateUserDto.cs`: Kullanıcı oluşturma için istek DTO'su (email, password vb.).
  - `CreateUserRoleDto.cs`: Kullanıcıya rol atama/oluşturma isteği DTO'su.
  - `LoginDto.cs`: Kullanıcı giriş DTO'su (email/password).
  - `ProductDto.cs`: Ürün veri transfer modeli.
  - `RefreshTokenDto.cs`: Yenileme token'ı ile yeni erişim token talebi DTO'su.
  - `TokenDto.cs`: Erişim ve yenileme token'ı, süre bilgileri DTO'su.
  - `UserAppDto.cs`: Kullanıcıya ait dışa açılan bilgiler DTO'su.

- `Entities`
  - `Product.cs`: Ürün varlığı (Id, Name, Stock, Price vb.).
  - `UserApp.cs`: ASP.NET Identity tabanlı kullanıcı varlığı (IdentityUser'dan türemiş).
  - `UserRefreshToken.cs`: Kullanıcıya ait refresh token kaydı.

- `Repositories`
  - `IGenericRepository.cs`: Temel CRUD operasyonları için generic repository arayüzü.

- `Services`
  - `IAuthenticationService.cs`: Kimlik doğrulama akışları (login, client credential, token yenileme) sözleşmesi.
  - `IGenericService.cs`: Generic CRUD servis sözleşmesi (Entity <-> DTO dönüşümleri ile).
  - `ITokenService.cs`: JWT ve refresh token üretim/doğrulama sözleşmesi.
  - `IUserService.cs`: Kullanıcı yönetimi (oluşturma, roller, profil) sözleşmesi.

- `UnitOfWork`
  - `IUnitOfWork.cs`: EF Core üzerinden atomik işlem/transaction yönetimi sözleşmesi.

---

## AuthServer.Data

Veri erişim katmanı; EF Core `DbContext`, entity konfigürasyonları, migration'lar ve repository/unit of work implementasyonları.

### Klasör Yapısı ve Sınıflar

- `Context`
  - `AppDbContext.cs`: Identity destekli ana veritabanı bağlamı; entity setleri ve konfigürasyon uygulamaları.

- `Configuration`
  - `ProductConfiguration.cs`: `Product` için EF Core model yapılandırması (alan zorunlulukları, uzunluklar, ilişkiler).
  - `UserAppConfiguration.cs`: `UserApp` için özelleştirilmiş Identity alan/ilişki ayarları.
  - `UserRefreshTokenConfiguration.cs`: `UserRefreshToken` için tablo/alan konfigürasyonu.

- `Repositories`
  - `GenericRepository.cs`: `IGenericRepository` implementasyonu; asenkron CRUD, sorgular.

- `UnitOfWork`
  - `UnitOfWork.cs`: `IUnitOfWork` implementasyonu; `SaveChangesAsync` ve transaction sınırları.

- `Migrations`
  - `20*********_mig1.cs(+Designer)`: Başlangıç şeması migrasyonu.
  - `20*********_add-BirthDate.cs(+Designer)`: `UserApp` için `BirthDate` alanı ekleyen migration.
  - `AppDbContextModelSnapshot.cs`: Son şemanın anlık görüntüsü.

---

## AuthServer.Service

İş kuralları ve uygulama servisleri; token üretimi, kullanıcı işlemleri, generic servis ve AutoMapper profilleri.

### Klasör Yapısı ve Sınıflar

- `Services`
  - `AuthenticationService.cs`: Kullanıcı ve client giriş akışları, refresh token yenileme.
  - `GenericService.cs`: Entity <-> DTO dönüşümleriyle generic CRUD operasyonları.
  - `TokenService.cs`: JWT üretimi, refresh token oluşturma/saklama kuralları.
  - `UserService.cs`: Kullanıcı oluşturma, rol atama, kullanıcı sorguları.

- `AutoMapper`
  - `DtoMapper.cs`: Entity-DTO haritalama profilleri (`Profile`).
  - `ObjectMapper.cs`: Mapper örneği sağlayan statik yardımcı.

---

## AuthServer.API

Sunum katmanı; HTTP endpoint'ler, doğrulamalar ve program başlatma.

### Klasör Yapısı ve Sınıflar

- `Controllers`
  - `AuthController.cs`: Login, token yenileme ve client credential uçları.
  - `ProductsController.cs`: Ürün CRUD endpoint'leri.
  - `UsersController.cs`: Kullanıcı oluşturma ve rol atama uçları.
  - `CustomBaseController.cs`: Tutarlı `Response<T>` dönüşleri için ortak taban controller.

- `Validations`
  - `CreateUserDtoValidator.cs`: FluentValidation ile kullanıcı oluşturma istek doğrulaması.

- `Program.cs`: DI, authentication/authorization, middleware ve konfigürasyonların uygulama başlangıcı.
- `appsettings*.json`: Ortam bazlı uygulama ayarları (JWT, ConnectionStrings vb.).

---

## SharedLibrary

Katmanlar arası ortak bileşenler: response şablonları, özel exception ve handler, token ayarları, signin yardımcıları.

### Klasör Yapısı ve Sınıflar

- `Configuration`
  - `CustomTokenOption.cs`: JWT üretimi için Issuer, Audience, Secret, süre ayarları.

- `Dtos`
  - `ErrorDto.cs`: Hata detayları (mesajlar, alan hataları).
  - `NoDataDto.cs`: Veri içermeyen başarı yanıtları için yer tutucu.
  - `Response.cs`: Standart `Response<T>` sarmalayıcısı (status, data, errors).

- `Exceptions`
  - `CustomException.cs`: Uygulamaya özel iş kuralı/validasyon istisnası.

- `Extensions`
  - `CustomExceptionHandler.cs`: Global istisna yakalama/response yazımı için middleware extension.
  - `CustomTokenAuth.cs`: JWT doğrulama ve authentication şemasının DI/ayar uzantısı.
  - `CustomValidationResponse.cs`: ModelState/FluentValidation hatalarını `Response<ErrorDto>` biçimine dönüştürme.

- `Service`
  - `SignInService.cs`: Giriş/signin yardımcı servisleri (örn. token doğrulama/yenileme akış desteği).

---

## Kurulum ve Çalıştırma (Özet)

1) Ortam değişkenleri veya `appsettings.Development.json` içinde JWT ve DB bağlantılarını tanımlayın.
2) Veritabanı migrasyonlarını uygulayın:
```
dotnet ef database update
```
3) API'yi başlatın:
```
dotnet run --project AuthServer.API
```

---




