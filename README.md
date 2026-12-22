# SahaProMobil

CET 301 için geliştirilen .NET MAUI halısaha yönetim uygulaması. Saha
bilgileri, rezervasyonlar ve aboneler cihazdaki SQLite veritabanında saklanır.

## Ekranlar

- **Giriş:** Yerel demo hesabıyla uygulamaya giriş.
- **Saha Detayları:** Saha adı, adres, iletişim bilgileri ve hizmetleri kaydetme.
- **Takvim:** Tarihe göre seansları görme, rezervasyon ekleme ve silme.
- **Aboneler:** Arama, ekleme, düzenleme, silme ve haftalık seans atama.

Demo hesabı: `admin` / `SahaPro123`.

## Mac’te çalıştırma

.NET 10 SDK, .NET MAUI iş yükü ve Xcode gerekir. Repo klasöründe çalıştırın:

    dotnet build SahaProMobil/SahaProMobil.csproj -t:Build,Run -p:TargetFrameworks=net10.0-maccatalyst26.0 -f net10.0-maccatalyst26.0 -r maccatalyst-arm64

Xcode 26.6 ile sürüm doğrulaması derlemeyi durdurursa komuta
`-p:ValidateXcodeVersion=false` ekleyin.

## Sunumda gösterilecek dosyalar

- `SahaProMobil/Resources/Styles/SahaTheme.xaml` renkleri, başlık fontunu ve kart stilini tanımlar.
- `SahaProMobil/Models/CalendarSettings.cs` çalışma saatlerini ve seans süresini belirler.
- `SahaProMobil/AppShell.xaml` üç ana ekranı sekmelerle bağlar.
- `SahaProMobil/Services/` SQLite kayıt işlemlerini içerir.
