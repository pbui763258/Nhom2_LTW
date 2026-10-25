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
