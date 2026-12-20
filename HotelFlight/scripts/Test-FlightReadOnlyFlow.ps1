param(
    [string]$BuildDirectory = 'tmp/flight-booking-repair-final',
    [int]$Port = 5259,
    [int[]]$JourneyTypes = @(1,2,3),
    [ValidatePattern('^[A-Z]{3}$')][string]$Origin = 'DEL',
    [ValidatePattern('^[A-Z]{3}$')][string]$Destination = 'BOM',
    [ValidatePattern('^[A-Z]{3}$')][string]$MultiCityDestination = 'BLR'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$secretCandidates = @(
    (Join-Path $root '..\ALNASA.PORTAL\ALNASA.PORTAL.UI\App_Data\FlightGateway.secrets.config'),
    'C:\Users\flyal\OneDrive\Desktop\27082026\ALNASA.PORTAL\ALNASA.PORTAL.UI\App_Data\FlightGateway.secrets.config'
)
$secretPath = $secretCandidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if(-not $secretPath) { throw 'Flight gateway server credential file is unavailable.' }
$build = [IO.Path]::GetFullPath((Join-Path $root $BuildDirectory))
if(-not $build.StartsWith($root + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Build must be inside this workspace.' }
if(Get-NetTCPConnection -State Listen -LocalPort $Port -ErrorAction SilentlyContinue) { throw 'Verification port is occupied.' }
[xml]$secrets = Get-Content -LiteralPath $secretPath
$credential = ($secrets.appSettings.add | Where-Object key -eq 'FlightApiBearerToken').value
if([string]::IsNullOrWhiteSpace($credential)) { throw 'Server API credential is missing.' }
$headers = @{ Authorization = 'Bearer ' + $credential }
$api = 'http://localhost:' + $Port + '/api/Flight/'
function Invoke-FlightRead([string]$Operation, $Body) {
    # This verification must never create, ticket, cancel, or modify a booking.
    if($Operation -notin @('Authenticate','SearchFlightsAsync','GetFareQuote','GetFareRule','GetSSR')) { throw 'Operation is not read-only.' }
    try {
        $args = @{ Uri=$api+$Operation; Headers=$headers; UseBasicParsing=$true; TimeoutSec=250 }
        if($null -ne $Body) { $args.Method='Post'; $args.ContentType='application/json'; $args.Body=($Body | ConvertTo-Json -Depth 15 -Compress) }
        $response = Invoke-WebRequest @args
        return @{ Status=[int]$response.StatusCode; Payload=($response.Content | ConvertFrom-Json) }
    } catch {
        if(-not $_.Exception.Response) { throw }
        $response=$_.Exception.Response
        $reader=New-Object IO.StreamReader($response.GetResponseStream())
        try { $content=$reader.ReadToEnd() } finally { $reader.Dispose() }
        return @{ Status=[int]$response.StatusCode; Payload=($content | ConvertFrom-Json) }
    }
}
function Write-Outcome([string]$Stage, [int]$Journey, $Result) {
    $data=$Result.Payload
    $supplier=$data.supplierResponse.Response
    if($null -eq $supplier -and $Stage -eq 'GetSSR') { $supplier=$data.Response }
    [pscustomobject]@{ Stage=$Stage; Journey=$Journey; Route=($Origin+'-'+$Destination); SelectionGroup=$selectionGroup; HTTP=$Result.Status; Category=$data.category;
        Message=$data.message; ErrorCode=$supplier.Error.ErrorCode; SupplierPresent=($null -ne $supplier);
        ResultCount=$data.totalResults } | ConvertTo-Json -Compress | Write-Output
}
$process=$null
$previousEnvironment=$env:ASPNETCORE_ENVIRONMENT
try {
    $env:ASPNETCORE_ENVIRONMENT='Development'
    $process=Start-Process 'C:\Program Files\dotnet\dotnet.exe' -ArgumentList @(
        ('"'+(Join-Path $build 'WebApi.dll')+'"'),'--urls',('http://localhost:'+$Port),
        '--contentRoot',('"'+(Join-Path $root 'WebApi')+'"')) -WindowStyle Hidden -PassThru `
        -RedirectStandardOutput (Join-Path $root 'tmp/flight-readonly-flow.stdout.log') `
        -RedirectStandardError (Join-Path $root 'tmp/flight-readonly-flow.stderr.log')
    $ready=$false
    for($i=0;$i -lt 30;$i++) {
        try { $null=Invoke-WebRequest ('http://localhost:'+$Port+'/swagger/index.html') -UseBasicParsing -TimeoutSec 2; $ready=$true; break }
        catch { Start-Sleep -Milliseconds 500 }
    }
    if(-not $ready) { throw 'Verification backend did not start.' }
    $authentication=Invoke-FlightRead 'Authenticate' $null
    if($authentication.Status -ne 200 -or $authentication.Payload.environment -ne 'Test') { throw 'Verification requires an active TBO Test profile.' }
    foreach($journey in $JourneyTypes) {
        if($journey -notin @(1,2,3)) { throw 'Unsupported verification journey type.' }
        $selectionGroup=$null
        $segments=@(@{Origin=$Origin;Destination=$Destination;FlightCabinClass=2;PreferredDepartureTime='2026-12-23T00:00:00';PreferredArrivalTime='2026-12-23T00:00:00'})
        if($journey -gt 1) { $segments+=@{Origin=$Destination;Destination=$(if($journey -eq 2){$Origin}else{$MultiCityDestination});FlightCabinClass=2;PreferredDepartureTime='2026-12-26T00:00:00';PreferredArrivalTime='2026-12-26T00:00:00'} }
        $search=Invoke-FlightRead 'SearchFlightsAsync' @{TokenId=$null;AdultCount=1;ChildCount=0;InfantCount=0;JourneyType=$journey;Segments=$segments;PageNumber=1;PageSize=1000}
        Write-Outcome 'SearchFlightsAsync' $journey $search
        if($search.Status -ne 200) { continue }
        $supplier=$search.Payload.supplierResponse.Response
        $trace=$supplier.TraceId
        for($selectionGroup=0;$selectionGroup -lt $supplier.Results.Count;$selectionGroup++) {
        $index=$supplier.Results[$selectionGroup][0].ResultIndex
        if(-not $trace -or -not $index) { throw 'Successful search did not contain an original supplier selection.' }
        $selection=@{TokenId=('session:'+$trace);TraceId=$trace;ResultIndex=$index}
        $quote=Invoke-FlightRead 'GetFareQuote' $selection
        Write-Outcome 'GetFareQuote' $journey $quote
        if($quote.Status -ne 200) { continue }
        if($quote.Payload.data.Results.ResultIndex) { $selection.ResultIndex=$quote.Payload.data.Results.ResultIndex }
        foreach($stage in @('GetFareRule','GetSSR')) {
            $result=Invoke-FlightRead $stage $selection
            Write-Outcome $stage $journey $result
        }
        }
    }
} finally {
    if($process -and -not $process.HasExited) { $process.Kill(); Write-Output 'Temporary verification backend stopped. Port 5248 was not changed.' }
    $env:ASPNETCORE_ENVIRONMENT=$previousEnvironment
}
