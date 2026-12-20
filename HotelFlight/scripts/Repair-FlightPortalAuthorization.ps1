param([switch]$Apply)
$ErrorActionPreference = 'Stop'
if (-not $Apply) { throw 'Review this script, then run with -Apply to configure the identified local portal.' }

$backendRoot = 'C:\Users\flyal\OneDrive\Desktop\27082026\HotelFlight\HotelFlight'
$portalRoot = 'C:\Users\flyal\OneDrive\Desktop\27082026\ALNASA.PORTAL'
$portalUiRoot = Join-Path $portalRoot 'ALNASA.PORTAL.UI'
$webConfigPath = Join-Path $portalUiRoot 'Web.config'
$secretsPath = Join-Path $portalUiRoot 'App_Data\FlightGateway.secrets.config'
$ignorePath = Join-Path $portalRoot '.gitignore'
$secretRelativePath = 'App_Data/FlightGateway.secrets.config'
$ignoreEntry = '/ALNASA.PORTAL.UI/App_Data/FlightGateway.secrets.config'

$webConfigOriginal = [IO.File]::ReadAllText($webConfigPath)
$ignoreOriginal = [IO.File]::ReadAllText($ignorePath)
[xml]$portalConfig = $webConfigOriginal
$settings = $portalConfig.configuration.appSettings
if ($settings.GetAttribute('configSource')) { throw 'Portal has configSource; repair requires reviewing that external configuration first.' }
if ($settings.GetAttribute('file') -and $settings.GetAttribute('file') -ne $secretRelativePath) {
    throw 'Portal already uses another external settings file; merge it deliberately rather than replacing it.'
}
foreach ($name in @('FLIGHT_API_BEARER_TOKEN','FLIGHT_API_OWNER_SCOPE')) {
    foreach ($target in @('Process','User','Machine')) {
        if (-not [string]::IsNullOrWhiteSpace([Environment]::GetEnvironmentVariable($name, $target))) {
            throw 'A gateway environment override already exists. Resolve it before changing file-based settings.'
        }
    }
}

