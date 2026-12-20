param([int]$MaximumMinutes = 120)
$ErrorActionPreference = 'Stop'
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class HotelSyncPower {
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern uint SetThreadExecutionState(uint flags);
}
'@
$stopFile = Join-Path $PSScriptRoot 'hotel-sync-awake.stop'
$deadline = [DateTime]::UtcNow.AddMinutes($MaximumMinutes)
try {
    if ([HotelSyncPower]::SetThreadExecutionState([uint32]2147483649) -eq 0) { throw 'Could not request temporary sleep prevention.' }
    "Active until $($deadline.ToString('o')); PID=$PID" | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'hotel-sync-awake.status')
    while ([DateTime]::UtcNow -lt $deadline -and -not (Test-Path -LiteralPath $stopFile)) {
        Start-Sleep -Seconds 10
    }
}
finally {
    [HotelSyncPower]::SetThreadExecutionState([uint32]2147483648) | Out-Null
    'Released' | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'hotel-sync-awake.status')
}
