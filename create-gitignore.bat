@echo off
chcp 65001 >nul
title Tạo .gitignore cho DNU Resource Booker

echo.
echo 🚀 Đang tạo file .gitignore cho DNU Resource Booker...
echo.

REM Tạo file .gitignore
(
echo # DNU Resource Booker .gitignore
echo # Tạo tự động bởi create-gitignore.bat
echo.
echo # .NET
echo bin/
echo obj/
echo *.user
echo *.suo
echo *.cache
echo *.dll
echo *.exe
echo *.pdb
echo *.log
echo.
echo # Visual Studio
echo .vs/
echo *.sln.docstates
echo *.userprefs
echo *.userosscache
echo *.rsuser
echo.
echo # Build results
echo [Dd]ebug/
echo [Rr]elease/
echo x64/
echo x86/
echo [Aa][Rr][Mm]/
echo [Aa][Rr][Mm]64/
echo bld/
echo [Bb]in/
echo [Oo]bj/
echo [Ll]og/
echo [Ll]ogs/
echo.
echo # NuGet
echo *.nupkg
echo *.snupkg
echo **/[Pp]ackages/*
echo !**/[Pp]ackages/build/
echo *.nuget.props
echo *.nuget.targets
echo.
echo # User-specific files
echo *.rsuser
echo *.suo
echo *.user
echo *.userosscache
echo *.sln.docstates
echo.
echo # SQL Server
echo *.mdf
echo *.ldf
echo *.ndf
echo.
echo # Logs
echo Logs/
echo *.log
echo log/
echo.
echo # Environment files
echo appsettings.Development.json
echo appsettings.Production.json
echo appsettings.Local.json
echo.
echo # IDE
echo .vscode/
echo .idea/
echo *.swp
echo *.swo
echo *~
echo.
echo # OS
echo .DS_Store
echo Thumbs.db
echo desktop.ini
echo.
echo # Temporary files
echo *.tmp
echo *.temp
echo *.bak
echo *.orig
echo.
echo # Database
echo *.db
echo *.sqlite
echo *.sqlite3
echo.
echo # Backup files
echo *.backup
echo *.old
echo.
echo # Test results
echo TestResults/
echo [Tt]est[Rr]esult*/
echo [Bb]uild[Ll]og.*
echo.
echo # Code coverage
echo *.coverage
echo *.coveragexml
echo.
echo # Performance
echo *.perf
echo.
echo # Profiling
echo *.diag
echo.
echo # ASP.NET Core
echo wwwroot/lib/
echo wwwroot/css/
echo wwwroot/js/
echo wwwroot/images/
echo.
echo # Entity Framework
echo Migrations/*.Designer.cs
echo Migrations/*.Designer.vb
echo.
echo # Publish
echo publish/
echo publish-*/
echo.
echo # Docker
echo .dockerignore
echo Dockerfile
echo docker-compose*.yml
echo.
echo # Azure
echo .azure/
echo.
echo # AWS
echo .aws/
echo.
echo # Local development
echo .env
echo .env.local
echo .env.development.local
echo .env.test.local
echo .env.production.local
echo.
echo # IDE specific
echo .vscode/settings.json
echo .vscode/launch.json
echo .vscode/tasks.json
echo .idea/workspace.xml
echo .idea/tasks.xml
echo .idea/dictionaries/
echo .idea/shelf/
echo.
echo # OS generated files
echo .DS_Store
echo .DS_Store?
echo ._*
echo .Spotlight-V100
echo .Trashes
echo ehthumbs.db
echo Thumbs.db
echo.
echo # Windows
echo *.lnk
echo.
echo # Linux
echo *~
echo.
echo # macOS
echo .AppleDouble
echo .LSOverride
echo.
echo # Icon must end with two \r
echo Icon
echo.
echo # Thumbnails
echo ._*
echo.
echo # Files that might appear in the root of a volume
echo .DocumentRevisions-V100
echo .fseventsd
echo .Spotlight-V100
echo .TemporaryItems
echo .Trashes
echo .VolumeIcon.icns
echo .com.apple.timemachine.donotpresent
echo.
echo # Directories potentially created on remote AFP share
echo .AppleDB
echo .AppleDesktop
echo Network Trash Folder
echo Temporary Items
echo .apdisk
echo.
echo # End of .gitignore
) > .gitignore

REM Kiểm tra file đã tạo
if exist .gitignore (
    echo ✅ File .gitignore đã được tạo thành công!
    echo 📍 Đường dẫn: %CD%\.gitignore
    
    REM Đếm số dòng
    set /a lineCount=0
    for /f %%i in (.gitignore) do set /a lineCount+=1
    echo 📏 Số dòng: %lineCount%
    
    echo.
    echo 📋 Nội dung file .gitignore:
    echo ----------------------------------------
    type .gitignore | findstr /n "^" | findstr "^1:" | findstr /v "^1:$"
    type .gitignore | findstr /n "^" | findstr "^2:" | findstr /v "^2:$"
    type .gitignore | findstr /n "^" | findstr "^3:" | findstr /v "^3:$"
    type .gitignore | findstr /n "^" | findstr "^4:" | findstr /v "^4:$"
    type .gitignore | findstr /n "^" | findstr "^5:" | findstr /v "^5:$"
    echo ... và %lineCount% dòng khác
    echo ----------------------------------------
) else (
    echo ❌ Không thể tạo file .gitignore
)

echo.
echo 🎯 Bước tiếp theo:
echo 1. Kiểm tra file .gitignore đã tạo
echo 2. Chạy: git add .gitignore
echo 3. Chạy: git commit -m "Add .gitignore file"
echo 4. Chạy: git push origin main
echo.
echo ✨ Hoàn thành!
echo.
pause
