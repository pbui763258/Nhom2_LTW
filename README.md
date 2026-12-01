# ChronoWatch – Website bán đồng hồ (Nhóm 2 – Lập trình web)

- **Website đang chạy (Somee):** http://nhom2ltw.somee.com
- **Repository GitHub:** https://github.com/pbui763258/Nhom2_LTW

## 1. Mục tiêu

Website bán đồng hồ trực tuyến **ChronoWatch** viết bằng **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core** và **SQL Server**.
Khách hàng có thể xem, lọc, so sánh sản phẩm, tư vấn chọn mẫu, đặt hàng và gửi yêu cầu hoàn hàng; quản trị viên quản lý sản phẩm, đơn hàng, hoàn hàng, khách hàng, mã giảm giá và xem thống kê doanh thu.

## 2. Kiến trúc tổng quan

Chi tiết (sơ đồ phân lớp, ERD, luồng đặt hàng) xem [ARCHITECTURE.md](ARCHITECTURE.md).

- **Phía khách:** `Controllers/` + `Views/` + `_LayoutUser`.
- **Phía quản trị:** **Area `Admin`** (`Areas/Admin/`) + `_LayoutAdmin`, mọi controller kế thừa `AdminBaseController` (`[Authorize(Roles = "Admin")]`).
- **Truy cập dữ liệu:** `Data/ChronoDbContext` (EF Core). Logic dùng chung tách ra `Services/` và `Repositories/`.
- **ViewComponent động:** `BrandMenu` (cache 15 phút), `CartSummary`, `MenuCuaHang` (menu 2 cấp) và `DaXemGanDay` (lịch sử xem).

## 3. Cách chạy & Triển khai

Yêu cầu: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), SQL Server có database `QuanLyShopDongHo` (chạy thêm `Database/HoanHang.sql` và `Database/KhachHang.sql` khi khởi tạo mới).

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:ChronoDb" "Server=<server>;Database=QuanLyShopDongHo;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
dotnet run --launch-profile http      # http://localhost:5267

```

### Triển khai lên Somee (CI/CD)

* Nhóm cấu hình tự động hóa qua **GitHub Actions** (`.github/workflows/deploy.yml`): mỗi khi merge code vào nhánh `main`, hệ thống tự động chạy `dotnet publish -c Release` và đẩy file qua FTP lên `www.Nhom2LTW.somee.com`.
* Trên hosting Somee, chuỗi kết nối đọc từ `appsettings.json`, đã tắt `UseHttpsRedirection` để tương thích gói hosting HTTP miễn phí và cấp quyền ghi thư mục `wwwroot/images/products` cho chức năng tải ảnh sản phẩm.

## 4. Phân quyền và tài khoản

| Vai trò | Quyền hạn |
| --- | --- |
| Khách (chưa đăng nhập) | Xem sản phẩm, tìm kiếm, so sánh, tư vấn, thêm giỏ hàng |
| `KhachHang` | Như trên + đặt hàng, xem "Đơn của tôi", yêu cầu hoàn hàng, yêu thích, đánh giá, đổi mật khẩu |
| `Admin` | Vào `/Admin`: đồng hồ, đơn hàng, hoàn hàng, khách hàng, loại khách hàng, mã giảm giá, thương hiệu, loại máy, thống kê |

Khách thường vào `/Admin` bị chuyển tới `/Account/AccessDenied` (403); chưa đăng nhập thì chuyển tới trang đăng nhập.
Mật khẩu băm PBKDF2 (`Services/PasswordHasher.cs`), tự động khóa tạm 15 phút nếu đăng nhập sai quá 5 lần và hủy cookie cũ ngay khi đổi mật khẩu hoặc khóa tài khoản (qua claim `Stamp`).

**Tài khoản test trên hệ thống:**

| Vai trò | Tên đăng nhập | Mật khẩu test |
| --- | --- | --- |
| Admin | `admin` | `Admin@123` |
| Khách | `test1` | `test123` |

## 5. Cấu trúc thư mục

```text
.github/workflows/    deploy.yml (tự động build & deploy qua FTP lên Somee)
Controllers/          Home, Shop, Cart, DonHang (đơn của tôi), YeuThich, TuVan, Account
Filters/              NapYeuThichFilter (nạp danh sách yêu thích cho view)
Areas/Admin/
  Controllers/        Home (thống kê), DongHo, DonHang, HoanHang, KhachHang, LoaiKhachHang, MaGiamGia, ThuongHieu, LoaiMay
  Repositories/       IThongKeRepository, ThongKeRepository
  ViewModels/         ThongKeViewModel
  Views/              view của từng controller + Shared/_LayoutAdmin
Models/               Entity EF Core (scaffold) và phần mở rộng (ImageUrlExtensions)
ViewModels/           HomeViewModel, ShopViewModel, CartViewModel, CheckoutViewModel, DongHoFormViewModel, ...
Services/             GioHang, GiamGia, DaXem, TuVanService, PasswordHasher, ControllerExtensions
Repositories/         IYeuThichRepository, YeuThichRepository
ViewComponents/       BrandMenu, CartSummary, MenuCuaHang, DaXemGanDay
Data/                 ChronoDbContext
Database/             HoanHang.sql, KhachHang.sql
Views/                View phía khách, Shared (_LayoutUser, _LayoutAuth, partial)
wwwroot/              CSS, JS (Chart.js cho dashboard, img-fallback.js), ảnh sản phẩm & logo thương hiệu

