# Biên bản họp nhóm - Nhóm 2

### Buổi họp số 1 – ngày 05/11/2026

- **Hình thức / địa điểm:** Họp online qua Google Meet (20h00 – 21h00)
- **Có mặt:** Nguyễn Thành Đức, Nguyễn Đăng Khoa, Võ Trí Thức, Lương Tuấn Anh · **Vắng:** Không

**Đã làm được gì (từ buổi trước):**
- Nhóm thống nhất đề tài website bán đồng hồ **ChronoWatch** dùng ASP.NET Core 8.0 MVC và SQL Server.
- Đức đã tạo database `QuanLyShopDongHo` trên host Somee để cả nhóm dùng chung dữ liệu, đỡ bị lệch dữ liệu giữa các máy.

**Sẽ làm gì (đến buổi sau):**
- Đức: Dựng lại khung project chuẩn 3 lớp (`Controllers`, `Repositories`, `Services`, `Areas`), scaffold `ChronoDbContext` và làm `AccountController` (Đăng ký/Đăng nhập/Cookie Auth) – hạn 12/11.
- Khoa: Tạo `Areas/Admin`, `_LayoutAdmin`, phân quyền 2 Role (`Admin`, `KhachHang`) và trang thống kê `Chart.js` – hạn 12/11.
- Thức: Thiết kế giao diện Client (`_LayoutUser`, `_LayoutAuth`, CSS) và trang Cửa hàng `/Shop` – hạn 15/11.
- Tuấn Anh: Làm giỏ hàng, thanh toán, đơn hàng và các chức năng quản lý bên Admin – hạn 20/11.

**Vướng mắc:**
- Lúc mới tạo project, các thành viên để file hơi lộn xộn và chưa thống nhất tên nhánh Git nên khó gộp code.

**Quyết định / xung đột và cách giải quyết:**
- Thống nhất quy tắc làm việc trên Git: không push trực tiếp vào `main`, mỗi phần việc phải tạo một nhánh `feature/...` riêng (ví dụ `feature/rebuild-core-structure`, `feature/admin-area-crud`) rồi tạo Pull Request để Đức kiểm tra và merge.

---

### Buổi họp số 2 – ngày 13/11/2026

- **Hình thức / địa điểm:** Họp trực tiếp tại phòng lab trường (sau giờ thực hành)
- **Có mặt:** Nguyễn Thành Đức, Nguyễn Đăng Khoa, Võ Trí Thức, Lương Tuấn Anh · **Vắng:** Không

**Đã làm được gì (từ buổi trước):**
- Đức đã merge xong `PR #2` (dựng lại khung project chuẩn, scaffold `DbContext`, hoàn thiện `AccountController` với băm mật khẩu PBKDF2).
- Khoa đã merge xong `PR #3` (tạo `Areas/Admin`, phân quyền 2 Role, viết `ThongKeRepository` và vẽ 4 biểu đồ trên Dashboard Admin).

**Sẽ làm gì (đến buổi sau):**
- Thức: Hoàn thiện giao diện Client, bộ lọc đa tiêu chí trang `/Shop`, so sánh sản phẩm, `BrandMenuViewComponent` có `IMemoryCache` và `CartSummaryViewComponent` – hạn 15/11.
- Tuấn Anh: Hoàn thiện Giỏ hàng AJAX, Thanh toán Transaction, Đơn hàng, Yêu thích, Tư vấn và các trang CRUD Admin – hạn 20/11.

**Vướng mắc:**
- Trang chủ và thanh menu mỗi lần tải trang đều truy vấn lại bảng `ThuongHieu` và `LoaiMay` làm chậm trang và dễ bị lặp truy vấn.

**Quyết định / xung đột và cách giải quyết:**
- Thức dùng `IMemoryCache` lưu danh sách thương hiệu và loại máy trong 15 phút (`HomeBrands`, `ActiveBrands`, `HomeLoaiMays`), đồng thời dặn Tuấn Anh khi viết controller sửa/xóa thương hiệu, loại máy bên Admin thì gọi `_cache.Remove(...)` để dữ liệu không bị cũ.

