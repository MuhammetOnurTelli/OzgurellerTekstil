# Özgüreller Tekstil Web Sitesi

Eminönü'ndeki **Özgüreller Tekstil** için hazırlanan tanıtım ve iletişim sitesi. Sitede ürün satışı yoktur; her kategoride müşterinin Trendyol mağazasına ve Instagram sayfasına yönlendiren butonlar bulunur, böylece yeni ürünlerin siteye ayrıca eklenmesi gerekmez.

| | |
|---|---|
| **Canlı site** | https://ozgurellertekstil.runasp.net |
| **GitHub** | https://github.com/MuhammetOnurTelli/OzgurellerTekstil |
| **Öğrenci** | Muhammet Onur Telli ([GitHub profili](https://github.com/MuhammetOnurTelli)) |
| **Ders** | Işık Üniversitesi, BİLP2135 Web Programlama II (gerçek müşteri projesi) |

## Müşteri ve brief

Müşteri: Özgüreller Tekstil (yazma, şal, eşarp ve tesettür giyim, Eminönü).

Proje, müşteriye e-postayla önerilen kapsam üzerinden başladı. Müşteri 26.11.2026 tarihli yanıtında kapsamı uygun bulduğunu bildirdi ve Instagram ile Trendyol adreslerini paylaştı. Brief kanıtı (müşteriyle e-posta yazışması), kişisel veriler içerdiği için bu depoda yer almaz; Blackboard'a yüklenen teslim dosyasında bulunur.

Onaylanan kapsam:
- Ana sayfa, ürün kategorileri ve görselleri
- Hakkımızda; adres, telefon ve WhatsApp bilgileri
- İletişim/teklif formu
- Her kategoride Trendyol ve Instagram'a yönlendiren butonlar

## Özellikler

- Kategorileri kartlar halinde listeleyen ana sayfa, kategori arama ve detay penceresi
- Hakkımızda sayfası ve sıkça sorulan sorular
- İletişim sayfası: adres, telefon, WhatsApp bağlantısı ve doğrulamalı iletişim formu (mesajlar veritabanına kaydedilir)
- Parola korumalı yönetici paneli: kategori ekleme, listeleme, düzenleme ve silme (CRUD), gelen mesajları görme
- Koyu/açık tema, mobil uyumlu (responsive) arayüz

## Teknolojiler

ASP.NET Core MVC (.NET 10), Entity Framework Core, SQL Server, Bootstrap, JavaScript

## Yerelde çalıştırma

Gereksinimler: [.NET 10 SDK](https://dotnet.microsoft.com/download) ve SQL Server LocalDB (Visual Studio ile gelir) ya da başka bir SQL Server.

1. Depoyu indirin ve proje klasörüne girin:
   ```bash
   git clone https://github.com/MuhammetOnurTelli/OzgurellerTekstil.git
   cd OzgurellerTekstil/OzgurellerTekstil
   ```
2. Yönetici parolasını tanımlayın (parola depoda tutulmaz, kendi parolanızı yazın):
   ```bash
   dotnet user-secrets set "Admin:Password" "kendi-parolaniz"
   ```
3. Veritabanı bağlantısı `appsettings.json` içinde LocalDB için hazırdır. Başka bir SQL Server kullanacaksanız aynı yöntemle değiştirin:
   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Database=...;..."
   ```
4. Veritabanını migration dosyalarından oluşturun:
   ```bash
   dotnet tool restore
   dotnet ef database update
   ```
5. Uygulamayı başlatın:
   ```bash
   dotnet run --launch-profile https
   ```
   Adres: https://localhost:7070

Yönetici girişi: `/Account/Login` adresinde, 2. adımda tanımlanan parola ile yapılır. Giriş yapınca kategori yönetimi ve gelen mesajlar menüde görünür.

## Veritabanı

Şema, `OzgurellerTekstil/Migrations` klasöründeki Entity Framework migration dosyalarıyla oluşturulur. Tablolar: `Categories` (kategoriler) ve `ContactMessages` (iletişim mesajları).

## Gizli bilgiler

Veritabanı bağlantısı (canlı ortam) ve yönetici parolası bu depoda yoktur. Canlıda `appsettings.Production.json` ya da ortam değişkenleri, yerelde kullanıcı gizli anahtarları (user secrets) ile verilir.
