/*
    05_seed_mo_rong.sql  (task T13DB)
    Dữ liệu mẫu cho các bảng mới của 04_mo_rong_tinh_nang.sql.
    - Chạy lại được nhiều lần: chỉ thêm dòng chưa có, KHÔNG ghi đè giá trị
      admin đã chỉnh (cấu hình, mã giảm giá).
    - Chạy: sqlcmd -S . -E -d WebThoiTrang -f 65001 -i database\05_seed_mo_rong.sql
*/
USE [WebThoiTrang];
GO
SET NOCOUNT ON;
GO

/* ===================== 1. CauHinh ===================== */
MERGE dbo.CauHinh AS dich
USING (VALUES
    ('PhiVanChuyen',     N'30000',  N'Phí vận chuyển mặc định cho mỗi đơn (đồng)'),
    ('NguongMienPhi',    N'500000', N'Tạm tính từ mức này trở lên được miễn phí vận chuyển (đồng)'),
    ('PhutGiuDonOnline', N'30',     N'Số phút giữ đơn thanh toán online (VNPay/ZaloPay/QR) trước khi tự hủy')
) AS nguon (Khoa, GiaTri, MoTa)
ON dich.Khoa = nguon.Khoa
WHEN NOT MATCHED THEN
    INSERT (Khoa, GiaTri, MoTa) VALUES (nguon.Khoa, nguon.GiaTri, nguon.MoTa);
PRINT N'CauHinh: thêm ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' khóa.';
GO

/* ===================== 2. MaGiamGia ===================== */
-- Có sẵn các trường hợp để kiểm thử T05: còn hạn, hết hạn, hết lượt, tạm tắt.
MERGE dbo.MaGiamGia AS dich
USING (VALUES
    ('CHAOBAN10', 'PhanTram', 10,     50000, 200000, 1000, 0,  '20260101', '20271231', 1), -- giảm 10%, tối đa 50k, đơn từ 200k
    ('GIAM50K',   'SoTien',   50000,  NULL,  500000, 200,  0,  '20260101', '20271231', 1), -- giảm 50k, đơn từ 500k
    ('SALE20',    'PhanTram', 20,     100000, 0,     50,   0,  '20261201', '20270331', 1), -- giảm 20%, tối đa 100k
    ('TET2026',   'SoTien',   30000,  NULL,  300000, 100,  12, '20260115', '20260228', 1), -- đã hết hạn
    ('HETLUOT',   'SoTien',   20000,  NULL,  0,      5,    5,  '20260101', '20271231', 1), -- đã dùng hết lượt
    ('TAMNGUNG',  'PhanTram', 15,     70000, 0,      100,  0,  '20260101', '20271231', 0)  -- admin đã tắt
) AS nguon (Code, Loai, GiaTri, GiamToiDa, DonToiThieu, SoLuong, DaDung, NgayBatDau, NgayKetThuc, TrangThai)
ON dich.Code = nguon.Code
WHEN NOT MATCHED THEN
    INSERT (Code, Loai, GiaTri, GiamToiDa, DonToiThieu, SoLuong, DaDung, NgayBatDau, NgayKetThuc, TrangThai)
    VALUES (nguon.Code, nguon.Loai, nguon.GiaTri, nguon.GiamToiDa, nguon.DonToiThieu, nguon.SoLuong,
            nguon.DaDung, nguon.NgayBatDau, nguon.NgayKetThuc, nguon.TrangThai);
PRINT N'MaGiamGia: thêm ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' mã.';
GO

/* ===================== 3. DanhGia ===================== */
-- Chỉ tạo đánh giá cho sản phẩm thật sự nằm trong đơn "Đã giao" của khách có tài khoản
-- (đúng quy tắc nghiệp vụ T06). Tối đa 5 đánh giá, nội dung xoay vòng theo thứ tự.
;WITH DaMua AS (
    SELECT DISTINCT d.MaNguoiDung, b.MaSanPham, d.MaDonHang, d.NgayDatHang
    FROM dbo.DonHang d
    JOIN dbo.ChiTietDonHang c ON c.MaDonHang = d.MaDonHang
    JOIN dbo.BienTheSanPham b ON b.MaBienThe = c.MaBienThe
    WHERE d.TrangThaiDonHang = N'Đã giao' AND d.MaNguoiDung IS NOT NULL
),
DanhSo AS (
    SELECT *, ROW_NUMBER() OVER (ORDER BY MaDonHang, MaSanPham) AS SoThuTu
    FROM DaMua
),
NoiDungMau AS (
    SELECT * FROM (VALUES
        (1, 5, N'Chất vải mềm, mặc mát, form chuẩn như hình. Sẽ ủng hộ shop tiếp.'),
        (2, 4, N'Màu đẹp, đường may chắc chắn. Giao hàng hơi lâu một chút.'),
        (3, 5, N'Đóng gói cẩn thận, size vừa vặn. Rất hài lòng!'),
        (4, 3, N'Sản phẩm ổn so với giá, nhưng vải hơi nhăn sau khi giặt.'),
        (5, 4, N'Mặc lên tôn dáng, nhân viên tư vấn size nhiệt tình.')
    ) AS t (SoThuTu, SoSao, NoiDung)
)
INSERT INTO dbo.DanhGia (MaSanPham, MaNguoiDung, MaDonHang, SoSao, NoiDung, NgayTao, HienThi)
SELECT ds.MaSanPham, ds.MaNguoiDung, ds.MaDonHang, nd.SoSao, nd.NoiDung,
       DATEADD(DAY, 5, ds.NgayDatHang), 1
FROM DanhSo ds
JOIN NoiDungMau nd ON nd.SoThuTu = ds.SoThuTu
WHERE NOT EXISTS (SELECT 1 FROM dbo.DanhGia g
                  WHERE g.MaNguoiDung = ds.MaNguoiDung
                    AND g.MaSanPham = ds.MaSanPham
                    AND g.MaDonHang = ds.MaDonHang);
PRINT N'DanhGia: thêm ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' đánh giá.';
GO

PRINT N'05_seed_mo_rong.sql: hoàn tất.';
GO
