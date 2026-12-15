# ĐÁNH GIÁ HIỆN TRẠNG NOVEASTORE

*Ngày đánh giá: 15/12/2026 · Người đánh giá: PM (Claude) · Nguồn: repo `WebThoiTrang1` (66 commit, nhánh `main`).*

## 1. Những gì đã có (nền tảng tốt, giữ lại)

**Khách hàng**
- Trang chủ (banner, danh mục, sản phẩm nổi bật/mới, phân trang), lọc theo danh mục, tìm theo tên.
- Chi tiết sản phẩm: biến thể size/màu, ảnh theo màu, tồn kho, sản phẩm cùng danh mục.
- Đăng ký / đăng nhập (form + modal AJAX), đăng nhập Google & Facebook (OAuth), quên mật khẩu qua OTP email.
- Giỏ hàng lưu DB theo người dùng; đặt hàng có transaction `Serializable`, trừ tồn kho, kiểm tra tồn.
- Thanh toán: COD, QR chuyển khoản (VietQR), VNPay sandbox (+ chế độ mô phỏng), ZaloPay sandbox.
- Hồ sơ cá nhân, đổi mật khẩu, lịch sử đơn (lọc theo trạng thái), hủy đơn (hoàn tồn kho), mua lại.
- Chatbot tư vấn theo luật (tìm sản phẩm theo giá/size, tra đơn, chính sách).

**Quản trị (`/Admin`)**
- Dashboard tổng quan; CRUD danh mục, sản phẩm, biến thể, ảnh (upload nhiều ảnh theo màu).
- Quản lý đơn: lọc, chi tiết, cập nhật trạng thái (hoàn kho khi hủy), in hóa đơn, gửi hóa đơn qua email.
- Quản lý người dùng: tạo, khóa/mở, đổi vai trò, đặt lại mật khẩu. Báo cáo lợi nhuận/doanh thu.

**Kỹ thuật**: Build sạch 0 lỗi (MSBuild VS 18). CSRF token trên các POST. Phân quyền admin bằng bộ lọc toàn cục. BCrypt. Có 37 sản phẩm mẫu + đơn mẫu.

## 2. Vấn đề nghiêm trọng (ưu tiên P0)

| # | Vấn đề | Ảnh hưởng | Trạng thái |
|---|---|---|---|
| S1 | `Web.config` trong repo cũ **chứa khóa thật**: Google Client Secret, Facebook App Secret, VNPay HashSecret, ZaloPay Key1/Key2 (nằm trong lịch sử git). | Lộ khóa nếu repo bị công khai. | **Đã xử lý ở repo mới**: chuyển sang `Secrets.config` (gitignore), repo mới không mang lịch sử cũ. **Chủ dự án cần đổi (rotate) Google/Facebook secret.** |
| S2 | `MatKhauHelper.KiemTra` chấp nhận mật khẩu **dạng chữ thường** nếu DB chưa băm. | Tài khoản cũ lưu plaintext. | T02 |
| S3 | Không giới hạn số lần đăng nhập sai (chỉ OTP có đếm). | Dò mật khẩu. | T02 |
| S4 | Không có **IPN** VNPay / callback ZaloPay; chỉ dựa vào trang return trên trình duyệt. | Khách đóng tab → đơn đã trả tiền vẫn "Chưa thanh toán". | T03 |
| S5 | Đơn online chưa thanh toán **giữ tồn kho vĩnh viễn**. | Hàng bị "khóa" ảo. | T03 |
| S6 | `compilation debug="true"`, chưa có `customErrors`/security headers cho bản Release. | Lộ thông tin lỗi. | T02 |

## 3. Thiếu sót chức năng

