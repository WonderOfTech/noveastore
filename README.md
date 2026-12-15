# NOVEASTORE

Website thương mại điện tử thời trang nữ — ASP.NET MVC 5 · Entity Framework 6 · SQL Server · Bootstrap 5.

> Phát triển tiếp từ đồ án môn Lập trình Web (HUFLIT). Kế hoạch và quy tắc làm việc:
> - [docs/NGUYEN_TAC.md](docs/NGUYEN_TAC.md) — nguyên tắc bắt buộc
> - [docs/KE_HOACH.md](docs/KE_HOACH.md) — kế hoạch & bảng phân việc
> - [docs/DANH_GIA_HIEN_TRANG.md](docs/DANH_GIA_HIEN_TRANG.md) — đánh giá hiện trạng

## Chức năng chính

- Khách hàng: duyệt/tìm sản phẩm theo danh mục, biến thể size–màu, giỏ hàng, đặt hàng, thanh toán COD / QR / VNPay / ZaloPay (sandbox), hồ sơ, lịch sử & hủy đơn, đăng nhập Google/Facebook, quên mật khẩu qua OTP, chatbot tư vấn.
- Quản trị (`/Admin`): tổng quan, danh mục, sản phẩm, biến thể, hình ảnh, đơn hàng (in/gửi hóa đơn), người dùng, báo cáo lợi nhuận.

## Yêu cầu

- Windows, Visual Studio 2022+ (đã thử VS 18 Community) với workload *ASP.NET and web development*
- .NET Framework 4.7.2 Developer Pack
- SQL Server (Express trở lên) + SSMS
- IIS Express

## Cài đặt

1. **CSDL** — chạy lần lượt trong SSMS:
   `database/01_schema.sql` → `02_seed_san_pham.sql` → `03_seed_don_hang.sql` → các script số lớn hơn (nếu có).
2. **Chuỗi kết nối** — chép `WebThoiTrang/ConnectionStrings.example.config` thành `ConnectionStrings.config`, sửa `data source` thành tên SQL Server của bạn.
3. **Bí mật** — chép `WebThoiTrang/Secrets.example.config` thành `Secrets.config`, điền khóa sandbox VNPay/ZaloPay, Google/Facebook, mật khẩu ứng dụng Gmail (không có vẫn chạy, chỉ thiếu các chức năng tương ứng).
   Hai file này **đã được gitignore — không bao giờ commit**.
4. **Gói NuGet** — mở `WebThoiTrang.sln` bằng Visual Studio để tự restore, hoặc:
   ```powershell
   & "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" WebThoiTrang.sln -t:restore -p:RestorePackagesConfig=true
   ```
5. **Chạy** — F5 trong Visual Studio, hoặc:
   ```powershell
   & "C:\Program Files\IIS Express\iisexpress.exe" /path:D:\DuAnCaNhan\noveastore\WebThoiTrang /port:54841
   ```
   Mở http://localhost:54841/

Làm việc trong git worktree mới: chạy `tools/setup-worktree.ps1` để chép `packages/` và file cấu hình cục bộ.

## Cấu trúc

```
WebThoiTrang/
  Areas/Admin/      Khu quản trị (controllers, views, view models)
  Controllers/      Controller phía khách hàng
  Helpers/          Xác thực, giỏ hàng, VNPay, ZaloPay, chatbot, ảnh
  Models/           EF6 Database-First (WebQuanAo.edmx) + ViewModel
  Views/            Razor views
  Content/          CSS, ảnh sản phẩm
database/           Script tạo & seed CSDL (đánh số thứ tự)
docs/               Nguyên tắc, kế hoạch, đánh giá
tools/              Script hỗ trợ
```

## Nhóm phát triển ban đầu

Đồ án nhóm — HUFLIT, Lập trình Web, HK1 năm 2.
