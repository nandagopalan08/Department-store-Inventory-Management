$ErrorActionPreference = "Stop"

$ExePath = ".\DepartStoreManagementSystem\DepartStoreManagementSystem\bin\Debug\DepartStoreManagementSystem.exe"
$ExeWorkingDir = ".\DepartStoreManagementSystem\DepartStoreManagementSystem\bin\Debug"

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host " Starting Department Store Management App " -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan

Write-Host "`n[1/1] Launching C# Windows Forms Client UI..." -ForegroundColor Green
if (Test-Path $ExePath) {
    Start-Process -FilePath $ExePath -WorkingDirectory $ExeWorkingDir
    Write-Host "`nApplication launched successfully!" -ForegroundColor Green
} else {
    Write-Host "`n[WARNING] Executable not found." -ForegroundColor Yellow
    Write-Host "Since we updated the C# code, you need to compile it first." -ForegroundColor Cyan
    Write-Host "Please open 'DepartStoreManagementSystem\DepartStoreManagementSystem.sln' in Visual Studio and click Build -> Build Solution." -ForegroundColor Cyan
}

Write-Host "`nPress any key to exit this script..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