| Mức | Thiếu sót | Task |
|---|---|---|
| P1 | **Phí vận chuyển** không được tính (chatbot nói 30.000 đ, miễn phí từ 500.000 đ — nhưng checkout không áp dụng). | T05 |
| P1 | Không có **mã giảm giá / khuyến mãi**, không có giá gốc–giá sale. | T05 |
| P1 | Tìm kiếm chỉ theo tên; **không lọc theo giá, size, màu; không sắp xếp**. | T04 |
| P1 | Không có **đánh giá / bình luận sản phẩm**. | T06 |
| P1 | Trang **Giới thiệu, Liên hệ** vẫn là nội dung mẫu của Microsoft ("One Microsoft Way…"). Không có trang chính sách, FAQ, bảng size. | T08 |
| P2 | Không có **danh sách yêu thích**. | T07 |
| P2 | Không gửi **email xác nhận đơn / cập nhật trạng thái** cho khách (chỉ admin gửi hóa đơn thủ công). | T09 |
| P2 | Bắt buộc đăng nhập mới thêm giỏ hàng (không có giỏ cho khách vãng lai). | T10 |
| P2 | Admin: không có cảnh báo sắp hết hàng, quản lý liên hệ, xuất CSV đơn hàng. | T11 |
| P3 | SEO: không có URL thân thiện (slug), meta description, Open Graph, sitemap. | T18 |

## 4. Chất lượng mã

- **Mã thừa từ scaffold**: `Views/sanphams/{Create,Edit,Delete,Index}.cshtml`, `Views/giohang/{Create,Edit,Delete,Details}.cshtml`, có thể cả `Site.css` → không controller nào dùng. (T01)
- `DbContext` không được `Dispose` trong hầu hết controller (chỉ `AdminBaseController` có). (T01)
- Một số controller admin kế thừa `Controller` thay vì `AdminBaseController` (vẫn được bảo vệ nhờ bộ lọc toàn cục, nhưng không nhất quán). (T01)
- `GioHangController.cs` **1.161 dòng** gánh cả giỏ hàng, đặt hàng, 3 cổng thanh toán, lịch sử đơn → khó bảo trì, dễ xung đột khi nhiều người sửa. (T03 tách phần thanh toán)
- Không có kiểm thử tự động, không có CI. (T19, T20)
- Tên thư mục view lẫn chữ hoa/thường (`giohang`, `sanphams`, `HoSo`).

## 5. Giao diện

Chụp thực tế ở 1366px và 375px:
- **Màu nền xanh xám `#afc3df`** cho toàn trang không hợp với hình ảnh thời trang nữ tông hồng/pastel → trông "cũ" và lạc tông.
- **Hai hệ màu khác nhau**: trang khách `--brand: #4f6bed`, trang admin `--brand: #4f46e5`, nền `#b8c4de`. Không có design system chung.
- CSS viết **inline trong `_Layout.cshtml` (383 dòng)** và `Index.cshtml` (695 dòng) → khó tái sử dụng.
- Logo chữ "NOVEA" kiểu viết tay, không đồng bộ với font Inter của trang.
- Menu ở ~800px rớt dòng ("Trang chủ", "Áo Kiểu" bị gãy 2 dòng); viết hoa không thống nhất ("Áo Kiểu" / "Áo khoac" thiếu dấu).
- Thiếu ô tìm kiếm trên header, thiếu số lượng trên icon giỏ hàng, footer sơ sài.
- Trang chi tiết sản phẩm: ảnh nhỏ so với khung, nhiều khoảng trống, chưa có phóng to ảnh, chưa có bảng size, chưa có đánh giá.
- Mobile: hero và danh mục ổn; nút chat che nội dung.

## 6. Môi trường trên máy

| Công cụ | Trạng thái |
|---|---|
| Visual Studio 18 Community + MSBuild | Có — build OK |
| .NET Framework 4.7.2 targeting pack | Có |
| IIS Express | Có — chạy OK ở cổng 54841 |
| SQL Server (instance mặc định `.`) + CSDL `WebThoiTrang` | Có |
| git, gh (đăng nhập `WonderOfTech`), Node 24 | Có |
| NuGet CLI | Không có (không cần: thư mục `packages/` đã được chép sẵn cục bộ) |
| Khung kiểm thử (MSTest) | **Chưa có** — cần chủ dự án duyệt trước khi thêm (T19) |
