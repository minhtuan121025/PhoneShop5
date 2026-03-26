# 📱 PhoneShop — Web Bán Điện Thoại
**ASP.NET MVC 5 + SQL Server + Visual Studio 2022**

---

## 🗂️ Cấu trúc dự án

```
PhoneShop/
├── App_Start/
│   ├── FilterConfig.cs          ← Đăng ký global filter
│   └── RouteConfig.cs           ← Cấu hình route URL
├── Controllers/
│   ├── HomeController.cs        ← Trang chủ + xem chi tiết SP
│   └── ProductController.cs     ← CRUD admin (có đầy đủ chức năng)
│   (AccountController nằm trong HomeController.cs)
├── Data/
│   └── DatabaseHelper.cs        ← Tầng truy cập CSDL (ADO.NET thuần)
├── Filters/
│   └── SessionAuthorizeFilter.cs ← Phân quyền qua Session
├── Models/
│   ├── Product.cs               ← Model: Product, ProductType, PagedResult
│   └── User.cs                  ← Model: User, LoginViewModel, RegisterViewModel
├── Views/
│   ├── Account/
│   │   ├── Login.cshtml         ← Trang đăng nhập
│   │   └── Register.cshtml      ← Trang đăng ký
│   ├── Home/
│   │   ├── Index.cshtml         ← Giao diện cửa hàng
│   │   └── ProductDetail.cshtml ← Chi tiết sản phẩm
│   ├── Product/                 ← Quản trị admin
│   │   ├── Index.cshtml         ← Danh sách + bảng đầy đủ tính năng
│   │   ├── Create.cshtml        ← Form thêm mới
│   │   ├── Edit.cshtml          ← Form chỉnh sửa
│   │   └── Details.cshtml       ← Xem chi tiết
│   ├── Shared/
│   │   └── _Layout.cshtml       ← Layout chung
│   └── _ViewStart.cshtml
├── wwwroot/
│   ├── css/site.css             ← Toàn bộ CSS (dark theme)
│   ├── js/site.js               ← JS chính (AJAX, shortcuts...)
│   └── images/                  ← Thư mục ảnh sản phẩm
├── Database_PhoneShop.sql       ← Script tạo CSDL ⭐
├── Web.config                   ← Cấu hình kết nối CSDL
├── Global.asax / .cs
├── PhoneShop.csproj
└── packages.config
```

---

## ⚡ Hướng dẫn chạy dự án (5 bước)

### Bước 1 — Tạo Database
1. Mở **SQL Server Management Studio (SSMS)**
2. Mở file `Database_PhoneShop.sql`
3. Nhấn **F5** hoặc Execute
4. Kiểm tra database `PhoneShop` đã được tạo ✅

### Bước 2 — Cấu hình Connection String
Mở file `Web.config`, sửa dòng:
```xml
<add name="PhoneShopDB"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=PhoneShop;Integrated Security=True"
     .../>
```
- Nếu dùng SQL Express: `Data Source=.\SQLEXPRESS`
- Nếu dùng SQL Server đầy đủ: `Data Source=localhost` hoặc `Data Source=(local)`
- Nếu có tên instance: `Data Source=TEN_MAY\TEN_INSTANCE`

### Bước 3 — Mở dự án trong Visual Studio 2022
1. File → Open → Project/Solution
2. Chọn file `PhoneShop.csproj`

### Bước 4 — Restore NuGet Packages
- Chuột phải vào Solution → **Restore NuGet Packages**
- Hoặc: Tools → NuGet Package Manager → Package Manager Console:
```
Install-Package Microsoft.AspNet.Mvc -Version 5.3.0
Install-Package EPPlus -Version 6.2.10
Install-Package Newtonsoft.Json -Version 13.0.3
```

### Bước 5 — Chạy dự án
- Nhấn **F5** hoặc **Ctrl+F5**
- Mở trình duyệt: `http://localhost:PORT/`

---

## 🔑 Tài khoản mặc định

| Tài khoản | Mật khẩu | Vai trò |
|-----------|----------|---------|
| `admin`   | `admin123` | Admin (quản trị) |
| `user1`   | `user123`  | User (khách) |

---

## ✅ Chức năng đã hoàn thành

### Trang Admin (`/Product`)
| # | Chức năng | Phím tắt |
|---|-----------|----------|
| 1 | Hiển thị bảng phân trang (10–15 item/page) | — |
| 2 | Thêm mới sản phẩm + upload ảnh | `Alt+N` |
| 3 | Cập nhật sản phẩm | — |
| 4 | Xem chi tiết | — |
| 5 | Xóa 1 bản ghi (có xác nhận) | — |
| 5b| Xóa nhiều bản ghi từ checkbox | `Alt+Shift+D` |
| 6 | Tìm kiếm theo Tên, Mô tả (live search) | — |
| 6b| Lọc theo Loại sản phẩm | — |
| 7 | Sao chép 1 bản ghi | — |
| 8 | Sao chép nhiều bản ghi | `Alt+Shift+C` |
| 9 | Import từ file Excel (.xlsx) | `Alt+I` |
| 9b| Xuất Excel | `Alt+X` |
| 9c| Xuất JSON | — |
| 10| Cấu hình ẩn/hiện cột của Table | ⚙️ nút góc phải |
| 11| Phím tắt CRUD | Alt+N, S, I, X... |

### Trang khách hàng (`/`)
- Hero section với ô tìm kiếm
- Grid sản phẩm đẹp mắt
- Lọc theo loại sản phẩm (tabs)
- Phân trang
- Trang chi tiết sản phẩm

---

## 🖼️ Thêm ảnh sản phẩm
Đặt file ảnh vào thư mục: `wwwroot/images/`

Tên file ảnh mẫu trong database:
- `iphone15promax.jpg`, `iphone15pro.jpg`, `iphone15.jpg`, `iphone14.jpg`
- `s24ultra.jpg`, `s24plus.jpg`, `a55.jpg`, `zfold5.jpg`
- `xiaomi14ultra.jpg`, `redminote13.jpg`
- `findx7ultra.jpg`, `reno11.jpg`, `vivov30pro.jpg`, `realme_gt5pro.jpg`

> Nếu không có ảnh, hệ thống sẽ hiển thị icon điện thoại thay thế (không bị lỗi).

---

## 🛠️ Công nghệ sử dụng
- **ASP.NET MVC 5** (.NET Framework 4.8)
- **SQL Server** (ADO.NET — không dùng Entity Framework)
- **EPPlus 6** — Import/Export Excel
- **Newtonsoft.Json** — Export JSON
- **jQuery 3.7** — AJAX, DOM
- **Font Awesome 6** — Icons
- **Google Fonts** (Sora + JetBrains Mono)
- CSS thuần — Dark theme, không dùng Bootstrap
