# AKM CRM'i bu bilgisayarda çalıştırır: http://localhost:5173
#   .\baslat.ps1            API ve arayüzü başlatır (zaten çalışıyorsa dokunmaz)
#   .\baslat.ps1 -Arayuz    yalnızca arayüz (VS Code F5 API'yi kendisi başlatır)
#   .\baslat.ps1 -Durdur    ikisini de durdurur      -ApiDurdur  yalnızca API
#   .\baslat.ps1 -Kaydet    Windows oturumu açılınca otomatik başlatır      -Kaldir  otomatik başlatmayı iptal eder
param([switch]$Arayuz, [switch]$Durdur, [switch]$ApiDurdur, [switch]$Kaydet, [switch]$Kaldir)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$api = Join-Path $root 'backend\src\AkmCRM.WebApi'
$ui = Join-Path $root 'frontend'
$logs = Join-Path $env:LOCALAPPDATA 'AkmCRM\logs'
$task = 'AkmCRM yerel sunucu'

function Get-Owner([int]$Port) { Get-NetTCPConnection -State Listen -LocalPort $Port -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique }
function Stop-Port([int]$Port, [string[]]$Names) {
    foreach ($id in Get-Owner $Port) {
        $process = Get-Process -Id $id -ErrorAction SilentlyContinue
        # Yalnızca bu projenin kullandığı süreç türleri kapatılır.
        if ($process -and $Names -contains $process.ProcessName) { Stop-Process -Id $id -Force; Wait-Process -Id $id -Timeout 10 -ErrorAction SilentlyContinue }
        elseif ($process) { throw "$Port portunu başka bir program kullanıyor: $($process.ProcessName)" }
    }
}
function Wait-Url([string]$Url, [int]$Seconds) {
    for ($i = 0; $i -lt $Seconds; $i++) {
        try { if ((Invoke-WebRequest $Url -UseBasicParsing -TimeoutSec 3).StatusCode -eq 200) { return $true } } catch { }
        Start-Sleep 1
    }
    return $false
}

if ($Kaldir) { Unregister-ScheduledTask -TaskName $task -Confirm:$false; Write-Output 'Otomatik başlatma kaldırıldı.'; return }
if ($Kaydet) {
    $action = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument "-NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File `"$PSCommandPath`""
    $trigger = New-ScheduledTaskTrigger -AtLogOn -User "$env:USERDOMAIN\$env:USERNAME"
    $settings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries
    Register-ScheduledTask -TaskName $task -Action $action -Trigger $trigger -Settings $settings -Description 'AKM CRM: http://localhost:5173' -Force | Out-Null
    Write-Output 'Oturum açılınca otomatik başlayacak.'
    return
}
if ($Durdur -or $ApiDurdur) {
    Stop-Port 5080 @('AkmCRM.WebApi', 'dotnet')
    if ($Durdur) { Stop-Port 5173 @('node') }
    Write-Output 'Durduruldu.'
    return
}

New-Item -ItemType Directory -Force $logs | Out-Null
$env:Path = [Environment]::GetEnvironmentVariable('Path', 'Machine') + ';' + [Environment]::GetEnvironmentVariable('Path', 'User')

if (-not $Arayuz -and -not (Get-Owner 5080)) {
    dotnet build $api -v q -clp:ErrorsOnly *> "$logs\build.log"
    if ($LASTEXITCODE -ne 0) { throw "API derlenemedi: $logs\build.log" }
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    Remove-Item Env:ASPNETCORE_URLS -ErrorAction SilentlyContinue
    Start-Process dotnet -ArgumentList 'bin\Debug\net10.0\AkmCRM.WebApi.dll' -WorkingDirectory $api -WindowStyle Hidden -RedirectStandardOutput "$logs\api.log" -RedirectStandardError "$logs\api.hata.log"
}
if (-not (Get-Owner 5173)) {
    if (-not (Test-Path "$ui\node_modules\vite")) { Push-Location $ui; npm.cmd install --no-fund *> "$logs\npm.log"; Pop-Location }
    Start-Process node -ArgumentList 'node_modules/vite/bin/vite.js --strictPort' -WorkingDirectory $ui -WindowStyle Hidden -RedirectStandardOutput "$logs\arayuz.log" -RedirectStandardError "$logs\arayuz.hata.log"
}
if (-not $Arayuz -and -not (Wait-Url 'http://localhost:5080/swagger/index.html' 60)) { throw "API açılmadı: $logs\api.log" }
if (-not (Wait-Url 'http://localhost:5173/' 60)) { throw "Arayüz açılmadı: $logs\arayuz.hata.log" }
Write-Output 'Hazır: http://localhost:5173'
