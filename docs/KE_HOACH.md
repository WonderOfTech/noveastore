# KẾ HOẠCH PHÁT TRIỂN & PHÂN VIỆC — NOVEASTORE

*PM: Claude · Bắt đầu: 15/12/2026 · Đọc trước: [NGUYEN_TAC.md](NGUYEN_TAC.md), [DANH_GIA_HIEN_TRANG.md](DANH_GIA_HIEN_TRANG.md)*

## 1. Mục tiêu

1. Vá các lỗ hổng bảo mật & thanh toán (P0).
2. Bổ sung chức năng còn thiếu của một web bán thời trang hoàn chỉnh (lọc/sắp xếp, phí ship, mã giảm giá, đánh giá, yêu thích, trang thông tin, email).
3. Thiết kế lại giao diện theo một design system thống nhất, đẹp và chuẩn responsive.
4. Có CI build tự động và (nếu được duyệt) kiểm thử tự động.

## 2. Chiến lược chia đợt (tránh xung đột giữa các agent)

```
Đợt 0 (PM, xong) ──► Đợt 1 (4 agent song song) ──► Đợt 2 (5 agent song song) ──► Đợt 3 (UI từng trang) ──► Đợt 4 (hoàn thiện)
  nền tảng repo        T01 T02+T03 T12 T13DB          T04 T05 T06 T07 T08          T14 T15 T16 T17         T09 T10 T11 T18 T19
```

- **Đợt 1** làm "nền": dọn mã, bảo mật, design system, và **toàn bộ thay đổi CSDL trong một task duy nhất** (T13DB) — vì EDMX là file nóng, gộp lại để chỉ sửa một lần.
- **Đợt 2** làm tính năng trên nền CSDL + design system mới. Tính năng chèn vào trang khác bằng **partial view**.
- **Đợt 3** thiết kế lại từng trang, ghép các partial của đợt 2 vào.
- Một đợt chỉ bắt đầu khi PM đã merge đủ các task "chặn" của đợt trước.

## 3. Mức agent đề xuất

| Mức | Dùng cho | Gợi ý agent trên máy |
|---|---|---|
| **Nặng** | Bảo mật, thanh toán, CSDL, logic nhiều ràng buộc | Claude Opus (savvy-careful / savvy-heavy) |
| **Vừa** | Tính năng CRUD + view rõ yêu cầu | Claude Opus/Sonnet (savvy-medium) |
| **Thiết kế** | Design system, trang UI | Claude Opus + skill `frontend-design` / `ui-ux-pro-max` |
| **Nhẹ** | Dọn mã, cấu hình, tài liệu, CI | savvy-light / Haiku |

## 4. Bảng task

Trạng thái: `Chờ` · `Đang làm` · `PR mở` · `Xong` · `Chặn`

