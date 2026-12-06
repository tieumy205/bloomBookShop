# Bloom Book Shop

Website bán sách và quản trị nhà sách, sử dụng ASP.NET Core MVC/Razor, JavaScript và MySQL. Project khởi chạy là **`BloomBookShop.GUI`**, target **.NET 8**.

## 1. Chuẩn bị

- .NET SDK 8.0 để restore, build và chạy ứng dụng.
- MySQL 8.0 hoặc MySQL/MariaDB đi kèm XAMPP đã dùng cho project.
- Trình duyệt web. Có thể dùng Visual Studio 2022 có hỗ trợ .NET 8.
- Kết nối Internet cho lần restore NuGet đầu tiên, thư viện CDN, font và ảnh sách từ nguồn bên ngoài.

Kiểm tra SDK trong terminal:

```powershell
dotnet --list-sdks
```

Không cần cài Node.js/npm để chạy website.

## 2. Chuẩn bị database

### Đã có database `BookShopManagement`

Bật dịch vụ MySQL trong XAMPP hoặc dịch vụ MySQL đang sử dụng, rồi chuyển đến bước cấu hình kết nối. **Không import lại dữ liệu mẫu vào database đã có dữ liệu.**

MySQL Workbench là công cụ quản lý kết nối; dịch vụ MySQL/MariaDB vẫn cần chạy riêng.

### Cài trên máy mới

File [BookShopManagement.sample.sql](BookShopManagement.sample.sql) tại thư mục gốc chứa schema và dữ liệu mẫu, bao gồm bảng `ShippingMethod`.

1. Bật MySQL trong XAMPP, hoặc khởi động MySQL Server.
2. Mở kết nối bằng MySQL Workbench hoặc phpMyAdmin.
3. Import/chạy toàn bộ file `BookShopManagement.sample.sql` **một lần trên database trống**. Script tạo và sử dụng database tên `BookShopManagement`.
4. Kiểm tra database đã có các bảng như `Books`, `Users`, `Employee`, `Order`, `GoodsReceivedNote`, `ShippingMethod`.

Nếu dùng XAMPP cài tại `D:\xampp`, có thể import bằng PowerShell từ thư mục project:

```powershell
& "D:\xampp\mysql\bin\mysql.exe" --host=127.0.0.1 --port=3306 --user=root --default-character-set=utf8mb4 --execute="SOURCE D:/BloomBookShop/BookShopManagement.sample.sql;"
```

Lệnh trên dành cho tài khoản `root` local không có mật khẩu. Nếu tài khoản có mật khẩu, thêm `--password` để nhập khi được hỏi. Điều chỉnh đường dẫn và cổng theo máy của bạn. Không thêm `--force`; cần dừng và kiểm tra nếu import báo lỗi.

Ứng dụng không tự tạo schema hoặc tự thêm dữ liệu mẫu khi khởi động.

## 3. Cấu hình kết nối

Chọn một trong hai cách sau.

### Cách A — File cấu hình phát triển

Mở `BloomBookShop.GUI/appsettings.Development.json`, thêm hoặc cập nhật khóa sau; giữ nguyên các cấu hình khác trong file:

```json
{
  "ConnectionStrings": {
    "BookShop": "Server=127.0.0.1;Port=3306;Database=BookShopManagement;User ID=root;Password=;SslMode=None;"
  }
}
```

Ví dụ này dùng XAMPP local, tài khoản `root` không có mật khẩu. Thay `User ID`, `Password`, `Port` theo cấu hình thực tế. `SslMode=None` chỉ phù hợp với môi trường local trong hướng dẫn này.

### Cách B — Biến môi trường PowerShell

```powershell
$env:ConnectionStrings__BookShop = "Server=127.0.0.1;Port=3306;Database=BookShopManagement;User ID=root;Password=;SslMode=None;"
```

Sau đó chạy project trong **cùng cửa sổ PowerShell**. Biến này chỉ có hiệu lực trong phiên terminal hiện tại và được ưu tiên hơn giá trị trong file cấu hình. Không đưa mật khẩu kết nối thật vào repository.

## 4. Chạy bằng terminal

Mở PowerShell tại thư mục chứa `BloomBookShop.sln`:

```powershell
cd D:\BloomBookShop
dotnet restore BloomBookShop.sln
dotnet build BloomBookShop.sln
dotnet run --project BloomBookShop.GUI/BloomBookShop.GUI.csproj --launch-profile http
```

Nếu lưu project ở vị trí khác, thay đường dẫn trong lệnh `cd`.

Khi terminal hiển thị `Now listening on: http://localhost:5150`, mở:

