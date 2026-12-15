/*
    04_mo_rong_tinh_nang.sql  (task T13DB)
    Mở rộng CSDL cho các tính năng Đợt 2: giá sale, lượt xem, phí vận chuyển,
    mã giảm giá, đánh giá, yêu thích, liên hệ, cấu hình.

    - Chạy lại được nhiều lần (mọi lệnh đều kiểm tra tồn tại trước).
    - Chỉ THÊM cột/bảng/index, không đổi tên hay xóa cột cũ.
    - Chạy: sqlcmd -S . -E -d WebThoiTrang -f 65001 -i database\04_mo_rong_tinh_nang.sql
*/
USE [WebThoiTrang];
GO
SET XACT_ABORT ON;
GO

/* ===================== 1. SanPham ===================== */
-- Giá trước giảm (hiển thị gạch ngang khi sale). NULL = không sale.
-- Đặt ở cấp sản phẩm vì mọi biến thể của một sản phẩm đang cùng giá bán.
IF COL_LENGTH('dbo.SanPham', 'GiaGoc') IS NULL
    ALTER TABLE dbo.SanPham ADD GiaGoc DECIMAL(18,2) NULL
        CONSTRAINT CK_SanPham_GiaGoc CHECK (GiaGoc IS NULL OR GiaGoc >= 0);
GO
IF COL_LENGTH('dbo.SanPham', 'LuotXem') IS NULL
    ALTER TABLE dbo.SanPham ADD LuotXem INT NOT NULL
        CONSTRAINT DF_SanPham_LuotXem DEFAULT 0;
GO

/* ===================== 2. DonHang ===================== */
-- Quy ước: TongTien = TamTinh + PhiVanChuyen - GiamGia (tính phía server, task T05).
IF COL_LENGTH('dbo.DonHang', 'TamTinh') IS NULL
    ALTER TABLE dbo.DonHang ADD TamTinh DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_DonHang_TamTinh DEFAULT 0;
GO
IF COL_LENGTH('dbo.DonHang', 'PhiVanChuyen') IS NULL
    ALTER TABLE dbo.DonHang ADD PhiVanChuyen DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_DonHang_PhiVanChuyen DEFAULT 0;
GO
IF COL_LENGTH('dbo.DonHang', 'GiamGia') IS NULL
    ALTER TABLE dbo.DonHang ADD GiamGia DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_DonHang_GiamGia DEFAULT 0;
GO
-- Lưu mã (chuỗi) thay vì khóa ngoại: mã giảm giá có thể bị sửa/xóa sau này
-- nhưng đơn cũ vẫn phải giữ đúng mã đã áp dụng.
IF COL_LENGTH('dbo.DonHang', 'MaGiamGiaApDung') IS NULL
    ALTER TABLE dbo.DonHang ADD MaGiamGiaApDung VARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.DonHang', 'NgayThanhToan') IS NULL
    ALTER TABLE dbo.DonHang ADD NgayThanhToan DATETIME NULL;
GO
IF OBJECT_ID('dbo.CK_DonHang_TienKhongAm', 'C') IS NULL
    ALTER TABLE dbo.DonHang ADD CONSTRAINT CK_DonHang_TienKhongAm
        CHECK (TamTinh >= 0 AND PhiVanChuyen >= 0 AND GiamGia >= 0);
GO

/*  Backfill TamTinh cho đơn cũ.
    Trước T13DB hệ thống không có phí ship hay giảm giá: TongTien luôn bằng tổng
    ChiTietDonHang.ThanhTien. Vì vậy:
      - TamTinh      = tổng ThanhTien của đơn (đơn không có dòng chi tiết thì lấy TongTien);
      - PhiVanChuyen = 0, GiamGia = 0 (giữ giá trị mặc định).
    Chỉ cập nhật đơn có TamTinh = 0 và PhiVanChuyen = 0 và GiamGia = 0 (chưa được
    tính theo cách mới), nên chạy lại không ghi đè dữ liệu đơn mới.
    Trường hợp chênh lệch (TongTien khác tổng chi tiết) vẫn lấy tổng chi tiết làm
    TamTinh để phản ánh đúng giá hàng; danh sách đơn lệch được in ra để kiểm tra tay.
    NgayThanhToan của đơn cũ để NULL vì không có dữ liệu thời điểm thanh toán thật. */
