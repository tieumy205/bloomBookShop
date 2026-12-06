# Bloom — giao diện cửa hàng desktop

Triển khai bằng Razor + JavaScript hiện có. Phạm vi 1280px và 1440px, không thêm backend, API hoặc sửa các project BUS/DAO/DTO. Admin giữ nguyên module và dữ liệu riêng.

## Trang và nghiệm thu

| Trang | Đường dẫn hash | Thay đổi và tiêu chí kiểm thử |
|---|---|---|
| Trang chủ | `#/` | Hero 512px; 8 danh mục; carousel ưu đãi và đồng hồ đếm ngược; lưới bán chạy/mới 5 cột; 3 tuyển chọn; ảnh thư viện; carousel phản hồi; 3 liên kết đọc thêm. |
| Danh sách sách | `#/sach` | Sidebar sticky 280px; lọc tức thì có skeleton; tìm tên/tác giả/NXB; checkbox nhiều giá trị; tìm trong tác giả/NXB; khoảng giá hai đầu đồng bộ input; chip có thể bỏ; sort; grid/list; 20/40/60 mục/trang; empty state có nút xóa bộ lọc. |
| Chi tiết sách | `#/sach/NN004` | Gallery thật; bố cục 5/7; thông tin sách; số lượng có giới hạn; thêm giỏ/mua ngay; tab mô tả/thông tin; sách cùng tác giả khi có, cùng danh mục và đã xem. Không tạo phiên bản hoặc mục lục chưa có nguồn. |
| Giỏ hàng | `#/gio-hang` | Checkbox từng sách/chọn tất cả; số lượng; xóa cần xác nhận; trạng thái hàng; tóm tắt sticky có thể cuộn; ghi chú; voucher điều kiện và hạn dùng. |
| Thanh toán | `#/thanh-toan` | Thông tin 2 cột; địa chỉ liên kết 3 cấp; vận chuyển tiêu chuẩn/nhanh; 4 phương thức thanh toán mẫu; danh sách sản phẩm gọn; voucher và tổng tiền cập nhật ngay. |
| Xác nhận đơn | `#/xac-nhan-don-hang?id=...` | Mã đơn có nút sao chép; thời gian; timeline 4 bước; sách/địa chỉ/thanh toán/tổng tiền; liên kết lịch sử và mua tiếp. `#/don-hang/BL...` mở lại chi tiết. |
| Lịch sử đơn | `#/tai-khoan?tab=orders` | 6 tab trạng thái; tìm mã/tên sách; khoảng ngày có kiểm tra hợp lệ; card đơn; hủy có xác nhận; nhận hàng; mua lại; phân trang và empty state. |
| Thông tin người dùng | `#/tai-khoan` | Sidebar 280px; hồ sơ 2 cột; ảnh đại diện ≤2MB; lưu/hủy; sổ địa chỉ thêm/sửa/xóa/mặc định; tổng hợp đơn; form đổi mật khẩu có độ mạnh và kiểm tra xác nhận. |

Header cao 72px, sticky; tìm kiếm tối thiểu 480px; menu danh mục; badge giỏ hàng; drawer thông báo; avatar mở menu theo phiên guest/đăng nhập. Đăng xuất cần xác nhận. Modal hỗ trợ Escape, giữ focus và quay lại nút đã mở. Có trạng thái hover, focus-visible, reduced-motion. Footer 4 cột.

## File liên quan

