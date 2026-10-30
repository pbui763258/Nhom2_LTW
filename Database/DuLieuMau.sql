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

/* ============================================================================
   PHẦN 1: TẠO CẤU TRÚC BẢNG (GIỮ NGUYÊN IDENTITY, CHỈ GỘP VÀ DỌN BẢNG ĐƠN HÀNG)
   ============================================================================ */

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

-- Giữ nguyên KhachHang cũ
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

-- Giữ nguyên NhanVien cũ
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

-- Giữ nguyên TaiKhoan cũ (dùng cho đăng nhập Entity Framework)
CREATE TABLE dbo.TaiKhoan (
    MaTK         INT IDENTITY(1,1) CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    TenDangNhap  NVARCHAR(50)  NOT NULL CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE,
    MatKhauHash  NVARCHAR(200) NOT NULL, 
    HoTen        NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(100) NULL,
    VaiTro       NVARCHAR(20)  NOT NULL CONSTRAINT DF_TaiKhoan_VaiTro DEFAULT N'KhachHang',
    TrangThai    INT           NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT 1,
    NgayTao      DATETIME      NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT GETDATE(),
    CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Admin', N'KhachHang'))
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
    PhongCach    NVARCHAR(20)  NULL,
    TrangThai    INT NOT NULL DEFAULT 1,
    NgayTao      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_DongHo_ThuongHieu FOREIGN KEY (MaTH) REFERENCES ThuongHieu(MaTH),
    CONSTRAINT FK_DongHo_LoaiMay    FOREIGN KEY (MaLM) REFERENCES LoaiMay(MaLM),
    CONSTRAINT CK_DongHo_Gia CHECK (GiaBan >= 0 AND (GiaKhuyenMai IS NULL OR (GiaKhuyenMai > 0 AND GiaKhuyenMai <= GiaBan))),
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

CREATE TABLE dbo.YeuThich (
    MaTK     INT NOT NULL CONSTRAINT FK_YeuThich_TaiKhoan FOREIGN KEY REFERENCES dbo.TaiKhoan(MaTK) ON DELETE CASCADE,
    MaDH     INT NOT NULL CONSTRAINT FK_YeuThich_DongHo   FOREIGN KEY REFERENCES dbo.DongHo(MaDH)   ON DELETE CASCADE,
    NgayThem DATETIME NOT NULL CONSTRAINT DF_YeuThich_Ngay DEFAULT GETDATE(),
    CONSTRAINT PK_YeuThich PRIMARY KEY (MaTK, MaDH)
);
GO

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

-- BẢNG ĐƠN HÀNG: Đã được dọn dẹp sạch sẽ, khớp chính xác 100% với class DonHang.cs
CREATE TABLE DonHang (
    MaDon              INT IDENTITY(1,1) PRIMARY KEY,
    MaTK               INT NULL,                   -- Khớp với public int? MaTK trong C#
    NgayDat            DATETIME NOT NULL DEFAULT GETDATE(),
    HoTenNhan          NVARCHAR(100) NULL,         -- Khớp với public string? HoTenNhan
    SoDienThoai        VARCHAR(20)   NULL,         -- Khớp với public string? SoDienThoai
    DiaChi             NVARCHAR(300) NULL,         -- Khớp với public string? DiaChi
    GhiChu             NVARCHAR(500) NULL,         -- Khớp với public string? GhiChu
    PhuongThucTT       NVARCHAR(10)  NULL,         -- Khớp với public string? PhuongThucTT
    TongTien           DECIMAL(18,0) NOT NULL,
    MaGiamGia          NVARCHAR(30)  NULL,
    TienGiam           DECIMAL(18,0) NULL,
    TrangThaiThanhToan INT NOT NULL DEFAULT 0,
    TrangThai          INT NOT NULL DEFAULT 0,
    MaNVXuLy           INT NULL,
    
    CONSTRAINT FK_DonHang_TaiKhoan  FOREIGN KEY (MaTK)     REFERENCES dbo.TaiKhoan(MaTK),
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
    DonGia  DECIMAL(18,0) NOT NULL CONSTRAINT DF_CTDH_DonGia DEFAULT 0,
    PRIMARY KEY (MaDon, MaDH),
    CONSTRAINT FK_CTDH_DonHang FOREIGN KEY (MaDon) REFERENCES DonHang(MaDon),
    CONSTRAINT FK_CTDH_DongHo  FOREIGN KEY (MaDH)  REFERENCES DongHo(MaDH),
    CONSTRAINT CK_CTDH_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTDH_DonGia  CHECK (DonGia >= 0)
);
GO

CREATE TABLE dbo.LichSuDon (
    MaLS      INT IDENTITY(1,1) CONSTRAINT PK_LichSuDon PRIMARY KEY,
    MaDon     INT NOT NULL CONSTRAINT FK_LichSuDon_DonHang FOREIGN KEY REFERENCES dbo.DonHang(MaDon) ON DELETE CASCADE,
    TrangThai INT NOT NULL,
    ThoiGian  DATETIME NOT NULL CONSTRAINT DF_LichSuDon_TG DEFAULT GETDATE()
);
GO


/* ============================================================================
   PHẦN 2: THÊM DỮ LIỆU
   ============================================================================ */

-- 1. TÀI KHOẢN & NGƯỜI DÙNG CŨ
INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhauHash, HoTen, Email, VaiTro) VALUES
 (N'admin', N'PBKDF2$210000$2xo7Vo6XmFZDO1O0R2qoDg==$29xk5BKce50P8j8nvz2ON4b8OsumlfXJNnG33I0rfzU=', N'Quản trị viên', N'admin@chrono.vn', N'Admin'),
 (N'an@example.com', '123456', N'Nguyễn Văn An', 'an@example.com', N'KhachHang'),
 (N'binh@example.com', '123456', N'Trần Thị Bình', 'binh@example.com', N'KhachHang');

