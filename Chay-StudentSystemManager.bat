@echo off
chcp 65001 >nul
title Student System Manager
cd /d "%~dp0"

echo ============================================
echo   STUDENT SYSTEM MANAGER - Quan ly sinh vien
echo ============================================
echo.

where dotnet >nul 2>nul
if errorlevel 1 (
    echo [LOI] Khong tim thay lenh "dotnet" tren may nay.
    echo Hay cai .NET SDK 8.0 hoac Visual Studio 2022 roi chay lai.
    echo Tai tai: https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    pause
    exit /b 1
)

dotnet --list-sdks | findstr /B "8." >nul
if errorlevel 1 (
    echo [LOI] May chua co .NET SDK 8.0.
    echo Hay cai .NET SDK 8.0 hoac Visual Studio 2022 roi chay lai.
    echo Tai tai: https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    pause
    exit /b 1
)

echo Dang khoi dong chuong trinh...
echo Lan chay dau tien se tu tao co so du lieu QuanLySinhVien
echo tren SQL Server Express LocalDB va nap du lieu mau.
echo.

dotnet run --project StudentSystemManager.GUI

if errorlevel 1 (
    echo.
    echo [LOI] Chuong trinh dung voi ma loi %errorlevel%.
    echo Hay doc thong bao loi o tren. Loi thuong gap:
    echo   - Chua cai SQL Server Express LocalDB.
    echo   - Chuoi ket noi trong StudentSystemManager.GUI\appsettings.json chua dung.
    echo Xem huong dan chi tiet trong file README.md.
    echo.
    pause
    exit /b %errorlevel%
)

echo.
echo Chuong trinh da dong.
pause
