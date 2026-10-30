USE master;
GO
IF DB_ID(N'QuanLyShopDongHo') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyShopDongHo SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyShopDongHo;
END
GO
CREATE DATABASE QuanLyShopDongHo;
GO
USE QuanLyShopDongHo;
GO

CREATE TABLE ThuongHieu (
    MaTH      INT IDENTITY(1,1) PRIMARY KEY,
    TenTH     NVARCHAR(100) NOT NULL UNIQUE,
    MoTa      NVARCHAR(MAX) NULL,
    TrangThai INT NOT NULL DEFAULT 1,
    CONSTRAINT CK_ThuongHieu_TrangThai CHECK (TrangThai IN (0,1))
);
GO

CREATE TABLE LoaiMay (
    MaLM      INT IDENTITY(1,1) PRIMARY KEY,
    TenLM     NVARCHAR(50) NOT NULL UNIQUE,
    MoTa      NVARCHAR(MAX) NULL,
    TrangThai INT NOT NULL DEFAULT 1,
    CONSTRAINT CK_LoaiMay_TrangThai CHECK (TrangThai IN (0,1))
);
GO

CREATE TABLE KhachHang (
    MaKH        INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    Email       VARCHAR(100)  NOT NULL UNIQUE,
    MatKhauHash VARCHAR(255)  NOT NULL,
    DienThoai   VARCHAR(15)   NULL,
    DiaChi      NVARCHAR(255) NULL,
    NgayDangKy  DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThai   INT NOT NULL DEFAULT 1,
    CONSTRAINT CK_KhachHang_TrangThai CHECK (TrangThai IN (0,1))
);
GO

CREATE TABLE NhanVien (
    MaNV        INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    Email       VARCHAR(100)  NOT NULL UNIQUE,
    MatKhauHash VARCHAR(255)  NOT NULL,
    VaiTro      NVARCHAR(20)  NOT NULL DEFAULT N'NhanVien',
    TrangThai   INT NOT NULL DEFAULT 1,
    NgayTao     DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_NhanVien_VaiTro CHECK (VaiTro IN (N'Admin', N'NhanVien')),
    CONSTRAINT CK_NhanVien_TrangThai CHECK (TrangThai IN (0,1))
);
GO

CREATE TABLE DongHo (
    MaDH         INT IDENTITY(1,1) PRIMARY KEY,
    TenDH        NVARCHAR(200) NOT NULL,
    MaTH         INT NOT NULL,
    MaLM         INT NOT NULL,
    GiaBan       DECIMAL(18,0) NOT NULL,
    GiaKhuyenMai DECIMAL(18,0) NULL,
    SoLuongTon   INT NOT NULL DEFAULT 0,
    AnhBia       NVARCHAR(255) NULL,
    ChatLieuDay  NVARCHAR(50)  NULL,
    Kinh         NVARCHAR(50)  NULL,
    GioiTinh     NVARCHAR(10)  NULL,
    DuongKinh    DECIMAL(4,1)  NULL,
    ChongNuoc    INT NULL,
    BaoHanh      INT NULL,
    MoTa         NVARCHAR(MAX) NULL,
    TrangThai    INT NOT NULL DEFAULT 1,
    NgayTao      DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_DongHo_ThuongHieu FOREIGN KEY (MaTH) REFERENCES ThuongHieu(MaTH),
    CONSTRAINT FK_DongHo_LoaiMay    FOREIGN KEY (MaLM) REFERENCES LoaiMay(MaLM),
    CONSTRAINT CK_DongHo_Gia CHECK (GiaBan >= 0 
        AND (GiaKhuyenMai IS NULL OR (GiaKhuyenMai > 0 AND GiaKhuyenMai <= GiaBan))),
    CONSTRAINT CK_DongHo_Ton        CHECK (SoLuongTon >= 0),
    CONSTRAINT CK_DongHo_TrangThai CHECK (TrangThai IN (0,1)),
    CONSTRAINT CK_DongHo_GioiTinh  CHECK (GioiTinh IS NULL OR GioiTinh IN (N'Nam', N'Nữ', N'Unisex'))
);
GO

CREATE TABLE HinhAnh (
    MaAnh    INT IDENTITY(1,1) PRIMARY KEY,
    MaDH     INT NOT NULL,
    DuongDan NVARCHAR(255) NOT NULL,
    ThuTu    INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_HinhAnh_DongHo FOREIGN KEY (MaDH) REFERENCES DongHo(MaDH) ON DELETE CASCADE
);
GO

CREATE TABLE DonHang (
    MaDon              INT IDENTITY(1,1) PRIMARY KEY,
    MaKH               INT NOT NULL,
    NgayDat            DATETIME NOT NULL DEFAULT GETDATE(),
    TenNguoiNhan       NVARCHAR(100) NOT NULL,
    SDTNhan            VARCHAR(15)   NOT NULL,
    DiaChiGiao         NVARCHAR(255) NOT NULL,
    GhiChu             NVARCHAR(MAX) NULL,
    TongTien           DECIMAL(18,0) NOT NULL,
    TrangThaiThanhToan INT NOT NULL DEFAULT 0,
    TrangThai          INT NOT NULL DEFAULT 0,
    MaNVXuLy           INT NULL,
    CONSTRAINT FK_DonHang_KhachHang FOREIGN KEY (MaKH)     REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_DonHang_NhanVien  FOREIGN KEY (MaNVXuLy) REFERENCES NhanVien(MaNV),
    CONSTRAINT CK_DonHang_TongTien  CHECK (TongTien >= 0),
    CONSTRAINT CK_DonHang_TrangThai CHECK (TrangThai IN (0,1,2,3)),
    CONSTRAINT CK_DonHang_ThanhToan CHECK (TrangThaiThanhToan IN (0,1))
);
GO

