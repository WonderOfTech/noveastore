USE [WebThoiTrang];
GO

DELETE FROM [ChiTietDonHang];
DELETE FROM [DonHang];
DBCC CHECKIDENT ('[DonHang]', RESEED, 0);
DBCC CHECKIDENT ('[ChiSTietDonHang]', RESEED, 0);
GO

DECLARE @IdDonHang INT;

INSERT INTO [DonHang] ([MaNguoiDung], [TenNguoiNhan], [SoDienThoaiNhan], [EmailNguoiNhan], [DiaChiGiaoHang], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [GhiChu], [NgayDatHang], [TrangThaiDonHang])
VALUES (NULL, N'Nguyễn Văn An', '0901234567', 'an.nguyen@gmail.com', N'123 Nguyễn Thị Minh Khai, Q.1, TP.HCM', 350000, N'COD', N'Đã thanh toán', N'Giao giờ hành chính', '2026-10-25 09:30:00', N'Đã giao');
SET @IdDonHang = SCOPE_IDENTITY();
INSERT INTO [ChiTietDonHang] ([MaDonHang], [MaBienThe], [TenSanPham], [KichCo], [MauSac], [SoLuong], [DonGia])
VALUES (@IdDonHang, 1, N'Áo Sơ Mi Tay Bồng Cổ Vuông Phối Ren', 'M', N'Trắng', 1, 350000);

INSERT INTO [DonHang] ([MaNguoiDung], [TenNguoiNhan], [SoDienThoaiNhan], [EmailNguoiNhan], [DiaChiGiaoHang], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [GhiChu], [NgayDatHang], [TrangThaiDonHang])
VALUES (NULL, N'Trần Thị Bích', '0912345678', 'bich.tran@gmail.com', N'456 Lê Văn Sỹ, Q.3, TP.HCM', 840000, N'Chuyển khoản', N'Đã thanh toán', N'Gọi trước khi giao', '2026-10-27 14:15:00', N'Đã giao');
SET @IdDonHang = SCOPE_IDENTITY();
INSERT INTO [ChiTietDonHang] ([MaDonHang], [MaBienThe], [TenSanPham], [KichCo], [MauSac], [SoLuong], [DonGia])
VALUES 
(@IdDonHang, 6, N'Váy Quây Chấm Bi Kèm Khăn Choàng', 'S', N'Đen', 1, 420000),
(@IdDonHang, 7, N'Váy Quây Chấm Bi Kèm Khăn Choàng', 'M', N'Đen', 1, 420000);

INSERT INTO [DonHang] ([MaNguoiDung], [TenNguoiNhan], [SoDienThoaiNhan], [EmailNguoiNhan], [DiaChiGiaoHang], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [GhiChu], [NgayDatHang], [TrangThaiDonHang])
VALUES (NULL, N'Lê Hoàng Cường', '0987654321', 'cuong.le@gmail.com', N'789 Sư Vạn Hạnh, Q.10, TP.HCM', 560000, N'COD', N'Đã thanh toán', N'Nhà riêng', '2026-10-29 11:20:00', N'Đã giao');
SET @IdDonHang = SCOPE_IDENTITY();
INSERT INTO [ChiTietDonHang] ([MaDonHang], [MaBienThe], [TenSanPham], [KichCo], [MauSac], [SoLuong], [DonGia])
VALUES (@IdDonHang, 11, N'Áo Thun Dài Tay Raglan Mèo Đen', 'L', N'Xám/Đen', 2, 280000);

INSERT INTO [DonHang] ([MaNguoiDung], [TenNguoiNhan], [SoDienThoaiNhan], [EmailNguoiNhan], [DiaChiGiaoHang], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [GhiChu], [NgayDatHang], [TrangThaiDonHang])
VALUES (NULL, N'Phạm Thuỳ Dung', '0933445566', 'dung.pham@gmail.com', N'12 Quang Trung, Gò Vấp, TP.HCM', 630000, N'COD', N'Đã thanh toán', NULL, '2026-10-31 16:45:00', N'Đã giao');
SET @IdDonHang = SCOPE_IDENTITY();
INSERT INTO [ChiTietDonHang] ([MaDonHang], [MaBienThe], [TenSanPham], [KichCo], [MauSac], [SoLuong], [DonGia])
VALUES 
(@IdDonHang, 16, N'Áo Form Rộng Hoạ Tiết Einklang', 'FreeSize', N'Be', 1, 310000),
(@IdDonHang, 21, N'Áo Polo Nữ Cổ Gập Phối Lưới', 'M', N'Xanh navy', 1, 320000);

