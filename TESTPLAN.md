# Kế hoạch kiểm thử

Chiến lược: kiểm thử **thủ công** theo từng luồng; hiện **chưa có test tự động** (`dotnet test`).
Cột "Kết quả" được ghi theo lần chạy thật. `Chưa chạy` nghĩa là nhóm chưa kiểm tra, không phải đã đạt.
Test Fail phải giữ lại, ghi nguyên nhân và người sửa.

| # | Luồng | Các bước | Kết quả mong đợi | Kết quả | Người test / ghi chú |
|---|-------|----------|------------------|---------|----------------------|
| 1 | Đăng ký | `/Account/Register` nhập thông tin hợp lệ | Tạo tài khoản `KhachHang`, chuyển về đăng nhập | Chưa chạy | |
| 2 | Đăng ký trùng | Đăng ký lại cùng tên đăng nhập | Báo "Tên đăng nhập này đã tồn tại" | Chưa chạy | |
| 3 | Đăng nhập sai | Nhập sai mật khẩu | Báo sai tên đăng nhập/mật khẩu | Chưa chạy | |
| 4 | Phân quyền | Đăng nhập khách, vào `/Admin` | Bị chuyển tới trang AccessDenied (403) | Chưa chạy | |
| 5 | Phân quyền | Chưa đăng nhập, vào `/Admin` | Chuyển tới trang đăng nhập | Chưa chạy | |
| 6 | Danh sách | `/Shop` lọc theo thương hiệu, giá, từ khóa, sắp xếp, phân trang | Kết quả đúng bộ lọc | Chưa chạy | |
| 7 | Chi tiết | Mở một sản phẩm | Hiện ảnh, thông số, sản phẩm liên quan, đã xem gần đây | Chưa chạy | |
| 8 | Giỏ hàng | Thêm 2 sản phẩm, đổi số lượng, xóa 1 | Tổng tiền đúng; không vượt tồn kho | Chưa chạy | |
| 9 | Giỏ trống | Xóa hết sản phẩm | Hiện trạng thái giỏ trống | Chưa chạy | |
| 10 | Đặt hàng | Checkout hợp lệ | Tạo đơn, giảm tồn kho, xóa giỏ, xem được ở "Đơn của tôi" | Chưa chạy | |
| 11 | Validation | Checkout với SĐT `123` | Báo lỗi ngay ở client (jQuery) và vẫn báo lỗi nếu tắt JS (server) | Chưa chạy | |
| 12 | Mã giảm giá | Áp mã hợp lệ / hết hạn / hết lượt / dưới đơn tối thiểu | Giảm đúng hoặc báo lỗi tương ứng | Chưa chạy | |
| 13 | Hết hàng | Hai trình duyệt cùng mua sản phẩm còn 1 cái | Chỉ một đơn thành công, tồn kho không âm | Chưa chạy | |
| 14 | Admin: đồng hồ | Thêm (có ảnh), sửa, xóa; thử xóa sản phẩm đã có đơn | Thêm/sửa được; sản phẩm đã có đơn chuyển sang ngừng bán | Chưa chạy | |
| 15 | Admin: upload | Tải file `.exe` hoặc ảnh > 2 MB | Bị từ chối kèm thông báo | Chưa chạy | |
| 16 | Admin: đơn hàng | Chuyển Chờ xử lý → Đang giao → Đã giao; thử hủy | Đúng luồng, đơn hủy trả hàng về kho, có lịch sử | Chưa chạy | |
| 17 | Admin: mã giảm giá | Thêm mã trùng, phần trăm > 100 | Bị từ chối kèm thông báo | Chưa chạy | |
| 18 | Admin: loại/thương hiệu | Thêm, sửa, xóa (có đồng hồ thuộc mục đó) | Xóa bị chặn có thông báo; menu cập nhật sau khi sửa | Chưa chạy | |
| 19 | Thống kê | Mở `/Admin` | Số liệu và biểu đồ khớp dữ liệu đơn | Chưa chạy | |
| 20 | Lỗi 404 | Mở `/Shop/Details/99999` | Hiện trang lỗi thân thiện, không lộ stack trace (môi trường Production) | Chưa chạy | |
| 21 | Yêu thích | Bấm ♡ trên sản phẩm, mở `/YeuThich` | Thêm/bỏ đúng, trang yêu thích hiển thị đúng | Chưa chạy | |
| 22 | Responsive | Thu nhỏ trình duyệt 1200 / 768 / 375 px | Bố cục không vỡ | Chưa chạy | |
| 24 | Tư vấn | `/TuVan` chọn ngân sách + phong cách + giới tính rồi bấm gợi ý | Hiện tối đa 6 mẫu còn hàng đúng khoảng giá; không chọn ngân sách thì không có kết quả | Chưa chạy | |
| 25 | Tư vấn trống | Chọn ngân sách mà không có mẫu nào khớp | Hiện thông báo trống kèm link vào cửa hàng | Chưa chạy | |
| 23 | Hiệu năng | DevTools > Network: thời gian tải `/`, `/Shop`, `/Admin` | Dưới 500 ms | Chưa chạy | Dán ảnh chụp số đo thật |