CREATE TABLE ChiTietDonHang (
    MaDon   INT NOT NULL,
    MaDH    INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia  DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaDon, MaDH),
    CONSTRAINT FK_CTDH_DonHang FOREIGN KEY (MaDon) REFERENCES DonHang(MaDon),
    CONSTRAINT FK_CTDH_DongHo  FOREIGN KEY (MaDH)  REFERENCES DongHo(MaDH),
    CONSTRAINT CK_CTDH_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTDH_DonGia  CHECK (DonGia >= 0)
);
GO

-- Chạy file này trong SSMS (sau khi đã chạy script QuanLyShopDongHo.sql của nhóm).
-- Tạo bảng TaiKhoan phục vụ đăng nhập + phân quyền (Admin / KhachHang) và 1 tài khoản admin mặc định.
IF OBJECT_ID('dbo.TaiKhoan', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan (
        MaTK         INT IDENTITY(1,1) CONSTRAINT PK_TaiKhoan PRIMARY KEY,
        TenDangNhap  NVARCHAR(50)  NOT NULL CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE,
        MatKhauHash  NVARCHAR(200) NOT NULL,                    -- PBKDF2$lặp$salt$hash (không lưu mật khẩu thô)
        HoTen        NVARCHAR(100) NOT NULL,
        Email        NVARCHAR(100) NULL,
        VaiTro       NVARCHAR(20)  NOT NULL 
                     CONSTRAINT DF_TaiKhoan_VaiTro DEFAULT N'KhachHang'
                     CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Admin', N'KhachHang')),
        TrangThai    INT           NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT 1,  -- 1: hoạt động, 0: khóa
        NgayTao      DATETIME      NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT GETDATE()
    );
END
GO

-- Tài khoản admin mặc định:  admin / Admin@123   (ĐỔI MẬT KHẨU TRƯỚC KHI DEPLOY)
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = N'admin')
    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhauHash, HoTen, Email, VaiTro)
    VALUES (N'admin', N'PBKDF2$210000$2xo7Vo6XmFZDO1O0R2qoDg==$29xk5BKce50P8j8nvz2ON4b8OsumlfXJNnG33I0rfzU=', N'Quản trị viên', N'admin@chrono.vn', N'Admin');
GO
-- Muốn cấp quyền admin cho một tài khoản đã đăng ký:
-- UPDATE dbo.TaiKhoan SET VaiTro = N'Admin' WHERE TenDangNhap = N'ten_dang_nhap';

INSERT INTO ThuongHieu (TenTH, MoTa) VALUES
 (N'Casio',  N'Thương hiệu Nhật Bản, bền và giá dễ tiếp cận'),
 (N'Rolex',  N'Thương hiệu đồng hồ cao cấp Thụy Sĩ'),
 (N'Orient', N'Đồng hồ cơ Nhật Bản giá hợp lý'),
 (N'Seiko',  N'Thương hiệu Nhật Bản nổi tiếng với dòng Seiko 5'),
 (N'Citizen',N'Thương hiệu Nhật Bản, công nghệ Eco-Drive');

INSERT INTO LoaiMay (TenLM, MoTa) VALUES
 (N'Quartz',    N'Máy pin, chính xác, giá mềm'),
 (N'Automatic', N'Máy cơ tự lên cót bằng chuyển động cổ tay'),
 (N'Eco-Drive', N'Máy năng lượng ánh sáng, không cần thay pin');

INSERT INTO NhanVien (HoTen, Email, MatKhauHash, VaiTro) VALUES
 (N'Quản trị viên', 'admin@shop.vn', '123456', N'Admin');

INSERT INTO KhachHang (HoTen, Email, MatKhauHash, DienThoai, DiaChi) VALUES
 (N'Nguyễn Văn An', 'an@example.com',   '123456', '0901234567', N'12 Lê Lợi, Q.1, TP.HCM'),
 (N'Trần Thị Bình', 'binh@example.com', '123456', '0912345678', N'45 Nguyễn Huệ, Q.1, TP.HCM');

INSERT INTO DongHo (TenDH, MaTH, MaLM, GiaBan, GiaKhuyenMai, SoLuongTon, AnhBia,
                    ChatLieuDay, Kinh, GioiTinh, DuongKinh, ChongNuoc, BaoHanh, MoTa) VALUES
 (N'Casio G-Shock GA-2100',     1, 1,   3200000, NULL,     24, 'casio-ga2100.jpg', 
    N'Dây cao su',   N'Kính khoáng',  N'Nam',  45.4, 20, 12, N'Dữ liệu mẫu'),
 (N'Casio MTP-1374D',           1, 1,   2100000, NULL,     40, 'casio-mtp1374.jpg', 
    N'Dây kim loại', N'Kính khoáng',  N'Nam',  43.0,  5, 12, N'Dữ liệu mẫu'),
 (N'Orient Bambino Automatic',  3, 2,   5900000, 5400000,  11, 'orient-bambino.jpg', 
    N'Dây da',       N'Kính khoáng',  N'Nam',  40.5,  3, 12, N'Dữ liệu mẫu'),
 (N'Seiko 5 Sports Automatic',  4, 2,   6500000, NULL,     15, 'seiko5-sports.jpg', 
    N'Dây kim loại', N'Kính Hardlex', N'Nam',  42.5, 10, 12, N'Dữ liệu mẫu'),
 (N'Citizen Eco-Drive Titanium',5, 3,   7800000, NULL,      7, 'citizen-ecodrive.jpg', 
    N'Dây kim loại', N'Kính Sapphire',N'Nam',  40.0, 10, 24, N'Dữ liệu mẫu'),
 (N'Rolex Submariner Date',     2, 2, 285000000, NULL,      2, 'rolex-submariner.jpg', 
    N'Dây kim loại', N'Kính Sapphire',N'Nam',  41.0, 30, 60, N'Dữ liệu mẫu'),
 (N'Casio Baby-G BGA-290',      1, 1,   2800000, 2500000,  18, 'casio-babyg.jpg', 
    N'Dây cao su',   N'Kính khoáng',  N'Nữ',   42.0, 10, 12, N'Dữ liệu mẫu');

