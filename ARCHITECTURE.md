# Kiến trúc ChronoWatch

## 1. Sơ đồ phân lớp

```mermaid
flowchart TD
    B[Trình duyệt] --> MW[Middleware: ExceptionHandler, StatusCodePages, Session, Authentication, Authorization]
    MW --> C1[Controllers/ - phía khách<br/>Home, Shop, Cart, DonHang, YeuThich, Account]
    MW --> C2[Areas/Admin/Controllers<br/>AdminBaseController: Authorize Admin]
    C1 --> S[Services/ + Repositories/<br/>GioHang, GiamGia, DaXem, PasswordHasher, YeuThichRepository]
    C2 --> R[Areas/Admin/Repositories<br/>ThongKeRepository]
    C1 --> D[(ChronoDbContext - EF Core)]
    C2 --> D
    S --> D
    R --> D
    D --> DB[(SQL Server QuanLyShopDongHo)]
    C1 --> V1[Views/ + _LayoutUser<br/>ViewComponents: BrandMenu, CartSummary]
    C2 --> V2[Areas/Admin/Views + _LayoutAdmin]
```

- Có 3 layout: `_LayoutUser` (khách), `_LayoutAdmin` (quản trị), `_LayoutAuth` (đăng nhập/đăng ký).
- ViewComponent: `BrandMenu` (menu thương hiệu, cache 15 phút), `CartSummary` (số lượng trong giỏ).
- PartialView dùng lại: `_DongHoCard`, `_QuickView`, `_Toasts`, `_ValidationScriptsPartial`. Partial không truy vấn DB; danh sách yêu thích được nạp sẵn bởi `NapYeuThichFilter`.

## 2. ERD (rút từ `Data/ChronoDbContext.cs`)

```mermaid
erDiagram
    TaiKhoan ||--o{ DonHang : dat
    TaiKhoan ||--o{ DanhGia : viet
    TaiKhoan ||--o{ YeuThich : luu
    NhanVien ||--o{ DonHang : xu_ly
    DonHang ||--|{ ChiTietDonHang : gom
    DonHang ||--o{ LichSuDon : ghi_nhan
    DongHo ||--o{ ChiTietDonHang : nam_trong
    DongHo ||--o{ DanhGia : co
    DongHo ||--o{ YeuThich : duoc_luu
    DongHo ||--o{ HinhAnh : co
    ThuongHieu ||--o{ DongHo : cua
    LoaiMay ||--o{ DongHo : thuoc
    MaGiamGia }o--o{ DonHang : "ap dung (luu theo chuoi Ma, khong co khoa ngoai)"
```

Ghi chú: bảng `KhachHang` có trong DB và model nhưng code hiện tại dùng `TaiKhoan` cho cả khách và admin.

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

**Xử lý đơn (admin)**: `Chờ xử lý → Đang giao → Đã giao`, có thể `Hủy` khi đang `Chờ xử lý` hoặc `Đang giao` (hàng trả về kho). `Đã giao` và `Đã hủy` là trạng thái cuối. Mỗi lần đổi trạng thái ghi một dòng vào `LichSuDon`.

**Thống kê**: `Areas/Admin/Repositories/ThongKeRepository` tổng hợp doanh thu (đơn đã giao), bán chạy, theo thương hiệu; hiển thị bằng Chart.js ở `/Admin`.