INSERT INTO NhanVien (HoTen, Email, MatKhauHash, VaiTro) 
VALUES (N'Quản trị viên', 'admin@shop.vn', '123456', N'Admin');

INSERT INTO KhachHang (HoTen, Email, MatKhauHash, DienThoai, DiaChi) VALUES
 (N'Nguyễn Văn An', 'an@example.com', '123456', '0901234567', N'12 Lê Lợi, Q.1, TP.HCM'),
 (N'Trần Thị Bình', 'binh@example.com', '123456', '0912345678', N'45 Nguyễn Huệ, Q.1, TP.HCM');

-- 2. LOẠI MÁY & THƯƠNG HIỆU
INSERT INTO LoaiMay (TenLM, MoTa) VALUES
 (N'Quartz',    N'Máy pin, chính xác, giá mềm'),
 (N'Automatic', N'Máy cơ tự lên cót bằng chuyển động cổ tay'),
 (N'Eco-Drive', N'Máy năng lượng ánh sáng, không cần thay pin');

INSERT INTO ThuongHieu (TenTH, MoTa) VALUES
 (N'Casio',             N'Thương hiệu Nhật Bản, bền và giá dễ tiếp cận'),
 (N'Rolex',             N'Thương hiệu đồng hồ cao cấp Thụy Sĩ'),
 (N'Orient',            N'Đồng hồ cơ Nhật Bản giá hợp lý'),
 (N'Seiko',             N'Thương hiệu Nhật Bản nổi tiếng với dòng Seiko 5'),
 (N'Citizen',           N'Thương hiệu Nhật Bản, công nghệ Eco-Drive'),
 (N'Tissot',            N'Thương hiệu Thụy Sĩ thuộc Swatch Group, nổi tiếng với dòng máy cơ Powermatic 80'),
 (N'Fossil',            N'Thương hiệu thời trang của Mỹ, đồng hồ quartz kiểu dáng hiện đại, giá dễ tiếp cận'),
 (N'Daniel Wellington', N'Thương hiệu Thụy Điển theo phong cách tối giản, dây thay nhanh không cần dụng cụ'),
 (N'Hamilton',          N'Thương hiệu Thụy Sĩ gốc Mỹ, nổi tiếng với dòng Khaki Field phong cách quân đội'),
 (N'Longines',          N'Thương hiệu Thụy Sĩ lâu đời (thành lập 1832), biểu tượng là chiếc đồng hồ cánh cung và đôi cánh'),
 (N'Bulova',            N'Thương hiệu Mỹ thành lập năm 1875, đồng hồ cổ điển giá dễ tiếp cận');

