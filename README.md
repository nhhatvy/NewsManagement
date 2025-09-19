# FunewsManagement — Assignment1 Solution (.NET 8, ASP.NET Core MVC)

## 🧭 Tổng quan
Solution gồm các project:
- **BusinessObjects**: Domain Entities (`Category`, `NewsArticle`, `SystemAccount`, `Tag`) và `FunewsManagementContext` (EF Core)
- **DataAccessLayer**: DAO thao tác dữ liệu (EF Core)
- **Repositories**: Interfaces + Implement Repository (trừu tượng hóa truy cập dữ liệu)
- **Services**: Business logic (validation/quy tắc nghiệp vụ)
- **FunewsManagement**: ASP.NET Core MVC (Controllers, Views, wwwroot)

Kiến trúc: `MVC (Presentation)` → `Services (Business)` → `Repositories/DAO (Data Access)` → `EF Core DbContext` → `Database`.

---

## 🧰 Yêu cầu
- .NET SDK **8.0+**
- SQL Server (hoặc cấu hình DB tương đương)
- IDE khuyến nghị: Visual Studio 2022 / Rider / VS Code

---

## ⚙️ Cấu hình & Chạy
1. **Clone source**
   ```bash
   git clone <your-repo-url>
   cd Assignment1
   ```

2. **Cấu hình DB**
   - Mở `appsettings.json` trong **FunewsManagement** (hoặc file config tương ứng), đặt `ConnectionStrings:DefaultConnection` trỏ tới SQL Server của bạn.
   - Chạy migrations (nếu có), hoặc tạo DB thủ công.

3. **Restore & Build**
   ```bash
   dotnet restore
   dotnet build
   ```

4. **Chạy WebApp**
   ```bash
   cd FunewsManagement
   dotnet run
   ```
   Truy cập: http://localhost:5000 (hoặc cổng hiển thị trong console)

---

## 🧩 Cấu trúc thư mục chính
```
Assignment1/
├─ BusinessObjects/
│  ├─ Models/
│  │  ├─ Category.cs
│  │  ├─ NewsArticle.cs
│  │  ├─ SystemAccount.cs
│  │  └─ Tag.cs
│  └─ Models/FunewsManagementContext.cs
├─ DataAccessLayer/
│  ├─ CategoryDAO.cs
│  ├─ NewsArticleDAO.cs
│  ├─ SystemAccountDAO.cs
│  └─ TagDAO.cs
├─ Repositories/
│  ├─ ICategoryRepository.cs
│  ├─ INewsArticleRepository.cs
│  ├─ ISystemAccountRepository.cs
│  ├─ ITagRepository.cs
│  ├─ CategoryRepository.cs
│  ├─ NewsArticleRepository.cs
│  ├─ SystemAccountRepository.cs
│  └─ TagRepository.cs
├─ Services/
│  ├─ ICategoryService.cs
│  ├─ INewsArticleService.cs
│  ├─ ISystemAccountService.cs
│  ├─ ITagService.cs
│  ├─ CategoryService.cs
│  ├─ NewsArticleService.cs
│  └─ ...
└─ FunewsManagement/
   ├─ Controllers/
   │  ├─ AccountController.cs
   │  ├─ CategoryController.cs
   │  ├─ HistoryController.cs
   │  ├─ HomeController.cs
   │  ├─ LoginController.cs
   │  ├─ NewsController.cs
   │  └─ ProfileController.cs
   ├─ Views/
   │  ├─ Account/*.cshtml
   │  ├─ Category/*.cshtml
   │  ├─ News/*.cshtml
   │  ├─ Home/*.cshtml
   │  └─ Shared/_Layout.cshtml (nếu có)
   └─ wwwroot/ (Bootstrap, jQuery, Validation, CSS/JS)
```

---

## 🔌 Dependency Injection (gợi ý)
Trong `Program.cs`, đăng ký DI:
```csharp
// ví dụ minh họa
builder.Services.AddDbContext<FunewsManagementContext>(...);

// Repositories
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<INewsArticleRepository, NewsArticleRepository>();
builder.Services.AddScoped<ISystemAccountRepository, SystemAccountRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();

// Services
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<INewsArticleService, NewsArticleService>();
builder.Services.AddScoped<ISystemAccountService, SystemAccountService>();
builder.Services.AddScoped<ITagService, TagService>();
```

---

## ✅ Quy ước coding & chất lượng
- Tách **ViewModel/DTO** khỏi Entity khi bind form
- Validation ở Service + DataAnnotations
- Logging, exception handling toàn cục
- Unit test cho Service với mock repository (khuyến nghị)

---
