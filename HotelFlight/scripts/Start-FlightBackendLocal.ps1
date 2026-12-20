$ErrorActionPreference='Stop'
$backendRoot=Split-Path -Parent $PSScriptRoot
$localPath=Join-Path $backendRoot 'WebApi\appsettings.Local.json'
$keyPath=Join-Path $backendRoot 'WebApi\App_Data\FlightDataProtectionKeys'
$localConfig=[IO.File]::ReadAllText($localPath) | ConvertFrom-Json
if(-not $localConfig.Tbo.Flight) { throw 'Local flight configuration is missing.' }
$localConfig.Tbo.Flight | Add-Member -NotePropertyName DataProtectionKeyPath -NotePropertyValue $keyPath -Force
if(-not $localConfig.Logging) { $localConfig | Add-Member -NotePropertyName Logging -NotePropertyValue ([pscustomobject]@{}) }
# Keep Console and database logs. A local service must not need administrative
# access to the Windows Event Log just to start under a restricted account.
$localConfig.Logging | Add-Member -NotePropertyName EventLog -NotePropertyValue ([pscustomobject]@{
    LogLevel=[pscustomobject]@{Default='None'}
}) -Force
$ignorePath=Join-Path $backendRoot '.gitignore'
$ignoreText=[IO.File]::ReadAllText($ignorePath)
$ignoreEntry='/WebApi/App_Data/FlightDataProtectionKeys/'
if(-not $ignoreText.Contains($ignoreEntry)) {
    [IO.File]::WriteAllText($ignorePath,$ignoreText.TrimEnd()+[Environment]::NewLine+'# Local persistent flight encryption keys'+[Environment]::NewLine+$ignoreEntry+[Environment]::NewLine)
}
[void][IO.Directory]::CreateDirectory($keyPath)
[IO.File]::WriteAllText($localPath,($localConfig | ConvertTo-Json -Depth 30))
$listening=$false
try { $null=Invoke-WebRequest -Uri 'http://localhost:5248/api/Flight/GetFlightFromCities?term=d' -UseBasicParsing -TimeoutSec 3; $listening=$true }
catch { if($_.Exception.Response) { $listening=$true } }
if($listening) { Write-Output 'Local backend is already listening. Its process was not replaced.'; exit 0 }
$oldEnvironment=$env:ASPNETCORE_ENVIRONMENT
try {
    $env:ASPNETCORE_ENVIRONMENT='Development'
    $arguments=@(('"'+(Join-Path $backendRoot 'tmp\flight-workflow-build\WebApi.dll')+'"'),'--urls','http://localhost:5248','--contentRoot',('"'+(Join-Path $backendRoot 'WebApi')+'"'))
    $process=Start-Process -FilePath 'C:\Program Files\dotnet\dotnet.exe' -ArgumentList $arguments -WorkingDirectory (Join-Path $backendRoot 'WebApi') -WindowStyle Hidden -RedirectStandardOutput (Join-Path $backendRoot 'tmp\flight-portal-backend.stdout.log') -RedirectStandardError (Join-Path $backendRoot 'tmp\flight-portal-backend.stderr.log') -PassThru
    Write-Output ('Local backend started hidden at http://localhost:5248. PID='+$process.Id)
    Write-Output 'Encryption keys use a persistent ignored local directory; server credentials were not printed.'
} finally { $env:ASPNETCORE_ENVIRONMENT=$oldEnvironment }