-- 3. ĐỒNG HỒ
INSERT INTO DongHo (TenDH, MaTH, MaLM, GiaBan, GiaKhuyenMai, SoLuongTon, AnhBia, ChatLieuDay, Kinh, GioiTinh, DuongKinh, ChongNuoc, BaoHanh, MoTa)
SELECT v.TenDH, th.MaTH, lm.MaLM, v.GiaBan, v.GiaKM, v.Ton, v.Anh, v.ChatLieu, v.Kinh, v.GT, v.DK, v.CN, v.BH, v.MoTa
FROM (VALUES
 (N'Casio G-Shock GA-2100', 'Casio', 'Quartz', 3200000, NULL, 24, 'casio-ga2100.svg', N'Dây cao su', N'Kính khoáng', N'Nam', 45.4, 20, 12, N'Thiết kế bát giác mỏng nhẹ được gọi là "CasiOak", vỏ nhựa chống sốc, mặt số analog kết hợp màn hình điện tử, chống nước 200m.'),
 (N'Casio MTP-1374D', 'Casio', 'Quartz', 2100000, NULL, 40, 'casio-mtp1374.svg', N'Dây kim loại', N'Kính khoáng', N'Nam', 43.0, 5, 12, N'Đồng hồ nam dây kim loại mặt trắng, có lịch ngày, kiểu dáng công sở gọn gàng, pin dùng khoảng 3 năm.'),
 (N'Orient Bambino Automatic', 'Orient', 'Automatic', 5900000, 5400000, 11, 'orient-bambino.svg', N'Dây da', N'Kính khoáng', N'Nam', 40.5, 3, 12, N'Dress watch mặt kính vòm, máy cơ tự lên cót, dây da nâu cổ điển. Lựa chọn quen thuộc cho người mới chơi đồng hồ cơ.'),
 (N'Seiko 5 Sports Automatic', 'Seiko', 'Automatic', 6500000, NULL, 15, 'seiko5-sports.svg', N'Dây kim loại', N'Kính Hardlex', N'Nam', 42.5, 10, 12, N'Dòng Seiko 5 Sports bền bỉ, máy cơ tự lên cót có lịch ngày, dây kim loại, phù hợp dùng hằng ngày.'),
 (N'Citizen Eco-Drive Titanium', 'Citizen', 'Eco-Drive', 7800000, NULL, 7, 'citizen-ecodrive.svg', N'Dây kim loại', N'Kính Sapphire', N'Nam', 40.0, 10, 24, N'Vỏ và dây titanium nhẹ, chống dị ứng, dùng năng lượng ánh sáng Eco-Drive nên không cần thay pin.'),
 (N'Rolex Submariner Date', 'Rolex', 'Automatic', 285000000, NULL, 2, 'rolex-submariner.svg', N'Dây kim loại', N'Kính Sapphire', N'Nam', 41.0, 30, 60, N'Đồng hồ lặn biểu tượng của Rolex, vỏ thép Oystersteel, bezel xoay một chiều, chống nước 300m, kính Sapphire.'),
 (N'Casio Baby-G BGA-290', 'Casio', 'Quartz', 2800000, 2500000, 18, 'casio-babyg.svg', N'Dây cao su', N'Kính khoáng', N'Nữ', 42.0, 10, 12, N'Phiên bản G-Shock dành cho nữ, màu hồng nổi bật, chống sốc, chống nước 100m, có đèn nền và bấm giờ.'),
 (N'Casio A168WA', 'Casio', 'Quartz', 1350000, 1190000, 35, 'casio-a168wa.svg', N'Dây kim loại', N'Kính khoáng', N'Unisex', 36.8, 3, 12, N'Mẫu đồng hồ điện tử phong cách retro, màn hình LCD có đèn nền, báo thức và bấm giờ. Nhẹ, bền, dễ phối đồ.'),
 (N'Casio G-Shock DW-5600E-1V', 'Casio', 'Quartz', 2650000, NULL, 28, 'casio-dw5600.svg', N'Dây cao su', N'Kính khoáng', N'Nam', 42.8, 20, 12, N'Thiết kế vuông kinh điển của dòng G-Shock, chống sốc, chống nước 200m, đèn nền LED và bấm giờ thể thao.'),
 (N'Casio G-Shock GA-B2100-1A1', 'Casio', 'Quartz', 4890000, 4390000, 14, 'casio-gab2100.svg', N'Dây cao su', N'Kính khoáng', N'Nam', 45.4, 20, 12, N'Phiên bản vỏ Carbon Core Guard mỏng nhẹ, dùng pin năng lượng mặt trời, kết nối Bluetooth với điện thoại.'),
 (N'Casio LTP-1183', 'Casio', 'Quartz', 1090000, NULL, 30, 'casio-ltp1183.svg', N'Dây da', N'Kính khoáng', N'Nữ', 33.0, 3, 12, N'Đồng hồ nữ mặt tròn nhỏ gọn, dây da mềm, phù hợp đi làm và đi học. Pin dùng khoảng 3 năm.'),
 (N'Casio Edifice EFB-710D', 'Casio', 'Quartz', 5290000, 4790000, 9, 'casio-edifice.svg', N'Dây kim loại', N'Kính Sapphire', N'Nam', 44.0, 10, 12, N'Dòng Edifice lấy cảm hứng từ xe đua, mặt số 3 kim phụ bấm giờ chronograph, kính Sapphire chống trầy.'),
 (N'Orient Mako II', 'Orient', 'Automatic', 6290000, 5690000, 12, 'orient-mako2.svg', N'Dây kim loại', N'Kính khoáng', N'Nam', 41.5, 20, 12, N'Đồng hồ lặn máy cơ tự lên cót, vành bezel xoay một chiều, chống nước 200m, dạ quang rõ ở nơi thiếu sáng.'),
 (N'Orient Sun & Moon', 'Orient', 'Automatic', 7490000, NULL, 8, 'orient-sunmoon.svg', N'Dây da', N'Kính khoáng', N'Nam', 42.5, 5, 12, N'Mặt số hiển thị ngày đêm đặc trưng, máy cơ tự lên cót, trữ cót khoảng 40 giờ. Phong cách cổ điển lịch lãm.'),
 (N'Seiko Presage Cocktail Time SRPB43', 'Seiko', 'Automatic', 12900000, 11900000, 6, 'seiko-presage-cocktail.svg', N'Dây da', N'Kính Hardlex', N'Nam', 40.5, 5, 12, N'Mặt số xanh sunray lấy cảm hứng từ ly cocktail, máy cơ 4R35 tự lên cót, thiết kế dress watch thanh lịch.'),
 (N'Seiko Prospex Turtle SRPE93', 'Seiko', 'Automatic', 12500000, NULL, 5, 'seiko-prospex-turtle.svg', N'Dây cao su', N'Kính Hardlex', N'Nam', 45.0, 20, 12, N'Đồng hồ lặn dáng vỏ rùa nổi tiếng, chống nước 200m, vành xoay một chiều, dây cao su mềm ôm tay.'),
 (N'Citizen Promaster Diver BN0150', 'Citizen', 'Eco-Drive', 8290000, 7490000, 10, 'citizen-promaster-diver.svg', N'Dây cao su', N'Kính khoáng', N'Nam', 44.0, 20, 24, N'Đồng hồ lặn dùng năng lượng ánh sáng Eco-Drive, không cần thay pin, chống nước 200m, bezel xoay một chiều.'),
 (N'Citizen Eco-Drive Elegant (nữ)', 'Citizen', 'Eco-Drive', 5990000, 5390000, 13, 'citizen-eco-nu.svg', N'Dây kim loại', N'Kính khoáng', N'Nữ', 29.0, 5, 24, N'Đồng hồ nữ vỏ vàng hồng, mặt số champagne, dùng năng lượng ánh sáng nên không phải thay pin.'),
 (N'Tissot PRX Powermatic 80', 'Tissot', 'Automatic', 17900000, NULL, 6, 'tissot-prx.svg', N'Dây kim loại', N'Kính Sapphire', N'Nam', 40.0, 10, 24, N'Thiết kế thập niên 70 với dây kim loại liền vỏ, máy Powermatic 80 trữ cót 80 giờ, kính Sapphire.'),
 (N'Tissot Everytime 40mm', 'Tissot', 'Quartz', 6590000, 5990000, 11, 'tissot-everytime.svg', N'Dây da', N'Kính Sapphire', N'Nam', 40.0, 3, 24, N'Đồng hồ quartz Thụy Sĩ mặt trắng tối giản, có lịch ngày, dây da đen, dùng được hằng ngày từ đi làm đến dự tiệc.'),
 (N'Tissot Le Locle Powermatic 80', 'Tissot', 'Automatic', 18900000, 17900000, 4, 'tissot-lelocle.svg', N'Dây da', N'Kính Sapphire', N'Nam', 39.3, 3, 24, N'Dòng dress watch cổ điển lấy tên từ thành phố Le Locle, mặt số vân guilloché, máy cơ trữ cót 80 giờ.'),
 (N'Fossil Grant Chronograph', 'Fossil', 'Quartz', 3990000, 2990000, 20, 'fossil-grant.svg', N'Dây da', N'Kính khoáng', N'Nam', 44.0, 5, 24, N'Đồng hồ chronograph phong cách thời trang, mặt số 3 kim phụ, dây da nâu, hợp trang phục smart casual.'),
 (N'Fossil Jacqueline (nữ)', 'Fossil', 'Quartz', 2890000, 2390000, 22, 'fossil-jacqueline.svg', N'Dây da', N'Kính khoáng', N'Nữ', 36.0, 3, 24, N'Đồng hồ nữ vỏ vàng hồng, dây da sáng màu, mặt số trắng nhẹ nhàng, phù hợp phong cách thanh lịch.'),
 (N'Daniel Wellington Classic 40mm', 'Daniel Wellington', 'Quartz', 3990000, 3290000, 25, 'dw-classic-40.svg', N'Dây da', N'Kính khoáng', N'Unisex', 40.0, 3, 24, N'Mặt số trắng tối giản, vỏ vàng hồng, dây da đen thay nhanh không cần dụng cụ. Kiểu dáng unisex.'),
 (N'Daniel Wellington Classic Petite 32mm', 'Daniel Wellington', 'Quartz', 3690000, NULL, 18, 'dw-petite-32.svg', N'Dây kim loại', N'Kính khoáng', N'Nữ', 32.0, 3, 24, N'Phiên bản nhỏ 32mm dây lưới kim loại màu vàng hồng, mỏng nhẹ, phù hợp cổ tay nhỏ.'),
 (N'Rolex Oyster Perpetual 41', 'Rolex', 'Automatic', 169000000, NULL, 1, 'rolex-op41.svg', N'Dây kim loại', N'Kính Sapphire', N'Nam', 41.0, 10, 60, N'Mẫu Oyster Perpetual không lịch, vỏ thép Oystersteel, mặt số xanh, máy cơ tự lên cót chuẩn chronometer, bảo hành 5 năm.'),
 (N'Hamilton Khaki Field Mechanical 38mm', 'Hamilton', 'Automatic', 19500000, 18500000, 7, 'hamilton-khaki-field.svg', N'Dây vải', N'Kính Sapphire', N'Nam', 38, 5, 24, N'Phong cách đồng hồ quân đội Mỹ, mặt số đen số Ả Rập rõ ràng, dây vải NATO xanh rêu. Máy cơ lên cót tay, trữ cót khoảng 80 giờ.'),
 (N'Hamilton Khaki Field Quartz 38mm', 'Hamilton', 'Quartz', 9900000, NULL, 9, 'hamilton-khaki-quartz.svg', N'Dây da', N'Kính Sapphire', N'Nam', 38, 10, 24, N'Phiên bản quartz của dòng Khaki Field: mặt kem cổ điển, kính Sapphire, bền và chính xác, không cần lên cót.'),
 (N'Longines Conquest Classic 41mm', 'Longines', 'Automatic', 38900000, 36900000, 4, 'longines-conquest-classic.svg', N'Dây da', N'Kính Sapphire', N'Nam', 41, 3, 24, N'Dress watch Thụy Sĩ mặt xanh navy, kim dạ quang, đáy kính trong nhìn thấy bộ máy tự lên cót.'),
 (N'Longines DolceVita (nữ)', 'Longines', 'Quartz', 29500000, NULL, 3, 'longines-dolcevita.svg', N'Dây da', N'Kính Sapphire', N'Nữ', 23, 3, 24, N'Đồng hồ nữ dáng chữ nhật thanh lịch, vỏ vàng hồng, mặt ngọc trai. Phù hợp làm quà tặng.'),
 (N'Bulova Classic Automatic', 'Bulova', 'Automatic', 9800000, 8900000, 8, 'bulova-classic-automatic.svg', N'Dây da', N'Kính khoáng', N'Nam', 41, 3, 24, N'Mặt số kem vỏ vàng, máy cơ tự lên cót, kiểu dáng cổ điển giá dễ tiếp cận.'),
 (N'Bulova Marine Star Chronograph', 'Bulova', 'Quartz', 8500000, 7700000, 10, 'bulova-marine-star.svg', N'Dây cao su', N'Kính khoáng', N'Nam', 43, 10, 24, N'Chronograph thể thao mặt xanh đậm, chống nước 100m, 3 kim phụ bấm giờ.'),
 (N'Bulova Crystal Collection (nữ)', 'Bulova', 'Quartz', 7900000, 6900000, 12, 'bulova-crystal-nu.svg', N'Dây kim loại', N'Kính khoáng', N'Nữ', 32, 3, 24, N'Đồng hồ nữ mạ vàng, viền đính đá nhỏ quanh mặt số, dây kim loại mềm, sáng và nổi bật.'),
 (N'Casio G-Shock GM-2100-1A', 'Casio', 'Quartz', 5490000, 4990000, 16, 'casio-gm2100.svg', N'Dây cao su', N'Kính khoáng', N'Nam', 44.4, 20, 12, N'Bản vỏ thép không gỉ viền kim loại của GA-2100, mỏng nhẹ, chống sốc, chống nước 200m.'),
 (N'Casio Vintage A700WMG-9A', 'Casio', 'Quartz', 2490000, NULL, 20, 'casio-a700wmg.svg', N'Dây kim loại', N'Kính khoáng', N'Unisex', 36.8, 3, 12, N'Mẫu retro màn hình điện tử màu vàng, đèn nền, báo thức, bấm giờ. Nhỏ gọn, dễ phối đồ.'),
 (N'Casio MTP-1302D-7A1', 'Casio', 'Quartz', 1590000, 1390000, 26, 'casio-mtp1302.svg', N'Dây kim loại', N'Kính khoáng', N'Nam', 38.5, 5, 12, N'Đồng hồ công sở mặt trắng 3 kim có lịch ngày, giá dễ tiếp cận, pin khoảng 3 năm.'),
 (N'Seiko 5 Sports Field SRPG', 'Seiko', 'Automatic', 8900000, 7900000, 9, 'seiko5-field.svg', N'Dây vải', N'Kính Hardlex', N'Nam', 39.4, 10, 12, N'Seiko 5 Sports kiểu field watch xanh quân đội, máy cơ 4R36 tự lên cót, lịch ngày thứ.'),
 (N'Citizen Tsuyosa Automatic', 'Citizen', 'Automatic', 10900000, 9900000, 7, 'citizen-tsuyosa.svg', N'Dây kim loại', N'Kính khoáng', N'Nam', 40, 5, 24, N'Mặt số màu ngọc lam, máy cơ Calibre 8210, dây kim loại liền vỏ, phong cách trẻ trung.'),
 (N'Citizen Eco-Drive Chandler', 'Citizen', 'Eco-Drive', 6200000, 5600000, 13, 'citizen-chandler.svg', N'Dây da', N'Kính khoáng', N'Nam', 42, 10, 24, N'Phong cách quân đội Eco-Drive: không cần thay pin, dây da nâu, chống nước 100m.'),
 (N'Orient Kamasu', 'Orient', 'Automatic', 6790000, NULL, 11, 'orient-kamasu.svg', N'Dây kim loại', N'Kính khoáng', N'Nam', 41.8, 20, 12, N'Đồng hồ lặn mặt xanh lục, vành xoay một chiều, chống nước 200m, máy cơ tự lên cót.'),
 (N'Tissot Gentleman Powermatic 80', 'Tissot', 'Automatic', 21900000, 20900000, 5, 'tissot-gentleman.svg', N'Dây kim loại', N'Kính Sapphire', N'Nam', 40, 10, 24, N'Mặt số xám xanh, máy Powermatic 80 trữ cót 80 giờ, kính Sapphire, chống nước 100m.'),
 (N'Fossil Neutra Chronograph', 'Fossil', 'Quartz', 3290000, 2790000, 19, 'fossil-neutra.svg', N'Dây da', N'Kính khoáng', N'Nam', 44, 5, 24, N'Chronograph vỏ vàng hồng dây da nâu, phong cách thời trang dễ phối đồ công sở.'),
 (N'Fossil Carlie Mini (nữ)', 'Fossil', 'Quartz', 2590000, 2190000, 21, 'fossil-carlie.svg', N'Dây kim loại', N'Kính khoáng', N'Nữ', 28, 3, 24, N'Đồng hồ nữ nhỏ gọn 28mm dây lưới vàng hồng, hợp cổ tay nhỏ.'),
 (N'Daniel Wellington Iconic Link 36mm', 'Daniel Wellington', 'Quartz', 4590000, 3890000, 15, 'dw-iconic-link.svg', N'Dây kim loại', N'Kính khoáng', N'Unisex', 36, 3, 24, N'Dây kim loại dạng mắt xích, mặt trắng tối giản, kiểu dáng unisex.')
) v(TenDH, TenTH, TenLM, GiaBan, GiaKM, Ton, Anh, ChatLieu, Kinh, GT, DK, CN, BH, MoTa)
JOIN ThuongHieu th ON th.TenTH = v.TenTH
JOIN LoaiMay    lm ON lm.TenLM = v.TenLM;
GO

