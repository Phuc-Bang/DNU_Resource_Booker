# PowerShell Script để tạo .gitignore cho DNU Resource Booker
# Chạy script này trong thư mục gốc của dự án

Write-Host "🚀 Đang tạo file .gitignore cho DNU Resource Booker..." -ForegroundColor Green

# Nội dung .gitignore cho .NET project
$gitignoreContent = @"
# DNU Resource Booker .gitignore
# Tạo tự động bởi create-gitignore.ps1

# .NET
bin/
obj/
*.user
*.suo
*.cache
*.dll
*.exe
*.pdb
*.log

# Visual Studio
.vs/
*.sln.docstates
*.userprefs
*.userosscache
*.rsuser

# Build results
[Dd]ebug/
[Rr]elease/
x64/
x86/
[Aa][Rr][Mm]/
[Aa][Rr][Mm]64/
bld/
[Bb]in/
[Oo]bj/
[Ll]og/
[Ll]ogs/

# NuGet
*.nupkg
*.snupkg
**/[Pp]ackages/*
!**/[Pp]ackages/build/
*.nuget.props
*.nuget.targets

# User-specific files
*.rsuser
*.suo
*.user
*.userosscache
*.sln.docstates

# SQL Server
*.mdf
*.ldf
*.ndf

# Logs
Logs/
*.log
log/

# Environment files
appsettings.Development.json
appsettings.Production.json
appsettings.Local.json

# IDE
.vscode/
.idea/
*.swp
*.swo
*~

# OS
.DS_Store
Thumbs.db
desktop.ini

# Temporary files
*.tmp
*.temp
*.bak
*.orig

# Database
*.db
*.sqlite
*.sqlite3

# Backup files
*.backup
*.old

# Test results
TestResults/
[Tt]est[Rr]esult*/
[Bb]uild[Ll]og.*

# Code coverage
*.coverage
*.coveragexml

# Performance
*.perf

# Profiling
*.diag

# ASP.NET Core
wwwroot/lib/
wwwroot/css/
wwwroot/js/
wwwroot/images/

# Entity Framework
Migrations/*.Designer.cs
Migrations/*.Designer.vb

# Publish
publish/
publish-*/

# Docker
.dockerignore
Dockerfile
docker-compose*.yml

# Azure
.azure/

# AWS
.aws/

# Local development
.env
.env.local
.env.development.local
.env.test.local
.env.production.local

# IDE specific
.vscode/settings.json
.vscode/launch.json
.vscode/tasks.json
.idea/workspace.xml
.idea/tasks.xml
.idea/dictionaries/
.idea/shelf/

# OS generated files
.DS_Store
.DS_Store?
._*
.Spotlight-V100
.Trashes
ehthumbs.db
Thumbs.db

# Windows
*.lnk

# Linux
*~

# macOS
.AppleDouble
.LSOverride

# Icon must end with two \r
Icon

# Thumbnails
._*

# Files that might appear in the root of a volume
.DocumentRevisions-V100
.fseventsd
.Spotlight-V100
.TemporaryItems
.Trashes
.VolumeIcon.icns
.com.apple.timemachine.donotpresent

# Directories potentially created on remote AFP share
.AppleDB
.AppleDesktop
Network Trash Folder
Temporary Items
.apdisk

# End of .gitignore
"@

# Tạo file .gitignore
$gitignorePath = Join-Path $PSScriptRoot ".gitignore"

try {
    # Ghi nội dung vào file .gitignore
    $gitignoreContent | Out-File -FilePath $gitignorePath -Encoding UTF8
    
    # Kiểm tra file đã tạo
    if (Test-Path $gitignorePath) {
        $fileSize = (Get-Item $gitignorePath).Length
        Write-Host "✅ File .gitignore đã được tạo thành công!" -ForegroundColor Green
        Write-Host "📍 Đường dẫn: $gitignorePath" -ForegroundColor Cyan
        Write-Host "📏 Kích thước: $fileSize bytes" -ForegroundColor Cyan
        
        # Hiển thị nội dung file
        Write-Host "`n📋 Nội dung file .gitignore:" -ForegroundColor Yellow
        Get-Content $gitignorePath | Select-Object -First 10
        Write-Host "... (và $((Get-Content $gitignorePath).Count - 10) dòng khác)" -ForegroundColor Gray
    } else {
        Write-Host "❌ Không thể tạo file .gitignore" -ForegroundColor Red
    }
} catch {
    Write-Host "❌ Lỗi khi tạo file .gitignore: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n🎯 Bước tiếp theo:" -ForegroundColor Yellow
Write-Host "1. Kiểm tra file .gitignore đã tạo" -ForegroundColor White
Write-Host "2. Chạy: git add .gitignore" -ForegroundColor White
Write-Host "3. Chạy: git commit -m 'Add .gitignore file'" -ForegroundColor White
Write-Host "4. Chạy: git push origin main" -ForegroundColor White

Write-Host "`n✨ Hoàn thành!" -ForegroundColor Green
