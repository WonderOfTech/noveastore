USE [WebThoiTrang];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;

DELETE FROM [ChiTietDonHang];
DELETE FROM [DonHang];
DELETE FROM [ChiTietGioHang];
DELETE FROM [GioHang];
DELETE FROM [HinhAnhSanPham];
DELETE FROM [BienTheSanPham];
DELETE FROM [SanPham];
DELETE FROM [DanhMuc];
DELETE FROM [NguoiDung];
GO

SET IDENTITY_INSERT [NguoiDung] ON;
INSERT INTO [NguoiDung] ([MaNguoiDung], [TenDangNhap], [MatKhau], [HoVaTen], [Email], [SoDienThoai], [DiaChi], [VaiTro], [TrangThai], [NgayTao])
VALUES
(1, 'admin', '123456', N'Quản Trị Viên', 'admin@webthoitrang.vn', '0901234567', N'TP. Hồ Chí Minh', 'Admin', 1, GETDATE()),
(2, 'hoanganh', '123456', N'Hoàng Anh', 'hoanganh@webthoitrang.vn', '0987654321', N'TP. Hồ Chí Minh', 'Admin', 1, GETDATE()),
(3, 'khachhang', '123456', N'Khách Mua Hàng', 'khachhang@gmail.com', '0933111222', N'TP. Hồ Chí Minh', 'KhachHang', 1, GETDATE());
SET IDENTITY_INSERT [NguoiDung] OFF;
GO

SET IDENTITY_INSERT [DanhMuc] ON;
INSERT INTO [DanhMuc] ([MaDanhMuc], [TenDanhMuc], [MoTa], [TrangThai])
VALUES
(1, N'Váy & Đầm', N'Váy dạ hội, đầm quây chấm bi, váy halter và set váy tiểu thư quyến rũ', 1),
(2, N'Áo Sơ Mi & Áo Kiểu', N'Áo sơ mi cổ vuông ren, sơ mi sọc, áo kiểu phối layer nữ tính', 1),
(3, N'Áo Khoác, Hoodie & Sweater', N'Áo khoác denim, jacket dù, sweater Y2K, cardigan thêu gấu', 1),
(4, N'Quần Dài & Quần Jeans', N'Quần jeans ống rộng, wash rêu retro, quần thêu nơ, quần thể thao', 1),
(5, N'Áo Thun & Polo', N'Áo thun cotton, áo polo cổ bẻ phối ren, thun streetwear cá tính', 1);
SET IDENTITY_INSERT [DanhMuc] OFF;
GO

