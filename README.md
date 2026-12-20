# CinemaApp

CinemaApp film, seans və bilet məlumatlarını idarə edən .NET 10 konsol tətbiqidir. Layihə üç hissəyə bölünüb:

- `CinemaApp.DAL` — modellər, repository interfeysləri və məlumatın yadda saxlanması.
- `CinemaApp.BLL` — qaydalar, xidmətlər, DTO-lar və hesabatlar.
- `CinemaApp.ConsoleUI` — istifadəçi menyuları.

## İşə salmaq

Kompüterdə .NET 10 SDK quraşdırıldıqdan sonra layihənin qovluğunda bu əmrləri işlədin:

```powershell
dotnet build .\CinemaApp.ConsoleUI\CinemaApp.ConsoleUI.csproj
dotnet run --project .\CinemaApp.ConsoleUI\CinemaApp.ConsoleUI.csproj
```

## Məlumatın saxlanması

Saxlama növü `CinemaApp.ConsoleUI/Program.cs` faylının əvvəlində seçilir:

```csharp
var appServices = CinemaAppFactory.Create(StorageType.File);
```

`File` seçiləndə tətbiq məlumatları `Sənədlər\CinemaApp` qovluğundakı `movies.txt`, `sessions.txt` və `tickets.txt` fayllarında saxlayır. Fayllar ilk işə salınmada yoxdursa, tətbiq onları yaradır. Nümunə məlumatlarla başlamaq üçün `sample-data` qovluğundakı üç faylı həmin qovluğa köçürün və mövcud faylların üzərinə yazılmasına razı olun.

Yaddaşda müvəqqəti saxlama üçün həmin sətri belə dəyişin:

```csharp
var appServices = CinemaAppFactory.Create(StorageType.InMemory);
```

`InMemory` rejimində məlumat proqram bağlanana qədər saxlanır.

## Fayl formatı

Hər sətir bir məlumat qeydidir, sahələr `|` işarəsi ilə ayrılır. Tarix `yyyy-MM-dd HH:mm`, qiymət isə nöqtəli onluq formatında yazılır. Fayl repository-ləri tarix və qiyməti kompüterin dil/region quruluşundan asılı olmayan `InvariantCulture` formatında oxuyur.

- Film: `Id|Title|Genre|DurationMinutes|AgeLimit`
- Seans: `Id|MovieId|Hall|StartTime|Price`
- Bilet: `Id|SessionId|Row|Seat|CustomerName|Price|SoldAt`

## Menyular

- Filmlər: siyahı, əlavə etmə, yeniləmə, silmə və ada görə axtarış.
- Seanslar: siyahı, əlavə etmə, yeniləmə, silmə və bugünkü seanslar.
- Bilet kassası: oturacaq xəritəsi, bilet satışı, qaytarma və seans biletləri.
- Hesabatlar: film üzrə satılan biletlər və gəlir; seans üzrə satılmış yer sayı və doluluq faizi.

Oturacaq tutumu hər seans üçün 5 sıra × 8 yerdir, yəni 40 yer. Seans saatları üst-üstə düşməməsi üçün film müddətinə əlavə 15 dəqiqə ara nəzərə alınır. Bilet qaytarılması seansa ən azı 60 dəqiqə qalmış mümkündür.

## Bonuslar

- **+10 bal — Spectre.Console:** yalnız `CinemaApp.ConsoleUI` layihəsinə əlavə olunub. Menyular ox düymələri ilə seçilir, siyahı və hesabatlar çərçivəli cədvəllərlə, başlıqlar və nəticələr rəngli göstərilir.
- **+5 bal — öz exception sinfi:** BLL-də biznes qaydaları `BusinessException` atır; ConsoleUI həmin xətanı tutub istifadəçiyə göstərir.

## Nümunə məlumatlar

`sample-data` qovluğundakı nümunə fayllarda 4 film, 4 seans və 10 bilet var. Tarixlər nümunə üçündür; köhnəldikdə seans tarixlərini gələcək tarixlərlə yeniləyin.

## Ekran görüntüləri

Tətbiq konsolda işləyir. Təqdimat üçün proqramı işə salıb əsas menyunun və iki hesabatın ekran görüntülərini bu README-nin sonuna əlavə edin.
