# Kết nối giao diện với BookShopManagement

Ngày kiểm tra: **06/12/2026**. Razor/JavaScript và các file CSS hiện có được giữ nguyên công nghệ, bố cục và phong cách. Database chính là `BookShopManagement` trên XAMPP, không đổi schema.

## Cách chạy

1. Bật MySQL trong XAMPP.
2. Chạy `dotnet run --project BloomBookShop.GUI/BloomBookShop.GUI.csproj --launch-profile http`.
3. Mở `http://localhost:5150`. Khách mua sách đăng nhập tại `/#/tai-khoan?tab=login`; nhân viên đăng nhập ở trang riêng `/#/admin`. Hai form không có bộ chọn loại tài khoản; quyền được xác thực bởi backend.

Kết nối phát triển ở `BloomBookShop.GUI/appsettings.Development.json`. Phiên đăng nhập dùng cookie HTTP-only; mỗi request ghi có `X-CSRF-TOKEN`. Quyền lấy từ server. UI chỉ cập nhật dữ liệu sau khi server xác nhận.

### Kiểm tra tách trang đăng nhập (06/12/2026)

- `/#/admin` luôn mở màn hình đăng nhập quản trị riêng; trang này không cần tải catalog để hiển thị.
- Truy cập trang quản trị khi chưa đăng nhập chuyển về login quản trị, giữ đường dẫn và ID để quay lại sau xác thực.
- Form cửa hàng gửi `employee=false`, form quản trị gửi `employee=true`; không có bộ chọn loại tài khoản. Backend vẫn kiểm tra tài khoản, mật khẩu và quyền.
- Đã kiểm tra trình duyệt: mở trực tiếp URL, đăng nhập nhân viên vào dashboard, xác nhận đăng xuất về login quản trị, form khách mua sách không có loại tài khoản.
- `node BloomBookShop.GUI/tests/login-ui.test.cjs`: 6/6; bộ kiểm thử UI hiện có: 11/11. Build thành công, không warning/error.

## Yêu cầu – Thay đổi – File liên quan

| Phân hệ | Thay đổi | File chính / endpoint |
|---|---|---|
| Cửa hàng | Catalog, giá sau ưu đãi sản phẩm, tác giả, danh mục, ảnh, số đã bán từ DB; tìm/lọc/sắp xếp/phân trang dùng dữ liệu đã tải | `bloom-api.js`, `bloom-store.js`; `/backend/presentation/catalog` |
| Tài khoản | Đăng ký, đăng nhập, đăng xuất, hồ sơ, mật khẩu và địa chỉ thực; bỏ phiên giả từ localStorage | `bloom-store.js`; `/backend/account/*` |
| Giỏ hàng / thanh toán | Đọc/ghi giỏ thật, chọn dòng thanh toán, báo giá server, một ưu đãi cấp đơn, ShippingMethod/Payments thật | `/backend/cart`, `/backend/cart/quote`, `/backend/cart/checkout` |
| Đơn của tôi | Lịch sử, chi tiết, hủy, nhận hàng, mua lại và xác nhận đặt hàng từ dữ liệu của đúng khách hàng | `/backend/presentation/customer`, `/backend/orders/*` |
| 5.1 Layout admin | Role/cá nhân từ cookie, bỏ đổi role giả, sửa hồ sơ thật, logout có confirm | `bloom-admin.js`, `bloom-admin-remote.js`, `_AdminLayout.cshtml` |
| 5.2 Tổng quan | KPI/biểu đồ/đơn mới từ DB; chọn năm; click row/low-stock tới đúng ID; tối đa 4 sách còn tồn dưới ngưỡng | `bloom-admin-reports.js`; snapshot admin |
| 5.3 Sách | Thêm/sửa metadata và danh mục cùng transaction; ảnh tải lên server; xóa/ẩn theo ràng buộc; tồn và giá vốn chỉ đọc | `BookManagementBUS.cs`, `BooksBackendController.cs`; `/backend/books/profile`, `/backend/books/image` |
| 5.4 Thống kê | Bốn nhóm dùng `/backend/reports`; giá vốn tại thời điểm bán, giảm giá phân bổ tại BUS; giữ palette pastel và nhãn tên/tháng | `bloom-admin-remote.js`, `ReportBUS.cs` |
| 5.5 Danh mục | CRUD/nhập/xuất thật, đếm sách theo toàn bộ liên kết danh mục | `/backend/categories` |
| 5.6 Hóa đơn | Master-detail, confirm/ship/complete/cancel, xác nhận thanh toán online qua server | `/backend/orders/admin/*` |
| 5.7 Phiếu nhập | Lưu toàn bộ header/dòng nháp nguyên tử; chiết khấu từng dòng; hoàn thành cập nhật tồn/giá bình quân; Completed chỉ đọc | `GoodsReceivedNoteBUS.Presentation.cs`; `/backend/receipts/draft`, `/backend/receipts/{id}/complete` |
| 5.8 Kho | Tồn/giá vốn thật và panel lịch sử từ InventoryTransaction, không suy diễn từ đơn Completed | `PresentationDAO.cs`, `bloom-admin-remote.js` |
| 5.9 Khách hàng | Lưu khách hàng và địa chỉ mặc định nguyên tử; khóa/mở thực; lịch sử giao dịch thực | `CustomerManagementBUS.cs`; `/backend/customers/profile` |
| 5.10 Khuyến mãi | Form động theo subtype, lưu chương trình và quy tắc ở server, mã/điều kiện lấy từ DB | `/backend/promotions/*` |
| 5.11 Nhà cung cấp / nhân viên | CRUD thật; Nhân viên chỉ cho SuperAdmin; Admin nhận lookup tên nhân viên để lọc/chọn phiếu | `/backend/suppliers`, `/backend/employees`, `/backend/presentation/admin` |
| Excel / PDF | Excel xuất dữ liệu đúng bộ lọc; nhập có preview/lỗi và gửi API; PDF giữ luồng In → Lưu dưới dạng PDF, dùng dữ liệu thật | `bloom-admin-remote.js`, `bloom.js` |