INSERT INTO HinhAnh (MaDH, DuongDan, ThuTu) VALUES
 (1, 'casio-ga2100-1.jpg', 1),
 (1, 'casio-ga2100-2.jpg', 2),
 (3, 'orient-bambino-1.jpg', 1);

INSERT INTO DonHang (MaKH, NgayDat, TenNguoiNhan, SDTNhan, DiaChiGiao, TongTien,
                     TrangThaiThanhToan, TrangThai) VALUES
 (1, GETDATE(),               N'Nguyễn Văn An',  '0901234567', N'12 Lê Lợi, Q.1, TP.HCM',     8600000, 0, 0),
 (2, DATEADD(DAY, -3, GETDATE()), N'Trần Thị Bình', '0912345678', N'45 Nguyễn Huệ, Q.1, TP.HCM', 7800000, 1, 2);

INSERT INTO ChiTietDonHang (MaDon, MaDH, SoLuong, DonGia) VALUES
 (1, 1, 1, 3200000),
 (1, 3, 1, 5400000),
 (2, 5, 1, 7800000);
GO


/* ============================================================================
   DonHang.sql - Đặt hàng + Đánh giá
   Chạy SAU script QuanLyShopDongHo.sql của nhóm. Chạy lại nhiều lần không sao.
   - Bổ sung cột cho DonHang (người nhận, địa chỉ...) và ChiTietDonHang (DonGia)
   - Tạo bảng DanhGia (1 tài khoản đánh giá 1 đồng hồ 1 lần, đánh giá lại thì ghi đè)
   - Quy ước TrangThai: 0 Chờ xử lý, 1 Đang giao, 2 Đã giao, 3 Đã hủy (khớp trang thống kê)
   ============================================================================ */
USE QuanLyShopDongHo;
GO

IF COL_LENGTH('dbo.DonHang', 'MaTK')        IS NULL ALTER TABLE dbo.DonHang ADD MaTK INT NULL;
IF COL_LENGTH('dbo.DonHang', 'HoTenNhan')   IS NULL ALTER TABLE dbo.DonHang ADD HoTenNhan NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.DonHang', 'SoDienThoai') IS NULL ALTER TABLE dbo.DonHang ADD SoDienThoai NVARCHAR(20) NULL;
IF COL_LENGTH('dbo.DonHang', 'DiaChi')      IS NULL ALTER TABLE dbo.DonHang ADD DiaChi NVARCHAR(300) NULL;
IF COL_LENGTH('dbo.DonHang', 'GhiChu')      IS NULL ALTER TABLE dbo.DonHang ADD GhiChu NVARCHAR(500) NULL;
IF COL_LENGTH('dbo.DonHang', 'PhuongThucTT') IS NULL ALTER TABLE dbo.DonHang ADD PhuongThucTT NVARCHAR(10) NULL;   -- COD | CK
IF COL_LENGTH('dbo.ChiTietDonHang', 'DonGia') IS NULL 
    ALTER TABLE dbo.ChiTietDonHang ADD DonGia DECIMAL(18,0) NOT NULL CONSTRAINT DF_CTDH_DonGia DEFAULT 0;   -- giá lúc đặt
GO

IF OBJECT_ID('dbo.DanhGia', 'U') IS NULL
    CREATE TABLE dbo.DanhGia (
        MaDG    INT IDENTITY(1,1) CONSTRAINT PK_DanhGia PRIMARY KEY,
        MaDH    INT NOT NULL CONSTRAINT FK_DanhGia_DongHo   FOREIGN KEY REFERENCES dbo.DongHo(MaDH)   ON DELETE CASCADE,
        MaTK    INT NOT NULL CONSTRAINT FK_DanhGia_TaiKhoan FOREIGN KEY REFERENCES dbo.TaiKhoan(MaTK) ON DELETE CASCADE,
        SoSao   INT NOT NULL CONSTRAINT CK_DanhGia_SoSao CHECK (SoSao BETWEEN 1 AND 5),
        NoiDung NVARCHAR(1000) NULL,
        NgayTao DATETIME NOT NULL CONSTRAINT DF_DanhGia_NgayTao DEFAULT GETDATE(),
        CONSTRAINT UQ_DanhGia UNIQUE (MaDH, MaTK)
    );
GO

-- KIỂM TRA: nếu truy vấn này trả về dòng nào thì đó là cột BẮT BUỘC mà code đặt hàng chưa điền 
-- (script của nhóm có thêm cột khác) -> gửi kết quả cho người viết code để bổ sung.
SELECT t.name AS Bang, c.name AS CotBatBuoc
FROM sys.columns c JOIN sys.tables t ON t.object_id = c.object_id
WHERE t.name IN ('DonHang', 'ChiTietDonHang')
  AND c.is_nullable = 0 AND c.is_identity = 0 AND c.is_computed = 0 AND c.default_object_id = 0
  AND c.name NOT IN ('MaDon', 'NgayDat', 'TongTien', 'TrangThai', 'MaDH', 'SoLuong', 'DonGia');
GO


/* ============================================================================
   DuLieuMau.sql  -  Bổ sung dữ liệu cho QuanLyShopDongHo
   - Thêm 3 thương hiệu (Tissot, Fossil, Daniel Wellington) và 19 đồng hồ mới (tổng 26 mẫu)
   - Gắn ảnh .svg cho cả 7 mẫu cũ và 19 mẫu mới, thêm 2 ảnh phụ cho mỗi mẫu (cận cảnh, mặt sau)
   - Viết lại mô tả của 7 mẫu cũ (đang là "Dữ liệu mẫu")
   - Chạy được nhiều lần (không bị trùng): chạy SAU script QuanLyShopDongHo.sql của nhóm.
   - Không đổi cấu trúc bảng. Giá và thông số chỉ mang tính minh họa cho đồ án.
   ============================================================================ */