-- 4. TỰ ĐỘNG PHÂN LOẠI PHONG CÁCH
UPDATE d SET PhongCach = CASE
    WHEN d.ChongNuoc >= 20 OR (d.ChongNuoc >= 10 AND (d.ChatLieuDay LIKE N'%cao su%' OR d.ChatLieuDay LIKE N'%vải%')) THEN N'Thể thao'
    WHEN d.GiaBan >= 20000000 THEN N'Sang trọng'
    WHEN d.GioiTinh = N'Nữ' OR t.TenTH IN (N'Fossil', N'Daniel Wellington') THEN N'Thời trang'
    ELSE N'Công sở' END
FROM dbo.DongHo d JOIN dbo.ThuongHieu t ON t.MaTH = d.MaTH;
GO

-- 5. TỰ ĐỘNG THÊM ẢNH PHỤ
INSERT INTO HinhAnh (MaDH, DuongDan, ThuTu)
SELECT d.MaDH, REPLACE(d.AnhBia, N'.svg', N'-' + CAST(n.ThuTu AS NVARCHAR(2)) + N'.svg'), n.ThuTu
FROM DongHo d CROSS JOIN (VALUES (1), (2)) n(ThuTu)
WHERE d.AnhBia LIKE N'%.svg';
GO

-- 6. MÃ GIẢM GIÁ
INSERT INTO dbo.MaGiamGia (Ma, LoaiGiam, GiaTri, DonToiThieu, SoLuong, HetHan)
VALUES 
 (N'CHRONO10', N'PT',  10, 1000000, 100, DATEADD(YEAR, 1, GETDATE())),
 (N'GIAM200K', N'VND', 200000, 2000000, 50, DATEADD(YEAR, 1, GETDATE())),
 (N'XINCHAO5', N'PT',  5, 0, 200, DATEADD(YEAR, 1, GETDATE()));
GO

-- 7. ĐƠN HÀNG VÀ CHI TIẾT (Lưu ý MaTK là 2 và 3 tương ứng với Tài Khoản Khách Hàng)
INSERT INTO DonHang (MaTK, NgayDat, HoTenNhan, SoDienThoai, DiaChi, TongTien, TrangThaiThanhToan, TrangThai) VALUES
 (2, GETDATE(), N'Nguyễn Văn An', '0901234567', N'12 Lê Lợi, Q.1, TP.HCM', 8600000, 0, 0),
 (3, DATEADD(DAY, -3, GETDATE()), N'Trần Thị Bình', '0912345678', N'45 Nguyễn Huệ, Q.1, TP.HCM', 7800000, 1, 2);

INSERT INTO ChiTietDonHang (MaDon, MaDH, SoLuong, DonGia) VALUES
 (1, 1, 1, 3200000),
 (1, 3, 1, 5400000),
 (2, 5, 1, 7800000);
GO

-- 8. LỊCH SỬ ĐƠN HÀNG
INSERT INTO dbo.LichSuDon (MaDon, TrangThai, ThoiGian)
SELECT o.MaDon, o.TrangThai, o.NgayDat FROM dbo.DonHang o;
GO