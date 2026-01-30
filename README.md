# Öðrenci Yönetim Sistemi

Bu proje, öðrenciler, dersler ve sýnav sonuçlarýný yönetmek için hazýrlanmýþ basit bir ASP.NET Core uygulamasýdýr. Proje Razor Views (MVC) kullanýr ve verileri Microsoft SQL Server üzerinde Entity Framework Core ile saklar.

## Özellikler

- Öðrenci kayýt ve yönetimi
- Ders ekleme ve düzenleme
- Sýnav sonucu giriþi ve görüntüleme
- Basit istatistikler (toplam öðrenci, ders, sýnav sonucu)

## Gereksinimler

- .NET 8 SDK
- Visual Studio 2022/2023 veya VS Code (C# eklentisi)
- Microsoft SQL Server (ör. SQL Server Express)

## Baðlantý Dizgisi (Connection String)

Projede varsayýlan baðlantý dizesi `appsettings.json` içinde `DefaultConnection` olarak tanýmlýdýr. Örnek:

`Server=CRUSER\\SQLEXPRESS;Database=StudentExamDb;User Id=sa;Password=Saic68.;TrustServerCertificate=True;`

Notlar:
- Kendi makinenizde farklý bir SQL Server örneði kullanýyorsanýz bu deðeri güncelleyin.
- Üretimde parolalarý veya hassas bilgileri `appsettings.json` içinde saklamayýn. Bunun yerine environment variable, `dotnet user-secrets` veya bir gizli yönetim çözümü kullanýn.

## Veritabaný Baþlatma

Uygulama `Program.cs` içinde uygulama baþlarken `EnsureCreated()` çaðýrarak veritabaný ve tablolarýn oluþturulmasýný saðlar. Bu nedenle aþaðýdaki adýmlarý takip ettikten sonra uygulamayý çalýþtýrdýðýnýzda veritabaný otomatik olarak oluþturulacaktýr.

Eðer EF Migrations kullanmak isterseniz:

1. .NET CLI ile proje dizininde:

   `dotnet tool install --global dotnet-ef` (eðer yüklü deðilse)

   `dotnet ef migrations add InitialCreate` 

   `dotnet ef database update`

Bu adýmlar migration tabanlý bir veritabaný oluþturur.

## Yerelde Çalýþtýrma

1. Depoyu klonlayýn veya proje klasörüne gidin.
2. Gerekliyse `appsettings.json` içindeki `DefaultConnection` deðerini kendi SQL Server bilgilerinize göre düzenleyin.
3. Terminalde proje dizininde çalýþtýrýn:

   `dotnet restore`

   `dotnet build`

   `dotnet run`

4. Tarayýcýda `https://localhost:5001` veya `http://localhost:5000` adresine gidin (konsol çýktýsýnda gösterilen URL'leri kontrol edin).

Alternatif: Visual Studio kullanýyorsanýz projeyi açýp F5 ile çalýþtýrabilirsiniz.

## Güvenlik ve Tavsiyeler

- `sa` hesabýný kullanmak yerine mümkünse SQL Server'da uygulama için ayrý, kýsýtlý bir kullanýcý oluþturun.
- Hassas bilgileri repoya eklemeyin. `appsettings.json` içindeki þifreleri production ortamýnda ortam deðiþkenleri veya gizli servislerle yönetin.

## Lisans

Bu proje örnek amaçlýdýr. Ýstediðiniz þekilde kullanabilirsiniz.