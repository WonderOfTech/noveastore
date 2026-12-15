# NOVEASTORE — hướng dẫn cho AI Agent

Trước khi làm bất cứ việc gì, ĐỌC:
1. `docs/NGUYEN_TAC.md` — nguyên tắc bắt buộc (bảo mật, CSDL, quy ước mã, UI, git, phối hợp agent, Definition of Done).
2. `docs/KE_HOACH.md` — tìm task được giao (T01, T02, …), chỉ sửa file trong phạm vi task đó.

Tóm tắt nhanh:
- ASP.NET MVC 5 / .NET Framework 4.7.2 / EF6 Database-First / SQL Server / Bootstrap 5.3. Không đổi stack, không cài gói mới khi chưa được duyệt.
- Không commit bí mật (`Secrets.config`, `ConnectionStrings.config` bị gitignore). Không push thẳng `main`.
- csproj kiểu cũ: file mới phải thêm vào `WebThoiTrang/WebThoiTrang.csproj`.
- File `.cs`/`.cshtml`: UTF-8 có BOM, CRLF, định danh tiếng Việt không dấu PascalCase.
- Worktree mới: `powershell -ExecutionPolicy Bypass -File tools\setup-worktree.ps1`.
- Build: `"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" WebThoiTrang.sln -p:Configuration=Debug -v:minimal -nologo`
- Chạy: `"C:\Program Files\IIS Express\iisexpress.exe" /path:<thư mục worktree>\WebThoiTrang /port:<cổng riêng>` (mỗi agent dùng cổng khác nhau, ví dụ 54841 + số task).