| ID | Task | Đợt | Mức | Phụ thuộc | Giữ file nóng | Trạng thái |
|---|---|---|---|---|---|---|
| T00 | Nền tảng repo, tách bí mật, tài liệu | 0 | PM | — | — | Xong |
| T01 | Dọn mã thừa + Dispose + CI build | 1 | Nhẹ | T00 | `.csproj` (xóa dòng) | Chờ |
| T02 | Bảo mật đăng nhập & cấu hình Release | 1 | Nặng | T00 | `Web.config` | PR mở |
| T03 | Thanh toán: IPN, tự hủy đơn treo, tách controller | 1 | Nặng | T00 | `GioHangController.cs` | Chờ |
| T12 | Design system + layout chung | 1 | Thiết kế | T00 | `_Layout.cshtml`, `noveastore.css` | Đã có PR (chờ duyệt) |
| T13DB | Thay đổi CSDL cho mọi tính năng mới | 1 | Nặng | T00 | `WebQuanAo.edmx` | Chờ |
| T04 | Lọc & sắp xếp sản phẩm | 2 | Vừa | T12, T13DB | — | Chờ |
| T05 | Phí vận chuyển + mã giảm giá (khách + admin) | 2 | Nặng | T03, T13DB | `GioHangController.cs` (sau T03) | Chờ |
| T06 | Đánh giá sản phẩm (khách + admin duyệt) | 2 | Vừa | T13DB | — | Chờ |
| T07 | Danh sách yêu thích | 2 | Vừa | T13DB | — | Chờ |
| T08 | Trang thông tin: Giới thiệu, Liên hệ, Chính sách, FAQ, Bảng size | 2 | Vừa | T12, T13DB | — | Chờ |
| T14 | UI: Header/Footer, Trang chủ, Danh sách SP, thẻ sản phẩm | 3 | Thiết kế | T04, T07 | `_Layout.cshtml` | Chờ |
| T15 | UI: Chi tiết sản phẩm | 3 | Thiết kế | T06, T07 | — | Chờ |
| T16 | UI: Giỏ hàng, Thanh toán, Đặt hàng thành công | 3 | Thiết kế | T05 | — | Chờ |
| T17 | UI: Tài khoản khách + trang Admin | 3 | Thiết kế | T12 | `Store.css` | Chờ |
| T09 | Email xác nhận đơn & đổi trạng thái | 4 | Vừa | T03 | — | Chờ |
| T10 | Giỏ hàng khách vãng lai + gộp khi đăng nhập | 4 | Nặng | T05 | `GioHangController.cs` | Chờ |
| T11 | Admin: cảnh báo tồn kho, quản lý liên hệ, xuất CSV | 4 | Vừa | T08, T17 | — | Chờ |
| T18 | SEO, hiệu năng, accessibility | 4 | Vừa | T14–T17 | `_Layout.cshtml` | Chờ |
| T19 | Dự án kiểm thử tự động | 4 | Vừa | T03, **cần chủ dự án duyệt gói MSTest** | `.sln` | Chặn |

---

## 5. Chi tiết từng task (giao cho agent)

> Mỗi agent: đọc `NGUYEN_TAC.md` → tạo nhánh/worktree → chạy `tools/setup-worktree.ps1` → làm → kiểm theo DoD → mở PR vào `main`.

### T01 — Dọn mã thừa + Dispose + CI build *(Nhẹ)*
- **Phạm vi**: `Views/sanphams/`, `Views/giohang/{Create,Edit,Delete,Details}.cshtml`, `Content/Site.css`, các controller (chỉ thêm `Dispose`), `WebThoiTrang.csproj`, `.github/workflows/build.yml`.
- **Việc**:
  1. Xác minh bằng grep từng view/CSS **không được tham chiếu** rồi mới xóa (và xóa dòng trong csproj). `Views/sanphams/Details.cshtml` **đang được dùng** — giữ lại.
  2. Thêm `protected override void Dispose(bool disposing)` giải phóng `db` cho mọi controller có `WebThoiTrangEntities`. **Không** sửa logic khác trong `GioHangController.cs`, `TaiKhoanController.cs` (để tránh đụng T02/T03 — chỉ thêm khối Dispose ở cuối class).
  3. Cho các controller trong `Areas/Admin/Controllers` kế thừa `AdminBaseController`.
  4. GitHub Actions `windows-latest`: `microsoft/setup-msbuild` + `nuget restore` + `msbuild` build Release. Tạo `ConnectionStrings.config`/`Secrets.config` rỗng từ file `.example` trong workflow để build qua.
- **Xong khi**: build 0 lỗi, workflow chạy xanh trên PR, site chạy bình thường (trang chủ, chi tiết, giỏ, admin).

### T02 — Bảo mật đăng nhập & cấu hình Release *(Nặng)*
- **Phạm vi**: `Helpers/MatKhauHelper.cs`, `Controllers/TaiKhoanController.cs`, `Web.config`, `Web.Release.config`, `Global.asax.cs`, script `database/` nếu cần cột mới (**phối hợp T13DB**, không tự sửa EDMX).
- **Việc**:
  1. Bỏ chấp nhận mật khẩu plaintext: khi đăng nhập mà DB còn plaintext và khớp → **băm lại ngay** (nâng cấp dần); viết script SQL báo cáo số tài khoản còn plaintext.
  2. Giới hạn đăng nhập sai: 5 lần/15 phút theo tên đăng nhập + IP (lưu `MemoryCache`, không cần cột DB) → thông báo chung chung, không lộ tài khoản có tồn tại hay không.
  3. `Web.Release.config`: `debug=false`, `customErrors mode="RemoteOnly"` + trang lỗi thân thiện, `requireSSL`, cookie `HttpOnly`/`SameSite=Lax`.
  4. Header bảo mật: `X-Content-Type-Options`, `X-Frame-Options: SAMEORIGIN`, `Referrer-Policy`; gỡ `X-AspNet-Version`, `X-AspNetMvc-Version`.
  5. Rà toàn bộ `[HttpPost]` thiếu `[ValidateAntiForgeryToken]`, action GET thay đổi dữ liệu (ví dụ `GioHang/Xoa` đang là GET → chuyển POST, **báo T03** vì cùng file; T02 chỉ ghi nhận, T03 sửa).
