# NGUYÊN TẮC DỰ ÁN NOVEASTORE

> Tài liệu **bắt buộc đọc** trước khi bắt đầu bất kỳ task nào, áp dụng cho mọi người và mọi AI Agent.
> Nếu yêu cầu của task mâu thuẫn với tài liệu này thì **dừng lại và hỏi** quản lý dự án (PM) / chủ dự án.

---

## 1. Tổng quan và công nghệ cố định

| Thành phần | Công nghệ | Ghi chú |
|---|---|---|
| Web | ASP.NET MVC 5, .NET Framework **4.7.2**, Razor | **Không** chuyển sang ASP.NET Core |
| Dữ liệu | Entity Framework 6, **Database-First** (`Models/WebQuanAo.edmx`) | SQL Server, CSDL `WebThoiTrang` |
| Giao diện | Bootstrap **5.3**, Font Awesome 6, jQuery 3.7 | Không thêm React/Vue/Tailwind |
| Mật khẩu | BCrypt.Net-Next | |
| Thanh toán | COD, chuyển khoản QR (VietQR), VNPay sandbox, ZaloPay sandbox | |

**Không được tự ý**: đổi framework, thêm gói NuGet/npm, cài công cụ mới, đổi cấu trúc thư mục. Cần thì ghi lý do vào PR / báo PM, và **chỉ làm sau khi chủ dự án đồng ý**.

### Lệnh chuẩn

```powershell
# Build (phải 0 lỗi trước khi mở PR)
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" WebThoiTrang.sln -p:Configuration=Debug -v:minimal -nologo

# Chạy thử
& "C:\Program Files\IIS Express\iisexpress.exe" /path:D:\DuAnCaNhan\noveastore\WebThoiTrang /port:54841
# -> http://localhost:54841/   (khu quản trị: /Admin)
```

---

## 2. Bảo mật (KHÔNG ĐƯỢC VI PHẠM)

1. **Không bao giờ commit bí mật.** Khóa API, mật khẩu SMTP, client secret, chuỗi kết nối chỉ nằm trong
   `WebThoiTrang/Secrets.config` và `WebThoiTrang/ConnectionStrings.config` (đã có trong `.gitignore`).
   `Web.config` chỉ giữ khóa **rỗng** làm chỗ trống. Thêm khóa mới → thêm vào `Secrets.example.config` với giá trị rỗng.
2. Mọi action `[HttpPost]` phải có `[ValidateAntiForgeryToken]`; form phải có `@Html.AntiForgeryToken()`.
   Action thay đổi dữ liệu **không** được dùng `HttpGet`.
3. Kiểm tra quyền sở hữu (chống IDOR): khách chỉ được xem/sửa dữ liệu của chính mình
   (dùng lại mẫu `TimDonCuaKhach(...)` trong `GioHangController`). Khu `/Admin` đã được bảo vệ bởi
   `AdminAreaAuthorizeAttribute` toàn cục — **không gỡ** bộ lọc này.
4. Chỉ truy vấn qua LINQ/EF. **Cấm** nối chuỗi SQL. Nếu bắt buộc dùng SQL thô thì phải tham số hóa.
5. Không dùng `Html.Raw` với dữ liệu do người dùng nhập.
6. Mật khẩu luôn băm bằng `MatKhauHelper.Bam` (BCrypt). Không log/hiển thị mật khẩu, OTP, token.
7. Upload file: kiểm tra phần mở rộng **và** nội dung (MIME), giới hạn dung lượng, đổi tên file ngẫu nhiên — dùng `AnhHelper`.
8. Callback/IPN thanh toán: **luôn** xác thực chữ ký **và** đối chiếu số tiền, mã đơn trước khi đổi trạng thái.
   Xử lý phải idempotent (gọi lại nhiều lần không sai dữ liệu).
9. Thông báo lỗi cho người dùng không lộ stack trace / thông tin hệ thống.

---

## 3. Cơ sở dữ liệu

1. **Mọi thay đổi schema** = một file script mới trong `database/` theo số thứ tự: `NN_mo_ta_ngan.sql`
   (ví dụ `04_them_ma_giam_gia.sql`). Script phải **chạy lại được nhiều lần** (`IF NOT EXISTS`, `IF COL_LENGTH(...) IS NULL`).
