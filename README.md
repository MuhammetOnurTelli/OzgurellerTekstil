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

Proje, müşteriye e-postayla önerilen kapsam üzerinden başladı. Müşteri 26.11.2026 tarihli yanıtında kapsamı uygun bulduğunu bildirdi ve Instagram ile Trendyol adreslerini paylaştı. Brief kanıtı (müşteriyle e-posta yazışması), kişisel veriler içerdiği için bu depoda yer almaz; Blackboard'a yüklenen teslim dosyasında `Brief/musteri-brief-kaniti.png` olarak bulunur.

Onaylanan kapsam:
- Ana sayfa, ürün kategorileri ve görselleri
- Hakkımızda; adres, telefon ve WhatsApp bilgileri
- İletişim/teklif formu
- Her kategoride Trendyol ve Instagram'a yönlendiren butonlar

## Özellikler

- Kategorileri kartlar halinde listeleyen ana sayfa, kategori arama ve detay penceresi
- Hakkımızda sayfası ve sıkça sorulan sorular
- İletişim sayfası: adres, telefon, WhatsApp bağlantısı ve doğrulamalı iletişim formu (mesajlar veritabanına kaydedilir)
- Parola korumalı yönetici paneli: kategori ekleme, listeleme, düzenleme ve silme (CRUD), kategori görselini bilgisayardan yükleme, gelen mesajları görme
- Sayfa altında Trendyol, Instagram ve yönetici giriş bağlantıları (adresler `appsettings.json` içindeki `Sosyal` bölümünden değiştirilir)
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
4. Uygulamayı başlatın:
   ```bash
   dotnet run --launch-profile https
   ```
   Adres: https://localhost:7070. Veritabanı ve tablolar ilk açılışta migration dosyalarından otomatik oluşturulur.
5. (İsteğe bağlı) Örnek kategorileri ve test mesajını yüklemek için `Veritabani/ornek-veri.sql` dosyasını çalıştırın (SSMS ya da `sqlcmd` ile). Kategorileri yönetici panelinden elle de ekleyebilirsiniz.

Veritabanını elle kurmak isterseniz `Veritabani/schema.sql` dosyası aynı şemayı oluşturur. Migration komutuyla kurmak için: `dotnet tool restore` ve `dotnet ef database update`.

Yönetici girişi: `/Account/Login` adresinde, 2. adımda tanımlanan parola ile yapılır. Giriş yapınca kategori yönetimi ve gelen mesajlar menüde görünür. Sayfanın altındaki "Yönetici Girişi" bağlantısı da aynı sayfaya gider.

## Veritabanı

Şema, `OzgurellerTekstil/Migrations` klasöründeki Entity Framework migration dosyalarıyla oluşturulur. Tablolar: `Categories` (kategoriler) ve `ContactMessages` (iletişim mesajları).

- `Veritabani/schema.sql`: SQL Server şeması
- `Veritabani/ornek-veri.sql`: örnek kategoriler (yazma, eşarp, şal) ve test mesajı
- Kategori görselleri `OzgurellerTekstil/wwwroot/uploads` klasöründedir; yönetici panelinden yüklenen görseller de buraya kaydedilir.

## Gizli bilgiler

Veritabanı bağlantısı (canlı ortam) ve yönetici parolası bu depoda yoktur. Canlıda `appsettings.Production.json` ya da ortam değişkenleri, yerelde kullanıcı gizli anahtarları (user secrets) ile verilir. Örnek yapı için `OzgurellerTekstil/appsettings.Production.example.json` dosyasına bakın (içinde gerçek bilgi yoktur).
