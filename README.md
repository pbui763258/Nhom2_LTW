# ChronoWatch – Website bán đồng hồ (Nhóm 2 – Lập trình web)

## 1. Mục tiêu

Website bán đồng hồ viết bằng **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core** và **SQL Server**.
Khách xem, lọc, so sánh sản phẩm, đặt hàng; quản trị viên quản lý sản phẩm, đơn hàng, mã giảm giá và xem thống kê doanh thu.

## 2. Kiến trúc tổng quan

Chi tiết (sơ đồ phân lớp, ERD, luồng đặt hàng) xem [ARCHITECTURE.md](ARCHITECTURE.md).

- Phía khách: `Controllers/` + `Views/` + `_LayoutUser`.
- Phía quản trị: **Area `Admin`** (`Areas/Admin/`) + `_LayoutAdmin`, mọi controller kế thừa `AdminBaseController` (`[Authorize(Roles = "Admin")]`).
- Truy cập dữ liệu: `Data/ChronoDbContext` (EF Core). Logic dùng chung nằm ở `Services/` và `Repositories/`.
- 2 ViewComponent: `BrandMenu` (cache 15 phút), `CartSummary`.

## 3. Cách chạy

Yêu cầu: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), SQL Server có database `QuanLyShopDongHo`.

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:ChronoDb" "Server=<server>;Database=QuanLyShopDongHo;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
dotnet run --launch-profile http      # http://localhost:5267
```

### Triển khai lên Somee

1. `dotnet publish -c Release -o publish`, upload nội dung thư mục `publish` lên `wwwroot` của hosting (FTP hoặc Web Deploy).
2. Trên server, chuỗi kết nối đọc từ `appsettings.json` (user-secrets chỉ dùng khi chạy máy cá nhân). Không đẩy mật khẩu lên GitHub.
3. Kiểm tra trong panel Somee: site chạy .NET 8 và có quyền ghi vào `wwwroot/images/products` (để admin tải ảnh lên).
4. `Program.cs` bật `UseHttpsRedirection`; nếu gói hosting chưa có HTTPS thì tắt dòng này hoặc bật SSL.

## 4. Phân quyền và tài khoản

| Vai trò | Quyền |
|---------|-------|
| Khách (chưa đăng nhập) | Xem sản phẩm, tìm kiếm, so sánh, thêm giỏ hàng |
| `KhachHang` | Như trên + đặt hàng, xem "Đơn của tôi", yêu thích, đánh giá |
| `Admin` | Vào `/Admin`: đồng hồ, đơn hàng, mã giảm giá, thương hiệu, loại máy, thống kê |

Khách vào `/Admin` bị chuyển tới `/Account/AccessDenied`; chưa đăng nhập thì chuyển tới trang đăng nhập.
Mật khẩu băm PBKDF2 (`Services/PasswordHasher.cs`).

**Tài khoản test:** nhóm điền vào bảng sau sau khi tạo trên database thật (không ghi mật khẩu thật của hệ thống vào repo công khai).

| Vai trò | Tên đăng nhập | Mật khẩu test |
|---------|---------------|---------------|
| Admin | _(điền)_ | _(điền)_ |
| Khách | _(điền)_ | _(điền)_ |

Tạo Admin: đăng ký bình thường tại `/Account/Register`, rồi chạy
`UPDATE TaiKhoan SET VaiTro = 'Admin' WHERE TenDangNhap = '<tên>';`

## 5. Cấu trúc thư mục

```
Controllers/          Home, Shop, Cart, DonHang (đơn của tôi), YeuThich, TuVan, Account
Filters/              NapYeuThichFilter (nạp danh sách yêu thích cho view)
Areas/Admin/
  Controllers/        Home (thống kê), DongHo, DonHang, MaGiamGia, ThuongHieu, LoaiMay
  Repositories/       IThongKeRepository, ThongKeRepository
  ViewModels/         ThongKeViewModel
  Views/              view của từng controller + Shared/_LayoutAdmin