- **Xong khi**: đăng nhập tài khoản cũ plaintext vẫn được và DB đã chuyển sang hash; sai 6 lần bị chặn tạm; header xuất hiện trong response.

### T03 — Thanh toán: IPN, tự hủy đơn treo, tách controller *(Nặng)*
- **Phạm vi**: `Controllers/GioHangController.cs` (giữ file nóng), controller mới `Controllers/ThanhToanController.cs`, `Helpers/VNPayHelper.cs`, `Helpers/ZaloPayHelper.cs`, view `Views/giohang/ThanhToan*.cshtml` (chỉ đổi URL action).
- **Việc**:
  1. Tách toàn bộ phần VNPay/ZaloPay/QR sang `ThanhToanController` (giữ nguyên hành vi; cập nhật `Url.Action` trong view). Giữ **route cũ** hoạt động nếu cổng thanh toán đã cấu hình URL cũ (`GioHang/VNPayReturn`).
  2. Thêm `VNPay IPN` (`GET /ThanhToan/VNPayIpn`, trả JSON `RspCode` theo tài liệu VNPay) và `ZaloPay callback` (`POST`, xác thực MAC bằng Key2). Idempotent, đối chiếu số tiền.
  3. Đơn VNPay/ZaloPay/QR **chưa thanh toán quá 30 phút** → tự hủy + hoàn kho. Không thêm thư viện: kiểm tra "lười" khi admin mở danh sách đơn / khách mở lịch sử đơn, cộng một timer nhẹ trong `Global.asax` (`System.Threading.Timer`, 5 phút/lần, bắt mọi exception). Thời gian chờ đọc từ `appSettings`.
  4. Chuyển `GioHang/Xoa` sang POST + anti-forgery (theo ghi nhận của T02).
- **Xong khi**: luồng COD/QR/VNPay mô phỏng/ZaloPay sandbox vẫn chạy; gọi IPN 2 lần không đổi dữ liệu lần 2; đơn treo bị hủy và tồn kho được hoàn.

### T12 — Design system + layout chung *(Thiết kế)*
- **Phạm vi**: tạo `Content/css/noveastore.css`; `Views/Shared/_Layout.cshtml` (giữ file nóng); `Views/Shared/_CustomerLayout.cshtml`; partial mới `Views/Shared/_TheSanPham.cshtml`, `_Breadcrumb.cshtml`, `_PhanTrang.cshtml`.
- **Việc**:
  1. Định hướng: thời trang nữ thanh lịch — nền **trắng ngà / be nhạt**, màu nhấn **hồng đất (rosé) hoặc đen**, chữ tiêu đề serif (ví dụ *Playfair Display* / *Cormorant Garamond* từ Google Fonts), chữ thân *Inter*. Bỏ nền xanh xám `#afc3df`.
  2. Khai báo token: màu (primary, ink, muted, line, surface, success/warning/danger), font, cỡ chữ (scale), khoảng cách, bo góc, bóng đổ, breakpoint.
  3. Thành phần: nút (primary/outline/ghost), ô nhập, badge (Mới, Sale, Hết hàng), thẻ sản phẩm, breadcrumb, phân trang, toast, empty state.
  4. Chuyển **toàn bộ** `<style>` inline trong `_Layout.cshtml` sang file CSS. Không thay đổi nội dung các trang con (việc của đợt 3), chỉ đảm bảo chúng không vỡ.
  5. Tạo trang `/Home/StyleGuide` (chỉ admin xem) hiển thị tất cả thành phần để các agent đợt 3 dùng chung.
