# PROJECT_DOCS — Bloom Book Shop

## Cập nhật kết nối giao diện — 06/12/2026

Giao diện hiện đọc/ghi dữ liệu thực qua `/backend/*`, kết nối database `BookShopManagement` trên XAMPP. Các nguồn mock không được nạp vào trang chạy. Xem [bảng phân hệ, quy tắc tương thích và kết quả kiểm tra](docs/UI_BACKEND_INTEGRATION.md): 187 kiểm tra API, 27 kiểm tra nghiệp vụ C#, 11 kiểm tra JS. Các đoạn mô tả phiên UI mock trong tài liệu bên dưới là ghi chép giai đoạn trước.

## Mục lục

1. [Tổng quan dự án](#1-tổng-quan-dự-án)
2. [Thư viện đã nạp](#2-thư-viện-đã-nạp)
3. [Cách triển khai](#3-cách-triển-khai)
4. [Cấu trúc solution và tham chiếu](#4-cấu-trúc-solution-và-tham-chiếu)
5. [Ý nghĩa các file](#5-ý-nghĩa-các-file)
6. [Ý nghĩa các hàm](#6-ý-nghĩa-các-hàm)
7. [Luồng xử lý](#7-luồng-xử-lý)
8. [Quy ước code](#8-quy-ước-code)
9. [Lưu ý và quyết định đã chốt](#9-lưu-ý-và-quyết-định-đã-chốt)

## 1. Tổng quan dự án

- Quản lý bán sách, tài khoản, giỏ hàng, địa chỉ, hóa đơn, nhập hàng, kho, khuyến mãi, vận chuyển và báo cáo.
- Target **.NET 8**, GUI **ASP.NET Core MVC/Razor**, MySQL 8.0, ADO.NET với MySqlConnector. SDK kiểm tra tại máy: 9.0.319 (build target net8.0).
- Luồng: **GUI controller → BUS → DAO → MySQL**. DTO chứa property/constructor tương ứng 20 bảng. BUS tính toán/validation/transaction; DAO chỉ truy cập dữ liệu.
- Giai đoạn này chỉ thêm backend: giữ nguyên Views, CSS và JavaScript của giao diện. Các controller `/backend/*` gọi BUS; **JavaScript hiện có vẫn dùng mock/localStorage, chưa chuyển các nút trên UI sang gọi endpoint thật**. Có thể kiểm thử backend độc lập bằng HTTP sau khi cấu hình DB.
- Không sửa schema, seed hoặc tạo bảng/cột. Không tích hợp cổng thu tiền/hoàn tiền bên ngoài; PaymentStatus là trạng thái ghi nhận trong DB.

## 2. Thư viện đã nạp

| Package / tham chiếu | Phiên bản | Project | Mục đích |
|---|---|---|---|
| [MySqlConnector](https://www.nuget.org/packages/MySqlConnector/2.6.2) | 2.6.2 | DAO, truyền sang BUS/GUI | Bắt buộc: ADO.NET async, pooling, transaction |
| [BCrypt.Net-Next](https://www.nuget.org/packages/BCrypt.Net-Next/4.2.0) | 4.2.0 | BUS | Bắt buộc: hash/verify mật khẩu, cost 10 |
| Microsoft.Extensions.DependencyInjection.Abstractions | 8.0.2 | Gián tiếp qua MySqlConnector | Phụ thuộc tự động của package đã duyệt |
| Microsoft.Extensions.Logging.Abstractions | 8.0.2 | Gián tiếp qua MySqlConnector | Phụ thuộc tự động của package đã duyệt |
| Microsoft.NETCore.App | net8.0 | Tất cả | Shared framework .NET, không phải package tự thêm |
| Microsoft.AspNetCore.App | net8.0 | GUI | Shared framework MVC, cookie authentication, antiforgery |

Đã được người dùng duyệt **async toàn bộ**, **MySqlConnector + BCrypt.Net-Next**. Không thêm DAO interface. Không thêm EF Core, Dapper, ClosedXML, QuestPDF hoặc thư viện test. Excel/PDF frontend hiện có được giữ nguyên.

Cài lại đúng package nếu cần:

```powershell
dotnet add BloomBookShop.DAO/BloomBookShop.DAO.csproj package MySqlConnector --version 2.6.2
dotnet add BloomBookShop.BUS/BloomBookShop.BUS.csproj package BCrypt.Net-Next --version 4.2.0
dotnet restore BloomBookShop.sln
```

## 3. Cách triển khai

### Môi trường

Visual Studio 2022 có hỗ trợ .NET 8, hoặc .NET SDK 8+; ASP.NET Core Runtime 8; MySQL 8.0. Không cần cài Node package cho backend.

### Bước 1 — Database

Import **một lần trên database trống** bằng MySQL Workbench hoặc mysql client:

`sample-data/shipping-method-v2/BookShopManagement.sample.sql`

File đã có schema + seed, bao gồm ShippingMethod. Không import lặp lên DB có dữ liệu. Nếu đã có schema mới và bảng nghiệp vụ còn trống, dùng file `BookShopManagement.seed.sql` cùng thư mục thay vì bản đầy đủ. Đọc `sample-data/shipping-method-v2/README.md` trước khi chọn file.

**Seed cũ có một số quy ước khác BR mới; xem mục 9.** Backend không tự chuyển đổi dữ liệu cũ.

### Bước 2 — Connection string

`BloomBookShop.GUI/appsettings.json` có khóa `ConnectionStrings:BookShop` rỗng. GUI đọc cấu hình rồi gọi `BackendConfiguration.Configure`; không có connection string hoặc mật khẩu hard-code trong C#.

Khuyến nghị đặt biến môi trường cho phiên chạy:

```powershell
$env:ConnectionStrings__BookShop = 'Server=localhost;Port=3306;Database=BookShopManagement;User ID=<tai-khoan>;Password=<mat-khau>;'
dotnet run --project BloomBookShop.GUI/BloomBookShop.GUI.csproj
```

Điền credential trên máy, không đưa vào tài liệu/source control. Có thể dùng appsettings riêng của môi trường. Nếu chưa cấu hình, endpoint truy cập DB trả **503**; GUI tĩnh và endpoint cấp CSRF vẫn chạy.

### Bước 3 — Restore / build

```powershell
dotnet restore BloomBookShop.sln
dotnet build BloomBookShop.sln --no-restore
```

### Bước 4 — Chạy GUI và thử endpoint

```powershell
dotnet run --project BloomBookShop.GUI/BloomBookShop.GUI.csproj --urls http://localhost:5150
```

Cookie đăng nhập HttpOnly, SameSite=Strict. Mọi POST/PUT/DELETE cần CSRF: gọi GET `/backend/account/token`, giữ cookie cùng phiên, gửi token trong header **X-CSRF-TOKEN**. Lấy token mới sau đăng nhập khi đổi danh tính. Không truyền userId/actorId từ client cho thao tác sở hữu; server lấy từ cookie đã xác thực.

- Đăng nhập: POST `/backend/account/login`, body `{ "userName": "mi", "password": "<mật khẩu>", "employee": true }`.
- Khách hàng: `employee: false`. Đăng ký POST `/backend/account/register` theo DTO User, Password đầu vào là plain rồi BUS hash.
- Checkout: POST `/backend/cart/checkout`, body `{ "addressId": 1, "paymentId": 1, "shippingMethodId": 1, "promotionIds": [], "cartDetailIds": null }`. `cartDetailIds: null` lấy cả giỏ; mảng ID chỉ lấy các dòng thuộc giỏ người đang đăng nhập. Không gửi giá, phí, tồn hoặc tổng tiền.
- GET `/backend/books?query=...&limit=20&offset=0` công khai, chỉ sách hiện và không trả giá vốn. `/backend/books/admin` cần Admin/SuperAdmin.
- GET `/backend/categories/public`, `/backend/shipping-methods`, `/backend/payments`, `/backend/promotions/effective` phục vụ danh mục công khai.
- `/backend/account/me`, `/backend/account/addresses`, `/backend/cart`, `/backend/orders` dùng phiên khách hàng.
- `/backend/receipts`, `/backend/suppliers`, `/backend/categories`, `/backend/customers`, `/backend/inventory`, `/backend/reports` dùng phiên Admin/SuperAdmin.
- `/backend/employees` chỉ SuperAdmin; BUS kiểm tra lại role trong DB.
- Chi tiết đơn quản trị: `/backend/orders/admin/{id}`; POST hậu tố `confirm`, `ship`, `complete`, `cancel`, `paid` chuyển qua BUS tương ứng.
- Phiếu nhập: POST `/backend/receipts`, POST `/{id}/items` thêm/sửa dòng (GRNDetailID=0 để thêm); DELETE `/{id}/items/{detailId}` xóa dòng; POST `/{id}/complete` hoàn thành.
- Khuyến mãi: POST/PUT `/backend/promotions` với `PromotionRequest` gồm parent và đúng một loại bill/voucher/products.
- Vận chuyển: DELETE `/backend/shipping-methods/{id}` **chỉ vô hiệu hóa**, theo Q23 đã chốt.

### Reset và kiểm thử

Không có endpoint reset DB. Với **database kiểm thử riêng**, sao lưu trước, xóa/tạo lại schema bằng công cụ MySQL rồi import file đầy đủ; không reset DB đang sử dụng. Agent chưa thực hiện reset/import hoặc ghi dữ liệu vào MySQL.

```powershell
dotnet run --project tests/BackendChecks/BackendChecks.csproj
node BloomBookShop.GUI/tests/admin-ui.test.cjs
node BloomBookShop.GUI/tests/store-ui.test.cjs
python -X utf8 tests/check_backend_architecture.py
```

Bộ BackendChecks không thêm NuGet test framework, chỉ gọi các quy tắc thuần trong BUS. Kiểm tra HTTP không cần DB: trang chủ 200, CSRF token 200, endpoint bảo vệ 401 khi chưa đăng nhập, POST thiếu CSRF 400, đọc DB chưa cấu hình 503.

**Chưa kiểm thử transaction/rollback/deadlock thực tế trên MySQL:** chưa có connection string/server khả dụng. Khi có DB kiểm thử, cần chạy thêm: hai checkout đồng thời với cuốn cuối; Complete phiếu hai lần; lỗi giữa Insert OrderDetail và ghi sổ; thay địa chỉ mặc định đồng thời; thay giá/phí rồi đọc snapshot đơn cũ. Đây là kiểm tra tích hợp còn phải thực hiện, không được suy ra từ build/unit test.

## 4. Cấu trúc solution và tham chiếu

```text
BloomBookShop.sln
├─ BloomBookShop.DTO/                   # class library .NET 8
│  └─ Entities/                         # 20 POCO theo bảng, có cả cột generated để đọc
├─ BloomBookShop.DAO/                   # class library .NET 8
│  ├─ DataAccess/                       # DAO theo bảng; *.Relations/Reporting/BusinessQueries
│  ├─ Infrastructure/                   # DbConnectionFactory, DbCommands
│  └─ Exceptions/                       # DAOException
├─ BloomBookShop.BUS/                   # class library .NET 8
│  ├─ Services/                         # Book, User, Employee, Cart, Address, Order,
│  │                                    # GoodsReceivedNote, Promotion, ShippingMethod,
│  │                                    # Category, Supplier, Payment, Inventory, Report BUS
│  ├─ Infrastructure/                   # validation, quyền, transaction, lỗi
│  ├─ Models/                           # kết quả phối hợp/report, không phải DTO bảng mới
│  ├─ Exceptions/                       # BusinessException
│  └─ BackendConfiguration.cs           # cấu hình DAO qua BUS
├─ BloomBookShop.GUI/                   # host ASP.NET Core MVC/Razor duy nhất
│  ├─ Controllers/Backend/              # JSON controllers chỉ gọi BUS
│  ├─ Controllers/HomeController.cs     # view GUI cũ, giữ nguyên
│  ├─ Models/BackendRequests.cs         # request/response HTTP, không phải DTO database
│  ├─ Views/, wwwroot/                  # GUI/CSS/JS cũ giữ nguyên
│  ├─ Program.cs                       # cấu hình BUS, cookie, CSRF, xử lý lỗi
│  └─ appsettings.json                 # khóa cấu hình trống, override từ môi trường
├─ tests/BackendChecks/                # console test không package ngoài
├─ tests/check_backend_architecture.py # kiểm tra lớp/SQL/docs/bất biến
├─ sample-data/shipping-method-v2/      # schema/seed hiện có, không sửa
└─ PROJECT_DOCS.md
```

Các thư mục template MVC cũ trong DTO/DAO/BUS vẫn được giữ trên đĩa; Program.cs/Controllers/ErrorViewModel template bị loại khỏi compile. Chỉ GUI chạy web host. Không đổi tên project hoặc phá bỏ file frontend cũ.

Reference trực tiếp: **GUI → BUS + DTO; BUS → DAO + DTO; DAO → DTO; DTO không reference project khác**. GUI không gọi hoặc import namespace DAO. Hai package Microsoft.Extensions là dependency gián tiếp của MySqlConnector, không phải package chức năng tự thêm.

## 5. Ý nghĩa các file

Bảng đầy đủ các file backend và namespace được nối ở phụ lục sau; các nhóm chính:

| Đường dẫn | Layer | Namespace | Mục đích |
|---|---|---|---|
| DTO/Entities/*.cs | DTO | BloomBookShop.DTO.Entities | Property tương ứng cột DB; nullable bám schema |
| DAO/DataAccess/*DAO.cs và partial | DAO | BloomBookShop.DAO.DataAccess | SQL cố định, parameter hóa, map reader |
| DAO/Infrastructure/DbCommands.cs | Util/DAO | BloomBookShop.DAO.Infrastructure | using reader/command/owned connection; không đóng conn do BUS truyền |
| DAO/Infrastructure/DbConnectionFactory.cs | Config/DAO | BloomBookShop.DAO.Infrastructure | Cấp connection mới từ cấu hình, pooling mặc định |
| DAO/Exceptions/DAOException.cs | DAO | BloomBookShop.DAO.Exceptions | Lỗi truy cập DB, giữ inner exception |
| BUS/Services/*BUS.cs | BUS | BloomBookShop.BUS.Services | Nghiệp vụ và điều phối DAO |
| BUS/Infrastructure/TransactionRunner.cs | BUS | BloomBookShop.BUS.Infrastructure | Mở connection, transaction; commit/rollback toàn bộ |
| BUS/Infrastructure/ValidationUtil.cs | Util/BUS | BloomBookShop.BUS.Infrastructure | Validation dùng chung, làm tròn, bcrypt |
| BUS/Infrastructure/AuthorizationUtil.cs | BUS | BloomBookShop.BUS.Infrastructure | Đọc role/trạng thái thật trước thao tác nhân viên |
| BUS/Infrastructure/CustomerAccess.cs | BUS | BloomBookShop.BUS.Infrastructure | Khóa user để tuần tự thao tác địa chỉ/giỏ/checkout |
| BUS/Models/*.cs | BUS | BloomBookShop.BUS.Models | Kết quả report/phối hợp nhiều bảng, không thêm entity vào schema |
| BUS/Exceptions/BusinessException.cs | BUS | BloomBookShop.BUS.Exceptions | Dữ liệu, quyền hoặc trạng thái không hợp lệ |
| GUI/Controllers/Backend/*.cs | GUI | BloomBookShop.GUI.Controllers.Backend | Bind HTTP, xác thực, gọi BUS, trả JSON |
| GUI/Models/BackendRequests.cs | GUI | BloomBookShop.GUI.Models | Request và projection BookView không lộ AverageCost |

## 6. Ý nghĩa các hàm

Danh mục method theo từng DAO/BUS, chữ ký và ngoại lệ được nối ở phụ lục. Quy ước tham số lặp:

- `conn`, `tx`: tài nguyên do BUS sở hữu; DAO không mở/đóng lại khi được truyền vào.
- `ct`: CancellationToken xuyên suốt; rollback dùng CancellationToken.None để không bỏ dở vì request đã hủy.
- `actorId`: ID nhân viên từ cookie, không phải ID trong request body.
- `userId`: ID khách hàng từ phiên đã xác thực.
- `limit`, `offset`: BUS chuẩn hóa limit mặc định 20, tối đa 100; offset không âm. Mỗi Search DAO đi cùng Count.
- `entity`, `book`, `order`, `detail`: DTO theo cột thật của bảng.
- DAO ném DAOException khi MySQL lỗi; BUS ném BusinessException khi dữ liệu/quyền/trạng thái sai. CancellationToken giữ OperationCanceledException; lỗi lập trình không bị biến thành “lưu thành công”.

OrderDetailDAO và InventoryTransactionDAO không có public Update/Delete. PaymentDAO chỉ có các read cần dùng. Không tạo interface DAO do người dùng chưa yêu cầu sử dụng interface.

## 7. Luồng xử lý

| Chức năng | Luồng chính và validation BUS | Bảng ảnh hưởng | Lỗi |
|---|---|---|---|
| Đăng ký/đăng nhập | GUI → UserBUS.Create/Login hoặc EmployeeBUS.Login → FindByUserName/Insert; username/phone/tên, bcrypt cost 10, trạng thái Active; không trả hash | Users/Employee | BusinessException cho sai thông tin; DAOException cho lỗi DB |
| Thêm/sửa sách | BookBUS.Create/Update → BookDAO; giá bán ≤ giá bìa, năm/số trang/min stock, ISBN trống→NULL; Create tồn/giá vốn=0; Update giữ tồn/giá vốn đang có | Books | Validation hoặc unique/FK DB |
| Xóa sách | BookBUS.Delete → khóa Book → pre-check OrderDetail/GRN_Detail/InventoryTransaction; có lịch sử thì hide; chỉ cart/product thì xóa rule, cart/link cascade | Books, ProductPromotion, CartDetail, Book_Category | Không mất lịch sử; rollback khi FK lỗi |
| Gán danh mục | BookBUS.SetCategories → khóa Book → validate Category → thay quan hệ trong transaction | Book_Category | Danh mục thiếu/trùng hoặc lỗi DB |
| Giỏ hàng | CartBUS.AddItem → khóa User → CartDAO.FindByUser → CartDetailDAO.FindByCartAndBook → UpdateQuantity hoặc Insert; validate Book hiện/tồn. Update/Remove kiểm tra CartID sở hữu | Carts, CartDetail | Không có quyền, thiếu hàng; unique do DB bảo vệ |
| Địa chỉ | AddressBUS.Create/Update/Delete → khóa User → reset default trước ghi; tự chọn AddressID nhỏ nhất khi xóa mặc định; xóa cuối cùng được phép | Address; Order.AddressID tự NULL theo FK | Transaction tránh hai default, không làm đổi snapshot |
| Tạo đơn | OrderBUS.CreateOrder → khóa User/BookID tăng dần → kiểm tồn/giá thật → PromotionBUS → ShippingMethodBUS → tính SubTotal trước Insert Order → Insert chi tiết → UpdateStock + Insert ledger → xóa dòng giỏ đã mua → commit | Order, OrderDetail, Books, InventoryTransaction, CartDetail | Thiếu hàng/danh sách chọn không sở hữu/promo sai/ship inactive; rollback toàn bộ |
| Xác nhận/giao/hoàn thành | OrderBUS.Confirm/Ship/Complete → khóa Order, kiểm bước tuyến tính; Confirm gán actor Active, Ship/Complete giữ EmployeeID; COD Paid khi hoàn thành, online phải Paid trước | Order | Không nhảy bước/quay lui; không tự gọi cổng thanh toán |
| Hủy đơn | OrderBUS.Cancel → kiểm chủ đơn và Processing → đối soát đã xuất → khóa Books tăng dần → cộng Stock + sale_return; không sửa AverageCost/CostPrice/ShippingFee; Paid online → Refunded | Order, Books, InventoryTransaction | Legacy chưa có bút toán xuất bị chặn để không hoàn kho sai |
| Nhập hàng | GRN.Create/UpdateDraft/SaveDetail/RemoveDetail → chỉ Draft, validate Supplier/Employee/Book; tổng sau chiết khấu cập nhật cùng transaction | GoodsReceivedNote, GRN_Detail | Completed bất biến |
| Hoàn thành phiếu | GRN.Complete → khóa phiếu Draft → BookID tăng dần → bình quân tức thời + tăng tồn + ledger import → MarkCompleted | GoodsReceivedNote, Books, InventoryTransaction | Không complete hai lần; rollback nếu có dòng lỗi |
| Khuyến mãi | PromotionBUS.Create/Update/Delete → parent + đúng subtype trong transaction; validate ngày/phần trăm/unique book; không xóa promotion đã được Order tham chiếu | Promotions và ba subtype | Không đổi type đã dùng; max product discount lúc đặt |
| Vận chuyển | ShippingMethodBUS.Create/Update/Delete/GetActive → unique name, phí/ngưỡng; Delete luôn IsActive=false theo Q23; tính phí bằng SubTotal | ShippingMethod | Không đổi ShippingFee lịch sử |
| Báo cáo | ReportBUS.GetSales → DAO đọc Order/OrderDetail theo kỳ trong transaction → BUS phân bổ giảm theo từng xu → nhóm doanh thu/nhân viên/khách/sách | Chỉ đọc | Chỉ Completed; profit = doanh thu sau giảm − giá vốn snapshot, không tính ship vào doanh thu sách |
| Nhân viên | EmployeeBUS.Create/Update/Delete → kiểm actor SuperAdmin từ DB; không khóa/đổi role/xóa SuperAdmin; nhân viên có giao dịch thì khóa thay xóa | Employee | Admin bị chặn ở controller và BUS |

## 8. Quy ước code

- PascalCase class/property/method; camelCase tham số. DTO singular theo yêu cầu: Book↔Books, User↔Users, Supplier↔Suppliers; tên property giữ đúng tên cột SQL (BookID, CreateAt…).
- XML summary/param/returns/exception trên các method; header nêu mục đích/phụ thuộc. Method nhỏ, helper chỉ phục vụ luồng đang dùng.
- SQL chỉ ở DAO; text truy vấn cố định, mọi giá trị dùng MySqlParameter. Ghép `%` chỉ ở **giá trị parameter tìm kiếm**, không ghép dữ liệu vào SQL.
- Mỗi call tự sở hữu connection khi không được truyền conn/tx; dùng await using cho connection/command/reader. BUS sở hữu transaction đa DAO, DAO không tự commit.
- Async từ controller → BUS → DAO, không dùng `.Result`/`.Wait`. Không chia sẻ một connection cho nhiều tác vụ song song.
- GUI không tin actorId/userId từ JSON; quyền cookie còn được kiểm lại theo DB. POST/PUT/DELETE có antiforgery.
- Không lưu plain password, không trả hash ra endpoint; không log request password hoặc connection string.
- DTO chỉ property/constructor. Request HTTP ở GUI.Models và kết quả report ở BUS.Models, không thêm cột/bảng hay giả mạo DTO bảng mới.
- Cập nhật tài liệu theo cách nối thêm nhật ký/phụ lục khi thêm module; không xóa lịch sử quyết định.

## 9. Lưu ý và quyết định đã chốt

### Xác nhận từ người dùng trong chat

| Nội dung | Quyết định |
|---|---|
| Async | Toàn bộ DAO/BUS async |
| Dependency | MySqlConnector + BCrypt.Net-Next; không ClosedXML/QuestPDF |
| Q1–Q5 | Product percent cao nhất; min bill/SubTotal; voucher/SubTotal; AwayFromZero; DateTime.Now server |
| Q6–Q10 | Online Paid khi Cancel→Refunded; chỉ hủy Processing; chấp nhận AverageCost=0; product áp lên SalePrice; không thêm audit columns |
| Q11–Q15 | Pre-check lịch sử trước xóa sách; chỉ cart/product thì cleanup rồi xóa cứng; chặn giá bán>giá bìa; Confirm ghi actor; tính SubTotal trước Insert; không public Delete OrderDetail |
| Q16–Q19 | BCrypt cost 10, min 6 (tối đa 72 byte do bcrypt); user chọn một bill/voucher, không auto chọn; voucher không giới hạn lượt; chưa hỗ trợ trả đơn Completed |
| Q20–Q25 | ShippingMethodID nullable cho dữ liệu cũ, đơn mới phải chọn active; freeship/SubTotal; không snapshot tên; chỉ vô hiệu hóa ShippingMethod; dùng IsActive có sẵn; BUS tự tính phí |
| Thời điểm xuất kho | **CreateOrder** trừ kho để Cancel từ Processing có thể hoàn lượng đã xuất |
| Tổng phiếu BR-22 | **SubTotal=FinalAmount=tiền sau chiết khấu**; Complete không tính lại tổng |
| Database | Không duyệt bất kỳ thay đổi bảng/cột/constraint/index nào; không có thay đổi DB đang chờ thực hiện |

### Khác biệt với seed hiện có

Bộ seed trong `sample-data/shipping-method-v2/` được tạo **trước** các BR mới và giữ nguyên:

1. Một số Order.AppliedPromotionID cũ trỏ promotion product; backend mới chỉ nhận bill/voucher, còn giảm sản phẩm nằm ở UnitPrice.
2. Seed cũ trừ kho ở Confirmed trở đi; backend mới trừ ngay CreateOrder. Đơn Processing cũ chưa có ledger sale sẽ bị chặn Confirm/Cancel bằng thông báo đối soát, không tự tăng/trừ tồn để “sửa” dữ liệu.
3. Seed cũ có SubTotal phiếu trước chiết khấu và FinalAmount sau chiết khấu; BR-22 mới dùng cả hai sau chiết khấu. Phiếu Completed cũ không bị sửa. Draft được tính lại khi sửa chi tiết; Complete chặn tổng không phù hợp.
4. Seed cũ xét freeship trên SubTotal−DiscountAmount; BR-32 mới xét SubTotal. ShippingFee đơn cũ là snapshot, không cập nhật lại.
5. Seed cũ có tính lại AverageCost khi hoàn; backend mới chỉ cập nhật AverageCost trong GRN.Complete, Cancel không đổi giá vốn.
6. Username seed `mi` dài 2 ký tự vẫn đăng nhập được; quy tắc Create/Update hiện yêu cầu 3–50 ký tự. Không tự đổi username seed; khi cập nhật thông tin nhân viên theo policy mới cần cung cấp username hợp lệ.

Không thực hiện migration, không chỉnh seed, không sửa schema để che các khác biệt này. Test nghiệp vụ mới nên dùng đơn/phiếu **tạo mới qua BUS** trên DB kiểm thử. Lịch sử sẵn có vẫn đọc được.

### Trạng thái nghiệm thu

- [x] Không có SQL trong BUS; GUI không gọi DAO.
- [x] DAO chỉ ADO.NET/query/CRUD; tính tiền/giá vốn/trạng thái nằm ở BUS.
- [x] DTO đủ 20 bảng, cột generated chỉ đọc từ query, không INSERT/UPDATE.
- [x] OrderDetail và InventoryTransaction không có public Update/Delete.
- [x] XML doc/header; build kiểm tra không cảnh báo.
- [x] Không thay đổi schema hoặc SQL seed.
- [x] Chỉ hai package trực tiếp đã duyệt, tham chiếu đúng layer.
- [x] SQL parameter hóa; await using; transaction rollback và khóa theo BookID.
- [x] Kiểm tra nghiệp vụ thuần và hồi quy UI; HTTP auth/CSRF/config thiếu.
- [ ] Kiểm thử tích hợp thật trên MySQL, transaction/đồng thời (thiếu kết nối).
- [ ] Thay JavaScript mock hiện có bằng lời gọi `/backend/*` (giữ ngoài phạm vi backend-only hiện tại).

## Nhật ký module

Các mục dưới được nối sau khi tạo module, giữ nguyên phần tài liệu nền phía trên.

### Module DTO

20 POCO, nullability và cột generated bám schema.

### Module DAO

ADO.NET async, SQL cố định, parameters, map reader; loại CRUD không cần khỏi bảng bất biến.

### Module BUS — sách/danh mục/nhà cung cấp

Validation giá, CRUD và pre-check khóa tham chiếu.

### Module BUS — tài khoản

BCrypt, SuperAdmin, quyền actor/khách hàng, không trả hash.

### Module BUS — giỏ/địa chỉ

Gộp cart, quyền sở hữu và địa chỉ mặc định trong transaction.

### Module BUS — đơn hàng

Snapshot, khuyến mãi, freeship, khóa tồn, xuất/hoàn kho, trạng thái tuyến tính.

### Module BUS — nhập hàng

Draft mutable, Completed immutable, bình quân và ledger nguyên tử.

### Module BUS — khuyến mãi/vận chuyển

Subtype cùng transaction, dùng một promotion cấp đơn, ShippingMethod chỉ vô hiệu hóa.

### Module BUS — báo cáo

Tính từ snapshot Completed, phân bổ giảm theo xu, không hồi tố giá vốn.

### Module GUI backend controllers

Cookie, CSRF, projection công khai và gọi BUS; không sửa Views/CSS/JS.

### Module Kiểm thử

26 kiểm tra nghiệp vụ; 16 hồi quy UI; HTTP auth/CSRF/config; chưa có MySQL integration.

## Phụ lục A — Danh sách file backend

| File | Layer | Namespace | Mục đích |
|---|---|---|---|
| `BloomBookShop.BUS/BackendConfiguration.cs` | BUS | `BloomBookShop.BUS` | cấu hình kết nối qua BUS để GUI không tham chiếu DAO; phụ thuộc DbConnectionFactory. |
| `BloomBookShop.BUS/Exceptions/BusinessException.cs` | BUS | `BloomBookShop.BUS.Exceptions` | phân biệt lỗi tầng BUS với lỗi nghiệp vụ/tầng truy cập dữ liệu. |
| `BloomBookShop.BUS/Infrastructure/AuthorizationUtil.cs` | BUS | `BloomBookShop.BUS.Infrastructure` | xác minh nhân viên thực tế tại BUS; phụ thuộc EmployeeDAO. |
| `BloomBookShop.BUS/Infrastructure/BackendErrors.cs` | BUS | `BloomBookShop.BUS.Infrastructure` | phân loại lỗi để GUI không tham chiếu trực tiếp DAO; phụ thuộc DAOException. |
| `BloomBookShop.BUS/Infrastructure/CustomerAccess.cs` | BUS | `BloomBookShop.BUS.Infrastructure` | khóa chủ sở hữu khi thao tác nhiều bảng; phụ thuộc UserDAO. |
| `BloomBookShop.BUS/Infrastructure/TransactionRunner.cs` | BUS | `BloomBookShop.BUS.Infrastructure` | transaction đa DAO do BUS sở hữu; phụ thuộc DAO và MySqlConnector, không chứa SQL. |
| `BloomBookShop.BUS/Infrastructure/ValidationUtil.cs` | BUS | `BloomBookShop.BUS.Infrastructure` | validation dùng chung; phụ thuộc DTO và BusinessException, không chứa SQL. |
| `BloomBookShop.BUS/Models/ErrorViewModel.cs` | BUS | `BloomBookShop.BUS.Models` | namespace BloomBookShop.BUS.Models |
| `BloomBookShop.BUS/Models/PromotionDefinition.cs` | BUS | `BloomBookShop.BUS.Models` | kết quả phối hợp bảng khuyến mãi tại BUS, không ánh xạ bảng mới; phụ thuộc DTO. |
| `BloomBookShop.BUS/Models/ReportResult.cs` | BUS | `BloomBookShop.BUS.Models` | kết quả tính báo cáo tại BUS, không phải DTO ánh xạ database; phụ thuộc kiểu .NET. |
| `BloomBookShop.BUS/Services/AddressBUS.cs` | BUS | `BloomBookShop.BUS.Services` | địa chỉ mặc định và quyền sở hữu BR-04/11; phụ thuộc AddressDAO, UserDAO và transaction BUS. |
| `BloomBookShop.BUS/Services/BookBUS.cs` | BUS | `BloomBookShop.BUS.Services` | CRUD sách, bảo toàn giá vốn/tồn kho; phụ thuộc BookDAO, validation và transaction BUS. |
| `BloomBookShop.BUS/Services/CartBUS.cs` | BUS | `BloomBookShop.BUS.Services` | gộp giỏ hàng, kiểm tra tồn và chủ sở hữu; phụ thuộc DAO, không chứa SQL. |
| `BloomBookShop.BUS/Services/CategoryBUS.cs` | BUS | `BloomBookShop.BUS.Services` | quản lý Category với validation và bảo vệ dữ liệu tham chiếu; phụ thuộc CategoryDAO. |
| `BloomBookShop.BUS/Services/EmployeeBUS.cs` | BUS | `BloomBookShop.BUS.Services` | tài khoản nhân viên và quyền SuperAdmin, bảo vệ SuperAdmin hiện có; phụ thuộc EmployeeDAO. |
| `BloomBookShop.BUS/Services/GoodsReceivedNoteBUS.cs` | BUS | `BloomBookShop.BUS.Services` | phiếu nhập Draft, tổng sau chiết khấu và hoàn thành bất biến; phụ thuộc DAO và transaction BUS. |
| `BloomBookShop.BUS/Services/InventoryBUS.cs` | BUS | `BloomBookShop.BUS.Services` | đọc sổ kho bất biến cho trang quản trị; phụ thuộc InventoryTransactionDAO, BookDAO. |
| `BloomBookShop.BUS/Services/OrderBUS.cs` | BUS | `BloomBookShop.BUS.Services` | checkout, snapshot tiền/địa chỉ và trừ kho nguyên tử; phụ thuộc các DAO và transaction BUS. |
| `BloomBookShop.BUS/Services/OrderBUS.Lifecycle.cs` | BUS | `BloomBookShop.BUS.Services` | luồng trạng thái tuyến tính, hủy và hoàn kho không đổi giá vốn; phụ thuộc OrderDAO và BUS validation. |
| `BloomBookShop.BUS/Services/PaymentBUS.cs` | BUS | `BloomBookShop.BUS.Services` | danh mục thanh toán chỉ đọc, phục vụ checkout; phụ thuộc PaymentDAO. |
| `BloomBookShop.BUS/Services/PromotionBUS.Management.cs` | BUS | `BloomBookShop.BUS.Services` | điều phối các bảng khuyến mãi cùng transaction; phụ thuộc DAO, không chứa SQL. |
| `BloomBookShop.BUS/Services/PromotionBUS.Pricing.cs` | BUS | `BloomBookShop.BUS.Services` | chọn và tính khuyến mãi lúc tạo đơn; phụ thuộc DAO và các quy tắc BUS. |
| `BloomBookShop.BUS/Services/ReportBUS.cs` | BUS | `BloomBookShop.BUS.Services` | doanh thu/lợi nhuận dựa trên snapshot đơn hoàn thành; phụ thuộc DAO, tính toán nằm tại BUS. |
| `BloomBookShop.BUS/Services/ShippingMethodBUS.cs` | BUS | `BloomBookShop.BUS.Services` | CRUD cấu hình giao hàng và tính phí theo BR-30..33; phụ thuộc ShippingMethodDAO. |
| `BloomBookShop.BUS/Services/SupplierBUS.cs` | BUS | `BloomBookShop.BUS.Services` | quản lý Suppliers với validation và bảo vệ dữ liệu tham chiếu; phụ thuộc SupplierDAO. |
| `BloomBookShop.BUS/Services/UserBUS.cs` | BUS | `BloomBookShop.BUS.Services` | hồ sơ/đăng ký và mật khẩu khách hàng; phụ thuộc UserDAO và BCrypt đã duyệt. |
| `BloomBookShop.DAO/DataAccess/AddressDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Address, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/AddressDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của Address; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/BillBasedPromotionDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng BillBasedPromotion, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/BillBasedPromotionDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của BillBasedPromotion; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/BookCategoryDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | ánh xạ sách và danh mục; phụ thuộc DTO và MySqlConnector. |
| `BloomBookShop.DAO/DataAccess/BookDAO.BusinessQueries.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ/khóa tham chiếu của Book; chỉ truy cập dữ liệu. |
| `BloomBookShop.DAO/DataAccess/BookDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Books, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/BookDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của Book; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/BookDAO.Reporting.cs` | DAO | `BloomBookShop.DAO.DataAccess` | đọc dữ liệu liên quan báo cáo theo kỳ; chỉ truy vấn, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/CartDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Carts, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/CartDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của Cart; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/CartDetailDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng CartDetail, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/CartDetailDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của CartDetail; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/CategoryDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Category, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/CategoryDAO.References.cs` | DAO | `BloomBookShop.DAO.DataAccess` | kiểm tra tham chiếu trước khi xóa; phụ thuộc DbCommands và MySqlConnector. |
| `BloomBookShop.DAO/DataAccess/EmployeeDAO.BusinessQueries.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ/khóa tham chiếu của Employee; chỉ truy cập dữ liệu. |
| `BloomBookShop.DAO/DataAccess/EmployeeDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Employee, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/EmployeeDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của Employee; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/EmployeeDAO.Reporting.cs` | DAO | `BloomBookShop.DAO.DataAccess` | đọc dữ liệu liên quan báo cáo theo kỳ; chỉ truy vấn, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/GoodsReceivedNoteDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng GoodsReceivedNote, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/GoodsReceivedNoteDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của GoodsReceivedNote; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/GRNDetailDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng GRN_Detail, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/GRNDetailDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của GRNDetail; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/InventoryTransactionDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng InventoryTransaction, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/InventoryTransactionDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | đọc lịch sử đơn để đối chiếu xuất/hoàn; chỉ truy cập ADO.NET. |
| `BloomBookShop.DAO/DataAccess/OrderDAO.BusinessQueries.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ/khóa tham chiếu của Order; chỉ truy cập dữ liệu. |
| `BloomBookShop.DAO/DataAccess/OrderDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Order, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/OrderDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của Order; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/OrderDetailDAO.BusinessQueries.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ/khóa tham chiếu của OrderDetail; chỉ truy cập dữ liệu. |
| `BloomBookShop.DAO/DataAccess/OrderDetailDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng OrderDetail, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/OrderDetailDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của OrderDetail; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/PaymentDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Payments, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/ProductPromotionDAO.BusinessQueries.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ/khóa tham chiếu của ProductPromotion; chỉ truy cập dữ liệu. |
| `BloomBookShop.DAO/DataAccess/ProductPromotionDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng ProductPromotion, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/ProductPromotionDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của ProductPromotion; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/PromotionDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Promotions, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/PromotionDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của Promotion; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/ShippingMethodDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng ShippingMethod, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/ShippingMethodDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của ShippingMethod; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/SupplierDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Suppliers, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/SupplierDAO.References.cs` | DAO | `BloomBookShop.DAO.DataAccess` | kiểm tra tham chiếu trước khi xóa; phụ thuộc DbCommands và MySqlConnector. |
| `BloomBookShop.DAO/DataAccess/UserDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng Users, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/UserDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của User; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/UserDAO.Reporting.cs` | DAO | `BloomBookShop.DAO.DataAccess` | đọc dữ liệu liên quan báo cáo theo kỳ; chỉ truy vấn, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/VoucherPromotionDAO.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn bảng VoucherPromotion, chỉ thao tác ADO.NET, không tính nghiệp vụ. |
| `BloomBookShop.DAO/DataAccess/VoucherPromotionDAO.Relations.cs` | DAO | `BloomBookShop.DAO.DataAccess` | truy vấn quan hệ của VoucherPromotion; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ. |
| `BloomBookShop.DAO/Exceptions/DAOException.cs` | DAO | `BloomBookShop.DAO.Exceptions` | phân biệt lỗi tầng DAO với lỗi nghiệp vụ/tầng truy cập dữ liệu. |
| `BloomBookShop.DAO/Infrastructure/DbCommands.cs` | DAO | `BloomBookShop.DAO.Infrastructure` | thực thi ADO.NET, sở hữu connection khi không được truyền transaction; phụ thuộc MySqlConnector. |
| `BloomBookShop.DAO/Infrastructure/DbConnectionFactory.cs` | DAO | `BloomBookShop.DAO.Infrastructure` | cấp connection mới từ cấu hình do GUI nạp; phụ thuộc MySqlConnector. |
| `BloomBookShop.DTO/Entities/Address.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Address, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/BillBasedPromotion.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng BillBasedPromotion, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/Book.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Books, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/BookCategory.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Book_Category, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/Cart.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Carts, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/CartDetail.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng CartDetail, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/Category.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Category, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/Employee.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Employee, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/GoodsReceivedNote.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng GoodsReceivedNote, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/GRNDetail.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng GRN_Detail, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/InventoryTransaction.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng InventoryTransaction, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/Order.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Order, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/OrderDetail.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng OrderDetail, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/Payment.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Payments, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/ProductPromotion.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng ProductPromotion, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/Promotion.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Promotions, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/ShippingMethod.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng ShippingMethod, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/Supplier.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Suppliers, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/User.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng Users, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.DTO/Entities/VoucherPromotion.cs` | DTO | `BloomBookShop.DTO.Entities` | DTO ánh xạ bảng VoucherPromotion, không chứa nghiệp vụ hoặc SQL. |
| `BloomBookShop.GUI/Controllers/Backend/AccountBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | đăng nhập cookie, CSRF và hồ sơ; GUI chỉ gọi BUS, không chứa SQL. |
| `BloomBookShop.GUI/Controllers/Backend/BackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | định danh từ cookie đã xác thực, không lấy actor/user từ JSON; phụ thuộc ASP.NET Core. |
| `BloomBookShop.GUI/Controllers/Backend/BooksBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | JSON sách cho cửa hàng và CRUD quản trị; phụ thuộc BookBUS, không gọi DAO. |
| `BloomBookShop.GUI/Controllers/Backend/CartBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | giỏ và checkout của người dùng hiện tại; phụ thuộc BUS, không nhận giá/phí từ GUI. |
| `BloomBookShop.GUI/Controllers/Backend/CategoriesBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | quản lý categories qua BUS; không gọi trực tiếp DAO. |
| `BloomBookShop.GUI/Controllers/Backend/CustomersBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | đọc hồ sơ/lịch sử và quản lý trạng thái khách hàng qua BUS. |
| `BloomBookShop.GUI/Controllers/Backend/EmployeesBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | tài khoản nhân viên chỉ SuperAdmin; phụ thuộc EmployeeBUS, không gọi DAO. |
| `BloomBookShop.GUI/Controllers/Backend/InventoryBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | đọc tồn/lịch sử và báo cáo thực tế từ BUS; không chứa SQL hoặc phép tính nghiệp vụ. |
| `BloomBookShop.GUI/Controllers/Backend/OrdersBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | lịch sử đơn và chuyển trạng thái qua BUS; phụ thuộc cookie xác thực của GUI. |
| `BloomBookShop.GUI/Controllers/Backend/PromotionsBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | quản lý khuyến mãi qua BUS, giữ validation/cấu trúc giao dịch ngoài GUI. |
| `BloomBookShop.GUI/Controllers/Backend/ReceiptsBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | quản trị phiếu nhập, chỉ điều phối BUS; phụ thuộc ASP.NET Core và GoodsReceivedNoteBUS. |
| `BloomBookShop.GUI/Controllers/Backend/ShippingBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | cấu hình giao hàng/thanh toán checkout qua BUS; không thao tác database trực tiếp. |
| `BloomBookShop.GUI/Controllers/Backend/SuppliersBackendController.cs` | GUI | `BloomBookShop.GUI.Controllers.Backend` | quản lý suppliers qua BUS; không gọi trực tiếp DAO. |
| `BloomBookShop.GUI/Models/BackendRequests.cs` | GUI | `BloomBookShop.GUI.Models` | request HTTP của GUI, không phải DTO database; phụ thuộc DTO và kiểu .NET. |

## Phụ lục B — Method DAO/BUS

Chữ ký dưới đây được trích từ code hiện tại. Các tham số chung có ý nghĩa tại mục 6; XML trên từng method mô tả tham số cụ thể. Phương thức private phục vụ nội bộ, không phải API nghiệp vụ public.

### BloomBookShop.BUS — AddressBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetAll` (public) | `int userId,CancellationToken ct=default` | `Task<List<Address>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `Format` (public) | `Address address` | `string` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Format trong luồng xử lý của module. |
| `Validate` (public) | `Address address` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra dữ liệu và ràng buộc nghiệp vụ trước khi ghi. |
| `Create` (public) | `Address address,int userId,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo dữ liệu mới sau validation. |
| `Update` (public) | `Address address,int userId,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `Delete` (public) | `int id,int userId,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Xóa hoặc vô hiệu hóa theo ràng buộc tham chiếu. |

### BloomBookShop.BUS — AuthorizationUtil

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Staff` (public) | `int actorId, bool superAdmin = false, CancellationToken ct = default` | `Task<Employee>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Staff trong luồng xử lý của module. |

### BloomBookShop.BUS — BackendConfiguration

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Configure` (public) | `string connectionString` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Nhận cấu hình kết nối từ host, không chứa credential cố định. |

### BloomBookShop.BUS — BackendErrors

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `IsDatabaseError` (public) | `Exception exception` | `bool` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện IsDatabaseError trong luồng xử lý của module. |

### BloomBookShop.BUS — BookBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetById` (public) | `int id, CancellationToken ct = default` | `Task<Book?>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu ById theo phạm vi được phép. |
| `GetAll` (public) | `int? limit = 20, int offset = 0, CancellationToken ct = default` | `Task<List<Book>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `Search` (public) | `string query, int? limit = 20, int offset = 0, CancellationToken ct = default` | `Task<List<Book>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", CancellationToken ct = default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `ValidateBook` (public) | `Book book` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra quy tắc Book trước khi thay đổi dữ liệu. |
| `Create` (public) | `Book book, int actorId, CancellationToken ct = default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo dữ liệu mới sau validation. |
| `Update` (public) | `Book book, int actorId, CancellationToken ct = default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `Delete` (public) | `int id, int actorId, CancellationToken ct = default` | `Task<string>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Xóa hoặc vô hiệu hóa theo ràng buộc tham chiếu. |
| `SearchPublic` (public) | `string query,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Book>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `CountPublic` (public) | `string query,CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `SearchStock` (public) | `string range,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Book>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `CountStock` (public) | `string range,CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `SetCategories` (public) | `int bookId,IReadOnlyList<int> categoryIds,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện SetCategories trong luồng xử lý của module. |

### BloomBookShop.BUS — BusinessException

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `BusinessException` (public) | `string message` | `` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Khởi tạo lỗi với thông báo mô tả. |
| `BusinessException` (public) | `string message, Exception inner` | `` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Khởi tạo lỗi và giữ lại nguyên nhân gốc. |

### BloomBookShop.BUS — CartBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetAll` (public) | `int userId,CancellationToken ct=default` | `Task<List<CartDetail>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `AddItem` (public) | `int userId,int bookId,int quantity,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện AddItem trong luồng xử lý của module. |
| `UpdateItem` (public) | `int userId,int detailId,int quantity,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật Item theo điều kiện của module. |
| `RemoveItem` (public) | `int userId,int detailId,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện RemoveItem trong luồng xử lý của module. |
| `Change` (private) | `int userId,int detailId,int quantity,bool remove,CancellationToken ct` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Change trong luồng xử lý của module. |

### BloomBookShop.BUS — CategoryBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetAll` (public) | `int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Category>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `Search` (public) | `string query,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Category>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query="",CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Create` (public) | `Category entity,int actorId,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo dữ liệu mới sau validation. |
| `Update` (public) | `Category entity,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `Delete` (public) | `int id,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Xóa hoặc vô hiệu hóa theo ràng buộc tham chiếu. |

### BloomBookShop.BUS — CustomerAccess

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Lock` (internal) | `int userId,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task<User>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Lock trong luồng xử lý của module. |

### BloomBookShop.BUS — EmployeeBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Login` (public) | `string userName,string password,CancellationToken ct=default` | `Task<Employee>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra bcrypt/trạng thái và trả danh tính đã loại hash mật khẩu. |
| `Validate` (public) | `Employee employee` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra dữ liệu và ràng buộc nghiệp vụ trước khi ghi. |
| `GetAll` (public) | `int actorId,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Employee>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `Create` (public) | `Employee employee,int actorId,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo dữ liệu mới sau validation. |
| `Update` (public) | `Employee employee,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `Delete` (public) | `int id,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Xóa hoặc vô hiệu hóa theo ràng buộc tham chiếu. |
| `Count` (public) | `string query,int actorId,CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Search` (public) | `string query,int actorId,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Employee>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `ChangePassword` (public) | `int actorId,string current,string next,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện ChangePassword trong luồng xử lý của module. |

### BloomBookShop.BUS — GoodsReceivedNoteBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetAll` (public) | `int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<GoodsReceivedNote>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `GetById` (public) | `int id,CancellationToken ct=default` | `Task<GoodsReceivedNote?>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu ById theo phạm vi được phép. |
| `GetDetails` (public) | `int id,CancellationToken ct=default` | `Task<List<GRNDetail>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu Details theo phạm vi được phép. |
| `Create` (public) | `int supplierId,int actorId,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo dữ liệu mới sau validation. |
| `LockDraft` (private) | `int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task<GoodsReceivedNote>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện LockDraft trong luồng xử lý của module. |
| `UpdateDraft` (public) | `int id,int supplierId,int employeeId,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật Draft theo điều kiện của module. |
| `CalculateTotal` (public) | `IEnumerable<GRNDetail> details` | `decimal` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện CalculateTotal trong luồng xử lý của module. |
| `CalculateAverage` (public) | `int stock,decimal oldAverage,int quantity,decimal cost,decimal discount` | `decimal` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện CalculateAverage trong luồng xử lý của module. |
| `SaveDetail` (public) | `int noteId,GRNDetail detail,int actorId,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thêm/sửa chi tiết phiếu Draft và cập nhật tổng tiền nguyên tử. |
| `Recalculate` (private) | `GoodsReceivedNote note,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Recalculate trong luồng xử lý của module. |
| `RemoveDetail` (public) | `int noteId,int detailId,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện RemoveDetail trong luồng xử lý của module. |
| `Delete` (public) | `int id,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Xóa hoặc vô hiệu hóa theo ràng buộc tham chiếu. |
| `Complete` (public) | `int id,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Hoàn thành theo trạng thái hiện tại, đảm bảo bất biến và transaction. |
| `Import` (private) | `GRNDetail line,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Nhập sách đã khóa, tính bình quân và ghi sổ kho nguyên tử. |
| `Search` (public) | `string query,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<GoodsReceivedNote>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query="",CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |

### BloomBookShop.BUS — InventoryBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetByBook` (public) | `int bookId,int actorId,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<InventoryTransaction>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu ByBook theo phạm vi được phép. |
| `CountByBook` (public) | `int bookId,int actorId,CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |

### BloomBookShop.BUS — OrderBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `CreateOrder` (public) | `int userId,int addressId,int paymentId,int shippingMethodId,IReadOnlyList<int>? promotionIds=null,IReadOnlyList<int>? cartDetailIds=null,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo đơn, snapshot giá/địa chỉ, trừ kho và ghi sổ trong một transaction. |
| `SelectCartLines` (private) | `List<CartDetail> all,IReadOnlyList<int>? selected` | `List<CartDetail>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện SelectCartLines trong luồng xử lý của module. |
| `PrepareDetails` (private) | `List<CartDetail> lines,DateTime at,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task<List<OrderDetail>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện PrepareDetails trong luồng xử lý của module. |
| `BuildOrder` (private) | `int userId,int addressId,int paymentId,int shippingMethodId,int? promotionId,List<OrderDetail> details,DateTime at,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task<Order>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện BuildOrder trong luồng xử lý của module. |
| `PersistItems` (private) | `Order order,List<OrderDetail> details,List<CartDetail> lines,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện PersistItems trong luồng xử lý của module. |
| `MoveStock` (private) | `Book book,int quantity,bool returned,int orderId,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Ghi thay đổi tồn và bút toán kho cùng transaction, không đổi giá vốn. |
| `GetById` (public) | `int id,int userId,CancellationToken ct=default` | `Task<Order>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu ById theo phạm vi được phép. |
| `GetAll` (public) | `int userId,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Order>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `Count` (public) | `int userId,CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `GetDetails` (public) | `int id,int userId,CancellationToken ct=default` | `Task<List<OrderDetail>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu Details theo phạm vi được phép. |
| `ValidateTransition` (public) | `string current,string next` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra quy tắc Transition trước khi thay đổi dữ liệu. |
| `Confirm` (public) | `int id,int employeeId,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Xác nhận đơn Processing và gán nhân viên đang hoạt động. |
| `Ship` (public) | `int id,int employeeId,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Chuyển đơn Confirmed sang Shipping. |
| `Complete` (public) | `int id,int employeeId,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Hoàn thành theo trạng thái hiện tại, đảm bảo bất biến và transaction. |
| `Transition` (private) | `int id,string next,int employeeId,CancellationToken ct` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Transition trong luồng xử lý của module. |
| `Cancel` (public) | `int id,int userId,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Hủy đơn Processing, hoàn tồn đã xuất và giữ nguyên giá vốn. |
| `MarkPaid` (public) | `int id,int employeeId,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện MarkPaid trong luồng xử lý của module. |
| `IsCod` (private) | `Payment payment` | `bool` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện IsCod trong luồng xử lý của module. |
| `ValidateIssuedStock` (private) | `int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra quy tắc IssuedStock trước khi thay đổi dữ liệu. |
| `SearchAdmin` (public) | `string query,int actorId,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Order>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `CountAdmin` (public) | `string query,int actorId,CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `GetAdminById` (public) | `int id,int actorId,CancellationToken ct=default` | `Task<Order>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu AdminById theo phạm vi được phép. |
| `GetAdminDetails` (public) | `int id,int actorId,CancellationToken ct=default` | `Task<List<OrderDetail>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu AdminDetails theo phạm vi được phép. |
| `CancelAdmin` (public) | `int id,int actorId,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện CancelAdmin trong luồng xử lý của module. |

### BloomBookShop.BUS — PaymentBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetAll` (public) | `CancellationToken ct=default` | `Task<List<Payment>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |

### BloomBookShop.BUS — PromotionBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetAll` (public) | `int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Promotion>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `Validate` (public) | `Promotion promotion,BillBasedPromotion? bill,VoucherPromotion? voucher,IReadOnlyList<ProductPromotion>? products` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra dữ liệu và ràng buộc nghiệp vụ trước khi ghi. |
| `Create` (public) | `Promotion promotion,BillBasedPromotion? bill,VoucherPromotion? voucher,IReadOnlyList<ProductPromotion>? products,int actorId,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo dữ liệu mới sau validation. |
| `Update` (public) | `Promotion promotion,BillBasedPromotion? bill,VoucherPromotion? voucher,IReadOnlyList<ProductPromotion>? products,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `Delete` (public) | `int id,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Xóa hoặc vô hiệu hóa theo ràng buộc tham chiếu. |
| `ClearRules` (private) | `int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện ClearRules trong luồng xử lý của module. |
| `SaveRules` (private) | `Promotion promotion,BillBasedPromotion? bill,VoucherPromotion? voucher,IReadOnlyList<ProductPromotion>? products,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện SaveRules trong luồng xử lý của module. |
| `Search` (public) | `string query,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Promotion>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query="",CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `GetEffective` (public) | `CancellationToken ct=default` | `Task<List<Promotion>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu Effective theo phạm vi được phép. |
| `GetById` (public) | `int id,CancellationToken ct=default` | `Task<BloomBookShop.BUS.Models.PromotionDefinition>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu ById theo phạm vi được phép. |
| `ProductPrice` (public) | `decimal salePrice,decimal percent` | `decimal` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện ProductPrice trong luồng xử lý của module. |
| `GetProductPrice` (internal) | `Book book,DateTime at,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task<decimal>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu ProductPrice theo phạm vi được phép. |
| `GetOrderDiscount` (internal) | `int? promotionId,decimal subTotal,DateTime at,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct` | `Task<decimal>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu OrderDiscount theo phạm vi được phép. |

### BloomBookShop.BUS — ReportBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `AllocateDiscount` (public) | `IReadOnlyList<decimal> amounts,decimal discount` | `IReadOnlyList<decimal>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Phân bổ giảm giá theo tỷ lệ, giữ đúng tổng đến từng xu. |
| `GetSales` (public) | `DateTime from,DateTime to,string group,string period,int actorId,CancellationToken ct=default` | `Task<ReportResult>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tính doanh thu/lợi nhuận từ snapshot đơn Completed trong kỳ. |
| `Aggregate` (private) | `List<Order> orders,List<OrderDetail> details,Dictionary<int,string> books,Dictionary<int,string> staff,Dictionary<int,string> customers,string group,string period` | `ReportResult` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Aggregate trong luồng xử lý của module. |
| `Period` (private) | `DateTime at,string period` | `string` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Period trong luồng xử lý của module. |

### BloomBookShop.BUS — ShippingMethodBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetActive` (public) | `CancellationToken ct=default` | `Task<List<ShippingMethod>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu Active theo phạm vi được phép. |
| `GetAll` (public) | `int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<ShippingMethod>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `CalculateFee` (public) | `ShippingMethod method,decimal subTotal` | `decimal` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện CalculateFee trong luồng xử lý của module. |
| `Validate` (public) | `ShippingMethod method` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra dữ liệu và ràng buộc nghiệp vụ trước khi ghi. |
| `Create` (public) | `ShippingMethod method,int actorId,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo dữ liệu mới sau validation. |
| `Update` (public) | `ShippingMethod method,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `Delete` (public) | `int id,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Xóa hoặc vô hiệu hóa theo ràng buộc tham chiếu. |

### BloomBookShop.BUS — SupplierBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `GetAll` (public) | `int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Supplier>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu All theo phạm vi được phép. |
| `Search` (public) | `string query,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<Supplier>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query="",CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Create` (public) | `Supplier entity,int actorId,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo dữ liệu mới sau validation. |
| `Update` (public) | `Supplier entity,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `Delete` (public) | `int id,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Xóa hoặc vô hiệu hóa theo ràng buộc tham chiếu. |

### BloomBookShop.BUS — TransactionRunner

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Run` (internal) | `Func<MySqlConnection,MySqlTransaction,Task<T>> action, CancellationToken ct` | `Task<T>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Run trong luồng xử lý của module. |

### BloomBookShop.BUS — UserBUS

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Login` (public) | `string userName,string password,CancellationToken ct=default` | `Task<User>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra bcrypt/trạng thái và trả danh tính đã loại hash mật khẩu. |
| `Create` (public) | `User user,CancellationToken ct=default` | `Task<int>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tạo dữ liệu mới sau validation. |
| `Validate` (public) | `User user` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Kiểm tra dữ liệu và ràng buộc nghiệp vụ trước khi ghi. |
| `GetById` (public) | `int userId,CancellationToken ct=default` | `Task<User>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đọc và trả dữ liệu ById theo phạm vi được phép. |
| `Update` (public) | `User user,int userId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `ChangePassword` (public) | `int userId,string current,string next,CancellationToken ct=default` | `Task<bool>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện ChangePassword trong luồng xử lý của module. |
| `Search` (public) | `string query,int actorId,int? limit=20,int offset=0,CancellationToken ct=default` | `Task<List<User>>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query,int actorId,CancellationToken ct=default` | `Task<long>` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `SetStatus` (public) | `int id,bool active,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện SetStatus trong luồng xử lý của module. |
| `UpdateAdmin` (public) | `User user,int actorId,CancellationToken ct=default` | `Task` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Cập nhật Admin theo điều kiện của module. |

### BloomBookShop.BUS — ValidationUtil

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Require` (public) | `bool condition, string message` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Require trong luồng xử lý của module. |
| `Text` (public) | `string? value, string label, int max = 255` | `string` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Text trong luồng xử lý của module. |
| `Account` (public) | `string userName, string phone, string firstName, string lastName` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Account trong luồng xử lý của module. |
| `Phone` (public) | `string phone` | `void` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Phone trong luồng xử lý của module. |
| `Limit` (public) | `int? limit` | `int` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Limit trong luồng xử lý của module. |
| `Offset` (public) | `int offset` | `int` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Offset trong luồng xử lý của module. |
| `Money` (public) | `decimal value` | `decimal` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện Money trong luồng xử lý của module. |
| `HashPassword` (public) | `string password` | `string` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện HashPassword trong luồng xử lý của module. |
| `VerifyPassword` (public) | `string plain, string hash` | `bool` | BusinessException / DAOException theo thao tác; OperationCanceledException với I/O | Thực hiện VerifyPassword trong luồng xử lý của module. |

### BloomBookShop.DAO — AddressDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Address>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<Address?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<Address?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Address>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `Address entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `Address entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<Address>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `Address` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByUser` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Address>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo User. |
| `ResetDefault` (public) | `int userId, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Thực hiện ResetDefault trong luồng xử lý của module. |

### BloomBookShop.DAO — BillBasedPromotionDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Insert` (public) | `BillBasedPromotion entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<BillBasedPromotion>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `BillBasedPromotion` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByPromotion` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<BillBasedPromotion>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Promotion. |
| `DeleteByPromotion` (public) | `int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |

### BloomBookShop.DAO — BookCategoryDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindByBook` (public) | `int bookId, MySqlConnection? conn=null,MySqlTransaction? tx=null,CancellationToken ct=default` | `Task<List<BookCategory>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Book. |
| `Insert` (public) | `BookCategory entity,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `DeleteByBook` (public) | `int bookId,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |

### BloomBookShop.DAO — BookDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `HasHistory` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<bool>` | DAOException; OperationCanceledException | Thực hiện HasHistory trong luồng xử lý của module. |
| `SearchStock` (public) | `string range, int limit, int offset, CancellationToken ct = default` | `Task<List<Book>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `CountStock` (public) | `string range, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `SearchPublic` (public) | `string query,int limit,int offset,CancellationToken ct=default` | `Task<List<Book>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `CountPublic` (public) | `string query,CancellationToken ct=default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Book>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<Book?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<Book?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Book>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `Book entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `Book entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<Book>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `Book` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `UpdateStock` (public) | `int id, int stock, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật Stock theo điều kiện của module. |
| `UpdateStockAndCost` (public) | `int id, int stock, decimal cost, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật StockAndCost theo điều kiện của module. |
| `UpdateStatus` (public) | `int id, string status, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật Status theo điều kiện của module. |
| `FindUsedInPeriod` (public) | `DateTime from,DateTime to,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<List<Book>>` | DAOException; OperationCanceledException | Đọc dữ liệu UsedInPeriod bằng truy vấn tham số. |

### BloomBookShop.DAO — CartDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Insert` (public) | `Cart entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<Cart>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `Cart` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByUser` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Cart>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo User. |

### BloomBookShop.DAO — CartDetailDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Insert` (public) | `CartDetail entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<CartDetail>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `CartDetail` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByCart` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<CartDetail>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Cart. |
| `FindByCartAndBook` (public) | `int cartId, int bookId, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<CartDetail?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Cart And Book. |
| `FindByCartIdAndDetailId` (public) | `int cartId, int detailId, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<CartDetail?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Cart Id And Detail Id. |
| `UpdateQuantity` (public) | `int id, int quantity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật Quantity theo điều kiện của module. |

### BloomBookShop.DAO — CategoryDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Category>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<Category?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<Category?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Category>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `Category entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `Category entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<Category>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `Category` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `HasReferences` (public) | `int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<bool>` | DAOException; OperationCanceledException | Thực hiện HasReferences trong luồng xử lý của module. |

### BloomBookShop.DAO — DAOException

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `DAOException` (public) | `string message` | `` | DAOException; OperationCanceledException | Khởi tạo lỗi với thông báo mô tả. |
| `DAOException` (public) | `string message, Exception inner` | `` | DAOException; OperationCanceledException | Khởi tạo lỗi và giữ lại nguyên nhân gốc. |

### BloomBookShop.DAO — DbCommands

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Read` (public) | `string sql, MySqlParameter[] parameters, Func<MySqlDataReader,T> map, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<T>>` | DAOException; OperationCanceledException | Đọc dữ liệu ADO.NET và tự giải phóng reader/command. |
| `Write` (public) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, bool identity, CancellationToken ct` | `Task<int>` | DAOException; OperationCanceledException | Ghi dữ liệu ADO.NET và trả ID hoặc số dòng bị ảnh hưởng. |
| `P` (public) | `string name, object? value` | `MySqlParameter` | DAOException; OperationCanceledException | Thực hiện P trong luồng xử lý của module. |

### BloomBookShop.DAO — DbConnectionFactory

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Configure` (public) | `string value` | `void` | DAOException; OperationCanceledException | Nhận cấu hình kết nối từ host, không chứa credential cố định. |
| `CreateConnection` (public) | `không` | `MySqlConnection` | DAOException; OperationCanceledException | Tạo connection mới, chưa mở, theo cấu hình hiện tại. |

### BloomBookShop.DAO — EmployeeDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `HasTransactions` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<bool>` | DAOException; OperationCanceledException | Thực hiện HasTransactions trong luồng xử lý của module. |
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Employee>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<Employee?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<Employee?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Employee>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `Employee entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `Employee entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<Employee>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `Employee` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByUserName` (public) | `string userName, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<Employee?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo User Name. |
| `FindUsedInPeriod` (public) | `DateTime from,DateTime to,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<List<Employee>>` | DAOException; OperationCanceledException | Đọc dữ liệu UsedInPeriod bằng truy vấn tham số. |

### BloomBookShop.DAO — GRNDetailDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<GRNDetail?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `Insert` (public) | `GRNDetail entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `GRNDetail entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<GRNDetail>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `GRNDetail` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByGRN` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<GRNDetail>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo G R N. |

### BloomBookShop.DAO — GoodsReceivedNoteDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<GoodsReceivedNote>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<GoodsReceivedNote?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<GoodsReceivedNote?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<GoodsReceivedNote>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `GoodsReceivedNote entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `GoodsReceivedNote entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<GoodsReceivedNote>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `GoodsReceivedNote` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `MarkCompleted` (public) | `int id, DateTime completed, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Thực hiện MarkCompleted trong luồng xử lý của module. |

### BloomBookShop.DAO — InventoryTransactionDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Insert` (public) | `InventoryTransaction entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<InventoryTransaction>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `InventoryTransaction` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByOrder` (public) | `int orderId,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<List<InventoryTransaction>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Order. |
| `FindByBook` (public) | `int bookId,int limit,int offset,CancellationToken ct=default` | `Task<List<InventoryTransaction>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Book. |
| `CountByBook` (public) | `int bookId,CancellationToken ct=default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |

### BloomBookShop.DAO — OrderDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `CountByUser` (public) | `int userId, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `CountByPromotion` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Order>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<Order?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<Order?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Order>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `Order entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<Order>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `Order` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByUser` (public) | `int userId, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Order>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo User. |
| `FindByDateRange` (public) | `DateTime from, DateTime to, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Order>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Date Range. |
| `UpdateStatus` (public) | `int id, string status, int? employeeId, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật Status theo điều kiện của module. |
| `UpdatePaymentStatus` (public) | `int id, string status, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật PaymentStatus theo điều kiện của module. |

### BloomBookShop.DAO — OrderDetailDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindByDateRange` (public) | `DateTime from, DateTime to, MySqlConnection? conn=null, MySqlTransaction? tx=null, CancellationToken ct = default` | `Task<List<OrderDetail>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Date Range. |
| `Insert` (public) | `OrderDetail entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<OrderDetail>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `OrderDetail` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByOrder` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<OrderDetail>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Order. |

### BloomBookShop.DAO — PaymentDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Payment>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<Payment?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<Payment>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `Payment` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |

### BloomBookShop.DAO — ProductPromotionDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `DeleteByBook` (public) | `int bookId, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `FindEffectiveByBook` (public) | `int bookId, DateTime at, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<List<ProductPromotion>>` | DAOException; OperationCanceledException | Đọc dữ liệu EffectiveByBook bằng truy vấn tham số. |
| `Insert` (public) | `ProductPromotion entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<ProductPromotion>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `ProductPromotion` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByPromotion` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<ProductPromotion>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Promotion. |
| `DeleteByPromotion` (public) | `int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |

### BloomBookShop.DAO — PromotionDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Promotion>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<Promotion?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<Promotion?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Promotion>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `Promotion entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `Promotion entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<Promotion>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `Promotion` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindEffective` (public) | `DateTime at, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Promotion>>` | DAOException; OperationCanceledException | Đọc dữ liệu Effective bằng truy vấn tham số. |

### BloomBookShop.DAO — ShippingMethodDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<ShippingMethod>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<ShippingMethod?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<ShippingMethod?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<ShippingMethod>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `ShippingMethod entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `ShippingMethod entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<ShippingMethod>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `ShippingMethod` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindActive` (public) | `MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<ShippingMethod>>` | DAOException; OperationCanceledException | Đọc dữ liệu Active bằng truy vấn tham số. |

### BloomBookShop.DAO — SupplierDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Supplier>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<Supplier?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<Supplier?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<Supplier>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `Supplier entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `Supplier entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<Supplier>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `Supplier` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `HasReferences` (public) | `int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<bool>` | DAOException; OperationCanceledException | Thực hiện HasReferences trong luồng xử lý của module. |

### BloomBookShop.DAO — UserDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `FindAll` (public) | `int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<User>>` | DAOException; OperationCanceledException | Đọc dữ liệu All bằng truy vấn tham số. |
| `FindById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<User?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id. |
| `FindByIdForUpdate` (public) | `int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default` | `Task<User?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Id For Update. |
| `Search` (public) | `string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<User>>` | DAOException; OperationCanceledException | Tìm kiếm dữ liệu với phân trang và giới hạn số dòng. |
| `Count` (public) | `string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<long>` | DAOException; OperationCanceledException | Đếm dữ liệu phù hợp để phân trang/kiểm tra tham chiếu. |
| `Insert` (public) | `User entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Update` (public) | `User entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Cập nhật dữ liệu theo quyền và điều kiện nghiệp vụ. |
| `DeleteById` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<User>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `User` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByUserName` (public) | `string userName, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<User?>` | DAOException; OperationCanceledException | Tìm dữ liệu theo User Name. |
| `FindUsedInPeriod` (public) | `DateTime from,DateTime to,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<List<User>>` | DAOException; OperationCanceledException | Đọc dữ liệu UsedInPeriod bằng truy vấn tham số. |

### BloomBookShop.DAO — VoucherPromotionDAO

| Method | Tham số (kiểu, tên; ý nghĩa mục 6/XML) | Trả về | Exception | Chức năng |
|---|---|---|---|---|
| `Insert` (public) | `VoucherPromotion entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<int>` | DAOException; OperationCanceledException | Chèn dữ liệu bằng parameters, không ghi các cột generated. |
| `Query` (private) | `string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct` | `Task<List<VoucherPromotion>>` | DAOException; OperationCanceledException | Đọc DTO qua DbCommands, dùng lại connection/transaction nếu được truyền. |
| `Map` (private) | `MySqlDataReader r` | `VoucherPromotion` | DAOException; OperationCanceledException | Ánh xạ một dòng MySQL sang DTO, giữ đúng nullability. |
| `FindByPromotion` (public) | `int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default` | `Task<List<VoucherPromotion>>` | DAOException; OperationCanceledException | Tìm dữ liệu theo Promotion. |
| `DeleteByPromotion` (public) | `int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default` | `Task<int>` | DAOException; OperationCanceledException | Xóa dữ liệu theo khóa được truyền, để ràng buộc FK của MySQL bảo vệ tham chiếu. |

### Bổ sung module Dashboard / kiểm tra biên

- `/backend/inventory/low-stock?limit=4&offset=0`: chỉ sách `Status='show'`, `0 < StockQuantity <= MinStock`, có CountLowStock để phân trang. Bộ lọc kho thông thường vẫn được phép bao gồm sách ẩn để kiểm kê.
- BookDAO.FindLowStock(limit, offset, ct) → Task&lt;List&lt;Book&gt;&gt;; CountLowStock(ct) → Task&lt;long&gt;: truy vấn tham số, lỗi DAOException.
- BookBUS.GetLowStock(limit, offset, ct) → Task&lt;List&lt;Book&gt;&gt;; CountLowStock(ct) → Task&lt;long&gt;: chuẩn hóa phân trang và gọi DAO; không SQL.
- Giới hạn cộng tồn được kiểm tra trước phép cộng int; giá vốn không chia 0. ISBN rỗng được chuẩn hóa NULL để phù hợp unique nullable.
- BackendChecks bổ sung kiểm tra tràn số tồn: tổng hiện tại **27 kiểm tra**. Chuỗi triển khai/giới hạn MySQL integration ở mục 3 vẫn giữ nguyên.
- Các trường UI không có cột tương ứng (ví dụ ngày sinh/ảnh đại diện khách hàng) không được thêm vào DTO/database. Nếu cần lưu bền các trường đó phải đề xuất thay schema và hỏi người dùng trước; hiện chưa có yêu cầu thay schema được duyệt.

### Siết bất biến tồn/giá vốn trong cập nhật metadata sách

`BookDAO.Update` chỉ ghi metadata và MinStock; câu UPDATE không chứa StockQuantity/AverageCost. Chỉ thao tác nhập/xuất/hoàn chuyên biệt mới ghi tồn, và UpdateStockAndCost chỉ được BUS gọi trong GRN.Complete. Vì vậy việc sửa tên/giá bán/ISBN không ghi lại hoặc đổi giá vốn dù client gửi hai trường này.

### Bổ sung thứ tự và nhãn báo cáo

ReportBUS dùng Code kỳ dạng ISO để sắp xếp xuyên năm đúng thời gian, Name là nhãn tiếng Việt như “Tháng 2/2026”, “Quý 1/2026”; không dùng chỉ số mảng làm nhãn. Nhóm nhân viên/khách/sách sắp theo doanh thu giảm dần. Helper private `PeriodName(DateTime at, string period) → string` chỉ trình bày nhãn, không đổi doanh thu/lợi nhuận.
