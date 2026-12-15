-- Báo cáo (CHỈ ĐỌC) số tài khoản còn lưu mật khẩu dạng plaintext.
-- Mật khẩu hợp lệ là hash BCrypt: dài 60 ký tự, bắt đầu bằng $2a$ / $2b$ / $2y$.
-- Tài khoản plaintext sẽ tự được băm lại ở lần đăng nhập thành công kế tiếp (T02).
-- Script không sửa dữ liệu và không in mật khẩu; chạy bao nhiêu lần cũng được.
USE [WebThoiTrang];
GO

SET NOCOUNT ON;

SELECT
    COUNT(*) AS TongTaiKhoan,
    SUM(CASE WHEN LaBCrypt = 1 THEN 1 ELSE 0 END) AS DaBam,
    SUM(CASE WHEN LaBCrypt = 0 THEN 1 ELSE 0 END) AS ConPlaintext
FROM (
    SELECT CASE
               WHEN LEN(MatKhau) >= 59
                AND (LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$')) THEN 1
               ELSE 0
           END AS LaBCrypt
    FROM NguoiDung
) AS t;

-- Danh sách tài khoản còn plaintext (không hiển thị cột MatKhau).
SELECT MaNguoiDung, TenDangNhap, VaiTro, TrangThai, NgayTao
FROM NguoiDung
WHERE NOT (LEN(MatKhau) >= 59 AND LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$'))
ORDER BY MaNguoiDung;
GO