`Views/Home/Index.cshtml` nạp `bloom-api.js` thay `bloom-data.js`, bỏ nạp `nhanam-catalog.js`. Hai file dữ liệu cũ còn trong repository để tham khảo nhưng không tham gia giao diện chạy. localStorage chỉ lưu danh sách ID sách đã xem; tài khoản, giỏ, địa chỉ, voucher và đơn không được lấy từ kho dữ liệu giả cũ.

## Điểm cần biết khi giữ nguyên schema

- Các trường chưa có cột lưu (ngày sinh, ảnh đại diện, tên gợi nhớ địa chỉ, ghi chú đơn; email/người liên hệ/trạng thái NCC; mô tả/trạng thái danh mục) được để trống hoặc khóa chỉnh sửa. Không báo lưu thành công cho các trường này.
- Mã sách mới do DB cấp; tồn ban đầu bằng 0. Nhập hàng để tăng tồn. `AverageCost` được cập nhật khi hoàn thành phiếu, không nhận giá vốn/tồn từ form metadata.
- Phí miễn vận chuyển của đơn mới xét `SubTotal` trước giảm cấp đơn theo quy tắc đã duyệt. Thanh toán online chờ nhân viên đối soát; không tích hợp cổng thu tiền tự động.
- Một số seed cũ dùng quy tắc xuất kho/tổng phiếu khác BUS hiện tại. Đơn Processing thiếu bút toán xuất kho sẽ có thông báo đối soát và khóa xác nhận. Khách hàng vẫn hủy được đơn của mình khi còn Processing; chỉ hoàn lượng đã có bút toán xuất kho, không cộng tồn cho phần chưa từng xuất. Phiếu Draft có SubTotal trước chiết khấu cần **Chỉnh sửa → Lưu** trước khi hoàn thành. Không tự sửa seed hoặc lịch sử kho.
- Nhập Excel lưu nguyên tử từng sách/phiếu, không phải nguyên tử cả file. Nếu gặp lỗi giữa file, UI báo số chứng từ đã xác nhận và yêu cầu kiểm tra trước khi nhập lại.
- Các màn hình giữ cơ chế lọc/phân trang phía trình duyệt trên snapshot DB đầy đủ, đọc từng trang 100 dòng từ DAO. Với dữ liệu lớn cần chuyển phần tra cứu sang phân trang/lọc server để giảm tải snapshot.

## Kết quả kiểm tra

### Bổ sung thống kê và luồng mua ngay (06/12/2026)

