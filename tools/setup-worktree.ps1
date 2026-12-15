# Chuẩn bị một worktree / bản clone mới để build và chạy được NOVEASTORE.
# Chép thư mục packages/ và 2 file cấu hình cục bộ (không có trong git) từ thư mục gốc của dự án.
# Cách dùng (chạy tại thư mục gốc của worktree):
#   powershell -ExecutionPolicy Bypass -File tools\setup-worktree.ps1
#   powershell -ExecutionPolicy Bypass -File tools\setup-worktree.ps1 -Nguon D:\DuAnCaNhan\noveastore
param(
    [string]$Nguon = "D:\DuAnCaNhan\noveastore"
)

$ErrorActionPreference = "Stop"
$Dich = Split-Path -Parent $PSScriptRoot

if ((Resolve-Path $Nguon).Path -eq (Resolve-Path $Dich).Path) {
    Write-Host "Đang ở chính thư mục gốc, không cần chép." -ForegroundColor Yellow
    exit 0
}

# 1. Gói NuGet (bị gitignore)
if (-not (Test-Path "$Dich\packages")) {
    Write-Host "Chép packages/ ..."
    Copy-Item "$Nguon\packages" "$Dich\packages" -Recurse
}

# 2. File cấu hình cục bộ: ưu tiên bản thật ở thư mục gốc, nếu không có thì dùng bản mẫu
foreach ($ten in @("ConnectionStrings.config", "Secrets.config")) {
    $dichFile = "$Dich\WebThoiTrang\$ten"
    if (Test-Path $dichFile) { continue }
    $nguonFile = "$Nguon\WebThoiTrang\$ten"
    if (-not (Test-Path $nguonFile)) {
        $nguonFile = "$Dich\WebThoiTrang\" + ($ten -replace '\.config$', '.example.config')
    }
    Write-Host "Tạo $ten từ $nguonFile"
    Copy-Item $nguonFile $dichFile
}

Write-Host "Xong. Build bằng:" -ForegroundColor Green
Write-Host '& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" WebThoiTrang.sln -p:Configuration=Debug -v:minimal -nologo'
