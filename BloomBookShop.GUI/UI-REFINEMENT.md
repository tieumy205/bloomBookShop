# UI refinement — Bảng đối chiếu và nghiệm thu

Chỉ thay đổi Razor/CSS/JavaScript trong `BloomBookShop.GUI`. Không sửa backend, cấu hình ứng dụng hoặc CSDL. Mã nguồn theo module nằm tại `wwwroot/js/admin/`.

| Mục | Yêu cầu | Thay đổi | File liên quan |
| --- | --- | --- | --- |
| 5.1 | Nhất quán, sidebar tối, role, tài khoản, logout | Theme navy; icon thao tác có tooltip/aria-label; chức năng chỉ chữ; phân trang 8/16/24/48; tài khoản mở từ avatar; SuperAdmin mới thấy Nhân viên; logout có confirm | `_AdminLayout.cshtml`, `bloom-admin.js`, `admin-refinement.css` |
| 5.2 | Tổng quan | Row đơn hàng điều hướng theo id; sách sắp hết tối đa 4/trang, có hover và deep link tới sách; lọc năm/kỳ biểu đồ | `bloom-admin-reports.js` |
| 5.3 | Quản lý sách | Danh sách–chi tiết; đủ 16 trường; lọc giá/trạng thái/tồn trực tiếp; ảnh local; ISBN; chọn năm; giá bìa; tồn tối thiểu; giá nhập trung bình readonly; xóa sách có điều kiện | `bloom-admin-catalog.js` |
| 5.4 | Thống kê | 4 nhóm, thời gian Ngày/Tháng/Quý/Năm; 1 biểu đồ tài chính, 3 biểu đồ nhân viên, 2 khách hàng, 3 sản phẩm; bảng/KPI/xuất file cùng phạm vi | `bloom-admin-reports.js` |
| 5.5 | Danh mục & nhà cung cấp | Bộ lọc trực tiếp; trạng thái; NCC thêm lọc điện thoại/địa chỉ; thao tác icon; giữ nhập/xuất | `bloom-admin-directory.js` |
| 5.6 | Hóa đơn | Tìm mã/khách hàng, ngày, trạng thái, địa chỉ, phương thức, khoảng tiền luôn hiện; master–detail 60/40 | `bloom-admin-transactions.js` |
| 5.7 | Phiếu nhập | Tìm mã/NCC, chọn nhân viên, ngày, trạng thái, khoảng tiền luôn hiện; phiếu hoàn thành chỉ đọc | `bloom-admin-transactions.js` |
| 5.8 | Kho | Bỏ cột lịch sử; chọn dòng xem panel lịch sử bên phải; lọc danh mục/NXB/tồn trực tiếp | `bloom-admin-catalog.js` |
| 5.9 | Khách hàng | Bảng–chi tiết và lịch sử đơn; lọc mã/tên/trạng thái; không có nút Xem chi tiết; thêm khách không có Email, có mật khẩu mẫu | `bloom-admin-audience.js` |
| 5.10 | Khuyến mãi | Bảng đúng 5 cột; trạng thái/ngày/loại luôn hiện; chi tiết và form động theo Voucher/Hóa đơn/Sản phẩm | `bloom-admin-audience.js` |
| 5.11 | Nhân viên & tích hợp | SuperAdmin có module; Admin bị chặn cả URL trực tiếp; giữ form nhân viên; tách quản trị khỏi mã cửa hàng; nhập/xuất Excel dùng cấu hình cột có kiểu dữ liệu | `bloom-admin-directory.js`, `bloom-admin.js`, `bloom.js`, `Index.cshtml` |

Các file Razor trong `Views/Shared/`, ngoại trừ `Views/Home/Index.cshtml`. CSS mới trong `wwwroot/css/`. Các script có tiền tố `bloom-admin-` trong `wwwroot/js/admin/`.

## Checklist nghiệm thu