| Yêu cầu | Thay đổi | File liên quan |
|---|---|---|
| Sản phẩm: 10 sách | Top 10 theo doanh thu và theo số lượng độc lập; bảng/Excel/PDF lấy 10 sách theo doanh thu, tổng cộng khớp 10 dòng | `bloom-admin-remote.js` |
| Tổng chi và thu–chi | Hai tab mới, bộ lọc phạm vi thời gian và lựa chọn gộp Ngày/Tháng/Quý/Năm; bảng, biểu đồ pastel và xuất file | `ReportBUS.cs`, `ReportResult.cs`, `GoodsReceivedNoteDAO.Relations.cs`, `bloom-admin-reports.js` |
| Mua ngay | URL `/#/thanh-toan?bookId=…&quantity=…`; báo giá/đặt trực tiếp, không tạo hoặc sửa dòng giỏ | `bloom-store.js`, `OrderBUS.Direct.cs`, `OrderBUS.Presentation.cs`, `OrdersBackendController.cs`, `BackendRequests.cs` |
| Hủy đơn | Nút hủy ở lịch sử và chi tiết đơn Processing, có xác nhận; backend kiểm tra chủ đơn/trạng thái và chỉ hoàn lượng thực xuất | `bloom-store.js`, `OrderBUS.Lifecycle.cs`, `bloom-admin-remote.js` |
| Voucher | Radio cùng nhóm, chỉ một mã; đổi/bỏ mã cập nhật báo giá server, mã không đủ điều kiện bị khóa | `bloom-store.js`, `store-desktop.css` |

Quy ước báo cáo: **chi** = `GoodsReceivedNote.FinalAmount` của phiếu Completed, theo `CompletedDate`; **thu** = `Order.FinalAmount` của đơn Completed (gồm phí vận chuyển), theo `CreateAt`. Chênh lệch = thu − chi nhập hàng. Schema không có ngày thu tiền/ngày hoàn thành đơn hoặc chi phí vận hành, nên báo cáo ghi rõ đây là số liệu quản trị chứng từ, không phải dòng tiền thực tế hay lợi nhuận kế toán. Doanh thu/lợi nhuận ở tab cũ giữ nguyên cách tính.

- [x] API mua ngay kiểm tra tồn, giá/ưu đãi, địa chỉ thuộc khách hàng, phương thức giao hàng; transaction lỗi không đổi giỏ hoặc tồn.
- [x] Mua ngay với giỏ có sẵn sản phẩm vẫn chỉ tạo một dòng sách được chọn; giỏ giữ nguyên sau đặt/hủy.
- [x] Chặn khách khác hủy đơn, chặn hủy lần hai và hủy sau xác nhận; đơn cũ chưa xuất kho không tạo tồn giả.
- [x] Thu–chi đúng tổng cho cả bốn kỳ; loại đơn hủy/phiếu nháp, giữ số âm; kỳ trống trả 0.
- [x] Trình duyệt: chuyển Thu–Chi từ tháng sang quý; top 10; Mua ngay với số lượng 2; đổi hai radio voucher và cập nhật tổng.
- **217/217** kiểm tra HTTP/MySQL qua `tests/ApiIntegration/run.py` (gồm `check_commerce_reports.py`), trên DB riêng `BookShopManagement_UIIntegration_20261206_072549`; checksum DB chính và DB có sẵn giữ nguyên.
- **37/37** kiểm tra nghiệp vụ thuần; **24/24** kiểm tra JS; kiểm tra kiến trúc và build đạt. Kết quả HTTP: `validation/integration/api-results.json`.