| Trang | Đường dẫn |
|---|---|
| Cửa hàng | [http://localhost:5150/](http://localhost:5150/) |
| Đăng nhập khách hàng | [http://localhost:5150/#/tai-khoan?tab=login](http://localhost:5150/#/tai-khoan?tab=login) |
| Đăng nhập quản trị | [http://localhost:5150/#/admin](http://localhost:5150/#/admin) |

Profile `http` sử dụng môi trường `Development`, nên đọc thêm `appsettings.Development.json`. Khách hàng đăng nhập thành công sẽ về trang chủ; nhân viên sử dụng trang đăng nhập quản trị riêng.

Các lần chạy sau chỉ cần bật MySQL và chạy lệnh `dotnet run` ở trên. Nhấn **Ctrl+C** trong terminal để dừng website.

## 5. Chạy bằng Visual Studio

1. Mở `BloomBookShop.sln`.
2. Chọn **BloomBookShop.GUI → Set as Startup Project**.
3. Cấu hình database theo bước 2–3 và bật MySQL.
4. Chọn launch profile **http**.
5. Nhấn **Ctrl+F5** để chạy hoặc **F5** để debug.

Không chọn BUS, DAO hoặc DTO làm startup project; đây là các thư viện được GUI tham chiếu.

## 6. Tài khoản dữ liệu mẫu

Áp dụng nếu đã import file SQL đi kèm và chưa đổi mật khẩu:

| Loại tài khoản | Tên đăng nhập | Mật khẩu mẫu |
|---|---|---|
| SuperAdmin | `mi` | `BookShop@123` |
| Admin | `anh` | `BookShop@123` |
| Khách hàng | `bandoc01` | `BookShop@123` |

Đây là tài khoản dùng cho dữ liệu mẫu, chỉ nên sử dụng trong môi trường phát triển. Module Nhân viên chỉ hiển thị với SuperAdmin.

## 7. Kiểm tra nhanh sau khi chạy

- Trang chủ hiển thị sách và giá từ database.
- Đăng nhập khách hàng được chuyển về trang chủ.
- Bấm **Mua ngay** ở một sách để mở thanh toán với đúng sách và số lượng đã chọn.
- Mở `/#/admin`, đăng nhập nhân viên và kiểm tra các trang quản lý, thống kê.
- Trước khi thử đặt/hủy đơn hoặc thêm/sửa dữ liệu, lưu ý đây là thao tác với database thật đã cấu hình.

## 8. Xử lý lỗi thường gặp

| Hiện tượng | Cách kiểm tra |
|---|---|
| Không tìm thấy `dotnet` hoặc không hỗ trợ `net8.0` | Kiểm tra lại .NET SDK bằng `dotnet --list-sdks`. |
| Restore NuGet thất bại | Kiểm tra kết nối mạng và nguồn NuGet của máy, sau đó chạy lại `dotnet restore`. |
| Chưa cấu hình `ConnectionStrings:BookShop` | Kiểm tra đúng tên khóa, file `appsettings.Development.json` và launch profile `http`. |
| Không truy cập được database | Kiểm tra dịch vụ MySQL, cổng, tên database, tài khoản và mật khẩu; kiểm tra cả biến môi trường nếu đã đặt. |
| `Access denied for user` | Sửa tài khoản/mật khẩu và quyền truy cập database trong chuỗi kết nối. |
| `Unknown database` hoặc thiếu bảng | Import schema/dữ liệu mẫu trên database trống theo bước 2. Không import chồng lên database đang dùng. |
| Cổng `5150` đã được sử dụng | Dừng phiên website cũ trước khi chạy phiên mới. |
| Xóa `bin/obj` rồi không chạy được với `--no-build` | Chạy lại `dotnet restore` và `dotnet build`, hoặc dùng lệnh `dotnet run` thông thường. |
| Cảnh báo `CS1591: Missing XML comment` | Project còn bật sinh XML documentation trong khi comment đã chuyển sang `//`. Đây là cảnh báo tài liệu, không phải lỗi nghiệp vụ; xem `Error(s)` để xác định build có thất bại hay không. |
| Ảnh sách, font hoặc biểu đồ không tải | Kiểm tra kết nối đến nguồn ảnh, Google Fonts và CDN được khai báo trong các view. |

Thư mục `bin/obj` sẽ được tạo lại sau restore/build; đây là hành vi bình thường.

## 9. Cấu trúc chính

```text
BloomBookShop.sln
BloomBookShop.GUI/          # Website Razor, JavaScript và endpoint /backend/*
BloomBookShop.BUS/          # Xử lý nghiệp vụ
BloomBookShop.DAO/          # Truy cập MySQL
BloomBookShop.DTO/          # Các đối tượng dữ liệu
BookShopManagement.sample.sql
docs/                      # Tài liệu kỹ thuật bổ sung
```

Tài liệu chi tiết: [docs/UI_BACKEND_INTEGRATION.md](docs/UI_BACKEND_INTEGRATION.md).