```

## 6. Chức năng đã hoàn thiện

* **Khách hàng:** Trang chủ; menu "Cửa hàng" 2 cấp (thương hiệu / loại máy / giới tính / phong cách); danh sách có lọc/sắp xếp/phân trang; gợi ý tìm kiếm khi gõ; xem nhanh; chi tiết, sản phẩm liên quan, mục "Đã xem gần đây" trên thanh điều hướng; so sánh tối đa 3 mẫu (thanh so sánh sát mép phải); tư vấn chọn đồng hồ theo ngân sách, phong cách, giới tính (`/TuVan`); đánh giá; yêu thích; đăng ký/đăng nhập, trang Hồ sơ và Đổi mật khẩu.
* **Giỏ hàng, Đặt hàng & Hoàn hàng:** Thêm, sửa số lượng, xóa; checkout có mã giảm giá (xem trước mức giảm rồi mới xác nhận); lưu đơn trong transaction, trừ tồn kho bằng câu UPDATE có điều kiện; xem lịch sử đơn và gửi yêu cầu hoàn hàng trong vòng 7 ngày kể từ khi đơn chuyển trạng thái "Đã giao".
* **Admin:** Thống kê doanh thu và biểu đồ Chart.js; CRUD đồng hồ (chọn thương hiệu/loại máy, tải ảnh bìa); quản lý đơn hàng (lọc, tìm, đổi trạng thái theo luồng, hủy đơn trả hàng về kho, lịch sử); duyệt/từ chối yêu cầu hoàn hàng (**Admin → Hoàn hàng**); quản lý khách hàng & phân loại khách hàng (Thường / Thân thiết / VIP, khóa/mở tài khoản); CRUD mã giảm giá, thương hiệu và loại máy.

## 7. Hiệu năng & Đo lường thực tế

* **Kỹ thuật tối ưu:** Dùng `AsNoTracking` cho các truy vấn chỉ đọc; phân trang danh sách; `IMemoryCache` (15 phút) cho menu thương hiệu và danh mục trang chủ (tự xóa cache khi admin sửa danh mục); `asp-append-version="true"` cho toàn bộ file CSS/JS; bật log SQL ở môi trường Development (`appsettings.Development.json` và `EnableSensitiveDataLogging`).
* **Kết quả đo trên Chrome DevTools (tab Network, bật `Disable cache` tại `http://nhom2ltw.somee.com`):**
* Trang chủ (`/`): **250 ms**
* Trang cửa hàng (`/Shop`): **251 ms**
* Trang chi tiết (`/Shop/Details/1`): **255 ms**
* Trang quản trị (`/Admin`): **250 ms**


* **Giải thích dao động tốc độ:** Khi test chéo trên nhiều máy khác nhau, thời gian phản hồi dao động từ **250 ms đến ~400 ms** (vẫn đạt ngưỡng `< 500 ms`). Nguyên nhân do máy chủ gói miễn phí Somee đặt ở nước ngoài (độ trễ mạng từ Việt Nam thay đổi theo từng nhà mạng) và cơ chế tự nghỉ (IIS Idle Timeout) của host khiến lượt truy cập đầu tiên sau khi nghỉ mất thêm ~100–150 ms khởi động lại tiến trình.

## 8. Phạm vi chưa làm và vấn đề đã biết (Out of scope / Known issues)

* **Out of scope:**
* Chưa có trang Privacy riêng.
* Admin mới quản lý ảnh bìa sản phẩm, chưa làm phần quản lý nhiều ảnh phụ (`HinhAnh`).
* Giao diện thêm/sửa Thương hiệu, Loại máy dùng form cơ bản của Bootstrap, chưa trau chuốt nhiều hiệu ứng như trang Sản phẩm.
* Chưa tích hợp cổng thanh toán trực tuyến (VNPay/MoMo) và gửi email tự động; chưa viết unit test tự động (kế hoạch và kết quả kiểm thử thủ công chi tiết xem ở [TESTPLAN.md](TESTPLAN.md)).
* Tải ảnh kiểm tra đuôi file hợp lệ và dung lượng (≤ 2 MB), chưa quét sâu mã nhị phân nội dung ảnh.


* **Known issues (Lỗi tồn đọng đã ghi nhận):**
* Khi đăng ký tài khoản mới xong, hệ thống lưu `TempData["Success"]` để báo ở trang Đăng nhập; nếu người dùng đăng nhập ngay sau đó thì thông báo *"Đăng ký thành công! Vui lòng đăng nhập."* vẫn hiện lại ở trang chủ do `POST Login` chưa ghi đè `TempData` này (đã ghi nhận là case **Fail** trong [TESTPLAN.md](TESTPLAN.md)).



## 9. Thành viên nhóm & Credits nguồn code

* **Thành viên thực hiện (Nhóm 2):**
1. **Nguyễn Thành Đức** (`2001240089` — `pbui763258`)
2. **Lương Tuấn Anh** (`2001240011` — `tuananhtp5b`)
3. **Võ Trí Thức** (`2001240486` — `vthuc442006-create`)
4. **Nguyễn Đăng Khoa** (`2001240205` — `nguyenkhoa2713-ship-it`)


* **Thư viện & Công cụ tham khảo:**
* Bootstrap 5, jQuery, jQuery Validation, Chart.js (trong `wwwroot`), `SamKirkland/FTP-Deploy-Action` (GitHub Actions).
* Một số module mở rộng như giỏ hàng/đặt hàng (`CartController`, `Views/Cart`), "Đơn của tôi", `YeuThichController`, `TuVanController` + `TuVanService`, các action `QuickView/SoSanh/Goiy/DanhGia` của `ShopController`, `Areas/Admin` (DongHo, DonHang, MaGiamGia, HoanHang, KhachHang), `Filters/` và khung tài liệu được nhóm phát triển với sự hỗ trợ tham khảo từ AI và đã được cả nhóm đọc hiểu, chỉnh sửa, tích hợp và kiểm thử thực tế.