2. **Không sửa** script đã được merge vào `main`; cần đổi thì viết script mới.
3. **Cấm** `DROP DATABASE`, `DROP TABLE`, `TRUNCATE`, `DELETE` không có `WHERE` trên CSDL dùng chung. Dữ liệu mẫu chỉ thêm qua script seed.
4. Sau khi đổi schema phải **cập nhật EDMX** (Update Model from Database trong Visual Studio) và commit các file sinh ra
   (`*.edmx`, `*.Context.cs`, `*.tt` sinh ra class) **trong cùng PR**. Chỉ **một** task được sửa EDMX tại một thời điểm (xem mục 7).
5. Tiền: `DECIMAL(18,2)`, hiển thị dạng `350.000 đ`. Ngày giờ: `DATETIME`, lưu giờ máy chủ (VN).
6. Trạng thái đơn hàng dùng hằng trong `Models/TrangThaiDon.cs`, không gõ chuỗi trực tiếp ở nơi mới.
7. Tên bảng/cột: tiếng Việt không dấu, PascalCase, theo đúng phong cách hiện có (`MaDonHang`, `TenSanPham`).

---

## 4. Quy ước viết mã

1. **Đặt tên**: định danh tiếng Việt không dấu, PascalCase cho class/method/property, camelCase cho biến cục bộ
   (`LayGioHang()`, `tongTien`). Comment bằng tiếng Việt, ngắn, giải thích *vì sao*.
2. **Controller mỏng**: logic nghiệp vụ dùng lại → đưa vào `Helpers/` (hoặc `Services/` nếu được PM tạo). Không copy-paste khối logic dài.
3. `WebThoiTrangEntities` phải được giải phóng: override `Dispose(bool)` trong controller hoặc dùng `using`.
4. Dữ liệu chính của view truyền qua **ViewModel** (`Models/ViewModel/`, `Areas/Admin/Models/`), không dùng `ViewBag` cho dữ liệu chính.
5. Gọi HTTP ra ngoài (VNPay, ZaloPay, Google…) dùng `async/await`, có timeout và bắt lỗi.
6. **Dự án dùng csproj kiểu cũ**: mỗi file `.cs`, `.cshtml`, `.css`, `.js`, ảnh mới **phải được thêm vào `WebThoiTrang.csproj`**
   (`<Compile Include=...>` / `<Content Include=...>`), nếu không sẽ không được build/publish. Xóa file thì xóa luôn dòng trong csproj.
7. Không để lại code chết, file scaffold không dùng, `Console.WriteLine`, comment code cũ.
8. Mã hóa file: **UTF-8 có BOM** cho `.cs`/`.cshtml` (giống file hiện có) để tiếng Việt hiển thị đúng; xuống dòng CRLF.

---

## 5. Giao diện (UI/UX)

1. **Một nguồn design token**: màu, font, bo góc, bóng đổ khai báo bằng CSS variables trong
   `Content/css/noveastore.css` (task T12 tạo). Không hard-code mã màu mới trong view; **không thêm khối `<style>` inline mới** vào view.
2. Phong cách: thời trang nữ — thanh lịch, tối giản, nhiều khoảng trắng, ảnh sản phẩm là trọng tâm. Đồng bộ giữa trang khách và trang quản trị.
3. **Responsive bắt buộc**: kiểm tra ở 375px (mobile), 768px (tablet), 1366px (desktop). Không cuộn ngang, menu không rớt dòng.
4. **Khả năng truy cập**: ảnh có `alt` mô tả; input có `<label>`; độ tương phản chữ đạt WCAG AA; có trạng thái `:focus-visible`; nút bấm vùng chạm ≥ 44px trên mobile.
5. Chữ hiển thị: **tiếng Việt có dấu đầy đủ**, viết hoa nhất quán (ví dụ: "Áo khoác" — không lúc "Áo Khoác" lúc "Áo khoác").
6. Mọi trang danh sách có **trạng thái rỗng** (empty state), mọi form có thông báo lỗi rõ ràng cạnh ô nhập, mọi thao tác có phản hồi (toast/alert).
7. Ảnh: `loading="lazy"` (trừ ảnh đầu trang), có `width`/`height` hoặc `aspect-ratio` để tránh giật bố cục.
8. Tái sử dụng: thành phần lặp lại (thẻ sản phẩm, phân trang, breadcrumb, sao đánh giá) làm thành **partial view** `Views/Shared/_TenThanhPhan.cshtml`.

---

## 6. Quy trình Git

