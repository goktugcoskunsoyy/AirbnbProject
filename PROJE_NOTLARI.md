# Airbnb Projesi – Proje Aşamaları

ASP.NET Core MVC + MongoDB + AutoMapper ile yazılmış admin paneli.

## Genel Akış (her şey bu sırayla birbirine bağlı)

```
Entity → DTO → Mapping → Service (Interface + Class) → Program.cs (DI kaydı) → Controller → View
                                                                                              ↑
                                                                    AdminLayout (tek seferlik, View'lar bunu kullanır)
```

- **Controller** service'i çağırır → service bitmeden ve Program.cs'e kaydedilmeden controller çalışmaz.
- **View** controller'dan gelen DTO'yu gösterir.
- **AdminLayout** hiçbir entity'ye bağlı değil, bir kez kurulur, tüm sayfalar kullanır.

---

## 1. Entities (Veritabanı Sınıfları)

`Entitites` klasörü → MongoDB'de tutulacak her koleksiyon için bir sınıf:
`Category`, `City`, `House`, `AppUser`, `Review`, `Reservation`

Id alanı MongoDB için şöyle işaretlenir:

```csharp
[BsonId]
[BsonRepresentation(BsonType.ObjectId)]
public string CategoryId { get; set; }
```

- `[BsonId]` → bu alan dokümanın `_id`'si.
- `[BsonRepresentation(BsonType.ObjectId)]` → Mongo'da ObjectId olarak tutulur ama C#'ta `string` olarak kullanırız.
- Varsayılan değer verilebilir: `public bool IsActive { get; set; } = true;`, `CreatedDate = DateTime.UtcNow;`

## 2. MongoDB Paketleri

NuGet: `MongoDB.Driver`, `MongoDB.Bson`

## 3. Settings → MongoDbSettings

`Settings/MongoDbSettings.cs` → bağlantı bilgilerini tutan sınıf:
`ConnectionString`, `DatabaseName`, her koleksiyon için `XxxCollectionName`.

**appsettings.json**'a aynı isimlerle yazılır (property isimleri birebir aynı olmalı):

```json
"MongoDbSettings": {
  "ConnectionString": "mongodb://localhost:27017",
  "DatabaseName": "MYAcademyAirbnbDb",
  "CategoryCollectionName": "Categories",
  ...
}
```

**Program.cs**'te tanıtılır:

```csharp
builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDbSettings"));
```

→ Artık herhangi bir sınıfta `IOptions<MongoDbSettings>` ile bu ayarlara ulaşabiliriz.

## 4. DTOs (Data Transfer Object)

`Dtos/CategoryDtos/` gibi her entity için 4 DTO:

| DTO | Ne için | Id var mı? |
|---|---|---|
| `CreateXxxDto` | Ekleme formu | Yok (Mongo kendi üretir) |
| `UpdateXxxDto` | Güncelleme formu | Var |
| `ResultXxxDto` | Listeleme | Var |
| `GetByIdXxxDto` | Tek kayıt getirme (Update sayfasını doldurmak için) | Var |

**Neden DTO?** Entity'yi doğrudan View'a açmayız. Sayfa sadece ihtiyacı olan alanları görür.

Özel DTO örneği: `ResultReviewWithAppUsersDto` → Review alanları + kullanıcının `FirstName`, `LastName`'i (iki koleksiyonu birleştirmek için).

## 5. AutoMapper → Mapping

NuGet: `AutoMapper`

`Mapping/GeneralMapping.cs` → `Profile` sınıfından kalıtım alır:

```csharp
public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<Category, CreateCategoryDto>().ReverseMap();
        CreateMap<Category, UpdateCategoryDto>().ReverseMap();
        CreateMap<Category, ResultCategoryDto>().ReverseMap();
        CreateMap<Category, GetByIdCategoryDto>().ReverseMap();
    }
}
```

- `ReverseMap()` → iki yönlü çalışsın (Entity→DTO ve DTO→Entity).
- DTO'da olup entity'de olmayan alanlar için `ForMember(x => x.FirstName, opt => opt.Ignore())`.

Program.cs:

```csharp
builder.Services.AddAutoMapper(typeof(Program).Assembly);
```

## 6. Services → Abstract / Concrete

`Services/Abstract` → Interface'ler (`ICategoryService`)
`Services/Concrete` → Interface'i implement eden sınıflar (`CategoryService : ICategoryService`)

**Interface (ne yapılacak):**