| Yêu cầu | File |
|---|---|
| Màu, typography, layout desktop, thành phần dùng chung | `wwwroot/css/store-desktop.css` |
| Các view và tương tác cửa hàng; các hàm card/shelf/pager/form/quantity dùng lại | `wwwroot/js/store/bloom-store.js` |
| 40 sách và URL nguồn từng sách | `wwwroot/js/store/nhanam-catalog.js` |
| Ảnh bìa cục bộ | `wwwroot/images/nhanam/NN001…NN040.*` |
| Ảnh thư viện | `wwwroot/images/store/library.jpg` |
| Header/footer Razor | `Views/Shared/_CustomerHeader.cshtml`, `Views/Shared/_CustomerFooter.cshtml` |
| Nạp stylesheet/script và điều phối route/event hiện có | `Views/Shared/_Layout.cshtml`, `Views/Home/Index.cshtml`, `wwwroot/js/bloom.js` |
| Kiểm tra hành vi giỏ/voucher/đơn/tìm kiếm/phiên mẫu | `tests/store-ui.test.cjs` |

## Nguồn và dữ liệu mẫu

- Tên, tác giả, giá tham khảo, ảnh bìa và thông tin xuất bản: [Nhã Nam](https://nhanam.vn), chụp dữ liệu ngày 05/12/2026 từ [bán chạy](https://nhanam.vn/sach-ban-chay), [sách mới](https://nhanam.vn/sach-moi-xuat-ban), [kinh doanh](https://nhanam.vn/kinh-doanh), [kỹ năng](https://nhanam.vn/ky-nang), [thiếu nhi](https://nhanam.vn/thieu-nhi). Mỗi bản ghi lưu `source` và `imageSource` để đối chiếu; không gọi API khi sử dụng website.
- Ảnh thư viện minh họa: [Unsplash](https://images.unsplash.com/photo-1507842217343-583bb7270b66). Không phải ảnh cơ sở Bloom hay Nhã Nam.
- Metadata thiếu tại nguồn (đặc biệt ISBN/năm xuất bản) hiển thị **Đang cập nhật**. Không dùng mã sản phẩm 13 số thay cho ISBN. Các danh mục chưa có bản ghi trong tuyển chọn 40 sách sẽ hiển thị empty state.
- Tồn kho, số đã bán, điểm đánh giá, phản hồi, địa chỉ, đơn hàng, phương thức vận chuyển và voucher là dữ liệu trải nghiệm, được ghi chú trên giao diện. Giá là ảnh chụp tham khảo, không tự cập nhật theo nguồn.
- Chỉ **một voucher**: `BLOOM20` giảm 20.000đ từ 150.000đ; `DOCSACH10` giảm 10%, tối đa 50.000đ từ 300.000đ; `BLOOM50` giảm 50.000đ từ 600.000đ. Hạn mẫu 31/12/2026; mã hết hạn hoặc thiếu điều kiện bị vô hiệu hóa. Chọn mã mới thay mã cũ; bỏ mã khôi phục tổng tiền.
- Giao tiêu chuẩn 25.000đ (miễn phí từ 299.000đ), giao nhanh mẫu 45.000đ. Chỉ sách được chọn và còn hàng được đưa vào đơn; sách không chọn giữ trong giỏ. Tạo đơn không cập nhật tồn kho thực tế.
- Lưu dữ liệu trải nghiệm bằng khóa `bloom-shop-*` trong localStorage. Không lưu mật khẩu. Không xác thực, thu tiền hoặc gửi đơn thực tế. Dữ liệu Admin `BloomData` không bị thay đổi bởi cửa hàng.

## Kiểm tra

```powershell
dotnet build BloomBookShop.GUI/BloomBookShop.GUI.csproj --no-restore
node BloomBookShop.GUI/tests/store-ui.test.cjs
node BloomBookShop.GUI/tests/admin-ui.test.cjs
```

Đã kiểm tra trên trình duyệt ở 1280×1000 và 1440×1000: header 72px, không tràn ngang, catalog 4 cột, phân trang/chọn số mục, giỏ → đổi voucher → giao nhanh → đặt đơn → xác nhận, menu tài khoản, popup hủy/đăng xuất, sổ địa chỉ, drawer thông báo và chuyển sang Admin. Bộ kiểm tra cửa hàng xác minh cả việc không lưu mật khẩu và không tác động dữ liệu Admin.
