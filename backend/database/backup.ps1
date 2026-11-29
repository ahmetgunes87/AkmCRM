<#
  DC_AkmCRM için doğrulanmış günlük yedek alır ve yalnızca kendi ürettiği eski yedekleri siler.
  Görev olarak kaydetmek için: .\backup.ps1 -Register      Kaldırmak için: .\backup.ps1 -Unregister
#>
param(
    [string]$Server = '.\SQLEXPRESS',
    [ValidatePattern('^\w+$')][string]$Database = 'DC_AkmCRM',
    [int]$KeepDays = 14,
    [string]$At = '12:30',
    [switch]$Register,
    [switch]$Unregister
)
$ErrorActionPreference = 'Stop'
$task = "AkmCRM yedek ($Database)"

if ($Unregister) { Unregister-ScheduledTask -TaskName $task -Confirm:$false; return }
if ($Register) {
    $action = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument "-NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File `"$PSCommandPath`" -Server `"$Server`" -Database $Database -KeepDays $KeepDays"
    $settings = New-ScheduledTaskSettingsSet -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries
    Register-ScheduledTask -TaskName $task -Action $action -Trigger (New-ScheduledTaskTrigger -Daily -At $At) -Settings $settings -Description 'AKM CRM günlük veritabanı yedeği' -Force | Out-Null
    Write-Output "Görev kaydedildi: $task, her gün $At"
    return
}

$connection = New-Object System.Data.SqlClient.SqlConnection "Server=$Server;Integrated Security=True;TrustServerCertificate=True"
$connection.Open()
try {
    $command = $connection.CreateCommand()
    $command.CommandTimeout = 0
    $command.CommandText = "SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(300))"
    $folder = [string]$command.ExecuteScalar()
    $file = Join-Path $folder ("{0}_auto_{1:yyyyMMdd_HHmmss}.bak" -f $Database, (Get-Date))
    $command.CommandText = "BACKUP DATABASE [$Database] TO DISK = @f WITH COPY_ONLY, INIT, CHECKSUM; RESTORE VERIFYONLY FROM DISK = @f WITH CHECKSUM;"
    [void]$command.Parameters.AddWithValue('@f', $file)
    [void]$command.ExecuteNonQuery()
    Write-Output "Yedek alındı ve doğrulandı: $file"
}
finally { $connection.Dispose() }

# Yalnızca yeni yedek başarılı olduysa buraya gelinir.
Get-ChildItem -Path $folder -Filter "${Database}_auto_*.bak" | Where-Object LastWriteTime -lt (Get-Date).AddDays(-$KeepDays) | Remove-Item
