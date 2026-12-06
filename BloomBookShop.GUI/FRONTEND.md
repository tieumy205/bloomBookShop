# Giao diện Bloom Book Shop

**Cập nhật quản trị:** xem [UI-REFINEMENT.md](UI-REFINEMENT.md) để đối chiếu 11 nhóm thay đổi, checklist và cách thử vai trò SuperAdmin/Admin. Các mô tả 5 chế độ thống kê cũ bên dưới đã được thay bằng 4 nhóm, mỗi nhóm có bộ lọc Ngày/Tháng/Quý/Năm.

Chỉ triển khai trong project GUI. Không sửa controller, Program.cs, cấu hình ứng dụng, DAO, BUS, DTO hay cơ sở dữ liệu.

## Xem giao diện

Chạy project GUI bằng Visual Studio hoặc `dotnet run --project BloomBookShop.GUI --launch-profile http`, sau đó mở http://localhost:5150.

Điều hướng dùng URL hash trên view Home/Index hiện có, không cần thêm endpoint:

| Khu vực | Địa chỉ |
| --- | --- |
| Trang chủ | `/#/` |
| Danh sách / Chi tiết sách | `/#/sach`, `/#/sach/S001` |
| Giỏ hàng / Thanh toán | `/#/gio-hang`, `/#/thanh-toan` |
| Tài khoản / Đăng nhập / Đăng ký | `/#/tai-khoan`, thêm `?tab=login` hoặc `?tab=register` |
| Địa chỉ / Mật khẩu / Đơn hàng | `/#/tai-khoan?tab=addresses`, `?tab=password`, `?tab=orders` |
| Quản trị | `/#/admin/tong-quan` |
| Thống kê | `/#/admin/thong-ke` |
| Hóa đơn / Phiếu nhập | `/#/admin/hoa-don`, `/#/admin/phieu-nhap` |
| Các trang quản lý | `/#/admin/` + `sach`, `danh-muc`, `kho`, `nha-cung-cap`, `khach-hang`, `khuyen-mai`, `nhan-vien`, `tai-khoan` |

## Tổ chức

- `Views/Shared/_Layout.cshtml`: tài nguyên và ngôn ngữ chung.
- `_CustomerHeader.cshtml`, `_CustomerFooter.cshtml`, `_AdminLayout.cshtml`: khung giao diện dùng lại.
- `Views/Home/Index.cshtml`: điểm gắn các màn hình.
- `wwwroot/css/bloom.css`: hệ thống CSS riêng và responsive, không phụ thuộc Bootstrap.
- `wwwroot/js/bloom-data.js`: sách, khách hàng, nhân viên, hóa đơn, phiếu nhập và khuyến mãi mẫu.
- `wwwroot/js/bloom.js`: giao diện khách hàng, thành phần chung và kết nối giao diện quản trị.
- `wwwroot/js/admin/`: các module giao diện quản trị, báo cáo, nhập/xuất, danh sách–chi tiết.
- `wwwroot/css/admin-refinement.css`: theme navy, toolbar luôn hiện, phân trang và responsive cho quản trị.

## Quy ước dữ liệu

Mọi thay đổi quản trị và tài khoản chỉ tồn tại trong bộ nhớ của tab, mất khi tải lại. Giỏ hàng mẫu lưu riêng tại `localStorage['bloom-cart']`. Không lưu mật khẩu, không xác thực hay thanh toán thực tế. Các ngày dữ liệu được cố định trong năm 2026 để thuận tiện trình diễn. Tồn kho và lịch sử nhập/xuất là bộ dữ liệu minh họa độc lập; hoàn thành phiếu không cập nhật tồn kho.

Thống kê và dashboard chỉ tính đơn hoàn thành. Doanh thu là tiền sách sau giảm giá, không gồm vận chuyển. Báo cáo sản phẩm phân bổ giảm giá theo tỷ lệ để tổng khớp hóa đơn. Lợi nhuận chỉ là ước tính từ giá vốn mẫu.

## Nhập / xuất

- SheetJS 0.18.5 đọc và ghi `.xlsx` tại trình duyệt, không gửi file lên máy chủ. Xuất toàn bộ kết quả đang lọc, bao gồm các trang tiếp theo.
- Modal nhập có tải mẫu, xem trước 5 dòng và xác thực dữ liệu. File tối đa 5 MB / 500 dòng. Mã phải duy nhất. Nhập phiếu: mỗi dòng tạo một phiếu nháp gồm một đầu sách; nhiều sách trong một phiếu có thể nhập bằng form Thêm phiếu.
- Xuất PDF mở bản in riêng, có tên cửa hàng, tiêu đề, thời gian, bảng và tổng tiền. Chọn **Lưu dưới dạng PDF** trong hộp thoại in. Dùng font hệ thống hỗ trợ tiếng Việt, không phải tải font nhị phân cho jsPDF.
- Chart.js 4.4.7, SheetJS và Be Vietnam Pro tải từ CDN/Google Fonts. Khi mất mạng, font có fallback, biểu đồ có cột CSS dự phòng; Excel cần thư viện tải thành công.
- Bìa sách là minh họa HTML/CSS nội bộ, không phải ảnh bìa thương mại.

## Kiểm tra nhanh

1. Tìm sách, lọc danh mục / giá / tác giả / NXB, sắp xếp và chuyển trang.
2. Thêm sách, đổi số lượng, nhập `BLOOM20` cho giỏ từ 150.000đ, tạo đơn mẫu và xem trong tài khoản.
3. Chọn ô bất kỳ của dòng hóa đơn / phiếu nhập. Dòng được chọn nổi bật, chi tiết đổi ngay; ở mobile mở drawer.
4. Đơn hủy / hoàn thành không có nút chuyển trạng thái. Phiếu hoàn thành không có nút sửa.
5. Chuyển cả 4 nhóm báo cáo, thử Ngày/Tháng/Quý/Năm và năm 2025 (không có hóa đơn), sau đó xuất Excel.
6. Tải file mẫu, chọn lại file để xem trước, xác nhận nhập; nhập lại cùng mã phải báo lỗi và chặn xác nhận.
