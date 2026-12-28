# Chup 7 anh full man hinh va quay video thao tac that tren Windows.
# Dung UI Automation de bam nut/nhap lieu nhu nguoi dung, ffmpeg gdigrab de quay.
# App chay voi STUDENT_SYSTEM_DEMO=1: thong bao/xac nhan xoa hien tren thanh
# trang thai thay vi hop thoai, bao cao xuat thang ra thu muc ket-qua.
# Script khong con phai tim va dong bat ky hop thoai nao.
param(
    [string]$MaSinhVienDemo = "2410100025",
    [string]$TenSinhVienDemo = "Nguyễn Văn Mẫu"
)

$ErrorActionPreference = "Continue"
$script:ThuMucKetQua = Join-Path (Get-Location) "ket-qua"
New-Item -ItemType Directory -Force $script:ThuMucKetQua | Out-Null
$env:STUDENT_SYSTEM_DEMO = "1"
$env:STUDENT_SYSTEM_DEMO_OUTPUT = $script:ThuMucKetQua
$script:BatDau = Get-Date

function GhiLog($noiDung) {
    $giay = [int]((Get-Date) - $script:BatDau).TotalSeconds
    Write-Host "[$giay s] $noiDung"
}

# ------------------------------------------------------------ Moi truong
tzutil /s "SE Asia Standard Time" | Out-Null
GhiLog "Mui gio: SE Asia Standard Time"

# Thu dat do phan giai 1920x1080; runner khong cho thi giu nguyen 1024x768.
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class DisplayMode {
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
  public struct DEVMODE {
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
    public short dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
    public int dmFields, dmPositionX, dmPositionY, dmDisplayOrientation, dmDisplayFixedOutput;
    public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
    public short dmLogPixels;
    public int dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags, dmDisplayFrequency;
    public int dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2;
    public int dmPanningWidth, dmPanningHeight;
  }
  [DllImport("user32.dll", CharSet = CharSet.Ansi)]
  public static extern int EnumDisplaySettings(string device, int mode, ref DEVMODE devMode);
  [DllImport("user32.dll", CharSet = CharSet.Ansi)]
  public static extern int ChangeDisplaySettings(ref DEVMODE devMode, int flags);
}
"@
try {
    $dm = New-Object DisplayMode+DEVMODE
    $dm.dmSize = [System.Runtime.InteropServices.Marshal]::SizeOf($dm)
    if ([DisplayMode]::EnumDisplaySettings($null, -1, [ref]$dm) -ne 0) {
        $dm.dmPelsWidth = 1920; $dm.dmPelsHeight = 1080
        $dm.dmFields = 0x80000 -bor 0x100000
        $kq = [DisplayMode]::ChangeDisplaySettings([ref]$dm, 0)
        GhiLog "ChangeDisplaySettings 1920x1080 -> $kq (0 = thanh cong)"
    }
} catch { GhiLog "Khong doi duoc do phan giai: $_" }
Start-Sleep -Seconds 3

sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
sqllocaldb info MSSQLLocalDB

# ------------------------------------------------------------ ffmpeg
$ffmpeg = (Get-Command ffmpeg -ErrorAction SilentlyContinue).Source
if (-not $ffmpeg) {
    GhiLog "Chua co ffmpeg, tai ban portable tu gyan.dev"
    $zip = Join-Path $env:RUNNER_TEMP "ffmpeg.zip"
    $thuMuc = Join-Path $env:RUNNER_TEMP "ffmpeg"
    Invoke-WebRequest "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip" -OutFile $zip
    Expand-Archive $zip -DestinationPath $thuMuc -Force
    $ffmpeg = (Get-ChildItem $thuMuc -Recurse -Filter ffmpeg.exe | Select-Object -First 1).FullName
}
GhiLog "ffmpeg: $ffmpeg"
& $ffmpeg -version | Select-Object -First 1

# ------------------------------------------------------------ Ham ho tro
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class Win32 {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int n);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint flags, uint dx, uint dy, uint data, IntPtr extra);
}
"@

$script:Proc = $null
$script:Hwnd = [IntPtr]::Zero

function DiChuyenChuot([int]$x, [int]$y) {
    $diem = [System.Windows.Forms.Cursor]::Position
    $buoc = 10
    for ($i = 1; $i -le $buoc; $i++) {
        $nx = [int]($diem.X + ($x - $diem.X) * $i / $buoc)
        $ny = [int]($diem.Y + ($y - $diem.Y) * $i / $buoc)
        [Win32]::SetCursorPos($nx, $ny) | Out-Null
        Start-Sleep -Milliseconds 20
    }
}

