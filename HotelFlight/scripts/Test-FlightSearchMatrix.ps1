param(
    [string]$ApiBase = 'http://localhost:5248/api/Flight/',
    [string[]]$DepartureDates = @('2026-12-22','2026-12-23'),
    [int[]]$JourneyTypes = @(1,2,3),
    [ValidatePattern('^[A-Z]{3}$')][string]$Origin = 'DEL',
    [ValidatePattern('^[A-Z]{3}$')][string]$Destination = 'BOM',
    [ValidatePattern('^[A-Z]{3}$')][string]$MultiCityDestination = 'BLR',
    [int]$CabinClass = 2,
    [string[]]$Sources = $null,
    [int]$ReturnAfterDays = 3,
    [string]$EvidencePath = 'tmp/flight-search-matrix.json'
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Net.Http
$root = Split-Path -Parent $PSScriptRoot
$evidence = [IO.Path]::GetFullPath((Join-Path $root $EvidencePath))
if (-not $evidence.StartsWith($root + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Evidence must stay inside the workspace.' }
[xml]$secrets = Get-Content 'C:\Users\flyal\OneDrive\Desktop\27082026\ALNASA.PORTAL\ALNASA.PORTAL.UI\App_Data\FlightGateway.secrets.config'
$credential = ($secrets.appSettings.add | Where-Object key -eq 'FlightApiBearerToken').value
if ([string]::IsNullOrWhiteSpace($credential)) { throw 'Server API credential is missing.' }
$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [TimeSpan]::FromSeconds(250)
$client.DefaultRequestHeaders.Authorization = New-Object System.Net.Http.Headers.AuthenticationHeaderValue('Bearer', $credential)
$outcomes = @()
try {
    $auth = $client.GetAsync($ApiBase + 'Authenticate').GetAwaiter().GetResult()
    $authBody = $auth.Content.ReadAsStringAsync().GetAwaiter().GetResult() | ConvertFrom-Json
    if (-not $auth.IsSuccessStatusCode) { throw ('Authentication failed: HTTP ' + [int]$auth.StatusCode) }
    Write-Output ('Supplier environment: ' + $authBody.environment)
    foreach ($dateText in $DepartureDates) {
        $departure = [datetime]::ParseExact($dateText,'yyyy-MM-dd',[cultureinfo]::InvariantCulture)
        $pending = @()
        foreach ($journey in $JourneyTypes) {
            if ($journey -notin @(1,2,3)) { throw 'Only search journeys 1, 2 and 3 are supported.' }
            $segments = @(@{ Origin=$Origin; Destination=$Destination; FlightCabinClass=$CabinClass; PreferredDepartureTime=$departure.ToString('yyyy-MM-ddT00:00:00'); PreferredArrivalTime=$departure.ToString('yyyy-MM-ddT00:00:00') })
            if ($journey -gt 1) {
                $returnDate = $departure.AddDays($ReturnAfterDays).ToString('yyyy-MM-ddT00:00:00')
                $segments += @{ Origin=$Destination; Destination=$(if($journey -eq 2){$Origin}else{$MultiCityDestination}); FlightCabinClass=$CabinClass; PreferredDepartureTime=$returnDate; PreferredArrivalTime=$returnDate }
            }
            $body = @{ TokenId=$null; AdultCount=1; ChildCount=0; InfantCount=0; DirectFlight=$false; OneStopFlight=$false; JourneyType=$journey; Sources=$Sources; Segments=$segments; PageNumber=1; PageSize=1000 } | ConvertTo-Json -Depth 8 -Compress
            $content = New-Object System.Net.Http.StringContent($body, [Text.Encoding]::UTF8, 'application/json')
            $pending += @{ Journey=$journey; Date=$dateText; Task=$client.PostAsync($ApiBase+'SearchFlightsAsync',$content); Content=$content }
        }
        foreach ($item in $pending) {
            try {
                $response = $item.Task.GetAwaiter().GetResult()
                $data = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult() | ConvertFrom-Json
                $supplier = $data.supplierResponse.Response
                $groups = @()
                if ($supplier.Results) { foreach ($group in $supplier.Results) { $groups += @($group).Count } }
                $outcome = [pscustomobject]@{ Date=$item.Date; Route=($Origin+'-'+$Destination); ReturnAfterDays=$ReturnAfterDays; CabinClass=$CabinClass; Sources=$Sources; Journey=$item.Journey; HTTP=[int]$response.StatusCode; ErrorCode=$supplier.Error.ErrorCode; Message=$data.message; TraceId=$supplier.TraceId; TotalResults=$data.totalResults; GroupCounts=$groups }
            } catch {
                $outcome = [pscustomobject]@{ Date=$item.Date; Journey=$item.Journey; HTTP=$null; Message=$_.Exception.GetBaseException().Message }
            } finally { $item.Content.Dispose() }
            $outcomes += $outcome
            $outcomes | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $evidence
            $outcome | ConvertTo-Json -Depth 6 -Compress | Write-Output
        }
    }
} finally { $client.Dispose() }