UPDATE d
SET d.TamTinh = ISNULL(ct.TongChiTiet, d.TongTien)
FROM dbo.DonHang d
OUTER APPLY (SELECT SUM(c.ThanhTien) AS TongChiTiet
             FROM dbo.ChiTietDonHang c
             WHERE c.MaDonHang = d.MaDonHang) ct
WHERE d.TamTinh = 0 AND d.PhiVanChuyen = 0 AND d.GiamGia = 0
  AND ISNULL(ct.TongChiTiet, d.TongTien) > 0;
PRINT N'Backfill TamTinh: ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' đơn được cập nhật.';
GO
SELECT MaDonHang, TongTien, TamTinh, PhiVanChuyen, GiamGia
FROM dbo.DonHang
WHERE TongTien <> TamTinh + PhiVanChuyen - GiamGia;
GO

/* ===================== 3. MaGiamGia ===================== */
IF OBJECT_ID('dbo.MaGiamGia', 'U') IS NULL
CREATE TABLE dbo.MaGiamGia (
    MaGiamGiaId INT IDENTITY(1,1),
    Code VARCHAR(30) NOT NULL,
    Loai VARCHAR(10) NOT NULL,              -- 'PhanTram' | 'SoTien'
    GiaTri DECIMAL(18,2) NOT NULL,          -- % (1-100) hoặc số tiền
    GiamToiDa DECIMAL(18,2) NULL,           -- trần tiền giảm cho loại %; NULL = không giới hạn
    DonToiThieu DECIMAL(18,2) NOT NULL CONSTRAINT DF_MaGiamGia_DonToiThieu DEFAULT 0,
    SoLuong INT NOT NULL,                   -- tổng số lượt được dùng
    DaDung INT NOT NULL CONSTRAINT DF_MaGiamGia_DaDung DEFAULT 0,
    NgayBatDau DATETIME NOT NULL,
    NgayKetThuc DATETIME NOT NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_MaGiamGia_TrangThai DEFAULT 1,
    CONSTRAINT PK_MaGiamGia PRIMARY KEY (MaGiamGiaId),
    CONSTRAINT UQ_MaGiamGia_Code UNIQUE (Code),
    CONSTRAINT CK_MaGiamGia_Loai CHECK (Loai IN ('PhanTram', 'SoTien')),
    CONSTRAINT CK_MaGiamGia_GiaTri CHECK (GiaTri > 0 AND (Loai <> 'PhanTram' OR GiaTri <= 100)),
    CONSTRAINT CK_MaGiamGia_GiamToiDa CHECK (GiamToiDa IS NULL OR GiamToiDa > 0),
    CONSTRAINT CK_MaGiamGia_DonToiThieu CHECK (DonToiThieu >= 0),
    -- DaDung <= SoLuong: chốt chặn ở CSDL để 2 đơn tranh lượt cuối không cùng thành công
    CONSTRAINT CK_MaGiamGia_SoLuong CHECK (SoLuong >= 0 AND DaDung >= 0 AND DaDung <= SoLuong),
    CONSTRAINT CK_MaGiamGia_Ngay CHECK (NgayKetThuc > NgayBatDau)
);
GO

/* ===================== 4. DanhGia ===================== */
IF OBJECT_ID('dbo.DanhGia', 'U') IS NULL
CREATE TABLE dbo.DanhGia (
    MaDanhGia INT IDENTITY(1,1),
    MaSanPham INT NOT NULL,
    MaNguoiDung INT NOT NULL,
    MaDonHang INT NOT NULL,                 -- đơn "Đã giao" chứng minh đã mua
    SoSao INT NOT NULL,
    NoiDung NVARCHAR(1000) NULL,
    NgayTao DATETIME NOT NULL CONSTRAINT DF_DanhGia_NgayTao DEFAULT GETDATE(),
    HienThi BIT NOT NULL CONSTRAINT DF_DanhGia_HienThi DEFAULT 1,
    CONSTRAINT PK_DanhGia PRIMARY KEY (MaDanhGia),
    CONSTRAINT FK_DanhGia_SanPham FOREIGN KEY (MaSanPham) REFERENCES dbo.SanPham(MaSanPham) ON DELETE CASCADE,
    CONSTRAINT FK_DanhGia_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES dbo.NguoiDung(MaNguoiDung) ON DELETE CASCADE,
    -- NO ACTION: NguoiDung -> DonHang đã là SET NULL, thêm CASCADE ở đây sẽ tạo
    -- nhiều đường cascade (SQL Server không cho phép).
    CONSTRAINT FK_DanhGia_DonHang FOREIGN KEY (MaDonHang) REFERENCES dbo.DonHang(MaDonHang),
    CONSTRAINT UQ_DanhGia_NguoiDung_SanPham_DonHang UNIQUE (MaNguoiDung, MaSanPham, MaDonHang),
    CONSTRAINT CK_DanhGia_SoSao CHECK (SoSao BETWEEN 1 AND 5)
);
GO