USE QuanLyShopDongHo;
GO

-- 1. Thương hiệu mới
INSERT INTO ThuongHieu (TenTH, MoTa)
SELECT v.TenTH, v.MoTa 
FROM (VALUES 
 (N'Tissot',            N'Thương hiệu Thụy Sĩ thuộc Swatch Group, nổi tiếng với dòng máy cơ Powermatic 80'),
 (N'Fossil',            N'Thương hiệu thời trang của Mỹ, đồng hồ quartz kiểu dáng hiện đại, giá dễ tiếp cận'),
 (N'Daniel Wellington', N'Thương hiệu Thụy Điển theo phong cách tối giản, dây thay nhanh không cần dụng cụ')
) v(TenTH, MoTa)
WHERE NOT EXISTS (SELECT 1 FROM ThuongHieu t WHERE t.TenTH = v.TenTH);
GO

-- 2. Đồng hồ mới (tra MaTH, MaLM theo tên nên không phụ thuộc số thứ tự ID)
INSERT INTO DongHo (TenDH, MaTH, MaLM, GiaBan, GiaKhuyenMai, SoLuongTon, AnhBia,
                    ChatLieuDay, Kinh, GioiTinh, DuongKinh, ChongNuoc, BaoHanh, MoTa)
SELECT v.TenDH, th.MaTH, lm.MaLM, v.GiaBan, v.GiaKM, v.Ton, v.Anh, 
       v.ChatLieu, v.Kinh, v.GT, v.DK, v.CN, v.BH, v.MoTa
FROM (VALUES
 (N'Casio A168WA', N'Casio', N'Quartz', 1350000, 1190000, 35, N'casio-a168wa.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Unisex', 36.8, 3, 12, 
  N'Mẫu đồng hồ điện tử phong cách retro, màn hình LCD có đèn nền, báo thức và bấm giờ. Nhẹ, bền, dễ phối đồ.'),
 (N'Casio G-Shock DW-5600E-1V', N'Casio', N'Quartz', 2650000, NULL, 28, N'casio-dw5600.svg', 
  N'Dây cao su', N'Kính khoáng', N'Nam', 42.8, 20, 12, 
  N'Thiết kế vuông kinh điển của dòng G-Shock, chống sốc, chống nước 200m, đèn nền LED và bấm giờ thể thao.'),
 (N'Casio G-Shock GA-B2100-1A1', N'Casio', N'Quartz', 4890000, 4390000, 14, N'casio-gab2100.svg', 
  N'Dây cao su', N'Kính khoáng', N'Nam', 45.4, 20, 12, 
  N'Phiên bản vỏ Carbon Core Guard mỏng nhẹ, dùng pin năng lượng mặt trời, kết nối Bluetooth với điện thoại.'),
 (N'Casio LTP-1183', N'Casio', N'Quartz', 1090000, NULL, 30, N'casio-ltp1183.svg', 
  N'Dây da', N'Kính khoáng', N'Nữ', 33.0, 3, 12, 
  N'Đồng hồ nữ mặt tròn nhỏ gọn, dây da mềm, phù hợp đi làm và đi học. Pin dùng khoảng 3 năm.'),
 (N'Casio Edifice EFB-710D', N'Casio', N'Quartz', 5290000, 4790000, 9, N'casio-edifice.svg', 
  N'Dây kim loại', N'Kính Sapphire', N'Nam', 44.0, 10, 12, 
  N'Dòng Edifice lấy cảm hứng từ xe đua, mặt số 3 kim phụ bấm giờ chronograph, kính Sapphire chống trầy.'),
 (N'Orient Mako II', N'Orient', N'Automatic', 6290000, 5690000, 12, N'orient-mako2.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Nam', 41.5, 20, 12, 
  N'Đồng hồ lặn máy cơ tự lên cót, vành bezel xoay một chiều, chống nước 200m, dạ quang rõ ở nơi thiếu sáng.'),
 (N'Orient Sun & Moon', N'Orient', N'Automatic', 7490000, NULL, 8, N'orient-sunmoon.svg', 
  N'Dây da', N'Kính khoáng', N'Nam', 42.5, 5, 12, 
  N'Mặt số hiển thị ngày đêm đặc trưng, máy cơ tự lên cót, trữ cót khoảng 40 giờ. Phong cách cổ điển lịch lãm.'),
 (N'Seiko Presage Cocktail Time SRPB43', N'Seiko', N'Automatic', 12900000, 11900000, 6, N'seiko-presage-cocktail.svg', 
  N'Dây da', N'Kính Hardlex', N'Nam', 40.5, 5, 12, 
  N'Mặt số xanh sunray lấy cảm hứng từ ly cocktail, máy cơ 4R35 tự lên cót, thiết kế dress watch thanh lịch.'),
 (N'Seiko Prospex Turtle SRPE93', N'Seiko', N'Automatic', 12500000, NULL, 5, N'seiko-prospex-turtle.svg', 
  N'Dây cao su', N'Kính Hardlex', N'Nam', 45.0, 20, 12, 
  N'Đồng hồ lặn dáng vỏ rùa nổi tiếng, chống nước 200m, vành xoay một chiều, dây cao su mềm ôm tay.'),
 (N'Citizen Promaster Diver BN0150', N'Citizen', N'Eco-Drive', 8290000, 7490000, 10, N'citizen-promaster-diver.svg', 
  N'Dây cao su', N'Kính khoáng', N'Nam', 44.0, 20, 24, 
  N'Đồng hồ lặn dùng năng lượng ánh sáng Eco-Drive, không cần thay pin, chống nước 200m, bezel xoay một chiều.'),
 (N'Citizen Eco-Drive Elegant (nữ)', N'Citizen', N'Eco-Drive', 5990000, 5390000, 13, N'citizen-eco-nu.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Nữ', 29.0, 5, 24, 
  N'Đồng hồ nữ vỏ vàng hồng, mặt số champagne, dùng năng lượng ánh sáng nên không phải thay pin.'),
 (N'Tissot PRX Powermatic 80', N'Tissot', N'Automatic', 17900000, NULL, 6, N'tissot-prx.svg', 
  N'Dây kim loại', N'Kính Sapphire', N'Nam', 40.0, 10, 24, 
  N'Thiết kế thập niên 70 với dây kim loại liền vỏ, máy Powermatic 80 trữ cót 80 giờ, kính Sapphire.'),
 (N'Tissot Everytime 40mm', N'Tissot', N'Quartz', 6590000, 5990000, 11, N'tissot-everytime.svg', 
  N'Dây da', N'Kính Sapphire', N'Nam', 40.0, 3, 24, 
  N'Đồng hồ quartz Thụy Sĩ mặt trắng tối giản, có lịch ngày, dây da đen, dùng được hằng ngày từ đi làm đến dự tiệc.'),
 (N'Tissot Le Locle Powermatic 80', N'Tissot', N'Automatic', 18900000, 17900000, 4, N'tissot-lelocle.svg', 
  N'Dây da', N'Kính Sapphire', N'Nam', 39.3, 3, 24, 
  N'Dòng dress watch cổ điển lấy tên từ thành phố Le Locle, mặt số vân guilloché, máy cơ trữ cót 80 giờ.'),
 (N'Fossil Grant Chronograph', N'Fossil', N'Quartz', 3990000, 2990000, 20, N'fossil-grant.svg', 
  N'Dây da', N'Kính khoáng', N'Nam', 44.0, 5, 24, 
  N'Đồng hồ chronograph phong cách thời trang, mặt số 3 kim phụ, dây da nâu, hợp trang phục smart casual.'),
 (N'Fossil Jacqueline (nữ)', N'Fossil', N'Quartz', 2890000, 2390000, 22, N'fossil-jacqueline.svg', 
  N'Dây da', N'Kính khoáng', N'Nữ', 36.0, 3, 24, 
  N'Đồng hồ nữ vỏ vàng hồng, dây da sáng màu, mặt số trắng nhẹ nhàng, phù hợp phong cách thanh lịch.'),
 (N'Daniel Wellington Classic 40mm', N'Daniel Wellington', N'Quartz', 3990000, 3290000, 25, N'dw-classic-40.svg', 
  N'Dây da', N'Kính khoáng', N'Unisex', 40.0, 3, 24, 
  N'Mặt số trắng tối giản, vỏ vàng hồng, dây da đen thay nhanh không cần dụng cụ. Kiểu dáng unisex.'),
 (N'Daniel Wellington Classic Petite 32mm', N'Daniel Wellington', N'Quartz', 3690000, NULL, 18, N'dw-petite-32.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Nữ', 32.0, 3, 24, 
  N'Phiên bản nhỏ 32mm dây lưới kim loại màu vàng hồng, mỏng nhẹ, phù hợp cổ tay nhỏ.'),
 (N'Rolex Oyster Perpetual 41', N'Rolex', N'Automatic', 169000000, NULL, 1, N'rolex-op41.svg', 
  N'Dây kim loại', N'Kính Sapphire', N'Nam', 41.0, 10, 60, 
  N'Mẫu Oyster Perpetual không lịch, vỏ thép Oystersteel, mặt số xanh, máy cơ tự lên cót chuẩn chronometer, bảo hành 5 năm.')
) v(TenDH, TenTH, TenLM, GiaBan, GiaKM, Ton, Anh, ChatLieu, Kinh, GT, DK, CN, BH, MoTa)
JOIN ThuongHieu th ON th.TenTH = v.TenTH
JOIN LoaiMay    lm ON lm.TenLM = v.TenLM
WHERE NOT EXISTS (SELECT 1 FROM DongHo d WHERE d.TenDH = v.TenDH);
GO

