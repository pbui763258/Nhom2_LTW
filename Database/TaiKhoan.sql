-- Chạy file này trong SSMS (sau khi đã chạy script QuanLyShopDongHo.sql của nhóm).
-- Tạo bảng TaiKhoan phục vụ đăng nhập + phân quyền (Admin / KhachHang) và 1 tài khoản admin mặc định.
USE QuanLyShopDongHo;
GO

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