function BamChuot([int]$x, [int]$y) {
    DiChuyenChuot $x $y
    Start-Sleep -Milliseconds 120
    [Win32]::mouse_event(0x0002, 0, 0, 0, [IntPtr]::Zero)
    Start-Sleep -Milliseconds 60
    [Win32]::mouse_event(0x0004, 0, 0, 0, [IntPtr]::Zero)
    Start-Sleep -Milliseconds 250
}

function TimPhanTu([string]$ten, [string]$loai = "", [int]$choGiay = 4) {
    $hetHan = (Get-Date).AddSeconds($choGiay)
    do {
        try {
            $goc = [System.Windows.Automation.AutomationElement]::FromHandle($script:Hwnd)
            $dkTen = New-Object System.Windows.Automation.PropertyCondition(
                [System.Windows.Automation.AutomationElement]::NameProperty, $ten)
            if ($loai) {
                $ct = [System.Windows.Automation.ControlType]::$loai
                $dkLoai = New-Object System.Windows.Automation.PropertyCondition(
                    [System.Windows.Automation.AutomationElement]::ControlTypeProperty, $ct)
                $dk = New-Object System.Windows.Automation.AndCondition($dkTen, $dkLoai)
            } else { $dk = $dkTen }
            $pt = $goc.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $dk)
            if ($null -ne $pt) { return $pt }
        } catch { }
        Start-Sleep -Milliseconds 200
    } while ((Get-Date) -lt $hetHan)
    GhiLog "Khong tim thay phan tu: $ten ($loai)"
    return $null
}

function BamPhanTu($pt, [string]$moTa) {
    if ($null -eq $pt) { GhiLog "Bo qua bam: $moTa"; return $false }
    $r = $pt.Current.BoundingRectangle
    if ($r.Width -le 0 -or $r.Height -le 0) { GhiLog "Phan tu khong co vi tri: $moTa"; return $false }
    GhiLog "Bam: $moTa"
    BamChuot ([int]($r.X + $r.Width / 2)) ([int]($r.Y + $r.Height / 2))
    return $true
}

function BamNut([string]$ten) { BamPhanTu (TimPhanTu $ten "Button") $ten | Out-Null }

function NhapLieu([string]$tenO, [string]$giaTri) {
    $pt = TimPhanTu $tenO
    if (-not (BamPhanTu $pt "o $tenO")) { return }
    [System.Windows.Forms.SendKeys]::SendWait("^a")
    Start-Sleep -Milliseconds 200
    Set-Clipboard -Value $giaTri
    [System.Windows.Forms.SendKeys]::SendWait("^v")
    Start-Sleep -Milliseconds 500
    GhiLog "Nhap $tenO = $giaTri"
}

function ChonHopChon([string]$tenHop, [string]$tienTo) {
    # Hop chon dang DropDownList: dua focus vao roi go tien to de nhay toi muc.
    $pt = TimPhanTu $tenHop "ComboBox"
    if ($null -eq $pt) { GhiLog "Khong thay hop chon $tenHop"; return }
    $r = $pt.Current.BoundingRectangle
    DiChuyenChuot ([int]($r.X + $r.Width / 2)) ([int]($r.Y + $r.Height / 2))
    try { $pt.SetFocus() } catch { }
    Start-Sleep -Milliseconds 400
    foreach ($kyTu in $tienTo.ToCharArray()) {
        [System.Windows.Forms.SendKeys]::SendWait([string]$kyTu)
        Start-Sleep -Milliseconds 90
    }
    Start-Sleep -Milliseconds 600
    GhiLog "Chon $tenHop theo tien to $tienTo"
}

function ChoFileXuat([string]$duongDan, [int]$choGiay = 10) {
    # Che do demo xuat thang ra thu muc ket-qua, chi can cho file xuat hien.
    $hetHan = (Get-Date).AddSeconds($choGiay)
    do {
        if ((Test-Path $duongDan) -and (Get-Item $duongDan).Length -gt 0) {
            Start-Sleep -Milliseconds 500
            GhiLog "Da xuat $duongDan ($((Get-Item $duongDan).Length) byte)"
            return $true
        }
        Start-Sleep -Milliseconds 300
    } while ((Get-Date) -lt $hetHan)
    GhiLog "CHUA THAY FILE XUAT: $duongDan"
    return $false
}