/* ===================== 5. YeuThich ===================== */
IF OBJECT_ID('dbo.YeuThich', 'U') IS NULL
CREATE TABLE dbo.YeuThich (
    MaNguoiDung INT NOT NULL,
    MaSanPham INT NOT NULL,
    NgayTao DATETIME NOT NULL CONSTRAINT DF_YeuThich_NgayTao DEFAULT GETDATE(),
    CONSTRAINT PK_YeuThich PRIMARY KEY (MaNguoiDung, MaSanPham),
    CONSTRAINT FK_YeuThich_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES dbo.NguoiDung(MaNguoiDung) ON DELETE CASCADE,
    CONSTRAINT FK_YeuThich_SanPham FOREIGN KEY (MaSanPham) REFERENCES dbo.SanPham(MaSanPham) ON DELETE CASCADE
);
GO

/* ===================== 6. LienHe ===================== */
IF OBJECT_ID('dbo.LienHe', 'U') IS NULL
CREATE TABLE dbo.LienHe (
    MaLienHe INT IDENTITY(1,1),
    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(20) NULL,
    NoiDung NVARCHAR(2000) NOT NULL,
    NgayGui DATETIME NOT NULL CONSTRAINT DF_LienHe_NgayGui DEFAULT GETDATE(),
    DaXuLy BIT NOT NULL CONSTRAINT DF_LienHe_DaXuLy DEFAULT 0,
    CONSTRAINT PK_LienHe PRIMARY KEY (MaLienHe)
);
GO

/* ===================== 7. CauHinh ===================== */
-- Bảng khóa/giá trị cho tham số vận hành (phí ship, ngưỡng miễn phí, thời gian giữ đơn).
IF OBJECT_ID('dbo.CauHinh', 'U') IS NULL
CREATE TABLE dbo.CauHinh (
    Khoa VARCHAR(50) NOT NULL,
    GiaTri NVARCHAR(500) NOT NULL,
    MoTa NVARCHAR(255) NULL,                -- giải thích cho trang quản trị
    CONSTRAINT PK_CauHinh PRIMARY KEY (Khoa)
);
GO

/* ===================== 8. Index ===================== */
-- Lọc/sắp xếp theo giá trong danh sách sản phẩm (T04).
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_BienTheSanPham_MaSanPham_GiaBan' AND object_id = OBJECT_ID('dbo.BienTheSanPham'))
    CREATE INDEX IX_BienTheSanPham_MaSanPham_GiaBan ON dbo.BienTheSanPham (MaSanPham, GiaBan);
GO
-- Lịch sử đơn của khách, mới nhất trước.
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_DonHang_MaNguoiDung_NgayDatHang' AND object_id = OBJECT_ID('dbo.DonHang'))
    CREATE INDEX IX_DonHang_MaNguoiDung_NgayDatHang ON dbo.DonHang (MaNguoiDung, NgayDatHang DESC);
GO
-- Hiển thị đánh giá theo sản phẩm (T06); khóa UNIQUE của DanhGia bắt đầu bằng MaNguoiDung nên không dùng được.
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_DanhGia_MaSanPham_HienThi' AND object_id = OBJECT_ID('dbo.DanhGia'))
    CREATE INDEX IX_DanhGia_MaSanPham_HienThi ON dbo.DanhGia (MaSanPham, HienThi) INCLUDE (SoSao, NgayTao);
GO

PRINT N'04_mo_rong_tinh_nang.sql: hoàn tất.';
GO