```csharp
public interface ICategoryService
{
    Task<List<ResultCategoryDto>> GetAllCategoriesAsync();
    Task<GetByIdCategoryDto> GetCategoryByIdAsync(string id);
    Task CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto);
    Task DeleteCategoryAsync(string id);
}
```

**Concrete – Constructor (MongoDB bağlantısı):**

```csharp
private readonly IMongoCollection<Category> _categoryCollection;
private readonly IMapper _mapper;

public CategoryService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
{
    var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);   // sunucuya bağlan
    var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName); // veritabanını seç
    _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName); // koleksiyonu seç
    _mapper = mapper;
}
```

**Concrete – Metotların içi (CRUD):**

| İşlem | Kod |
|---|---|
| Ekle | `var category = _mapper.Map<Category>(dto);` → `await _categoryCollection.InsertOneAsync(category);` |
| Listele | `var values = await _categoryCollection.Find(x => true).ToListAsync();` → `return _mapper.Map<List<ResultCategoryDto>>(values);` |
| Id ile getir | `var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();` → `return _mapper.Map<GetByIdCategoryDto>(value);` |
| Güncelle | `var value = _mapper.Map<Category>(dto);` → `await _categoryCollection.ReplaceOneAsync(x => x.CategoryId == value.CategoryId, value);` |
| Sil | `await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id);` |

Mantık: **gelen DTO → entity'ye map'le → Mongo'ya yaz** / **Mongo'dan oku → DTO'ya map'le → döndür**.

### Ekstra service metotları (ReviewService)

- Sayma: `await _reviewCollection.CountDocumentsAsync(x => true);`
- Şartlı sayma: `CountDocumentsAsync(x => x.IsActive == true && x.Status == "Onaylandı")`
- Son 30 gün: `var lastDays = DateTime.Now.AddDays(-30);` → `CountDocumentsAsync(x => x.CreatedDate >= lastDays)`
- Ortalama: listeyi çek → `Math.Round(values.Average(x => x.Rating), 1)`
- **İki koleksiyonu birleştirme** (`GetAllReviewsWithAppUsersAsync`):
  1. Tüm review'ları çek
  2. Review'lardaki `AppUserId`'leri topla (`Select` → `Distinct`)
  3. Bu id'lere sahip kullanıcıları AppUser koleksiyonundan çek (`userIds.Contains(x.AppUserId)`)
  4. Review'ları `ResultReviewWithAppUsersDto`'ya map'le
  5. `foreach` ile her review'a kendi kullanıcısının adını soyadını yaz

## 7. Program.cs → Dependency Injection Kaydı

```csharp
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IAppUserService, AppUserService>();
```

"Biri `ICategoryService` isterse ona `CategoryService` ver" demek.
**Bu satır yoksa controller açılırken hata alırız** (service çözülemez).
Her yeni service yazınca buraya eklemeyi unutma.

## 8. AdminLayout (tek seferlik)

1. `AdminLayoutController` → `Index()` action'ı
2. `Views/AdminLayout/Index.cshtml` → hazır admin temasının ana iskeleti (`Layout = null;`)
3. Tema parçalara bölündü → **ViewComponent**:
   - Sınıf: `ViewComponents/AdminLayoutViewComponents/_AdminLayoutStyleComponentPartial.cs`
     ```csharp
     public class _AdminLayoutStyleComponentPartial : ViewComponent
     {
         public IViewComponentResult Invoke() { return View(); }
     }
     ```
   - Görünüm: `Views/Shared/Components/_AdminLayoutStyleComponentPartial/Default.cshtml`
     (klasör adı = sınıf adı, dosya adı = `Default.cshtml`)
   - Parçalar: **Style** (head/css), **Sidebar**, **Navbar**, **Script** (js)
4. Index.cshtml'de çağırma:
   ```cshtml
   @await Component.InvokeAsync("_AdminLayoutStyleComponentPartial")
   ...
   @RenderBody()   ← sayfaların içeriği buraya gelir
   ...
   @await Component.InvokeAsync("_AdminLayoutScriptComponentPartial")
   ```

Sayfaya özel component'ler de yapılabilir:
- `_CreateCategoryStyleComponentPartial` → sadece CreateCategory sayfasının css'i
- `_ReviewStyle...`, `_ReviewScript...` → ReviewList'in css/js'i
- `_ReviewStatisticsComponentPartial` → **service kullanan component**: constructor'da `IReviewService` alır, `InvokeAsync` içinde istatistikleri `ViewBag`'e koyar (toplam, ortalama puan, son 30 gün, yayınlanan).

## 9. Controller