-- 3. Ảnh bìa của 7 mẫu cũ: đổi .jpg -> .svg (chỉ đúng 7 tên trong script gốc)
UPDATE DongHo SET AnhBia = REPLACE(AnhBia, N'.jpg', N'.svg')
WHERE AnhBia IN (N'casio-ga2100.jpg', N'casio-mtp1374.jpg', N'orient-bambino.jpg', N'seiko5-sports.jpg', 
                 N'citizen-ecodrive.jpg', N'rolex-submariner.jpg', N'casio-babyg.jpg');
GO

-- 4. Mô tả cho 7 mẫu cũ (chỉ sửa dòng còn là "Dữ liệu mẫu")
UPDATE d SET d.MoTa = v.MoTa
FROM DongHo d
JOIN (VALUES 
 (N'Casio G-Shock GA-2100', N'Thiết kế bát giác mỏng nhẹ được gọi là "CasiOak", vỏ nhựa chống sốc, mặt số analog kết hợp màn hình điện tử, chống nước 200m.'),
 (N'Casio MTP-1374D', N'Đồng hồ nam dây kim loại mặt trắng, có lịch ngày, kiểu dáng công sở gọn gàng, pin dùng khoảng 3 năm.'),
 (N'Orient Bambino Automatic', N'Dress watch mặt kính vòm, máy cơ tự lên cót, dây da nâu cổ điển. Lựa chọn quen thuộc cho người mới chơi đồng hồ cơ.'),
 (N'Seiko 5 Sports Automatic', N'Dòng Seiko 5 Sports bền bỉ, máy cơ tự lên cót có lịch ngày, dây kim loại, phù hợp dùng hằng ngày.'),
 (N'Citizen Eco-Drive Titanium', N'Vỏ và dây titanium nhẹ, chống dị ứng, dùng năng lượng ánh sáng Eco-Drive nên không cần thay pin.'),
 (N'Rolex Submariner Date', N'Đồng hồ lặn biểu tượng của Rolex, vỏ thép Oystersteel, bezel xoay một chiều, chống nước 300m, kính Sapphire.'),
 (N'Casio Baby-G BGA-290', N'Phiên bản G-Shock dành cho nữ, màu hồng nổi bật, chống sốc, chống nước 100m, có đèn nền và bấm giờ.')
) v(TenDH, MoTa) ON v.TenDH = d.TenDH
WHERE d.MoTa = N'Dữ liệu mẫu';
GO

