Chuẩn rồi bạn, để `ARCHITECTURE.md` khớp với các cập nhật mới nhất của nhóm (thêm `TuVan`, các controller mới bên Admin như `HoanHang`, `KhachHang`, `LoaiKhachHang` cùng 3 bảng mới dưới DB) thì mình cập nhật lại sơ đồ và mô tả trong `ARCHITECTURE.md` cho đồng bộ hết.

Bạn copy toàn bộ nội dung dưới đây dán đè vào `ARCHITECTURE.md` trong VS Code rồi push cùng đợt với mấy file kia nhé:

```markdown
# Kiến trúc ChronoWatch

## 1. Sơ đồ phân lớp

```mermaid
flowchart TD
    B[Trình duyệt] --> MW[Middleware: ExceptionHandler, StatusCodePages, Session, Authentication, Authorization]
    MW --> C1[Controllers/ - phía khách<br/>Home, Shop, Cart, DonHang, YeuThich, TuVan, Account]
    MW --> C2[Areas/Admin/Controllers<br/>AdminBaseController: Authorize Admin]
    C1 --> S[Services/ + Repositories/<br/>GioHang, GiamGia, DaXem, TuVanService, PasswordHasher, YeuThichRepository]
    C2 --> R[Areas/Admin/Repositories<br/>ThongKeRepository]
    C1 --> D[(ChronoDbContext - EF Core)]
    C2 --> D
    S --> D
    R --> D
    D --> DB[(SQL Server QuanLyShopDongHo)]
    C1 --> V1[Views/ + _LayoutUser<br/>ViewComponents: BrandMenu, CartSummary, MenuCuaHang, DaXemGanDay]
    C2 --> V2[Areas/Admin/Views + _LayoutAdmin]

```

* **Layout:** Dùng 3 layout tách biệt: `_LayoutUser` (khách), `_LayoutAdmin` (quản trị), `_LayoutAuth` (đăng nhập/đăng ký).
* **ViewComponent:** Các widget động tự load dữ liệu độc lập gồm `BrandMenu` (cache 15 phút), `CartSummary` (số lượng trong giỏ), `MenuCuaHang` (menu 2 cấp) và `DaXemGanDay` (lịch sử xem).
* **PartialView dùng lại:** `_DongHoCard`, `_QuickView`, `_Toasts`, `_ValidationScriptsPartial`. Partial không chứa truy vấn DB; danh sách yêu thích được nạp sẵn bởi `NapYeuThichFilter`.

## 2. ERD (rút từ `Data/ChronoDbContext.cs` và các script mở rộng)

```mermaid
erDiagram
    TaiKhoan ||--o{ DonHang : dat
    TaiKhoan ||--o{ DanhGia : viet
    TaiKhoan ||--o{ YeuThich : luu
    TaiKhoan ||--o{ YeuCauHoan : gui_yeu_cau
    TaiKhoan ||--o| PhanLoaiKhachHang : thuoc_hang
    LoaiKhachHang ||--o{ PhanLoaiKhachHang : phan_loai
    NhanVien ||--o{ DonHang : xu_ly
    DonHang ||--|{ ChiTietDonHang : gom
    DonHang ||--o{ LichSuDon : ghi_nhan
    DonHang ||--o| YeuCauHoan : phat_sinh
    DongHo ||--o{ ChiTietDonHang : nam_trong
    DongHo ||--o{ DanhGia : co
    DongHo ||--o{ YeuThich : duoc_luu
    DongHo ||--o{ HinhAnh : co
    ThuongHieu ||--o{ DongHo : cua
    LoaiMay ||--o{ DongHo : thuoc
    MaGiamGia }o--o{ DonHang : "ap dung (luu theo chuoi Ma, khong co khoa ngoai)"

```

Ghi chú: Bảng `KhachHang` có trong DB gốc từ lúc scaffold, còn code hiện tại dùng bảng `TaiKhoan` chung cho cả khách hàng và admin (kết hợp `LoaiKhachHang`, `PhanLoaiKhachHang` và `YeuCauHoan` bổ sung từ script `Database/KhachHang.sql`, `Database/HoanHang.sql`).

## 3. Luồng nghiệp vụ chính

**Đặt hàng** (`CartController`)

```mermaid
sequenceDiagram
    participant K as Khách
    participant C as CartController
    participant DB as SQL Server
    K->>C: POST /Cart/Add (id, sl)
    C->>C: Lưu giỏ vào Session (chặn vượt tồn kho)
    K->>C: GET /Cart/Checkout (đăng nhập)
    K->>C: POST Checkout (nut=apdung) tính giảm giá để xem trước
    K->>C: POST Checkout (xác nhận)
    C->>DB: BEGIN TRANSACTION
    C->>DB: UPDATE tồn kho WHERE SoLuongTon >= sl (từng sản phẩm)
    C->>DB: UPDATE MaGiamGia SoLuong - 1 WHERE SoLuong > 0
    C->>DB: INSERT DonHang + ChiTietDonHang + LichSuDon
    C->>DB: COMMIT
    C-->>K: Chuyển tới /DonHang/Details/{id}

```

* **Xử lý đơn (Admin):** Theo luồng `Chờ xử lý → Đang giao → Đã giao`, có thể `Hủy` khi đang `Chờ xử lý` hoặc `Đang giao` (tự động cộng trả hàng về kho). `Đã giao` và `Đã hủy` là trạng thái cuối. Mỗi lần đổi trạng thái đều ghi lịch sử vào `LichSuDon`.
* **Hoàn hàng:** Khách gửi yêu cầu hoàn trong vòng 7 ngày kể từ khi đơn `Đã giao`; Admin duyệt/từ chối tại `/Admin/HoanHang` (nếu duyệt thì cập nhật trạng thái hoàn và cộng trả tồn kho).
* **Thống kê:** `Areas/Admin/Repositories/ThongKeRepository` tổng hợp doanh thu (chỉ tính đơn đã giao), top bán chạy, tồn kho theo thương hiệu và hiển thị qua Chart.js ở `/Admin`.

```

```