---

### Buổi họp số 3 – ngày 21/11/2026

- **Hình thức / địa điểm:** Họp online qua Google Meet (20h30 – 21h30)
- **Có mặt:** Nguyễn Thành Đức, Nguyễn Đăng Khoa, Võ Trí Thức, Lương Tuấn Anh · **Vắng:** Không

**Đã làm được gì (từ buổi trước):**
- Thức đã hoàn thành và merge `PR #4` (ngày 15/11: giao diện Client, 2 `ViewComponent`, `IMemoryCache`).
- Tuấn Anh đã hoàn thành và merge `PR #5` (ngày 20/11: Giỏ hàng AJAX, Thanh toán Transaction trừ tồn kho an toàn, Đơn của tôi, Yêu thích, Tư vấn và CRUD Admin).

**Sẽ làm gì (đến buổi sau):**
- Tuấn Anh: Bổ sung thêm chức năng **Hoàn hàng** (`HoanHang.sql`) và **Quản lý/Phân loại khách hàng** (`KhachHang.sql`) theo yêu cầu mở rộng – hạn 24/11.
- Đức: Thiết lập tự động deploy từ GitHub lên Somee để chuẩn bị nộp bài – hạn 25/11.

**Quyết định / xung đột và cách giải quyết:**
- **Xung đột code (Merge Conflict):** Khi gộp `PR #4` của Thức và `PR #5` của Tuấn Anh, hai người cùng sửa file `Program.cs` (đăng ký thêm Service/Repository) và `Views/Shared/_LayoutUser.cshtml` (gắn link giỏ hàng, yêu thích, đơn của tôi). Hai bạn đã cùng ngồi rà soát trên VS Code, giữ lại đủ các dòng `AddScoped` trong `Program.cs` và thống nhất vị trí các nút trên thanh navbar.

**Bài học rút ra:**
- Giai đoạn đầu nhóm build project ra thư mục `publish` rồi vào File Manager của Somee upload tay từng file rất mất thời gian và dễ sót file `.dll`. Rút kinh nghiệm ở chặng cuối, Đức viết file `.github/workflows/deploy.yml` dùng GitHub Actions để tự động build và đẩy FTP mỗi khi merge vào `main`.

---

### Buổi họp số 4 – ngày 26/11/2026

- **Hình thức / địa điểm:** Họp online qua Google Meet (21h00 – 22h15)
- **Có mặt:** Nguyễn Thành Đức, Nguyễn Đăng Khoa, Võ Trí Thức, Lương Tuấn Anh · **Vắng:** Không

**Đã làm được gì (từ buổi trước):**
- Tuấn Anh và Đức đã gộp xong `PR #6` (cập nhật Hoàn hàng, Khách hàng, Bảo mật tài khoản và CI/CD Somee).
- Xử lý xong lỗi mất logo thương hiệu trên host Somee (do trên server còn sót mấy file `.svg` cũ đè lên 12 file `.png` mới).
- Cả nhóm đã chia nhau test chéo 26 test case trong `TESTPLAN.md` và đo thời gian tải trang bằng F12 Network (`250ms – 255ms`).

**Sẽ làm gì (đến buổi sau):**
- Thức tổng hợp toàn bộ ảnh chụp màn hình kiểm thử, cùng cả nhóm điền nốt nội dung 6 file `.md` trên GitHub và xuất file báo cáo Word nộp giảng viên – hạn 27/11.

**Vướng mắc & Quyết định:**
- Lúc Thức test chéo phần Đăng ký của Đức (test case #26) thì phát hiện lỗi nhỏ: đăng ký xong đăng nhập liền thì toast `"Đăng ký thành công! Vui lòng đăng nhập."` vẫn hiện lại ở trang chủ. Vì đã chốt bản deploy cuối cùng lên Somee nên nhóm quyết định không sửa vội tránh đụng chạm code, ghi thẳng case này là `Fail` trong `TESTPLAN.md` kèm nguyên nhân rõ ràng.