-- 5. Ảnh phụ: mỗi mẫu có 2 ảnh (slug-1.svg cận cảnh mặt số, slug-2.svg mặt sau)
DELETE FROM HinhAnh WHERE DuongDan IN (N'casio-ga2100-1.jpg', N'casio-ga2100-2.jpg', N'orient-bambino-1.jpg');
GO
INSERT INTO HinhAnh (MaDH, DuongDan, ThuTu)
SELECT d.MaDH, REPLACE(d.AnhBia, N'.svg', N'-' + CAST(n.ThuTu AS NVARCHAR(2)) + N'.svg'), n.ThuTu
FROM DongHo d
CROSS JOIN (VALUES (1), (2)) n(ThuTu)
WHERE d.AnhBia LIKE N'%.svg' 
  AND NOT EXISTS (SELECT 1 FROM HinhAnh h WHERE h.MaDH = d.MaDH AND h.ThuTu = n.ThuTu);
GO

-- Kiểm tra nhanh
SELECT th.TenTH, COUNT(*) AS SoMau FROM DongHo d JOIN ThuongHieu th ON th.MaTH = d.MaTH GROUP BY th.TenTH ORDER BY SoMau DESC;
SELECT COUNT(*) AS TongDongHo FROM DongHo;
GO


/* ============================================================================
   DuLieuThem.sql - Thêm 3 thương hiệu (Hamilton, Longines, Bulova) và 18 đồng hồ nữa
   Chạy SAU DuLieuMau.sql. Chạy lại nhiều lần không bị trùng. Giá và thông số chỉ mang tính minh họa.
   Ảnh: wwwroot/images/products/{slug}.svg (+ -1, -2). Muốn dùng ảnh thật: UPDATE DongHo SET AnhBia = N'https://...'
   ============================================================================ */
USE QuanLyShopDongHo;
GO

INSERT INTO ThuongHieu (TenTH, MoTa)
SELECT v.TenTH, v.MoTa 
FROM (VALUES 
 (N'Hamilton', N'Thương hiệu Thụy Sĩ gốc Mỹ, nổi tiếng với dòng Khaki Field phong cách quân đội'),
 (N'Longines', N'Thương hiệu Thụy Sĩ lâu đời (thành lập 1832), biểu tượng là chiếc đồng hồ cánh cung và đôi cánh'),
 (N'Bulova', N'Thương hiệu Mỹ thành lập năm 1875, đồng hồ cổ điển giá dễ tiếp cận')
) v(TenTH, MoTa)
WHERE NOT EXISTS (SELECT 1 FROM ThuongHieu t WHERE t.TenTH = v.TenTH);
GO

INSERT INTO DongHo (TenDH, MaTH, MaLM, GiaBan, GiaKhuyenMai, SoLuongTon, AnhBia,
                    ChatLieuDay, Kinh, GioiTinh, DuongKinh, ChongNuoc, BaoHanh, MoTa)
SELECT v.TenDH, th.MaTH, lm.MaLM, v.GiaBan, v.GiaKM, v.Ton, v.Anh, 
       v.ChatLieu, v.Kinh, v.GT, v.DK, v.CN, v.BH, v.MoTa