SET IDENTITY_INSERT [SanPham] ON;
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (1, N'Áo Sơ Mi Tay Bồng Cổ Vuông Phối Ren', N'Áo màu hồng pastel, thiết kế cổ vuông sâu, tay bồng ngắn. Điểm nhấn là phần viền ren trắng ở cổ và dọc thân trước, thắt nơ nhỏ xinh. Form áo ôm eo, tôn dáng, phong cách tiểu thư, ngọt ngào.', '/Content/images/sanpham/sp1.jpg', 2, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (2, N'Váy Quây Chấm Bi Kèm Khăn Choàng', N'Váy ngắn màu trắng nền chấm bi đen, chất liệu satin mềm mại. Thiết kế quây (ống) kèm dải vải dài quấn chéo qua vai tạo điểm nhấn thanh lịch, quyến rũ. Phù hợp đi tiệc hoặc dạo phố.', '/Content/images/sanpham/sp2.jpg', 1, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (3, N'Áo Thun Dài Tay Raglan Mèo Đen', N'Áo thun phối màu trắng thân trước, tay và viền cổ màu đen. Họa tiết chú mèo đen thêu nổi bật ở giữa ngực với các chấm màu sắc. Phong cách năng động, cá tính, dễ phối đồ.', '/Content/images/sanpham/sp3.jpg', 5, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (4, N'Áo Form Rộng Họa Tiết Einklang', N'Áo thun form rộng màu xám nhạt. In hình ảnh và chữ mang phong cách thể thao học đường cổ điển (Einklang Athletics Club) với tông màu đen/đỏ. Phong cách Y2K, unisex.', '/Content/images/sanpham/sp4.jpg', 5, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (5, N'Áo Polo Nữ Cổ Gập Phối Lưới', N'Áo polo màu xám nhạt, thiết kế cổ gập, khuy cài. Điểm nhấn là hình chú mèo nhỏ thêu bên ngực trái và phần gấu áo được xếp ly bèo nhún màu trắng. Form ôm nhẹ, phong cách nữ sinh.', '/Content/images/sanpham/sp5.jpg', 5, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (6, N'Quần Jeans Xanh Đậm Viền Ren', N'Quần jeans ống suông màu xanh đậm. Thiết kế có điểm nhấn ở túi sau và gấu quần, viền ren trắng bèo nhún, tạo sự kết hợp giữa cá tính và nữ tính.', '/Content/images/sanpham/sp6.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (7, N'Áo Khoác Denim Kèm Áo Sơ Mi Kẻ Sọc', N'Áo khoác dáng ngắn chất liệu denim xanh đậm, phối cổ và tay áo lót bên trong bằng vải kẻ sọc xanh trắng. Thiết kế khỏe khoắn, phong cách retro.', '/Content/images/sanpham/sp7.jpg', 3, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (8, N'Quần Dài Thể Thao Viền Kẻ Sọc', N'Quần dài màu vàng nhạt, lưng thun. Điểm nhấn là phần lưng và gấu quần được bẻ lộ lớp lót vải kẻ sọc xanh trắng. Thêu một chiếc nơ nhỏ xinh ở đùi trái. Phong cách thể thao, dễ thương.', '/Content/images/sanpham/sp8.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (9, N'Quần Dài Màu Be Thêu Gấu Bông', N'Quần dài chất liệu nhung tăm/corduroy màu be. Được thêu hình gấu nhỏ và nơ ở các túi và gấu quần. Phong cách cozy, đáng yêu, phù hợp mặc nhà hoặc dạo phố.', '/Content/images/sanpham/sp9.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (10, N'Quần Jeans Xanh Nhạt Thêu Nơ Hồng', N'Quần jeans ống rộng màu xanh nhạt wash. Điểm ấn tượng là hình thêu chiếc nơ màu hồng pastel ở hai túi sau. Mang nét đẹp vừa bụi bặm vừa nữ tính.', '/Content/images/sanpham/sp10.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (11, N'Áo Hoodie Khóa Kéo Nơ Nhỏ', N'Áo hoodie dài tay có khóa kéo, màu hồng pastel. Toàn bộ bề mặt áo được in họa tiết những chiếc nơ nhỏ xinh. Chất liệu nỉ bông mềm mại.', '/Content/images/sanpham/sp11.jpg', 3, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (12, N'Áo Khoác Gió Dáng Rộng Vải Nhăn', N'Áo khoác gió dáng suông rộng, chất liệu vải nhăn nhẹ, có mũ trùm đầu và dây rút ở gấu áo. Phong cách thể thao, tối giản, phù hợp mặc hàng ngày hoặc đi tập.', '/Content/images/sanpham/sp12.jpg', 3, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (13, N'Áo Sweater Cổ Lật Sọc Đen Hello Kitty', N'Áo nỉ dài tay cổ lật, khóa kéo nửa ngực. Màu trắng xám, hai bên tay áo có hai đường sọc đen chạy dọc. Thêu logo Hello Kitty nhỏ ở ngực trái. Phong cách Y2K.', '/Content/images/sanpham/sp13.jpg', 3, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (14, N'Áo Cardigan Nỉ Gấu Bông', N'Áo khoác mỏng dạng cardigan cài khuy, màu xám nhạt. Áo được thêu các chi tiết nhỏ như chú gấu nhỏ, nơ, quả bóng bay dọc thân trước và tay áo. Phong cách dễ thương, tối giản.', '/Content/images/sanpham/sp14.jpg', 3, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (15, N'Quần Nỉ Ống Rộng Buộc Dây Hai Bên', N'Quần nỉ dài ống rộng màu xám nhạt, có dây rút ở lưng. Dọc hai bên hông quần có các dải ruy băng vải buộc dọc xuống ống chân. Phong cách芭蕾 (balletcore) kết hợp đường phố.', '/Content/images/sanpham/sp15.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (16, N'Quần Jeans Ống Rộng Wash Bụi', N'Quần jeans ống rộng màu xanh nhạt có hiệu ứng wash mờ ở đầu gối và đùi. Dáng quần dài, thoải mái, phong cách đường phố Hàn Quốc.', '/Content/images/sanpham/sp16.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (17, N'Quần Jeans Ống Rộng Xanh Rêu Wash', N'Tương tự mẫu trên nhưng mang tông màu xanh rêu/ngả vàng có hiệu ứng wash mờ mạnh mẽ, mang phong cách vintage cổ điển.', '/Content/images/sanpham/sp17.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (18, N'Quần Jeans Xám Thêu Nơ Hồng', N'Quần jeans ống rộng màu xám tro, có hình thêu các chiếc nơ màu hồng pastel rải rác trên ống quần.', '/Content/images/sanpham/sp18.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (19, N'Quần Jeans Xanh Đậm Thắt Nơ Kẻ Sọc', N'Quần jeans ống rộng màu xanh đen. Điểm đặc biệt là phần eo được thiết kế một dải vải kẻ sọc xanh trắng thắt thành nơ to, gấu quần cũng lộ viền kẻ sọc tương tự.', '/Content/images/sanpham/sp19.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (20, N'Quần Jeans Puma Phối Leopard', N'Quần jeans ống rộng màu xám đậm, thiết kế có một mảnh vải quấn chéo qua hông giả váy. Dọc hai bên ống quần có dải vải họa tiết da báo. Có logo Puma trắng. Phong cách Y2K, cá tính.', '/Content/images/sanpham/sp20.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (21, N'Quần Dài Eo Nhún Phối Kẻ Sọc', N'Quần suông màu xanh navy, phần eo được thiết kế nhún bèo hai tầng có dây buộc. Phong cách Nhật Bản, xu hướng Gothic Lolita.', '/Content/images/sanpham/sp21.jpg', 4, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (22, N'Áo Hai Dây Phối Layer Sọc Hồng', N'Áo dài tay cổ chữ V màu trắng, phía trong là áo hai dây (halter) màu hồng kẻ sọc. Phần eo áo được xếp nhún tạo nếp gấp mềm mại. Phong cách gợi cảm, thanh lịch.', '/Content/images/sanpham/sp22.jpg', 2, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (23, N'Áo Khoác Mỏng Màu Vàng Nhạt Phối Nơ', N'Áo khoác mỏng dáng lửng màu vàng nhạt, có dây thắt nơ ở ngực. Áo được mặc layer bên ngoài một chiếc áo trắng chấm bi đen có gấu ren bèo nhún. Phong cách tiểu thư.', '/Content/images/sanpham/sp23.jpg', 3, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (24, N'Áo Khoác Layer Xám Chấm Bi Gấu Ren', N'Áo khoác mỏng màu xám tro họa tiết chấm bi trắng, dáng suông, có dây thắt nơ. Bên trong phối áo trắng có gấu ren nhún. Có thêu hình mèo nhỏ ở ngực trái.', '/Content/images/sanpham/sp24.jpg', 3, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (25, N'Áo Thun Dài Tay Cổ Rộng In Xe Scooter', N'Áo thun dài tay màu xám, cổ rộng khoét sâu, có dây buộc ở vai. Họa tiết in hình xe scooter cổ điển cùng dòng chữ "Ride Easy". Phong cách bụi bặm, cá tính.', '/Content/images/sanpham/sp25.jpg', 5, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (26, N'Áo Thun Ngắn Tay In Ngựa "Sleek Glow"', N'Áo thun ngắn tay cổ tròn màu xám, form rộng nhẹ. In hình bóng con ngựa và dòng chữ "Sleek Glow" màu trắng, có điểm xuyết ngôi sao.', '/Content/images/sanpham/sp26.jpg', 5, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (27, N'Áo Thun Mèo Đeo Kính', N'Áo thun ngắn tay màu trắng, in hình chú mèo trắng đội mắt kính đen cực ngầu ở chính giữa. Phong cách hài hước, độc đáo.', '/Content/images/sanpham/sp27.jpg', 5, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (28, N'Áo Thun Xe Cổ Điển Vintage', N'Áo thun ngắn tay màu trắng kem. In hình chiếc xe hơi cổ điển màu đen cùng dòng chữ "VINTAGE - Keep Classic Alive" và "Live A Modern Life". Phong cách retro.', '/Content/images/sanpham/sp28.jpg', 5, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (29, N'Váy Dạ Hội Trắng Cổ Vuông Tay Bèo', N'Váy dạ hội dáng dài, xòe rộng, chất liệu satin bóng. Cổ vuông, tay áo được thiết kế bèo nhún nhiều tầng. Có dây thắt nơ nhỏ ở ngực. Phù hợp làm váy cưới hoặc dự tiệc.', '/Content/images/sanpham/sp29.jpg', 1, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (30, N'Váy Halter Màu Xanh Băng Kèm Khăn Quàng', N'Váy ngắn màu xanh pastel, thiết kế cổ yếm (halter) gợi cảm. Phần hông được xếp lớp xéo tạo hiệu ứng xòe nhẹ. Đi kèm một dải vải lụa dài quấn cổ. Phong cách thanh lịch, quý phái.', '/Content/images/sanpham/sp30.jpg', 1, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (31, N'Set Áo Sơ Mi Kẻ Sọc & Váy Yếm Đen', N'Bao gồm áo sơ mi tay dài kẻ sọc xanh trắng và chân váy yếm màu đen liền thân. Phần ngực có thắt nơ to từ vải kẻ sọc. Phong cách công sở, thanh lịch.', '/Content/images/sanpham/sp31.jpg', 1, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (32, N'Váy Denim Xám Dáng Xòe', N'Váy ngắn màu xám tro chất liệu denim. Thiết kế cổ bẻ, khuy cài nửa ngực. Phần eo được chiết gọn, dưới chân váy xòe nhẹ. Phong cách tối giản, hiện đại.', '/Content/images/sanpham/sp32.jpg', 1, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (33, N'Váy Đen Chấm Bi Cổ Peter Pan', N'Set váy màu đen họa tiết chấm bi trắng. Phần trên là áo sơ mi cổ tròn, tay bồng ngắn, chiết eo. Phần dưới là chân váy xòe xếp ly. Phong cách cổ điển, sang trọng.', '/Content/images/sanpham/sp33.jpg', 1, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (34, N'Váy Dạ Hội Hồng Phấn Dáng Dài', N'Váy dài màu hồng pastel, chất liệu voan/lụa mềm mại. Thiết kế cổ trễ, phần eo và hông được xếp nếp rủ chéo sang một bên tạo sự mềm mại, quyến rũ.', '/Content/images/sanpham/sp34.jpg', 1, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (35, N'Set Áo Khoác Tweed & Chân Váy Hồng', N'Set gồm áo khoác dáng lửng và chân váy ngắn xếp ly, chất liệu vải dạ tweed màu hồng nhạt. Được đính kết các đường viền ngọc trai ở cổ áo, túi và gấu áo. Phong cách tiểu thư, Channel vintage.', '/Content/images/sanpham/sp35.jpg', 1, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (36, N'Set Áo Sơ Mi Navy & Chân Váy Bèo 2 Tầng', N'Áo sơ mi ngắn tay màu xanh navy, thêu hình chiếc nơ nhỏ ở ngực trái, dáng ôm. Chân váy cạp cao xếp ly 2 tầng màu xanh navy. Phong cách nữ sinh, thanh lịch.', '/Content/images/sanpham/sp36.jpg', 1, 1, GETDATE());
INSERT INTO [SanPham] ([MaSanPham], [TenSanPham], [MoTa], [HinhAnhDaiDien], [MaDanhMuc], [TrangThai], [NgayTao])
VALUES (37, N'Váy Yếm Denim Xanh Nhạt', N'Váy yếm màu xanh denim nhạt. Dây yếm bản nhỏ, phần thân trên ôm, dưới xòe nhẹ. Mặc kèm áo sơ mi trắng tay bồng. Phong cách năng động, trẻ trung.', '/Content/images/sanpham/sp37.jpg', 1, 1, GETDATE());
SET IDENTITY_INSERT [SanPham] OFF;
GO

SET IDENTITY_INSERT [BienTheSanPham] ON;
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (1, 1, 'SP01-XS', 'XS', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (2, 1, 'SP01-S', 'S', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (3, 1, 'SP01-M', 'M', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (4, 1, 'SP01-L', 'L', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (5, 1, 'SP01-XL', 'XL', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (6, 2, 'SP02-XS', 'XS', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (7, 2, 'SP02-S', 'S', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (8, 2, 'SP02-M', 'M', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (9, 2, 'SP02-L', 'L', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (10, 2, 'SP02-XL', 'XL', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (11, 3, 'SP03-XS', 'XS', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (12, 3, 'SP03-S', 'S', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (13, 3, 'SP03-M', 'M', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (14, 3, 'SP03-L', 'L', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (15, 3, 'SP03-XL', 'XL', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (16, 4, 'SP04-XS', 'XS', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (17, 4, 'SP04-S', 'S', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (18, 4, 'SP04-M', 'M', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (19, 4, 'SP04-L', 'L', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (20, 4, 'SP04-XL', 'XL', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (21, 5, 'SP05-XS', 'XS', N'Tiêu chuẩn', 280000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (22, 5, 'SP05-S', 'S', N'Tiêu chuẩn', 280000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (23, 5, 'SP05-M', 'M', N'Tiêu chuẩn', 280000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (24, 5, 'SP05-L', 'L', N'Tiêu chuẩn', 280000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (25, 5, 'SP05-XL', 'XL', N'Tiêu chuẩn', 280000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (26, 6, 'SP06-XS', 'XS', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (27, 6, 'SP06-S', 'S', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (28, 6, 'SP06-M', 'M', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (29, 6, 'SP06-L', 'L', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (30, 6, 'SP06-XL', 'XL', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (31, 6, 'SP06-2XL', '2XL', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (32, 7, 'SP07-XS', 'XS', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (33, 7, 'SP07-S', 'S', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (34, 7, 'SP07-M', 'M', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (35, 7, 'SP07-L', 'L', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (36, 7, 'SP07-XL', 'XL', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (37, 8, 'SP08-XS', 'XS', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (38, 8, 'SP08-S', 'S', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (39, 8, 'SP08-M', 'M', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (40, 8, 'SP08-L', 'L', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (41, 8, 'SP08-XL', 'XL', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (42, 8, 'SP08-2XL', '2XL', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (43, 9, 'SP09-XS', 'XS', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (44, 9, 'SP09-S', 'S', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (45, 9, 'SP09-M', 'M', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (46, 9, 'SP09-L', 'L', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (47, 9, 'SP09-XL', 'XL', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (48, 9, 'SP09-2XL', '2XL', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (49, 10, 'SP10-XS', 'XS', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (50, 10, 'SP10-S', 'S', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (51, 10, 'SP10-M', 'M', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (52, 10, 'SP10-L', 'L', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (53, 10, 'SP10-XL', 'XL', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (54, 10, 'SP10-2XL', '2XL', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (55, 11, 'SP11-XS', 'XS', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (56, 11, 'SP11-S', 'S', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (57, 11, 'SP11-M', 'M', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (58, 11, 'SP11-L', 'L', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (59, 11, 'SP11-XL', 'XL', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (60, 12, 'SP12-XS', 'XS', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (61, 12, 'SP12-S', 'S', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (62, 12, 'SP12-M', 'M', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (63, 12, 'SP12-L', 'L', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (64, 12, 'SP12-XL', 'XL', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (65, 13, 'SP13-XS', 'XS', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (66, 13, 'SP13-S', 'S', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (67, 13, 'SP13-M', 'M', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (68, 13, 'SP13-L', 'L', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (69, 13, 'SP13-XL', 'XL', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (70, 14, 'SP14-XS', 'XS', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (71, 14, 'SP14-S', 'S', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (72, 14, 'SP14-M', 'M', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (73, 14, 'SP14-L', 'L', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (74, 14, 'SP14-XL', 'XL', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (75, 15, 'SP15-XS', 'XS', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (76, 15, 'SP15-S', 'S', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (77, 15, 'SP15-M', 'M', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (78, 15, 'SP15-L', 'L', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (79, 15, 'SP15-XL', 'XL', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (80, 15, 'SP15-2XL', '2XL', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (81, 16, 'SP16-XS', 'XS', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (82, 16, 'SP16-S', 'S', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (83, 16, 'SP16-M', 'M', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (84, 16, 'SP16-L', 'L', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (85, 16, 'SP16-XL', 'XL', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (86, 16, 'SP16-2XL', '2XL', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (87, 17, 'SP17-XS', 'XS', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (88, 17, 'SP17-S', 'S', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (89, 17, 'SP17-M', 'M', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (90, 17, 'SP17-L', 'L', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (91, 17, 'SP17-XL', 'XL', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (92, 17, 'SP17-2XL', '2XL', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (93, 18, 'SP18-XS', 'XS', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (94, 18, 'SP18-S', 'S', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (95, 18, 'SP18-M', 'M', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (96, 18, 'SP18-L', 'L', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (97, 18, 'SP18-XL', 'XL', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (98, 18, 'SP18-2XL', '2XL', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (99, 19, 'SP19-XS', 'XS', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (100, 19, 'SP19-S', 'S', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (101, 19, 'SP19-M', 'M', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (102, 19, 'SP19-L', 'L', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (103, 19, 'SP19-XL', 'XL', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (104, 19, 'SP19-2XL', '2XL', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (105, 20, 'SP20-XS', 'XS', N'Tiêu chuẩn', 600000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (106, 20, 'SP20-S', 'S', N'Tiêu chuẩn', 600000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (107, 20, 'SP20-M', 'M', N'Tiêu chuẩn', 600000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (108, 20, 'SP20-L', 'L', N'Tiêu chuẩn', 600000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (109, 20, 'SP20-XL', 'XL', N'Tiêu chuẩn', 600000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (110, 20, 'SP20-2XL', '2XL', N'Tiêu chuẩn', 600000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (111, 21, 'SP21-XS', 'XS', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (112, 21, 'SP21-S', 'S', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (113, 21, 'SP21-M', 'M', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (114, 21, 'SP21-L', 'L', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (115, 21, 'SP21-XL', 'XL', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (116, 21, 'SP21-2XL', '2XL', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (117, 22, 'SP22-XS', 'XS', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (118, 22, 'SP22-S', 'S', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (119, 22, 'SP22-M', 'M', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (120, 22, 'SP22-L', 'L', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (121, 22, 'SP22-XL', 'XL', N'Tiêu chuẩn', 350000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (122, 23, 'SP23-XS', 'XS', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (123, 23, 'SP23-S', 'S', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (124, 23, 'SP23-M', 'M', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (125, 23, 'SP23-L', 'L', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (126, 23, 'SP23-XL', 'XL', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (127, 24, 'SP24-XS', 'XS', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (128, 24, 'SP24-S', 'S', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (129, 24, 'SP24-M', 'M', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (130, 24, 'SP24-L', 'L', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (131, 24, 'SP24-XL', 'XL', N'Tiêu chuẩn', 300000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (132, 25, 'SP25-XS', 'XS', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (133, 25, 'SP25-S', 'S', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (134, 25, 'SP25-M', 'M', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (135, 25, 'SP25-L', 'L', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (136, 25, 'SP25-XL', 'XL', N'Tiêu chuẩn', 250000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (137, 26, 'SP26-XS', 'XS', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (138, 26, 'SP26-S', 'S', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (139, 26, 'SP26-M', 'M', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (140, 26, 'SP26-L', 'L', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (141, 26, 'SP26-XL', 'XL', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (142, 27, 'SP27-XS', 'XS', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (143, 27, 'SP27-S', 'S', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (144, 27, 'SP27-M', 'M', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (145, 27, 'SP27-L', 'L', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (146, 27, 'SP27-XL', 'XL', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (147, 28, 'SP28-XS', 'XS', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (148, 28, 'SP28-S', 'S', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (149, 28, 'SP28-M', 'M', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (150, 28, 'SP28-L', 'L', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (151, 28, 'SP28-XL', 'XL', N'Tiêu chuẩn', 220000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (152, 29, 'SP29-XS', 'XS', N'Tiêu chuẩn', 800000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (153, 29, 'SP29-S', 'S', N'Tiêu chuẩn', 800000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (154, 29, 'SP29-M', 'M', N'Tiêu chuẩn', 800000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (155, 29, 'SP29-L', 'L', N'Tiêu chuẩn', 800000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (156, 29, 'SP29-XL', 'XL', N'Tiêu chuẩn', 800000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (157, 30, 'SP30-XS', 'XS', N'Tiêu chuẩn', 500000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (158, 30, 'SP30-S', 'S', N'Tiêu chuẩn', 500000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (159, 30, 'SP30-M', 'M', N'Tiêu chuẩn', 500000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (160, 30, 'SP30-L', 'L', N'Tiêu chuẩn', 500000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (161, 30, 'SP30-XL', 'XL', N'Tiêu chuẩn', 500000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (162, 31, 'SP31-XS', 'XS', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (163, 31, 'SP31-S', 'S', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (164, 31, 'SP31-M', 'M', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (165, 31, 'SP31-L', 'L', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (166, 31, 'SP31-XL', 'XL', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (167, 32, 'SP32-XS', 'XS', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (168, 32, 'SP32-S', 'S', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (169, 32, 'SP32-M', 'M', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (170, 32, 'SP32-L', 'L', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (171, 32, 'SP32-XL', 'XL', N'Tiêu chuẩn', 400000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (172, 33, 'SP33-XS', 'XS', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (173, 33, 'SP33-S', 'S', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (174, 33, 'SP33-M', 'M', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (175, 33, 'SP33-L', 'L', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (176, 33, 'SP33-XL', 'XL', N'Tiêu chuẩn', 450000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (177, 34, 'SP34-XS', 'XS', N'Tiêu chuẩn', 750000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (178, 34, 'SP34-S', 'S', N'Tiêu chuẩn', 750000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (179, 34, 'SP34-M', 'M', N'Tiêu chuẩn', 750000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (180, 34, 'SP34-L', 'L', N'Tiêu chuẩn', 750000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (181, 34, 'SP34-XL', 'XL', N'Tiêu chuẩn', 750000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (182, 35, 'SP35-XS', 'XS', N'Tiêu chuẩn', 650000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (183, 35, 'SP35-S', 'S', N'Tiêu chuẩn', 650000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (184, 35, 'SP35-M', 'M', N'Tiêu chuẩn', 650000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (185, 35, 'SP35-L', 'L', N'Tiêu chuẩn', 650000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (186, 35, 'SP35-XL', 'XL', N'Tiêu chuẩn', 650000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (187, 36, 'SP36-XS', 'XS', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (188, 36, 'SP36-S', 'S', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (189, 36, 'SP36-M', 'M', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (190, 36, 'SP36-L', 'L', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (191, 36, 'SP36-XL', 'XL', N'Tiêu chuẩn', 420000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (192, 37, 'SP37-XS', 'XS', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (193, 37, 'SP37-S', 'S', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (194, 37, 'SP37-M', 'M', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (195, 37, 'SP37-L', 'L', N'Tiêu chuẩn', 380000, 50, 1);
INSERT INTO [BienTheSanPham] ([MaBienThe], [MaSanPham], [MaSKU], [KichCo], [MauSac], [GiaBan], [SoLuongTon], [TrangThai])
VALUES (196, 37, 'SP37-XL', 'XL', N'Tiêu chuẩn', 380000, 50, 1);
SET IDENTITY_INSERT [BienTheSanPham] OFF;
GO