$connectionText = $null
foreach ($file in @('appsettings.json','appsettings.Development.json','appsettings.Local.json')) {
    $configPath = Join-Path $backendRoot ('WebApi\' + $file)
    if (Test-Path -LiteralPath $configPath) {
        $parsed = [IO.File]::ReadAllText($configPath) | ConvertFrom-Json
        if ($parsed.ConnectionStrings.ConnStr) { $connectionText = [string]$parsed.ConnectionStrings.ConnStr }
    }
}
if ($env:ConnectionStrings__ConnStr) { $connectionText = $env:ConnectionStrings__ConnStr }
if (-not $connectionText) { throw 'Flight backend ConnStr is missing.' }
Add-Type -AssemblyName System.Data
$builder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder($connectionText)
if ($builder.InitialCatalog -ne 'RAVI123') { throw 'Unexpected database. This repair is scoped to RAVI123.' }
$builder['Connect Timeout'] = 15
$connection = New-Object System.Data.SqlClient.SqlConnection($builder.ConnectionString)
$transaction = $null
$createdSecretFile = $false
$changedFiles = $false
$committed = $false
try {
    $connection.Open()
    $owner = 'portal-flight'
    $credential = $null
    if (Test-Path -LiteralPath $secretsPath) {
        [xml]$existingSecrets = [IO.File]::ReadAllText($secretsPath)
        $credentialNode = $existingSecrets.appSettings.add | Where-Object { $_.key -eq 'FlightApiBearerToken' }
        $ownerNode = $existingSecrets.appSettings.add | Where-Object { $_.key -eq 'FlightApiOwnerScope' }
        if ($credentialNode -and $ownerNode) {
            $credential = [string]$credentialNode.value
            $owner = [string]$ownerNode.value
            $validate = $connection.CreateCommand()
            $validate.CommandText = "SELECT COUNT(*) FROM dbo.FlightApiClients WHERE OwnerId=@owner AND TokenHash=@hash AND IsEnabled=1 AND IsAdmin=0 AND (ExpiresUtc IS NULL OR ExpiresUtc>SYSUTCDATETIME())"
            $sha = [Security.Cryptography.SHA256]::Create()
            try { $hash = ([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($credential)))).Replace('-','') } finally { $sha.Dispose() }
            [void]$validate.Parameters.AddWithValue('@owner', $owner)
            [void]$validate.Parameters.AddWithValue('@hash', $hash)
            if ([int]$validate.ExecuteScalar() -ne 1) { throw 'Existing portal secret does not match an active non-admin credential. It was not overwritten.' }
        } else { throw 'Existing portal secret file is incomplete. It was not overwritten.' }
    }
    if (-not $credential) {
        $transaction = $connection.BeginTransaction()
        $mint = $connection.CreateCommand()
        $mint.Transaction = $transaction
        $mint.CommandText = @'
DECLARE @token varchar(64)=CONVERT(varchar(64),CRYPT_GEN_RANDOM(32),2);
INSERT dbo.FlightApiClients(OwnerId,TokenHash,IsAdmin,IsEnabled)
VALUES(@owner,CONVERT(varchar(64),HASHBYTES('SHA2_256',@token),2),0,1);
SELECT @token;
'@
        [void]$mint.Parameters.AddWithValue('@owner', $owner)
        $credential = [string]$mint.ExecuteScalar()
    }

    if ($ignoreOriginal -notmatch '(?m)^/?ALNASA\.PORTAL\.UI/App_Data/FlightGateway\.secrets\.config\s*$') {
        [IO.File]::WriteAllText($ignorePath, $ignoreOriginal.TrimEnd() + [Environment]::NewLine + '# Server-only flight gateway credential' + [Environment]::NewLine + $ignoreEntry + [Environment]::NewLine)
    }
    $changedFiles = $true
    if (-not (Test-Path -LiteralPath $secretsPath)) {
        [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($secretsPath))
        $secretConfig = New-Object System.Xml.XmlDocument
        [void]$secretConfig.AppendChild($secretConfig.CreateXmlDeclaration('1.0','utf-8',$null))
        $secretSettings = $secretConfig.CreateElement('appSettings')
        [void]$secretConfig.AppendChild($secretSettings)
        foreach ($entry in @(@('FlightApiBearerToken',$credential), @('FlightApiOwnerScope',$owner))) {
            $node = $secretConfig.CreateElement('add')
            $node.SetAttribute('key', [string]$entry[0]); $node.SetAttribute('value', [string]$entry[1])
            [void]$secretSettings.AppendChild($node)
        }
        $secretConfig.Save($secretsPath)
        $createdSecretFile = $true
    }
    if ($transaction) { $transaction.Commit(); $committed = $true }
    # Update only the opening appSettings tag, preserving all other portal configuration.
    if (-not $settings.GetAttribute('file')) {
        $updated = [regex]::Replace($webConfigOriginal, '<appSettings\s*>', '<appSettings file="App_Data/FlightGateway.secrets.config">', 1)
        if ($updated -eq $webConfigOriginal) { throw 'Expected opening appSettings tag was not found.' }
        [IO.File]::WriteAllText($webConfigPath, $updated)
    }
    Write-Output 'Portal server-only Bearer credential and owner scope are configured. No credential value was printed.'
    Write-Output 'Credential owner: portal-flight; role: non-admin; existing credentials were retained.'

    # Read-only backend validation. This airport lookup does not search/book/ticket with TBO.
    [xml]$effectiveConfig = [IO.File]::ReadAllText($webConfigPath)
    $baseSetting = $effectiveConfig.configuration.appSettings.add | Where-Object { $_.key -eq 'ApiBaseUrl' }
    $baseUri = New-Object Uri(([string]$baseSetting.value).TrimEnd('/') + '/')
    $apiRoot = New-Object Uri($baseUri, '../')
    $citiesUri = New-Object Uri($apiRoot, 'Flight/GetFlightFromCities?term=d')
    try {
        $response = Invoke-WebRequest -Uri $citiesUri.AbsoluteUri -Headers @{ Authorization = ('Bearer ' + $credential) } -UseBasicParsing -TimeoutSec 25
        Write-Output ('Authorized backend city lookup HTTP status: ' + $response.StatusCode)
    } catch {
        if ($_.Exception.Response) { Write-Output ('Authorized backend city lookup HTTP status: ' + [int]$_.Exception.Response.StatusCode) }
        else { Write-Output 'Portal credential configured, but the local flight backend could not be reached. Start/check the configured backend.' }
    }
    Write-Output 'Reload the portal and sign in again if Web.config reload cleared its application session.'
} catch {
    if ($transaction -and -not $committed) { try { $transaction.Rollback() } catch {} }
    if ($changedFiles -and -not $committed) {
        [IO.File]::WriteAllText($webConfigPath, $webConfigOriginal)
        [IO.File]::WriteAllText($ignorePath, $ignoreOriginal)
        if ($createdSecretFile) { Remove-Item -LiteralPath $secretsPath -Force }
    }
    Write-Error 'Portal authorization repair did not complete. No secrets were printed. Inspect configuration and database connectivity.'
    exit 1
} finally {
    if ($transaction) { $transaction.Dispose() }
    $connection.Dispose()
    $credential = $null
}