- **Xong khi**: mọi trang hiện có vẫn hiển thị đúng ở 375/768/1366px; style guide đầy đủ; ảnh chụp trước/sau trong PR.

### T13DB — Thay đổi CSDL cho mọi tính năng mới *(Nặng)*
- **Phạm vi**: `database/04_mo_rong_tinh_nang.sql`, `database/05_seed_mo_rong.sql`, `Models/WebQuanAo.edmx` + file sinh ra, các class model mới, `WebThoiTrang.csproj`.
- **Thiết kế (agent được tinh chỉnh nhưng phải ghi lý do trong PR)**:
  - `SanPham`: thêm `GiaGoc DECIMAL(18,2) NULL` (giá trước giảm, để hiện sale), `LuotXem INT NOT NULL DEFAULT 0`.
  - `DonHang`: thêm `TamTinh`, `PhiVanChuyen`, `GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0`, `MaGiamGiaApDung VARCHAR(30) NULL`, `NgayThanhToan DATETIME NULL`.
  - `MaGiamGia`(MaGiamGiaId, Code UNIQUE, Loai 'PhanTram'|'SoTien', GiaTri, GiamToiDa, DonToiThieu, SoLuong, DaDung, NgayBatDau, NgayKetThuc, TrangThai).
  - `DanhGia`(MaDanhGia, MaSanPham, MaNguoiDung, MaDonHang, SoSao 1–5 CHECK, NoiDung, NgayTao, HienThi BIT) — UNIQUE(MaNguoiDung, MaSanPham, MaDonHang).
  - `YeuThich`(MaNguoiDung, MaSanPham, NgayTao) — PK kép.
  - `LienHe`(MaLienHe, HoTen, Email, SoDienThoai, NoiDung, NgayGui, DaXuLy).
  - `CauHinh`(Khoa PK, GiaTri) — lưu phí ship (30000), ngưỡng miễn phí (500000), thời gian giữ đơn (30).
  - Index cho `BienTheSanPham(MaSanPham, GiaBan)`, `DonHang(MaNguoiDung, NgayDatHang)`.
- **Việc**: viết script idempotent, chạy trên DB cục bộ, cập nhật EDMX, seed vài mã giảm giá + đánh giá mẫu. **Không đổi tên/xóa cột cũ.**
- **Xong khi**: script chạy 2 lần không lỗi; build 0 lỗi; site cũ chạy bình thường.

### T04 — Lọc & sắp xếp sản phẩm *(Vừa)*
- **Phạm vi**: `Controllers/HomeController.cs` (action `DanhSachSanPham`), ViewModel lọc mới, partial `Views/Home/_BoLoc.cshtml`.
- **Việc**: lọc theo danh mục (theo **mã**, bỏ so khớp chuỗi "Áo"/"Áo Khoác"), khoảng giá, size, màu, còn hàng; sắp xếp mới nhất / giá tăng / giá giảm / bán chạy; giữ tham số trên URL (chia sẻ được); hoạt động không cần JS, có JS thì tự submit. Gợi ý tìm kiếm (autocomplete) qua endpoint JSON trả tối đa 8 sản phẩm.
- **Xong khi**: kết hợp nhiều bộ lọc đúng, phân trang giữ bộ lọc, truy vấn không N+1.

### T05 — Phí vận chuyển + mã giảm giá *(Nặng)*
- **Phạm vi**: `GioHangController.cs` (phần `ThanhToan`/`DatHang`, sau khi T03 merge), `Helpers/KhuyenMaiHelper.cs` mới, `Areas/Admin/Controllers/MaGiamGiaController.cs` + views, `Views/giohang/ThanhToan.cshtml` (chỉ phần tóm tắt tiền).
- **Việc**: tính `TamTinh → PhiVanChuyen (theo bảng CauHinh) → GiamGia → TongTien` **phía server**; áp mã bằng AJAX (kiểm tra hạn, số lượt, đơn tối thiểu, giảm tối đa); trừ lượt dùng trong cùng transaction đặt hàng; hoàn lượt khi hủy đơn. Admin CRUD mã. Cập nhật VNPay/ZaloPay dùng `TongTien` mới. Cập nhật nội dung chatbot nếu chính sách đổi.
- **Xong khi**: không thể sửa giá/phí từ client; 2 người dùng cùng lượt cuối của mã → chỉ 1 thành công.

