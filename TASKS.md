# Phân công công việc - Nhóm 2

**Danh sách thành viên:**
1. **Nguyễn Thành Đức** – `2001240089` (GitHub: `pbui763258`) – Nhóm trưởng: Dựng khung project, CSDL, Cookie Auth & Tài khoản, review/merge PR và deploy host Somee.
2. **Nguyễn Đăng Khoa** – `2001240205` (GitHub: `nguyenkhoa2713-ship-it`) – Phân hệ Admin (`Areas/Admin`), phân quyền 2 Role, biểu đồ thống kê `Chart.js`.
3. **Võ Trí Thức** – `2001240486` (GitHub: `vthuc442006-create`) – Giao diện Client (`_LayoutUser`, `_LayoutAuth`), trang Cửa hàng, 2 `ViewComponent`, `IMemoryCache`, chuẩn hóa EF Core.
4. **Lương Tuấn Anh** – `2001240011` (GitHub: `tuananhtp5b`) – Giỏ hàng AJAX, Thanh toán Transaction, Đơn hàng, Yêu thích, Tư vấn, CRUD Admin & tính năng mở rộng (Hoàn hàng, Phân loại khách hàng).

## Bảng phân công theo tiến độ thực tế

| Module | Công việc chi tiết | Người phụ trách | Nhánh / PR | Ngày xong | Trạng thái |
|--------|-------------------|-----------------|------------|-----------|------------|
| Khung dự án & CSDL | Dựng lại cấu trúc project chuẩn ASP.NET Core 8.0, cấu hình `.gitignore`, scaffold `ChronoDbContext` từ SQL Server | Nguyễn Thành Đức | `feature/rebuild-core-structure` (PR #2) | 12/11/2026 | Hoàn thành |
| Tài khoản & Xác thực | Làm `AccountController`, băm mật khẩu `PasswordHasher` (PBKDF2), cấu hình Cookie Authentication | Nguyễn Thành Đức | `feature/rebuild-core-structure` (PR #2) | 12/11/2026 | Hoàn thành |
| Admin Area & Thống kê | Tạo `Areas/Admin`, `_LayoutAdmin`, phân quyền `[Authorize(Roles = "Admin")]`, viết `ThongKeRepository` và vẽ biểu đồ `Chart.js` | Nguyễn Đăng Khoa | `feature/admin-area-crud` (PR #3) | 12/11/2026 | Hoàn thành |
| Giao diện Client & Cửa hàng | Thiết kế `_LayoutUser`, `_LayoutAuth`, `site.css`, trang chủ, trang `/Shop` lọc đa tiêu chí, so sánh, xem nhanh | Võ Trí Thức | `feature/client-shop-viewcomponent-cache` (PR #4) | 15/11/2026 | Hoàn thành |
| ViewComponent & Cache | Viết `BrandMenuViewComponent` (dùng `IMemoryCache` 15 phút), `CartSummaryViewComponent` và chuẩn hóa model EF Core | Võ Trí Thức | `feature/client-shop-viewcomponent-cache` (PR #4) | 15/11/2026 | Hoàn thành |
| Giỏ hàng & Thanh toán | Làm `CartController` (thêm giỏ AJAX, chặn vượt tồn kho), áp mã giảm giá `GiamGia`, đặt hàng có `BeginTransaction` | Lương Tuấn Anh | `feature/cart-checkout-order` (PR #5) | 20/11/2026 | Hoàn thành |
| Đơn hàng, Yêu thích, Tư vấn | Làm `DonHangController` (đơn của tôi), `YeuThichController` + `NapYeuThichFilter`, `TuVanController` + `TuVanService` | Lương Tuấn Anh | `feature/cart-checkout-order` (PR #5) | 20/11/2026 | Hoàn thành |
| CRUD Admin & Mở rộng | CRUD Đồng hồ (upload ảnh), Đơn hàng, Mã giảm giá, Loại máy, Thương hiệu; bổ sung Hoàn hàng & Phân loại khách hàng | Lương Tuấn Anh | `feature/cart-checkout-order` (PR #6) | 24/11/2026 | Hoàn thành |
| CI/CD & Triển khai | Cấu hình GitHub Actions (`.github/workflows/deploy.yml`) tự build và đẩy FTP lên `nhom2ltw.somee.com`, sửa lỗi logo `.png` | Nguyễn Thành Đức & Tuấn Anh | `main` (PR #6) | 25/11/2026 | Hoàn thành |
| Kiểm thử & Tài liệu | Chạy test thủ công 26 kịch bản, đo hiệu năng F12 Network, viết `README`, `TESTPLAN`, `MEETING_NOTES`, `PEER_REVIEW` | Võ Trí Thức & Cả nhóm | `main` | 27/11/2026 | Hoàn thành |

## Tổng kết theo 3 chặng làm việc

| Chặng | Thời gian | Mục tiêu đề ra | Kết quả làm được | Khó khăn / Trễ hẹn |
|-------|-----------|----------------|------------------|---------------------|
| Chặng 1 | Trước 12/11/2026 | Chốt DB, dựng khung chuẩn, xong đăng nhập/đăng ký và khung Admin + thống kê | Xong PR #2 (Đức) và PR #3 (Khoa), chạy được khung chính | Lúc đầu project để file hơi lộn xộn nên Đức phải refactor lại toàn bộ cấu trúc thư mục mất 2 ngày |
| Chặng 2 | 13/11 – 20/11/2026 | Xong toàn bộ giao diện khách, bộ lọc shop, giỏ hàng, đặt hàng và CRUD Admin | Xong PR #4 (Thức) và PR #5 (Tuấn Anh), nối thông luồng từ lúc khách chọn hàng tới lúc admin duyệt đơn | Khi gộp PR #4 và PR #5 bị đụng file `_LayoutUser.cshtml` và `Program.cs`, cả nhóm phải ngồi ghép lại |
| Chặng 3 | 21/11 – 27/11/2026 | Thêm hoàn hàng, phân loại khách hàng, tự động deploy lên Somee, test lỗi và viết báo cáo | Xong PR #6, chạy được CI/CD lên Somee, đo tốc độ xong hết | Bị kẹt lỗi đăng nhập FTP 530 và sót file logo `.svg` cũ trên host Somee làm mất 1 buổi tối xử lý; còn 1 lỗi nhỏ `TempData` lúc đăng ký xong đăng nhập liền chưa kịp sửa |