INSERT INTO [DonHang] ([MaNguoiDung], [TenNguoiNhan], [SoDienThoaiNhan], [EmailNguoiNhan], [DiaChiGiaoHang], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [GhiChu], [NgayDatHang], [TrangThaiDonHang])
VALUES (NULL, N'Võ Minh Em', '0944556677', 'em.vo@gmail.com', N'88 Hoàng Diệu, Q.4, TP.HCM', 320000, N'COD', N'Chưa thanh toán', N'Giao buổi chiều', '2026-11-01 10:00:00', N'Đang giao');
SET @IdDonHang = SCOPE_IDENTITY();
INSERT INTO [ChiTietDonHang] ([MaDonHang], [MaBienThe], [TenSanPham], [KichCo], [MauSac], [SoLuong], [DonGia])
VALUES (@IdDonHang, 22, N'Áo Polo Nữ Cổ Gập Phối Lưới', 'L', N'Trắng', 1, 320000);

INSERT INTO [DonHang] ([MaNguoiDung], [TenNguoiNhan], [SoDienThoaiNhan], [EmailNguoiNhan], [DiaChiGiaoHang], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [GhiChu], [NgayDatHang], [TrangThaiDonHang])
VALUES (NULL, N'Đỗ Quốc Hưng', '0977889900', 'hung.do@gmail.com', N'246 Cách Mạng Tháng 8, Q.10, TP.HCM', 700000, N'Chuyển khoản', N'Đã thanh toán', NULL, '2026-11-01 15:30:00', N'Đang giao');
SET @IdDonHang = SCOPE_IDENTITY();
INSERT INTO [ChiTietDonHang] ([MaDonHang], [MaBienThe], [TenSanPham], [KichCo], [MauSac], [SoLuong], [DonGia])
VALUES (@IdDonHang, 1, N'Áo Sơ Mi Tay Bồng Cổ Vuông Phối Ren', 'S', N'Hồng', 2, 350000);

INSERT INTO [DonHang] ([MaNguoiDung], [TenNguoiNhan], [SoDienThoaiNhan], [EmailNguoiNhan], [DiaChiGiaoHang], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [GhiChu], [NgayDatHang], [TrangThaiDonHang])
VALUES (NULL, N'Bùi Phương Linh', '0966112233', 'linh.bui@gmail.com', N'101 Nguyễn Văn Trỗi, Phú Nhuận, TP.HCM', 420000, N'COD', N'Chưa thanh toán', N'Khách gọi xác nhận trước', '2026-11-02 08:45:00', N'Chờ xác nhận');
SET @IdDonHang = SCOPE_IDENTITY();
INSERT INTO [ChiTietDonHang] ([MaDonHang], [MaBienThe], [TenSanPham], [KichCo], [MauSac], [SoLuong], [DonGia])
VALUES (@IdDonHang, 8, N'Váy Quây Chấm Bi Kèm Khăn Choàng', 'L', N'Đen', 1, 420000);

INSERT INTO [DonHang] ([MaNguoiDung], [TenNguoiNhan], [SoDienThoaiNhan], [EmailNguoiNhan], [DiaChiGiaoHang], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [GhiChu], [NgayDatHang], [TrangThaiDonHang])
VALUES (NULL, N'Đặng Gia Huy', '0922334455', 'huy.dang@gmail.com', N'55 Phan Đăng Lưu, Bình Thạnh, TP.HCM', 600000, N'COD', N'Chưa thanh toán', NULL, '2026-11-02 11:10:00', N'Chờ xác nhận');
SET @IdDonHang = SCOPE_IDENTITY();
INSERT INTO [ChiTietDonHang] ([MaDonHang], [MaBienThe], [TenSanPham], [KichCo], [MauSac], [SoLuong], [DonGia])
VALUES (@IdDonHang, 12, N'Áo Thun Dài Tay Raglan Mèo Đen', 'M', N'Trắng/Đen', 2, 300000);

INSERT INTO [DonHang] ([MaNguoiDung], [TenNguoiNhan], [SoDienThoaiNhan], [EmailNguoiNhan], [DiaChiGiaoHang], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [GhiChu], [NgayDatHang], [TrangThaiDonHang])
VALUES (NULL, N'Ngô Tấn Tài', '0911223344', 'tai.ngo@gmail.com', N'99 Điện Biên Phủ, Bình Thạnh, TP.HCM', 350000, N'COD', N'Chưa thanh toán', N'Khách đổi ý không mua nữa', '2026-10-26 13:00:00', N'Đã hủy');
SET @IdDonHang = SCOPE_IDENTITY();
INSERT INTO [ChiTietDonHang] ([MaDonHang], [MaBienThe], [TenSanPham], [KichCo], [MauSac], [SoLuong], [DonGia])
VALUES (@IdDonHang, 3, N'Áo Sơ Mi Tay Bồng Cổ Vuông Phối Ren', 'XL', N'Trắng', 1, 350000);
GO

SELECT 
    TrangThaiDonHang AS [Trạng Thái Đơn], 
    COUNT(*) AS [Số Lượng Đơn], 
    FORMAT(SUM(TongTien), 'N0') + ' đ' AS [Tổng Doanh Thu]
FROM [DonHang]
GROUP BY TrangThaiDonHang;

SELECT COUNT(*) AS [Tổng Số Bản Ghi Chi Tiết Đơn Hàng] FROM [ChiTietDonHang];
GO