### T06 — Đánh giá sản phẩm *(Vừa)*
- **Phạm vi**: `Controllers/DanhGiaController.cs`, partial `Views/Shared/_DanhGiaSanPham.cshtml`, `_SaoDanhGia.cshtml`, `Areas/Admin/Controllers/DanhGiaController.cs` + views, nút "Đánh giá" trong `Views/HoSo/ChiTietDon.cshtml`.
- **Việc**: chỉ khách có đơn **Đã giao** chứa sản phẩm mới được đánh giá; 1–5 sao + nội dung (giới hạn độ dài, chống XSS); hiển thị điểm trung bình, phân bố sao, phân trang; admin ẩn/hiện. Trang chi tiết SP chỉ thêm 1 dòng `@Html.Partial`.

### T07 — Danh sách yêu thích *(Vừa)*
- **Phạm vi**: `Controllers/YeuThichController.cs`, `Views/YeuThich/Index.cshtml`, partial `Views/Shared/_NutYeuThich.cshtml`, mục menu trong `Views/HoSo/_MenuHoSo.cshtml`.
- **Việc**: bật/tắt yêu thích bằng AJAX (POST + anti-forgery), chưa đăng nhập → mở modal đăng nhập sẵn có; trang danh sách yêu thích dùng `_TheSanPham`.

### T08 — Trang thông tin *(Vừa)*
- **Phạm vi**: `Controllers/ThongTinController.cs`, `Views/ThongTin/*`, xóa `Views/Home/About.cshtml`, `Contact.cshtml` (+ action) và chuyển hướng 301 URL cũ.
- **Việc**: Giới thiệu, Liên hệ (form lưu bảng `LienHe`, có chống spam đơn giản: honeypot + giới hạn tần suất), Chính sách giao hàng / đổi trả / bảo mật / thanh toán, FAQ (accordion), Bảng size. Nội dung chính sách **lấy chung một nguồn** với `ChatBotHelper` (không để 2 nơi lệch nhau). Nội dung tiếng Việt viết tự nhiên, phù hợp cửa hàng.

### T14 — UI Header/Footer, Trang chủ, Danh sách SP *(Thiết kế)*
- Header: logo, menu danh mục (lấy từ DB), ô tìm kiếm có gợi ý (T04), icon yêu thích + giỏ có **số lượng**, tài khoản; mobile dùng offcanvas. Footer đầy đủ (liên kết trang T08, mạng xã hội, đăng ký nhận tin – chỉ UI). Trang chủ: hero, danh mục, sản phẩm mới, bán chạy, banner khuyến mãi, cam kết (giao nhanh/đổi trả). Thẻ sản phẩm: ảnh thứ 2 khi hover, badge Sale/Mới/Hết hàng, giá gốc gạch ngang.

### T15 — UI Chi tiết sản phẩm *(Thiết kế)*
- Gallery lớn + thumbnail + phóng to; chọn màu đổi ảnh; chọn size báo tồn kho từng biến thể; modal bảng size; nút yêu thích; khu đánh giá (T06); sản phẩm liên quan dạng carousel; thanh "Thêm vào giỏ" dính dưới đáy trên mobile.

### T16 — UI Giỏ hàng & Thanh toán *(Thiết kế)*
- Stepper (Giỏ hàng → Thông tin → Thanh toán → Hoàn tất); tóm tắt đơn dính bên phải; ô mã giảm giá (T05); tự điền thông tin từ hồ sơ; validate phía client khớp server; trang thành công có mã đơn, tóm tắt, nút theo dõi đơn. Empty state giỏ hàng.

### T17 — UI Tài khoản khách + Admin *(Thiết kế)*
- Hồ sơ, đơn hàng (timeline trạng thái), đổi mật khẩu theo design system. Admin: dùng cùng token màu (bỏ nền `#b8c4de`), bảng gọn, bộ lọc, biểu đồ dashboard đồng bộ.

### T09 — Email đơn hàng *(Vừa)*
- Gửi email HTML khi đặt hàng thành công và khi admin đổi trạng thái (đang giao, đã giao, đã hủy). Dùng lại cấu hình SMTP sẵn có; gửi bất đồng bộ, lỗi email **không** làm hỏng đặt hàng. Mẫu email đồng bộ thương hiệu.