1. **Không commit/push trực tiếp lên `main`.** Mỗi task = 1 nhánh = 1 Pull Request.
2. Tên nhánh: `feature/T05-ma-giam-gia`, `fix/T02-bao-mat-dang-nhap`, `ui/T14-trang-chu`, `docs/...`, `chore/...`.
3. Commit theo Conventional Commits, mô tả tiếng Việt: `feat(giohang): thêm áp dụng mã giảm giá`, `fix(vnpay): ...`, `style(ui): ...`.
4. PR nhỏ, tập trung đúng phạm vi task. Mô tả PR gồm: **Mục tiêu · Thay đổi chính · Script CSDL (nếu có) · Cách kiểm thử · Ảnh chụp trước/sau (với UI)**.
5. Trước khi mở PR: `git fetch && git rebase origin/main`, build 0 lỗi, tự chạy thử.
6. **Cấm** `git push --force` lên `main`, cấm viết lại lịch sử chung, cấm commit file `bin/`, `obj/`, `packages/`, `.vs/`, file `.docx`/video.
7. PM review và merge. Agent không tự merge PR của chính mình.

---

## 7. Phối hợp nhiều AI Agent

1. Mỗi agent **chỉ sửa các file trong phạm vi task** được ghi trong `docs/KE_HOACH.md`. Cần sửa file ngoài phạm vi → ghi chú trong PR và báo PM.
2. **File "nóng"** (nhiều task cùng đụng) — chỉ một task giữ tại một thời điểm, theo cột "Giữ file nóng" trong kế hoạch:
   `Views/Shared/_Layout.cshtml`, `Models/WebQuanAo.edmx` (+ file sinh ra), `WebThoiTrang.csproj`, `Web.config`,
   `Controllers/GioHangController.cs`, `Content/css/noveastore.css`.
   Với `WebThoiTrang.csproj`: được phép **thêm dòng** cho file mới của mình; khi rebase gặp xung đột thì giữ cả hai phía.
3. Tính năng mới cần chèn vào trang của task khác → làm thành **partial view** riêng, ở trang chủ chỉ thêm **một dòng** `@Html.Partial(...)`.
4. Mỗi agent làm trong **git worktree / nhánh riêng**, không làm chung thư mục làm việc với agent khác.
5. Khi xong task: cập nhật trạng thái task trong `docs/KE_HOACH.md` (trong cùng PR) và ghi lại quyết định quan trọng vào mục "Nhật ký quyết định".
6. Gặp vấn đề vượt phạm vi (lỗi ở module khác, thiết kế chưa rõ) → **không tự sửa lan**, ghi vào mục "Vấn đề phát sinh" của kế hoạch.

---

## 8. Định nghĩa "Hoàn thành" (Definition of Done)

Một task chỉ được coi là xong khi **tất cả** đều đúng:

- [ ] Build `WebThoiTrang.sln` bằng MSBuild: **0 lỗi**, không thêm cảnh báo mới.
- [ ] Chạy thử bằng IIS Express, đi hết luồng chính của task + 1 luồng lỗi (dữ liệu sai, chưa đăng nhập, không có quyền).
- [ ] UI: chụp ảnh ở 375px và 1366px, không vỡ bố cục, không lỗi trong console trình duyệt.
- [ ] Không còn bí mật, code chết, file thừa trong diff. File mới đã có trong `.csproj`.
- [ ] Script CSDL (nếu có) chạy được 2 lần liên tiếp không lỗi.
- [ ] Đã cập nhật `docs/KE_HOACH.md` và README (nếu đổi cách cài đặt/chạy).
- [ ] Báo cáo trung thực trong PR: cái gì đã kiểm, cái gì **chưa** kiểm được.

---

## 9. Những điều tuyệt đối không làm

- Commit khóa bí mật / mật khẩu thật; dán bí mật vào PR, issue, log.
- Xóa hoặc ghi đè dữ liệu thật trong CSDL; chạy script phá hủy.
- Tự cài phần mềm, gói NuGet/npm, extension khi chưa được chủ dự án đồng ý.
- Tắt kiểm tra chống giả mạo (anti-forgery), bộ lọc phân quyền admin, xác thực chữ ký thanh toán.
- Thực hiện giao dịch thanh toán thật (chỉ dùng môi trường sandbox / chế độ mô phỏng).
- Sửa file ngoài phạm vi task mà không báo; force-push lên `main`.