```csharp
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)  // DI ile gelir
    {
        _categoryService = categoryService;
    }

    // Listele
    public async Task<IActionResult> CategoryList()
    {
        var values = await _categoryService.GetAllCategoriesAsync();
        return View(values);
    }

    // Ekle – GET: boş formu aç
    public IActionResult CreateCategory() { return View(); }

    // Ekle – POST: formdan gelen veriyi kaydet
    [HttpPost]
    public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
    {
        await _categoryService.CreateCategoryAsync(dto);
        return RedirectToAction("CategoryList");
    }
}
```

CityController'da tam CRUD var, Update ve Delete'in kalıbı:

```csharp
public async Task<IActionResult> DeleteCity(string id)
{
    await _cityService.DeleteCityAsync(id);
    return RedirectToAction("CityList");
}

[HttpGet]  // dolu formu aç
public async Task<IActionResult> UpdateCity(string id)
{
    var value = await _cityService.GetCityById(id);
    return View(value);
}

[HttpPost] // güncellemeyi kaydet
public async Task<IActionResult> UpdateCity(UpdateCityDto dto)
{
    await _cityService.UpdateCityAsync(dto);
    return RedirectToAction("CityList");
}
```

- Aynı isimde iki action: biri GET (sayfayı aç), biri `[HttpPost]` (formu kaydet).
- İşlem bitince `RedirectToAction` ile listeye dön.

## 10. View

Action'a sağ tık → **Add View**. En üstte:

```cshtml
@using AirbnbProject.Dtos.CityDtos
@model List<ResultCityDto>          // liste sayfası
@{
    ViewData["Title"] = "Şehir Listesi";
    Layout = "~/Views/AdminLayout/Index.cshtml";   // admin temasını kullan
}
```

| Sayfa | `@model` |
|---|---|
| Liste | `List<ResultXxxDto>` |
| Ekle | `CreateXxxDto` |
| Güncelle | `GetByIdXxxDto` |

Tag helper'lar:
- Form: `<form asp-action="CreateCity" method="post">`
- Input: `<input asp-for="CityName" />` (DTO property'sine bağlanır)
- Update formunda Id gizli taşınır: `<input type="hidden" asp-for="CityId" />`
- Link: `<a asp-action="UpdateCity" asp-route-id="@item.CityId">` → `id` parametresi olarak gider
- Listede döngü: `@foreach (var item in Model) { ... }`

## 11. Yeni bir entity eklerken tekrar edilen adımlar

1. Entity (zaten var)
2. DTO'lar (Create / Update / Result / GetById)
3. GeneralMapping'e `CreateMap` satırları
4. Interface + Concrete service (CRUD)
5. Program.cs'e `AddScoped`
6. Controller
7. View'lar (Layout = AdminLayout)

---

## Projenin Şu Anki Durumu

| Entity | DTO | Mapping | Service | DI Kaydı | Controller | View |
|---|---|---|---|---|---|---|
| Category | ✔ | ✔ | ✔ CRUD | ✔ | Liste, Ekle | CategoryList, CreateCategory |
| City | ✔ | ✔ | ✔ CRUD | ✔ | ✔ CRUD | CityList, CreateCity, UpdateCity |
| Review | ✔ | ✔ | ✔ CRUD + istatistik + kullanıcıyla birleştirme | ✔ | Liste, Liste2, Ekle | ReviewList, ReviewList2, CreateReview |
| AppUser | Create | Create | Sadece Create | ✔ | Ekle | CreateAppUser |
| House | ✔ | ✔ | ✔ CRUD | ✘ | ✘ | ✘ |
| Reservation | ✘ | ✘ | ✘ | ✘ | ✘ | ✘ |

### Bilinen eksikler / küçük hatalar
- `HouseService` Program.cs'e kaydedilmemiş.
- `ICategoryService` Program.cs'te iki kez kaydedilmiş (biri silinebilir).
- Program.cs'teki `IMongoClient` / `IMongoDatabase` kayıtları kullanılmıyor (service'ler bağlantıyı kendi constructor'larında kuruyor).
- `AppUserController` ekledikten sonra `AppUserList`'e yönlendiriyor ama böyle bir action/sayfa yok.
- Category'de Update/Delete action'ları yok (service'te var).
- Sidebar linkleri henüz gerçek sayfalara bağlı değil (`href="#"`).
- `Views/AdminLayout/Index.cshtml` → `id=content"` tırnak eksik.
- `GetAverageRatingAsync` → onaylı yorum yoksa `Average` boş listede hata verir.

---

## Case'ler

(Hocanın verdiği case'ler buraya)
