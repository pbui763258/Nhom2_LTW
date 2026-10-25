# CHRONO – Quản lý mặt hàng đồng hồ (ASP.NET Core MVC + Entity Framework Core, .NET 8)

Database: QuanLyShopDongHo (chạy script SQL của nhóm trong SSMS trước). Giá hiện tại = ISNULL(GiaKhuyenMai, GiaBan), tính ngay trong câu SQL (bảng DongHo không có cột GiaHienTai).

## Cấu trúc MVC
- Models/        DongHo, DanhMuc, ShopFilter, ViewModels
- Views/         Home, Shop (Index, Details), Shared/_LayoutUser, _DongHoCard
- Controllers/   HomeController, ShopController (user)
- Areas/Admin/   Controllers (Home, DongHo, DanhMuc, kế thừa AdminBaseController) + Views + Shared/_LayoutAdmin
- Controllers/AccountController.cs + Views/Account (đăng nhập / đăng ký / 403)
- wwwroot/css/site.css  theme Bootstrap; wwwroot/lib/bootstrap  Bootstrap 5.3.3
- Services/PasswordHasher.cs, Repositories/TaiKhoanRepository.cs, Database/TaiKhoan.sql
- Data/ChronoDbContext.cs   Entity Framework Core (Database First): khai báo bảng, khóa, quan hệ. Entity ở Models/; Repository dùng LINQ
- Repositories/        DongHoRepository, DanhMucRepository, ThongKeRepository (toàn bộ câu SQL)

## Giao diện (Bootstrap 5.3)
- Dùng Bootstrap 5.3.3 đặt sẵn ở `wwwroot/lib/bootstrap/` (CSS + JS bundle, chạy được khi không có mạng). Giao diện viết bằng class Bootstrap ngay trong view, không còn `user.css` / `auth.css` / `admin.css`.
- `wwwroot/css/site.css` (~3 KB) chỉ làm 3 việc: đổi màu thương hiệu (xanh rêu = `primary`, đồng thau = `warning`), nạp font Josefin cho tiêu đề, và map class validate của ASP.NET sang kiểu Bootstrap.
- Muốn đổi màu chủ đạo: sửa `--bs-primary` / `--bs-primary-rgb` trong `:root` và các dòng `.btn-primary`, `.btn-outline-primary` bên dưới (Bootstrap viết cứng màu ở cấp component nên phải sửa cả hai chỗ).
- Layout: `_LayoutUser` (navbar + footer), `_LayoutAuth` (đăng nhập / đăng ký / 403), `_LayoutAdmin` (sidebar dùng `nav-pills` + lưới `row/col`).

## Chạy
1. SSMS: mở script QuanLyShopDongHo.sql của nhóm, Execute.
1b. SSMS: chạy tiếp `Database/TaiKhoan.sql` (tạo bảng TaiKhoan + tài khoản admin mặc định).
1c. SSMS: chạy `Database/DuLieuMau.sql` (thêm 3 thương hiệu, 19 đồng hồ, ảnh và mô tả; chạy lại nhiều lần không bị trùng).
1d. SSMS: chạy tiếp `Database/DuLieuThem.sql` (thêm Hamilton, Longines, Bulova và 18 đồng hồ nữa, tổng 44 mẫu / 11 thương hiệu).
1e. SSMS: chạy `Database/DonHang.sql` (thêm cột người nhận cho DonHang, DonGia cho ChiTietDonHang, bảng DanhGia). BẮT BUỘC chạy trước khi mở web, vì thẻ sản phẩm đọc điểm đánh giá. Cuối script có truy vấn kiểm tra cột bắt buộc còn thiếu.
1f. SSMS: chạy `Database/TinhNang.sql` (cột PhongCach cho đồng hồ, bảng YeuThich, MaGiamGia, LichSuDon, 3 mã giảm giá mẫu: CHRONO10, GIAM200K, XINCHAO5). Chạy SAU DonHang.sql.
2. appsettings.json: ConnectionStrings:ChronoDb (đang trỏ MSI\SQLEXPRESS02).
3. `dotnet run` -> "/" , "/Shop", "/Account/Login", "/Admin".
4. Ảnh sản phẩm: bỏ file vào wwwroot/images/products/ đúng tên cột AnhBia. Thiếu ảnh thì web hiện hình đồng hồ mặc định.