FROM (VALUES
 (N'Hamilton Khaki Field Mechanical 38mm', N'Hamilton', N'Automatic', 19500000, 18500000, 7, N'hamilton-khaki-field.svg', 
  N'Dây vải', N'Kính Sapphire', N'Nam', 38, 5, 24, 
  N'Phong cách đồng hồ quân đội Mỹ, mặt số đen số Ả Rập rõ ràng, dây vải NATO xanh rêu. Máy cơ lên cót tay, trữ cót khoảng 80 giờ.'),
 (N'Hamilton Khaki Field Quartz 38mm', N'Hamilton', N'Quartz', 9900000, NULL, 9, N'hamilton-khaki-quartz.svg', 
  N'Dây da', N'Kính Sapphire', N'Nam', 38, 10, 24, 
  N'Phiên bản quartz của dòng Khaki Field: mặt kem cổ điển, kính Sapphire, bền và chính xác, không cần lên cót.'),
 (N'Longines Conquest Classic 41mm', N'Longines', N'Automatic', 38900000, 36900000, 4, N'longines-conquest-classic.svg', 
  N'Dây da', N'Kính Sapphire', N'Nam', 41, 3, 24, 
  N'Dress watch Thụy Sĩ mặt xanh navy, kim dạ quang, đáy kính trong nhìn thấy bộ máy tự lên cót.'),
 (N'Longines DolceVita (nữ)', N'Longines', N'Quartz', 29500000, NULL, 3, N'longines-dolcevita.svg', 
  N'Dây da', N'Kính Sapphire', N'Nữ', 23, 3, 24, 
  N'Đồng hồ nữ dáng chữ nhật thanh lịch, vỏ vàng hồng, mặt ngọc trai. Phù hợp làm quà tặng.'),
 (N'Bulova Classic Automatic', N'Bulova', N'Automatic', 9800000, 8900000, 8, N'bulova-classic-automatic.svg', 
  N'Dây da', N'Kính khoáng', N'Nam', 41, 3, 24, 
  N'Mặt số kem vỏ vàng, máy cơ tự lên cót, kiểu dáng cổ điển giá dễ tiếp cận.'),
 (N'Bulova Marine Star Chronograph', N'Bulova', N'Quartz', 8500000, 7700000, 10, N'bulova-marine-star.svg', 
  N'Dây cao su', N'Kính khoáng', N'Nam', 43, 10, 24, 
  N'Chronograph thể thao mặt xanh đậm, chống nước 100m, 3 kim phụ bấm giờ.'),
 (N'Bulova Crystal Collection (nữ)', N'Bulova', N'Quartz', 7900000, 6900000, 12, N'bulova-crystal-nu.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Nữ', 32, 3, 24, 
  N'Đồng hồ nữ mạ vàng, viền đính đá nhỏ quanh mặt số, dây kim loại mềm, sáng và nổi bật.'),
 (N'Casio G-Shock GM-2100-1A', N'Casio', N'Quartz', 5490000, 4990000, 16, N'casio-gm2100.svg', 
  N'Dây cao su', N'Kính khoáng', N'Nam', 44.4, 20, 12, 
  N'Bản vỏ thép không gỉ viền kim loại của GA-2100, mỏng nhẹ, chống sốc, chống nước 200m.'),
 (N'Casio Vintage A700WMG-9A', N'Casio', N'Quartz', 2490000, NULL, 20, N'casio-a700wmg.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Unisex', 36.8, 3, 12, 
  N'Mẫu retro màn hình điện tử màu vàng, đèn nền, báo thức, bấm giờ. Nhỏ gọn, dễ phối đồ.'),
 (N'Casio MTP-1302D-7A1', N'Casio', N'Quartz', 1590000, 1390000, 26, N'casio-mtp1302.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Nam', 38.5, 5, 12, 
  N'Đồng hồ công sở mặt trắng 3 kim có lịch ngày, giá dễ tiếp cận, pin khoảng 3 năm.'),
 (N'Seiko 5 Sports Field SRPG', N'Seiko', N'Automatic', 8900000, 7900000, 9, N'seiko5-field.svg', 
  N'Dây vải', N'Kính Hardlex', N'Nam', 39.4, 10, 12, 
  N'Seiko 5 Sports kiểu field watch xanh quân đội, máy cơ 4R36 tự lên cót, lịch ngày thứ.'),
 (N'Citizen Tsuyosa Automatic', N'Citizen', N'Automatic', 10900000, 9900000, 7, N'citizen-tsuyosa.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Nam', 40, 5, 24, 
  N'Mặt số màu ngọc lam, máy cơ Calibre 8210, dây kim loại liền vỏ, phong cách trẻ trung.'),
 (N'Citizen Eco-Drive Chandler', N'Citizen', N'Eco-Drive', 6200000, 5600000, 13, N'citizen-chandler.svg', 
  N'Dây da', N'Kính khoáng', N'Nam', 42, 10, 24, 
  N'Phong cách quân đội Eco-Drive: không cần thay pin, dây da nâu, chống nước 100m.'),
 (N'Orient Kamasu', N'Orient', N'Automatic', 6790000, NULL, 11, N'orient-kamasu.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Nam', 41.8, 20, 12, 
  N'Đồng hồ lặn mặt xanh lục, vành xoay một chiều, chống nước 200m, máy cơ tự lên cót.'),
 (N'Tissot Gentleman Powermatic 80', N'Tissot', N'Automatic', 21900000, 20900000, 5, N'tissot-gentleman.svg', 
  N'Dây kim loại', N'Kính Sapphire', N'Nam', 40, 10, 24, 
  N'Mặt số xám xanh, máy Powermatic 80 trữ cót 80 giờ, kính Sapphire, chống nước 100m.'),
 (N'Fossil Neutra Chronograph', N'Fossil', N'Quartz', 3290000, 2790000, 19, N'fossil-neutra.svg', 
  N'Dây da', N'Kính khoáng', N'Nam', 44, 5, 24, 
  N'Chronograph vỏ vàng hồng dây da nâu, phong cách thời trang dễ phối đồ công sở.'),
 (N'Fossil Carlie Mini (nữ)', N'Fossil', N'Quartz', 2590000, 2190000, 21, N'fossil-carlie.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Nữ', 28, 3, 24, 
  N'Đồng hồ nữ nhỏ gọn 28mm dây lưới vàng hồng, hợp cổ tay nhỏ.'),
 (N'Daniel Wellington Iconic Link 36mm', N'Daniel Wellington', N'Quartz', 4590000, 3890000, 15, N'dw-iconic-link.svg', 
  N'Dây kim loại', N'Kính khoáng', N'Unisex', 36, 3, 24, 
  N'Dây kim loại dạng mắt xích, mặt trắng tối giản, kiểu dáng unisex.')
) v(TenDH, TenTH, TenLM, GiaBan, GiaKM, Ton, Anh, ChatLieu, Kinh, GT, DK, CN, BH, MoTa)
JOIN ThuongHieu th ON th.TenTH = v.TenTH
JOIN LoaiMay    lm ON lm.TenLM = v.TenLM
WHERE NOT EXISTS (SELECT 1 FROM DongHo d WHERE d.TenDH = v.TenDH);
GO

-- Ảnh phụ: -1 cận cảnh mặt số, -2 mặt sau (chỉ thêm cho mẫu chưa có)
INSERT INTO HinhAnh (MaDH, DuongDan, ThuTu)
SELECT d.MaDH, REPLACE(d.AnhBia, N'.svg', N'-' + CAST(n.ThuTu AS NVARCHAR(2)) + N'.svg'), n.ThuTu
FROM DongHo d
CROSS JOIN (VALUES (1), (2)) n(ThuTu)
WHERE d.AnhBia LIKE N'%.svg' 
  AND NOT EXISTS (SELECT 1 FROM HinhAnh h WHERE h.MaDH = d.MaDH AND h.ThuTu = n.ThuTu);
GO

SELECT COUNT(*) AS TongDongHo FROM DongHo;
GO