- [x] **5.1** SuperAdmin thấy Nhân viên; Admin không thấy. Sidebar không có Tài khoản. Avatar mở thông tin; logout có Quay lại/Đăng xuất. Nút sửa/xóa/ẩn/hiện không có chữ, có tooltip. Xuất/nhập/tìm kiếm/hoàn thành chỉ có chữ.
- [x] **5.2** Click ô Tổng tiền của dòng dashboard mở `/#/admin/hoa-don?id=HD01087`. Low-stock hiển thị 4/5 sách ở trang 1 và 1/5 ở trang 2; click mở đúng sách. Có hover và chọn năm.
- [x] **5.3** Sách có giao dịch: popup chỉ cho Ẩn, không xóa. Sách mới chưa giao dịch: confirm rồi xóa. Modal có ảnh, ISBN, năm dạng select, giá bìa, tồn tối thiểu và giá nhập readonly. Chọn dòng đổi panel tại chỗ.
- [x] **5.4** Chuyển 4 nhóm có đúng loại/số biểu đồ. Lọc quý thay đổi bảng; năm 2025 trả doanh thu 0. Tổng doanh thu của nhân viên/khách hàng/sản phẩm khớp tổng doanh thu cùng kỳ.
- [x] **5.5** Bộ lọc danh mục/NCC hiển thị ngay; không cần nút mở rộng. Cập nhật tên danh mục/NCC giữ liên kết dữ liệu mẫu.
- [x] **5.6** Hóa đơn lọc được theo trạng thái; chọn 16 dòng/trang hiển thị 16 dòng. Mọi ô trong row chọn cùng một hóa đơn.
- [x] **5.7** Phiếu hoàn thành không có sửa/hoàn thành, kể cả gọi form trực tiếp. Có select nhân viên và bộ lọc luôn hiện.
- [x] **5.8** Kho không có cột Lịch sử; chọn S003 hiển thị lịch sử nhập trong panel phải. Các bộ lọc luôn hiện.
- [x] **5.9** Chọn KH002 cập nhật thông tin và lịch sử. Modal Thêm khách không có Email. Mật khẩu mẫu không được lưu vào object, localStorage hoặc file xuất.
- [x] **5.10** Form đổi Voucher → Hóa đơn → Sản phẩm hiển thị đúng trường; tạo ưu đãi sản phẩm hiển thị danh sách sách và %. Không lặp sách trong cùng chương trình.
- [x] **5.11** JavaScript kiểm tra cú pháp; project GUI build thành công; 8 ca hồi quy Node đều đạt.

Checklist kết hợp kiểm thử trình duyệt và kiểm tra hồi quy, không có nghĩa đã tự động hóa toàn bộ tương tác. Bản in PDF kế thừa cơ chế in trình duyệt; không xác minh file PDF đầu ra trong đợt này.

## Chạy kiểm tra

```powershell
dotnet build BloomBookShop.GUI/BloomBookShop.GUI.csproj --no-restore
node --test BloomBookShop.GUI/tests/admin-ui.test.cjs
dotnet run --project BloomBookShop.GUI --launch-profile http
```

Mở `http://localhost:5150/#/admin/tong-quan`. Vai trò mặc định là **SuperAdmin**. Click avatar → **Vai trò trải nghiệm** để chuyển sang **Admin**. Refresh trang khôi phục dữ liệu ban đầu.

## Quy ước dữ liệu và giới hạn

- Phân quyền chỉ mô phỏng UI, không phải cơ chế bảo mật backend. Không lưu mật khẩu khách hàng; form chỉ mô phỏng cấp mật khẩu.
- Sắp hết hàng: tồn kho **≤ tồn tối thiểu**. Hết hàng: **0**. Bộ lọc ba trạng thái loại trừ nhau.
- Quy tắc không xóa sách xét mọi hóa đơn mẫu có đầu sách đó, kể cả hóa đơn đã hủy.
- Doanh thu: tiền sách sau giảm giá, không gồm phí giao hàng, chỉ tính đơn hoàn thành. Lợi nhuận ước tính = doanh thu − giá vốn mẫu; chưa gồm chi phí vận hành. Giá vốn lấy trung bình gia quyền từ phiếu hoàn thành, nếu chưa có phiếu dùng giá vốn mẫu ban đầu. Giá nhập mới là 0 nếu chưa có dữ liệu vốn.
- Tổng doanh thu sản phẩm phân bổ giảm giá theo tỷ lệ tiền sách; phần chênh lệch làm tròn được đưa vào dòng cuối để tổng khớp hóa đơn.
- Nhập Excel đọc tại trình duyệt, tối đa 5 MB/500 dòng; chặn mã trùng, thiếu cột và dữ liệu sai. Mỗi dòng nhập phiếu tạo một phiếu nháp với một sách. Form hỗ trợ nhiều sách/phiếu.
- Xuất Excel lấy toàn bộ kết quả đang lọc, không chỉ trang hiện tại. Xuất PDF dùng hộp thoại in → **Lưu dưới dạng PDF**. Font hệ thống hỗ trợ tiếng Việt.
- Ảnh sách giới hạn PNG/JPG/WebP dưới 2 MB, lưu trong bộ nhớ tab. Chart.js và SheetJS dùng CDN như bản trước. Mất thư viện biểu đồ có bảng fallback; xuất Excel cần SheetJS tải thành công.