## Đăng nhập & phân quyền
- Cookie Authentication có sẵn của ASP.NET Core, mật khẩu băm PBKDF2-SHA256 (Services/PasswordHasher.cs). Không cần cài thêm gói nào.
- 2 vai trò (cột TaiKhoan.VaiTro): **Admin** và **KhachHang**.
- `/Admin/...` chỉ cho Admin: mọi controller trong Areas/Admin kế thừa `AdminBaseController` có `[Authorize(Roles = "Admin")]`.
  Chưa đăng nhập -> chuyển tới /Account/Login; khách hàng vào /Admin -> trang 403 (/Account/AccessDenied).
- Trang: /Account/Login, /Account/Register (chỉ tạo KhachHang), POST /Account/Logout.
- Tài khoản mặc định: `admin` / `Admin@123` -> **đổi mật khẩu trước khi deploy**.
- Cấp quyền admin cho tài khoản khác: `UPDATE TaiKhoan SET VaiTro = N'Admin' WHERE TenDangNhap = N'...'`.
- Khóa tài khoản: `UPDATE TaiKhoan SET TrangThai = 0 WHERE ...`.

## Dashboard thống kê (Admin > Tổng quan)
- Biểu đồ vẽ bằng Chart.js 4 (đặt sẵn ở wwwroot/js/lib/chart.umd.js, chạy được khi không có mạng).
- Truy vấn nằm trong Repositories/ThongKeRepository.cs; mã trạng thái đơn hàng -> nhãn nằm ở hàm `NhanTrangThai` (sửa nếu script SQL của nhóm đặt khác).

## Deploy
Tạo DB trên hosting, chạy script (bỏ phần DROP/CREATE DATABASE nếu hosting đã cấp DB và đổi tên DB trong chuỗi kết nối),
`dotnet publish -c Release -o publish`, upload thư mục publish.

## Dữ liệu mẫu và hình ảnh
- `Database/DuLieuMau.sql`: tổng 26 đồng hồ / 8 thương hiệu (Casio, Rolex, Orient, Seiko, Citizen, Tissot, Fossil, Daniel Wellington).
  Không đổi cấu trúc bảng. Giá và thông số chỉ mang tính minh họa cho đồ án.
- Ảnh sản phẩm: `wwwroot/images/products/*.svg` (mỗi mẫu 3 ảnh: `ten.svg` ảnh bìa, `ten-1.svg` cận cảnh, `ten-2.svg` mặt sau).
  Đây là hình minh họa vẽ bằng SVG, KHÔNG phải ảnh chụp sản phẩm thật.
- Logo thương hiệu: `wwwroot/images/brands/{tên-không-dấu}.svg` (vd `daniel-wellington.svg`); thiếu file thì hiện tên chữ.
  Các file này chỉ là chữ tên hãng, không phải logo chính thức.