- Build GUI: **0 lỗi, 0 cảnh báo**.
- **154/154** kiểm tra HTTP luồng chính: đăng nhập/quyền/CSRF, catalog, metadata, upload, phiếu nhập, chiết khấu/giá bình quân, địa chỉ, giỏ, báo giá, checkout, rollback, chống gửi lại checkout, hủy hoàn kho, COD/online, 16 kết hợp nhóm/kỳ báo cáo và xóa/ẩn sách.
- **33/33** kiểm tra HTTP bổ sung: khách hàng + địa chỉ nguyên tử, duplicate rollback, nhân viên/quyền/khóa phiên, bảo vệ SuperAdmin, vô hiệu hóa vận chuyển, che giá vốn ở chi tiết đơn khách hàng.
- **27/27** kiểm tra nghiệp vụ C#.
- **11/11** kiểm tra JS: role, navigation ID, phân trang low-stock, ISBN trống, sổ kho thực, lỗi mạng/validation không sửa dữ liệu trước xác nhận, không phục hồi localStorage giả, đọc Excel thật và tạo đúng payload nhập.
- Kiến trúc: 149 bộ SQL parameter, 426 phương thức có XML, 133 thuộc tính DTO; không SQL trong BUS, không GUI gọi DAO, không thêm package.
- Trình duyệt: đăng nhập SuperAdmin/Admin/khách hàng; row tổng quan mở đúng hóa đơn; báo cáo thật; thêm sách tồn tại sau reload; sửa khách hàng; nhập kho; voucher/phí ship đổi tức thì; tạo đơn **195.000đ**, reload còn dữ liệu, hủy hoàn lại tồn; sidebar Admin không có Nhân viên; xuất Excel thật **7 danh mục**.
- Trình duyệt trong ứng dụng gặp sự cố tại bước chọn file Excel; chưa xác minh hết thao tác file picker trực tiếp. Việc đọc workbook hợp lệ/lỗi và tạo request nhập đã được kiểm tra bằng cùng SheetJS 0.18.5. PDF chưa được lưu thành file qua hộp thoại in hệ điều hành trong lần kiểm tra này.

Các thao tác ghi chạy trên `BookShopManagement_UIIntegration_20261206_041631`. Database chính vẫn **35 sách / 50 đơn**, checksum 52 bảng trong bốn database có sẵn không đổi. Server kiểm thử đã dừng; server chính chạy ở cổng 5150.

Artifacts: `validation/integration/api-results.json`, `forms-api-results.json`, `browser-persistence.tsv`, `other-databases.after.tsv`, `export-categories.xlsx` và hai workbook import fixture. `xlsx.full.min.js` trong thư mục kiểm tra là bản tải từ URL CDN mà giao diện đang dùng, phục vụ test parser.

## Chạy lại kiểm tra

```powershell
dotnet build BloomBookShop.GUI/BloomBookShop.GUI.csproj --no-restore
dotnet run --project tests/BackendChecks/BackendChecks.csproj --no-restore
python -X utf8 tests/check_backend_architecture.py
node BloomBookShop.GUI/tests/admin-ui.test.cjs
node BloomBookShop.GUI/tests/store-ui.test.cjs
python -X utf8 tests/ApiIntegration/run.py
python -X utf8 tests/ApiIntegration/check_forms.py
```

Mỗi lần chạy `run.py` tạo database kiểm thử mới có hậu tố thời gian; `check_forms.py` chạy trên database ghi trong report của lần đó. Dừng ứng dụng đang giữ DLL trước khi build trên Windows.

## Checklist nghiệm thu

- [x] Tải lại trang vẫn đọc đúng dữ liệu DB, không khôi phục giỏ/tài khoản giả.
- [x] Sai thông tin đăng nhập không mở phiên; khóa nhân viên vô hiệu phiên cũ.
- [x] Admin không có module Nhân viên; endpoint cũng chặn bằng quyền server.
- [x] Click row tổng quan tới đúng hóa đơn; master-detail chọn đúng dòng.
- [x] Lưu form lỗi giữ dữ liệu cũ và hiển thị lỗi từ server.
- [x] Sách có giao dịch được ẩn; sách chưa có tham chiếu được xóa sau confirm.
- [x] Phiếu nháp không cộng kho; Completed chỉ nhập một lần và chỉ đọc.
- [x] Checkout chỉ lấy dòng được chọn; báo giá và snapshot đơn thống nhất.
- [x] Hủy Processing hoàn tồn, giữ giá vốn; không hủy khi đã giao vận.
- [x] COD hoàn thành tự ghi Paid; online chưa đối soát không hoàn thành.
- [x] Thống kê theo bộ lọc thời gian dùng doanh thu/giá vốn lịch sử từ BUS.
- [x] Excel xuất đúng dữ liệu hiển thị; parser nhập chặn file thiếu cột.
- [ ] Kiểm tra file picker nhập Excel trên Chrome/Edge thực tế.
- [ ] Lưu và kiểm tra file PDF qua hộp thoại in trên máy người dùng.
