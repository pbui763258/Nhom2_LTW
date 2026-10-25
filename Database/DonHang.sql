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