function ChupManHinh([string]$ten) {
    Start-Sleep -Milliseconds 600
    $b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    $bmp = New-Object System.Drawing.Bitmap($b.Width, $b.Height)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($b.Location, [System.Drawing.Point]::Empty, $b.Size)
    $duongDan = Join-Path $script:ThuMucKetQua "$ten.png"
    $bmp.Save($duongDan, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose()
    GhiLog "Da chup $ten $($b.Width)x$($b.Height)"
}

function MoTab([string]$ten, [int]$cho = 3) {
    BamNut $ten
    Start-Sleep -Seconds $cho
}

# ------------------------------------------------------------ Quay + mo app
$videoTam = Join-Path $script:ThuMucKetQua "quay-man-hinh.mkv"
$video = Join-Path $script:ThuMucKetQua "quay-man-hinh.mp4"
$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = $ffmpeg
$psi.Arguments = "-y -f gdigrab -framerate 15 -draw_mouse 1 -i desktop " +
    "-c:v libx264 -preset veryfast -crf 23 -pix_fmt yuv420p `"$videoTam`""
$psi.UseShellExecute = $false
$psi.RedirectStandardInput = $true
$psi.RedirectStandardError = $true
$psi.CreateNoWindow = $true
$quay = [System.Diagnostics.Process]::Start($psi)
GhiLog "Bat dau quay man hinh: $videoTam"
Start-Sleep -Seconds 2

try {
    $exe = "StudentSystemManager.GUI/bin/Release/net8.0-windows/StudentSystemManager.exe"
    $script:Proc = Start-Process $exe -PassThru
    $hetHan = (Get-Date).AddSeconds(90)
    do {
        Start-Sleep -Seconds 2
        $script:Proc.Refresh()
        $script:Hwnd = $script:Proc.MainWindowHandle
    } while ($script:Hwnd -eq [IntPtr]::Zero -and (Get-Date) -lt $hetHan)
    GhiLog "Cua so chinh: $($script:Proc.MainWindowTitle)"
    [Win32]::ShowWindow($script:Hwnd, 3) | Out-Null
    [Win32]::SetForegroundWindow($script:Hwnd) | Out-Null
    $b0 = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    GhiLog "Desktop: $($b0.Width)x$($b0.Height)"
    Start-Sleep -Seconds 5

    # --- Sinh Vien: tim sinh vien demo de form hien ten/MSSV/lop
    MoTab "Sinh Viên" 4
    NhapLieu "Ô tìm kiếm" $MaSinhVienDemo
    BamNut "Tìm kiếm"
    Start-Sleep -Seconds 2
    BamPhanTu (TimPhanTu $MaSinhVienDemo "" 6) "dong sinh vien $MaSinhVienDemo" | Out-Null
    Start-Sleep -Seconds 2
    ChupManHinh "01-sinh-vien"
    Start-Sleep -Seconds 3
    BamNut "Làm mới"
    Start-Sleep -Seconds 2

    # --- Giao Vien
    MoTab "Giáo Viên" 4
    ChupManHinh "02-giao-vien"
    Start-Sleep -Seconds 3

    # --- Lop: chup, roi them/sua/xoa mot lop mau va khoi phuc
    MoTab "Lớp" 4
    ChupManHinh "03-lop"
    Start-Sleep -Seconds 3
    BamNut "Làm mới"
    Start-Sleep -Seconds 1
    NhapLieu "Mã lớp" "24TEST01"
    NhapLieu "Tên lớp" "Lớp kiểm tra"
    NhapLieu "Khóa học" "2024-2028"
    Start-Sleep -Seconds 1
    BamNut "Thêm"
    Start-Sleep -Seconds 3
    NhapLieu "Ô tìm kiếm" "24TEST01"
    BamNut "Tìm kiếm"
    Start-Sleep -Seconds 2
    BamPhanTu (TimPhanTu "24TEST01" "" 6) "dong lop 24TEST01" | Out-Null
    Start-Sleep -Seconds 1
    NhapLieu "Tên lớp" "Lớp kiểm tra 2"
    BamNut "Sửa"
    Start-Sleep -Seconds 3
    BamNut "Xóa"
    Start-Sleep -Seconds 3

    # --- Khoa
    MoTab "Khoa" 4
    ChupManHinh "04-khoa"
    Start-Sleep -Seconds 3

    # --- Mon Hoc
    MoTab "Môn Học" 4
    ChupManHinh "05-mon-hoc"
    Start-Sleep -Seconds 3

    # --- Diem: loc theo sinh vien demo, chup, nhap diem moi roi xoa khoi phuc
    MoTab "Điểm" 4
    NhapLieu "Ô tìm kiếm" $MaSinhVienDemo
    BamNut "Tìm kiếm"
    Start-Sleep -Seconds 2
    BamPhanTu (TimPhanTu $MaSinhVienDemo "" 6) "dong diem $MaSinhVienDemo" | Out-Null
    Start-Sleep -Seconds 2
    ChupManHinh "06-diem"
    Start-Sleep -Seconds 3
    BamNut "Làm mới"
    Start-Sleep -Seconds 2
    ChonHopChon "Sinh viên" $MaSinhVienDemo
    ChonHopChon "Môn học" "MH005"
    NhapLieu "Học kỳ" "5"
    NhapLieu "Điểm quá trình (0-10)" "8"
    NhapLieu "Điểm cuối kỳ (0-10)" "9"
    Start-Sleep -Seconds 2
    BamNut "Thêm"
    Start-Sleep -Seconds 4
    NhapLieu "Ô tìm kiếm" $MaSinhVienDemo
    BamNut "Tìm kiếm"
    Start-Sleep -Seconds 2
    BamPhanTu (TimPhanTu "Quản trị học" "" 6) "dong diem Quan tri hoc" | Out-Null
    Start-Sleep -Seconds 2
    BamNut "Xóa"
    Start-Sleep -Seconds 3

    # --- Bao Cao: xem truoc, xuat PDF va Excel
    MoTab "Báo Cáo" 4
    ChupManHinh "07-bao-cao"
    Start-Sleep -Seconds 3
    BamNut "Xem trước"
    Start-Sleep -Seconds 3
    foreach ($xuat in @(
        @{ Nut = "Xuất PDF"; File = "bao-cao.pdf" },
        @{ Nut = "Xuất Excel"; File = "bao-cao.xlsx" })) {
        $duongDan = Join-Path $script:ThuMucKetQua $xuat.File
        Remove-Item $duongDan -Force -ErrorAction SilentlyContinue
        BamNut $xuat.Nut
        ChoFileXuat $duongDan | Out-Null
        Start-Sleep -Seconds 4
    }

    # --- Ket thuc o tab Sinh Vien
    MoTab "Sinh Viên" 4
    NhapLieu "Ô tìm kiếm" $MaSinhVienDemo
    BamNut "Tìm kiếm"
    Start-Sleep -Seconds 3
}
catch {
    GhiLog "Loi trong luc chup/quay: $_"
}
finally {
    try {
        $quay.StandardInput.Write("q")
        $quay.StandardInput.Flush()
        if (-not $quay.WaitForExit(20000)) {
            GhiLog "ffmpeg khong dung sau 20 giay, buoc phai dung tien trinh quay"
            $quay.Kill()
            $quay.WaitForExit(5000) | Out-Null
        }
    } catch { GhiLog "Loi khi dung quay: $_" }
    GhiLog "Dung quay. Thoi luong thao tac: $([int]((Get-Date) - $script:BatDau).TotalSeconds) giay"
    if ($null -ne $script:Proc) {
        Stop-Process -Id $script:Proc.Id -Force -ErrorAction SilentlyContinue
    }
}

# Remux MKV sang MP4; MKV van xem duoc ke ca khi tien trinh quay bi dung dot ngot.
if (Test-Path $videoTam) {
    & $ffmpeg -y -i $videoTam -c copy -movflags +faststart $video 2>&1 |
        Select-Object -Last 3 | ForEach-Object { GhiLog $_ }
    if ((Test-Path $video) -and (Get-Item $video).Length -gt 0) {
        Remove-Item $videoTam -Force
        GhiLog "Da remux video sang $video"
    } else {
        GhiLog "Remux MP4 that bai, giu lai file MKV trong artifact"
    }
}

Get-ChildItem $script:ThuMucKetQua | Format-Table Name, Length
$logDemo = Join-Path $script:ThuMucKetQua "demo-thong-bao.log"
if (Test-Path $logDemo) {
    GhiLog "--- Thong bao che do demo ---"
    Get-Content $logDemo | ForEach-Object { Write-Host $_ }
}
$soAnh = (Get-ChildItem $script:ThuMucKetQua -Filter "*.png").Count
$coVideo = (Test-Path $video) -or (Test-Path $videoTam)
$coPdf = Test-Path (Join-Path $script:ThuMucKetQua "bao-cao.pdf")
$coExcel = Test-Path (Join-Path $script:ThuMucKetQua "bao-cao.xlsx")
GhiLog "Ket qua: $soAnh anh, video: $coVideo, PDF: $coPdf, Excel: $coExcel"
if ($soAnh -ge 7 -and $coVideo -and $coPdf -and $coExcel) { exit 0 } else { exit 1 }