/* ============================================================================
   TinhNang.sql - Yêu thích, mã giảm giá, lịch sử đơn, phong cách đồng hồ
   Chạy SAU DonHang.sql. Chạy lại nhiều lần không sao.
   ============================================================================ */
USE QuanLyShopDongHo;
GO

-- 1) Phong cách của đồng hồ (admin sửa được trong form sản phẩm)
IF COL_LENGTH('dbo.DongHo', 'PhongCach') IS NULL ALTER TABLE dbo.DongHo ADD PhongCach NVARCHAR(20) NULL;
GO
-- Điền sẵn cho đồng hồ chưa có, theo quy tắc từ thông số. Chỉ là gợi ý ban đầu, sửa tay được.
UPDATE d SET PhongCach = CASE
    WHEN d.ChongNuoc >= 20 OR (d.ChongNuoc >= 10 AND (d.ChatLieuDay LIKE N'%cao su%' OR d.ChatLieuDay LIKE N'%vải%')) THEN N'Thể thao'
    WHEN d.GiaBan >= 20000000 THEN N'Sang trọng'
    WHEN d.GioiTinh = N'Nữ' OR t.TenTH IN (N'Fossil', N'Daniel Wellington') THEN N'Thời trang'
    ELSE N'Công sở' END
FROM dbo.DongHo d JOIN dbo.ThuongHieu t ON t.MaTH = d.MaTH
WHERE d.PhongCach IS NULL;
GO

-- 2) Yêu thích: mỗi tài khoản thích 1 đồng hồ tối đa 1 lần
IF OBJECT_ID('dbo.YeuThich', 'U') IS NULL
    CREATE TABLE dbo.YeuThich (
        MaTK     INT NOT NULL CONSTRAINT FK_YeuThich_TaiKhoan FOREIGN KEY REFERENCES dbo.TaiKhoan(MaTK) ON DELETE CASCADE,
        MaDH     INT NOT NULL CONSTRAINT FK_YeuThich_DongHo   FOREIGN KEY REFERENCES dbo.DongHo(MaDH)   ON DELETE CASCADE,
        NgayThem DATETIME NOT NULL CONSTRAINT DF_YeuThich_Ngay DEFAULT GETDATE(),
        CONSTRAINT PK_YeuThich PRIMARY KEY (MaTK, MaDH)
    );
GO

-- 3) Mã giảm giá. LoaiGiam: PT = giảm theo %, VND = giảm số tiền cố định. SoLuong = số lượt còn lại.
IF OBJECT_ID('dbo.MaGiamGia', 'U') IS NULL
    CREATE TABLE dbo.MaGiamGia (
        MaGG        INT IDENTITY(1,1) CONSTRAINT PK_MaGiamGia PRIMARY KEY,
        Ma          NVARCHAR(30) NOT NULL CONSTRAINT UQ_MaGiamGia_Ma UNIQUE,
        LoaiGiam    NVARCHAR(3)  NOT NULL CONSTRAINT CK_MaGiamGia_Loai CHECK (LoaiGiam IN (N'PT', N'VND')),
        GiaTri      DECIMAL(18,0) NOT NULL CONSTRAINT CK_MaGiamGia_GiaTri CHECK (GiaTri > 0),
        DonToiThieu DECIMAL(18,0) NOT NULL CONSTRAINT DF_MaGiamGia_Toi DEFAULT 0,
        SoLuong     INT NOT NULL CONSTRAINT DF_MaGiamGia_SL DEFAULT 0,
        HetHan      DATETIME NULL,
        TrangThai   INT NOT NULL CONSTRAINT DF_MaGiamGia_TT DEFAULT 1
    );
GO
INSERT INTO dbo.MaGiamGia (Ma, LoaiGiam, GiaTri, DonToiThieu, SoLuong, HetHan)
SELECT v.Ma, v.Loai, v.GiaTri, v.Toi, v.SL, DATEADD(YEAR, 1, GETDATE())
FROM (VALUES (N'CHRONO10', N'PT',  10, 1000000, 100),
             (N'GIAM200K', N'VND', 200000, 2000000, 50),
             (N'XINCHAO5', N'PT',  5, 0, 200)) v(Ma, Loai, GiaTri, Toi, SL)
WHERE NOT EXISTS (SELECT 1 FROM dbo.MaGiamGia g WHERE g.Ma = v.Ma);
GO

-- 4) Đơn hàng: mã đã dùng + số tiền giảm (TongTien là số tiền khách phải trả SAU khi giảm)
IF COL_LENGTH('dbo.DonHang', 'MaGiamGia') IS NULL ALTER TABLE dbo.DonHang ADD MaGiamGia NVARCHAR(30) NULL;
IF COL_LENGTH('dbo.DonHang', 'TienGiam')  IS NULL ALTER TABLE dbo.DonHang ADD TienGiam DECIMAL(18,0) NULL;
GO

-- 5) Lịch sử trạng thái đơn (để khách xem tiến trình)
IF OBJECT_ID('dbo.LichSuDon', 'U') IS NULL
    CREATE TABLE dbo.LichSuDon (
        MaLS      INT IDENTITY(1,1) CONSTRAINT PK_LichSuDon PRIMARY KEY,
        MaDon     INT NOT NULL CONSTRAINT FK_LichSuDon_DonHang FOREIGN KEY REFERENCES dbo.DonHang(MaDon) ON DELETE CASCADE,
        TrangThai INT NOT NULL,
        ThoiGian  DATETIME NOT NULL CONSTRAINT DF_LichSuDon_TG DEFAULT GETDATE()
    );
GO
-- Đơn cũ chưa có lịch sử: ghi 1 dòng theo trạng thái hiện tại
INSERT INTO dbo.LichSuDon (MaDon, TrangThai, ThoiGian)
SELECT o.MaDon, o.TrangThai, o.NgayDat FROM dbo.DonHang o
WHERE NOT EXISTS (SELECT 1 FROM dbo.LichSuDon l WHERE l.MaDon = o.MaDon);
GO