### T10 — Giỏ hàng khách vãng lai *(Nặng)*
- Giỏ lưu Session/cookie khi chưa đăng nhập; khi đăng nhập gộp vào giỏ DB (cộng số lượng, giới hạn theo tồn kho). Đặt hàng vẫn yêu cầu đăng nhập (hoặc đề xuất checkout khách — **hỏi PM trước**).

### T11 — Admin mở rộng *(Vừa)*
- Dashboard: danh sách biến thể sắp hết (≤ 5), đơn chờ xác nhận quá 24h. Quản lý liên hệ (đánh dấu đã xử lý). Xuất CSV đơn hàng theo khoảng ngày (UTF-8 BOM để Excel đọc tiếng Việt), không thêm thư viện.

### T18 — SEO, hiệu năng, accessibility *(Vừa)*
- URL thân thiện `/san-pham/{id}/{slug}` (slug sinh từ tên, không cần cột DB; URL cũ chuyển 301). `<meta description>`, Open Graph, `sitemap.xml`, `robots.txt`. Bundle + minify CSS/JS qua `BundleConfig`. Chạy Lighthouse (Chrome DevTools) cho 4 trang chính: mục tiêu Performance ≥ 80, Accessibility ≥ 90.

### T19 — Kiểm thử tự động *(Vừa, CHẶN chờ duyệt)*
- Đề xuất: thêm project `WebThoiTrang.Tests` (MSTest, cần gói NuGet `MSTest.TestFramework`, `MSTest.TestAdapter`). Test: `ChatBotHelper`, chữ ký `VNPayHelper`/`ZaloPayHelper`, tính tiền `KhuyenMaiHelper`, `MatKhauHelper`. Chạy trong CI của T01.

---

## 6. Quy trình làm việc giữa PM và agent

1. PM mở task (đổi trạng thái `Đang làm`, ghi tên agent/session).
2. Agent làm trong worktree riêng → PR vào `main` theo mẫu ở `NGUYEN_TAC.md` §6.
3. PM review (đọc diff, chạy build, kiểm thử nhanh trên IIS Express) → yêu cầu sửa hoặc merge.
4. Sau mỗi đợt: PM chạy kiểm thử hồi quy toàn site (luồng: xem SP → thêm giỏ → đặt COD → admin xác nhận → hủy/hoàn kho) rồi mở đợt sau.

## 7. Việc cần chủ dự án làm / quyết định

- [ ] **Đổi (rotate) Google Client Secret và Facebook App Secret** (đã từng nằm trong `Web.config` repo cũ), rồi điền vào `Secrets.config` cục bộ.
- [ ] Điền `SmtpPassword` (App Password Gmail) vào `Secrets.config` nếu muốn thử email.
- [ ] Duyệt thêm gói MSTest cho T19 (có/không).
- [ ] Quyết định có cho **đặt hàng không cần đăng nhập** (T10) hay không.
- [x] Duyệt định hướng màu/phông của T12 — **đã duyệt 15/12/2026** (agent vẫn gửi ảnh style guide trong PR).

## 8. Nhật ký quyết định