Models/               Entity EF Core (scaffold) và phần mở rộng
ViewModels/           HomeViewModel, ShopViewModel, CartViewModel, CheckoutViewModel, DongHoFormViewModel, ...
Services/             GioHang, GiamGia, DaXem, PasswordHasher, ControllerExtensions
Repositories/         IYeuThichRepository, YeuThichRepository
ViewComponents/       BrandMenu, CartSummary
Data/                 ChronoDbContext
Views/                View phía khách, Shared (_LayoutUser, _LayoutAuth, partial)
wwwroot/              CSS, JS (Chart.js cho dashboard), ảnh sản phẩm
```

## 6. Chức năng đã có

- **Khách:** trang chủ; danh sách có lọc/sắp xếp/phân trang; gợi ý tìm kiếm khi gõ; xem nhanh; chi tiết, sản phẩm liên quan, đã xem gần đây; so sánh tối đa 3 mẫu; tư vấn chọn đồng hồ theo ngân sách, phong cách, giới tính (`/TuVan`, logic ở `Services/TuVanService.cs`); đánh giá; yêu thích; đăng ký/đăng nhập.
- **Giỏ hàng và đặt hàng:** thêm, sửa số lượng, xóa; checkout có mã giảm giá (xem trước giảm giá rồi mới xác nhận); lưu đơn trong transaction, trừ tồn kho bằng câu UPDATE có điều kiện; xem lịch sử đơn.
- **Admin:** thống kê doanh thu và biểu đồ; CRUD đồng hồ (chọn thương hiệu/loại máy theo tên, giới tính dạng radio, trạng thái dạng công tắc, tải ảnh bìa); quản lý đơn (lọc, tìm, đổi trạng thái theo luồng, hủy đơn trả hàng về kho, lịch sử); CRUD mã giảm giá; CRUD thương hiệu và loại máy.

## 7. Hiệu năng

Đã làm: `AsNoTracking` cho truy vấn chỉ đọc; phân trang danh sách; `IMemoryCache` (15 phút) cho menu thương hiệu và danh mục trang chủ, được xóa khi admin sửa thương hiệu/loại máy; `asp-append-version="true"` cho CSS/JS; log câu lệnh SQL ở môi trường Development (`appsettings.Development.json`).
**Chưa làm / chưa đo:** chưa đo thời gian phản hồi bằng DevTools, chưa thêm index cho cột nào. Nhóm cần đo và ghi số liệu thật vào đây.

## 8. Phạm vi chưa làm và vấn đề đã biết (Out of scope / Known issues)

- Chưa có trang Privacy.
- Admin chưa quản lý ảnh phụ (`HinhAnh`), chỉ ảnh bìa.
- Giao diện thêm/sửa Thương hiệu, Loại máy là bản scaffold mặc định, chưa trau chuốt.
- Chưa có test tự động; kế hoạch và kết quả test thủ công ở [TESTPLAN.md](TESTPLAN.md) (hiện đang ở trạng thái "Chưa chạy").
- Phần giỏ hàng, đặt hàng, đơn của tôi, yêu thích, đơn hàng admin và form đồng hồ admin mới được viết bổ sung và **chưa được chạy thử trên máy**; kết quả thật xem TESTPLAN.md.
- Tải ảnh chỉ kiểm tra đuôi file và dung lượng (≤ 2 MB), chưa kiểm tra nội dung ảnh.
- Tài liệu cộng tác `TASKS.md`, `MEETING_NOTES.md`, `PEER_REVIEW.md` mới là **khung trống**, nhóm phải điền theo thực tế làm việc (xem các file này).

## 9. Credits và nguồn code

- Bootstrap 5, jQuery, jQuery Validation, Chart.js (thư viện trong `wwwroot`).
- Phần giỏ hàng/đặt hàng (`CartController`, `Views/Cart`), "Đơn của tôi", `YeuThichController`, `TuVanController` + `TuVanService`, các action `QuickView/SoSanh/Goiy/DanhGia` của `ShopController`, `Areas/Admin` (DongHo, DonHang, MaGiamGia), `Filters/`, `ARCHITECTURE.md`, `TESTPLAN.md` được viết với sự hỗ trợ của **Claude (Anthropic)** trong quá trình rà soát theo tiêu chí. Nhóm cần đọc, hiểu và tự chịu trách nhiệm về các phần này.
- Các phần còn lại do các thành viên nhóm viết. Nhóm ghi thêm tên từng người và nguồn tham khảo khác (nếu có) tại đây.

## 10. Lưu ý bảo mật

`appsettings.json` hiện chứa mật khẩu database. Nếu repo đã công khai, hãy **đổi mật khẩu SQL ngay** và đưa chuỗi kết nối ra khỏi file được commit.

## Cập nhật mới (hợp nhất từ bản 2)
- **Thanh điều hướng**: menu "Cửa hàng" 2 cấp (thương hiệu / loại máy / giới tính / phong cách), mục **"Đã xem gần đây"** (thay cho khối cuối trang), tên người dùng bấm vào được trang Hồ sơ.
- **Logo thương hiệu**: dùng ảnh PNG thật (`wwwroot/images/brands`), `Url.Brand()` tự tìm svg/png/webp/jpg.
- **So sánh**: thanh so sánh nằm sát mép phải màn hình.
- **Hoàn hàng**: khách xin hoàn trong 7 ngày kể từ khi đơn "Đã giao" (trang chi tiết đơn); admin duyệt/từ chối ở **Admin → Hoàn hàng**. **Chạy `Database/HoanHang.sql` trên somee (SQL Query) trước khi chạy web.**
- **Bảo mật tài khoản**: trang Hồ sơ, Đổi mật khẩu, khóa 15 phút khi nhập sai nhiều lần (5 lần/tài khoản+IP, 20 lần/IP), đổi mật khẩu/khóa tài khoản thì cookie cũ bị hủy ngay (claim `Stamp`, kiểm tra trong `Program.cs`).
- **Khách hàng (admin)**: nhóm menu Khách hàng gồm *Khách hàng* (lọc, phân trang, gán loại, khóa/mở tài khoản) và *Loại khách hàng* (Thường / Thân thiết / VIP). **Chạy `Database/KhachHang.sql` trên somee.**