- Dùng ảnh thật: chép file vào `wwwroot/images/products/` rồi `UPDATE DongHo SET AnhBia = N'ten-file.jpg' WHERE MaDH = ...`
  hoặc đặt thẳng link ảnh đầy đủ (https://...) vào cột AnhBia / HinhAnh.DuongDan. Tự kiểm tra bản quyền ảnh trước khi dùng.

## Giỏ hàng, đơn hàng, so sánh, đánh giá
- Giỏ hàng lưu trong Session (`Services/GioHang.cs`), xem ở /Cart. Thanh toán (/Cart/Checkout) bắt buộc đăng nhập, thanh toán khi nhận hàng.
- Đặt hàng chạy trong 1 transaction (`DonHangRepository.Create`): trừ kho chỉ khi còn đủ hàng, lưu đơn giá lúc đặt vào `ChiTietDonHang.DonGia`.
- Phương thức thanh toán: COD hoặc chuyển khoản (cột `DonHang.PhuongThucTT`). Chuyển khoản chỉ hiện thông tin tài khoản (điền ở `appsettings.json` mục `ChuyenKhoan`), KHÔNG có cổng thanh toán online; admin tự đối chiếu tiền rồi bấm đổi trạng thái.
- Trạng thái đơn: 0 Chờ xử lý, 1 Đang giao, 2 Đã giao, 3 Đã hủy. Admin đổi ở /Admin/DonHang (chỉ đi tiến, hủy được khi chưa giao xong và sẽ cộng lại kho). Khách xem ở /DonHang.
- Gợi ý tìm kiếm: /Shop/Goiy?q=... (JSON). So sánh: /Shop/SoSanh?id=1&id=2 (tối đa 3). Đánh giá: mỗi tài khoản 1 đánh giá cho mỗi đồng hồ, gửi lại thì ghi đè.

## Entity Framework Core (Database First)
- `Data/ChronoDbContext.cs` khai báo `DbSet` và ánh xạ tên bảng/khóa/quan hệ. KHÔNG dùng Migration: bảng vẫn tạo bằng các file .sql trong `Database/`.
- Entity nằm ở `Models/` (`DongHo`, `TaiKhoan`, `DonHang`, `Entities.cs`...). Thuộc tính chỉ để hiển thị (`TenTH`, `GiaHienTai`, `DiemTB`...) đánh dấu `[NotMapped]`, được điền bằng phép chiếu `Select` trong Repository.
- Repository giữ nguyên interface cũ nên Controller và View không đổi. Chuỗi kết nối vẫn là `ConnectionStrings:ChronoDb`.
- Lần đầu mở project cần có mạng để NuGet tải `Microsoft.EntityFrameworkCore.SqlServer`.
- Bảng `HinhAnh` map dạng chỉ đọc (keyless); bảng `KhachHang` chỉ được đếm bằng SQL thuần ở trang thống kê.

## Tính năng thêm (yêu thích, mã giảm giá, tiến trình đơn, tư vấn, hóa đơn)
- **Yêu thích**: trái tim trên thẻ sản phẩm và trang chi tiết, danh sách ở /YeuThich (cần đăng nhập). **Đã xem gần đây** lưu trong Session.
- **Mã giảm giá**: khách nhập ở giỏ hàng; admin tạo/bật/tắt ở /Admin/MaGiamGia. Mã được kiểm tra lại ở máy chủ khi xem giỏ và khi đặt hàng (hạn, lượt, đơn tối thiểu); hủy đơn trả lại 1 lượt. `DonHang.TongTien` là số tiền SAU giảm nên doanh thu thống kê đúng. Logic ở `Services/GiamGia.cs`.
- **Tiến trình đơn**: mỗi lần đổi trạng thái ghi 1 dòng vào `LichSuDon`; khách xem ở trang chi tiết đơn.
- **Tư vấn chọn đồng hồ** (/TuVan): ngân sách và người đeo là điều kiện bắt buộc; phong cách, loại máy, dây, thương hiệu được chấm điểm (40/25/20/25), cộng thêm điểm khi đang giảm giá hoặc được đánh giá từ 4 sao. Logic ở `Services/TuVan.cs`. Phong cách của từng đồng hồ do admin chọn trong form sản phẩm (TinhNang.sql điền sẵn theo quy tắc thông số).
- **Hóa đơn**: /DonHang/HoaDon/{mã} là trang in được, bấm "In hóa đơn / Lưu PDF" rồi chọn "Lưu dưới dạng PDF" của trình duyệt. (shortcut: chưa tạo file PDF phía máy chủ; cần thì thêm thư viện như QuestPDF.)
- Form thanh toán tự điền tên, SĐT, địa chỉ từ đơn gần nhất (chưa có sổ nhiều địa chỉ).
- Kiểm thử: `cd ChronoWatch.Tests && dotnet test` (mã giảm giá và chấm điểm tư vấn, không cần database).
