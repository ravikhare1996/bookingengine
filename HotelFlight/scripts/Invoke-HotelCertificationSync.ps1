param([switch]$SkipBuild)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$stopFile = Join-Path $PSScriptRoot 'hotel-sync-awake.stop'
$lockFile = Join-Path $PSScriptRoot 'hotel-certification.lock'
$lock = [IO.File]::Open($lockFile, [IO.FileMode]::OpenOrCreate, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None)
$helper = $null
try {
    if (Test-Path -LiteralPath $stopFile) { Remove-Item -LiteralPath $stopFile }
    $script = Join-Path $PSScriptRoot 'Keep-HotelSyncAwake.ps1'
    $helper = Start-Process powershell.exe -WindowStyle Hidden -PassThru -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$script`" -MaximumMinutes 120"
    Push-Location $root
    try {
        if (-not $SkipBuild) {
            dotnet build tests/HotelBooking.Checks/HotelBooking.Checks.csproj --no-restore --verbosity quiet
            if ($LASTEXITCODE -ne 0) { throw 'Certification runner build failed.' }
        }
        dotnet run --project tests/HotelBooking.Checks/HotelBooking.Checks.csproj --no-build --no-restore -- --sync-certification $root
        if ($LASTEXITCODE -ne 0) { throw 'Sync/readiness run failed. Read the latest artifacts/hotel-certification report.' }
    }
    finally { Pop-Location }
}
finally {
    'stop' | Set-Content -LiteralPath $stopFile
    if ($helper) { $helper.WaitForExit(15000) | Out-Null }
    $lock.Dispose()
}