| Ngày | Quyết định | Lý do |
|---|---|---|
| 15/12/2026 | Repo mới **không mang lịch sử git** của repo cũ | Lịch sử cũ chứa khóa bí mật thật |
| 15/12/2026 | Giữ ASP.NET MVC 5 / EF6 Database-First | Đồ án đã ổn định, build sạch; viết lại tốn công, rủi ro cao |
| 15/12/2026 | Gộp mọi thay đổi CSDL vào một task (T13DB) | EDMX là file sinh tự động, sửa song song sẽ xung đột |
| 15/12/2026 | Duyệt hướng thiết kế T12: nền trắng ngà/be nhạt, nhấn hồng đất, tiêu đề serif, thân Inter | Chủ dự án duyệt |
| 15/12/2026 | Worktree của agent đặt tại `.worktrees/<task>` (bỏ qua bằng `.git/info/exclude`) | Phiên agent mở chung thư mục gốc; tránh đụng nhánh của nhau |
| 15/12/2026 | T12: **xóa `Content/Site.css`**, thay bằng `Content/css/noveastore.css` (cả trong csproj và `BundleConfig`) | Là phần dư của mẫu MVC mặc định, chỉ bó `~/Content/css` mà không view nào render; luật `input,select,textarea{max-width:280px}` còn gây hại cho form |
| 15/12/2026 | T12: giữ alias cũ `--brand`, `--brand-dark`, `--ink`, `--muted`, `--line`, `--surface`, `--page` trong `noveastore.css` | Để trang con chưa thiết kế lại (T14–T17) tự đổi tông mà không vỡ; xóa alias khi T14–T17 xong |
| 15/12/2026 | T12: `Home/Index.cshtml` vẫn giữ `<style>` riêng (nền xanh/tím `--nv-blue`) | Nội dung trang con thuộc T14, T12 không thiết kế lại |
| 15/12/2026 | T12: `_CustomerLayout.cshtml` viết lại thành layout lồng (tiêu đề, breadcrumb) trên `_Layout`; chưa trang nào dùng | Tệp cũ chỉ là đoạn CSS đặt nhầm chỗ; T14–T17 chọn dùng hay không |
| 15/12/2026 | T12: trang `/Home/StyleGuide` tự kiểm tra `AuthHelper.LaAdmin()` (chưa đăng nhập → đăng nhập; không phải admin → `KhongCoQuyen`) | Chỉ admin xem được, không cần thêm khu vực/bộ lọc mới |
| 15/12/2026 | T12: header lưới 3 cột (logo \| menu giữa \| icon) ở ≥992px; tiêu đề h1–h3 dùng Playfair Display | Menu căn giữa thật sự dù độ dài tên người dùng khác nhau |
| 15/12/2026 | T02: mật khẩu plaintext cũ chỉ còn được chấp nhận **một lần** để băm lại BCrypt ngay khi đăng nhập; `MatKhauHelper.KiemTra` chỉ nhận BCrypt | Bỏ đường so khớp plaintext vĩnh viễn mà không khóa người dùng cũ |
| 15/12/2026 | T02: giới hạn đăng nhập sai 5 lần/15 phút theo (tên đăng nhập + IP) bằng `MemoryCache` trong tiến trình | Không cần gói mới; chấp nhận bộ đếm mất khi khởi động lại ứng dụng (một máy chủ) |

## 9. Vấn đề phát sinh

*(Agent ghi vào đây những vấn đề ngoài phạm vi task của mình.)*

| Ngày | Người phát hiện | Vấn đề | Đề xuất |
|---|---|---|---|
| 15/12/2026 | T02 | `GioHangController`: `[HttpGet] Xoa` xóa dòng giỏ hàng qua GET | T03 chuyển sang POST + `[ValidateAntiForgeryToken]` |
| 15/12/2026 | T02 | `GioHangController`: `[HttpGet] ThanhToanZaloPay` và `[HttpGet] VNPayReturn` gọi `SaveChanges` (đánh dấu đã thanh toán) trong action GET | T03 chuyển xác nhận sang IPN/callback có kiểm chữ ký; trang return chỉ hiển thị |
| 15/12/2026 | T02 | `TaiKhoan/GuiMaQuenMatKhauAjax` trả "Không tìm thấy tài khoản…" → lộ tài khoản có tồn tại | Trả thông báo chung + giới hạn số lần gửi mã |
| 15/12/2026 | T02 | Callback Google/Facebook đưa `ex.Message`/nội dung lỗi Facebook vào `TempData` hiển thị cho người dùng | Ghi log phía máy chủ, hiển thị thông báo chung |
| 15/12/2026 | T02 | Chưa có giới hạn theo IP trên mọi tên đăng nhập (dò mật khẩu rải nhiều tài khoản) và chưa có HSTS | Thêm giới hạn theo IP; bật HSTS khi đã chạy HTTPS thật |
| 15/12/2026 | T02 | `HoSo/DoiMatKhau` dùng `MatKhauHelper.KiemTra` (chỉ BCrypt): tài khoản còn plaintext đang giữ cookie cũ phải đăng nhập lại một lần trước khi đổi mật khẩu | Chấp nhận (CSDL hiện có 0 tài khoản plaintext theo `database/90_bao_cao_mat_khau_plaintext.sql`) |
