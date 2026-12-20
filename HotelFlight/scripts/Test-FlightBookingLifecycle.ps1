param(
    [Parameter(Mandatory=$true)][ValidateSet(1,2,3)][int]$JourneyType,
    [switch]$ExecuteTestBookings,
    [Parameter(Mandatory=$true)][string]$PassengerJsonPath,
    [string]$DepartureDate='2026-12-23',
    [int]$ReturnAfterDays=3,
    [int]$SelectionOffset=0,
    [switch]$OmitOptionalGst,
    [switch]$PreferNonLcc,
    [switch]$RequireNonLcc,
    [switch]$PublishedOnly,
    [string[]]$Sources=$null,
    [string[]]$PreferredAirlines=$null,
    [string]$Destination,
    [string]$ApiBase='http://localhost:5259/api/Flight/',
    [string]$EvidencePath
)
$ErrorActionPreference='Stop'
if(-not $ExecuteTestBookings) { throw 'This script creates and tickets Test bookings. Supply -ExecuteTestBookings only when authorized.' }
if(-not $EvidencePath) { $EvidencePath='tmp/flight-lifecycle-'+$JourneyType+'.json' }
$root=Split-Path -Parent $PSScriptRoot
$evidence=[IO.Path]::GetFullPath((Join-Path $root $EvidencePath))
if(-not $evidence.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Evidence must stay in the workspace.'}
if(Test-Path -LiteralPath $evidence){throw 'Evidence already exists. Inspect the previous attempt; do not repeat a mutation.'}
[xml]$secrets=Get-Content 'C:\Users\flyal\OneDrive\Desktop\27082026\ALNASA.PORTAL\ALNASA.PORTAL.UI\App_Data\FlightGateway.secrets.config'
$credential=($secrets.appSettings.add | Where-Object key -eq 'FlightApiBearerToken').value
Add-Type -AssemblyName System.Net.Http
$client=New-Object Net.Http.HttpClient
$client.Timeout=[TimeSpan]::FromSeconds(1200)
$client.DefaultRequestHeaders.Authorization=New-Object Net.Http.Headers.AuthenticationHeaderValue('Bearer',$credential)
$events=New-Object 'System.Collections.Generic.List[object]'
$trace=$null
function Call([string]$operation,$body,[string]$key=$null){
    if($operation -notin @('Authenticate','SearchFlightsAsync','GetFareQuote','GetFareRule','GetSSR','BookFlight','BookFlightRoundTrip','BookFlightMultiCity','ConfirmTicket','SyncBooking') -and $operation -notlike 'attempts*'){throw 'Unsupported lifecycle operation.'}
    $url=if($operation -like 'attempts*'){$ApiBase.Replace('/Flight/','/FlightOperations/')+$operation}else{$ApiBase+$operation}
    $request=New-Object Net.Http.HttpRequestMessage
    $request.RequestUri=$url
    $request.Method=if($null -eq $body){[Net.Http.HttpMethod]::Get}else{[Net.Http.HttpMethod]::Post}
    if($null -ne $body){$request.Content=New-Object Net.Http.StringContent(($body|ConvertTo-Json -Depth 35 -Compress),[Text.Encoding]::UTF8,'application/json')}
    if($key){$request.Headers.Add('Idempotency-Key',$key)}
    try{
        Write-Host ('Test lifecycle: '+$operation+' started')
        $response=$client.SendAsync($request).GetAwaiter().GetResult()
        $data=$response.Content.ReadAsStringAsync().GetAwaiter().GetResult()|ConvertFrom-Json
        return @{HTTP=[int]$response.StatusCode;Data=$data}
    }finally{$request.Dispose()}
}
function Record([string]$stage,$result){
    $data=$result.Data
    $supplier=$data.supplierResponse.Response
    $event=[pscustomobject]@{Journey=$JourneyType;Stage=$stage;HTTP=$result.HTTP;TraceId=$trace;Status=$data.status;BookingState=$data.bookingState;PNR=$data.pnr;BookingId=$data.bookingId;ErrorCode=$(if($data.errorCode){$data.errorCode}else{$supplier.Error.ErrorCode});Message=$data.message;Errors=$data.errors;TotalResults=$data.totalResults}
    $events.Add($event)
    $events.ToArray()|ConvertTo-Json -Depth 8|Set-Content -LiteralPath $evidence
    $event|ConvertTo-Json -Depth 8 -Compress|Write-Output
}
function AssertTest {
    $authentication=Call 'Authenticate' $null
    if($authentication.HTTP -ne 200 -or $authentication.Data.environment -ne 'Test'){throw 'Only an authenticated Test supplier profile is permitted.'}
}
try {
    AssertTest
    if(-not $Destination){$Destination=if($JourneyType -eq 2){'BLR'}else{'BOM'}}
    $departure=[datetime]::ParseExact($DepartureDate,'yyyy-MM-dd',[cultureinfo]::InvariantCulture)
    $segments=@(@{Origin='DEL';Destination=$Destination;FlightCabinClass=2;PreferredDepartureTime=$departure.ToString('yyyy-MM-ddT00:00:00');PreferredArrivalTime=$departure.ToString('yyyy-MM-ddT00:00:00')})
    if($JourneyType -gt 1){$segments+=@{Origin=$Destination;Destination=$(if($JourneyType -eq 2){'DEL'}else{'BLR'});FlightCabinClass=2;PreferredDepartureTime=$departure.AddDays($ReturnAfterDays).ToString('yyyy-MM-ddT00:00:00');PreferredArrivalTime=$departure.AddDays($ReturnAfterDays).ToString('yyyy-MM-ddT00:00:00')}}
    $search=Call 'SearchFlightsAsync' @{TokenId=$null;AdultCount=1;ChildCount=0;InfantCount=0;JourneyType=$JourneyType;Sources=$Sources;PreferredAirlines=$PreferredAirlines;Segments=$segments;PageSize=1000;PageNumber=1}
    $trace=$search.Data.supplierResponse.Response.TraceId
    Record 'Search' $search
    if($search.HTTP -ne 200){throw 'Search did not succeed. No booking attempted.'}
    $selections=@()
    foreach($group in $search.Data.supplierResponse.Response.Results){
        $candidates=@($group)
        if($PublishedOnly){$candidates=@($candidates|Where-Object {$_.FareClassification.Type -eq 'Publish'})}
        if($candidates.Count -le $SelectionOffset){throw 'No requested fare classification/selection is available. No booking attempted.'}
        $selected=@($candidates | Sort-Object @{Expression={if($_.IsLCC -eq (-not $PreferNonLcc)){0}else{1}}},@{Expression={$_.Segments[0].Count}},@{Expression={$_.Fare.PublishedFare}})[$SelectionOffset]
        if($RequireNonLcc -and $selected.IsLCC){throw 'The supplier did not offer a Non-LCC result for this selection. No booking attempted.'}
        $selection=@{TraceId=$trace;TokenId=('session:'+$trace);ResultIndex=$selected.ResultIndex}
        $quote=Call 'GetFareQuote' $selection
        Record 'FareQuote' $quote
        if($quote.HTTP -ne 200){throw 'Quote failed before booking.'}
        $quoted=$quote.Data.data.Results
        if($quoted.IsSeatMandatory -or $quoted.IsMealMandatory){throw 'Selected flight requires SSR. Select supplier SSR explicitly before any mutation.'}
        if($quoted.ResultIndex){$selection.ResultIndex=$quoted.ResultIndex}
        $diagnostic=[pscustomobject]@{Journey=$JourneyType;Stage='QuoteRequirements';TraceId=$trace;IsLCC=$quoted.IsLCC;GSTAllowed=$quoted.GSTAllowed;IsGSTMandatory=$quoted.IsGSTMandatory;Fare=$quoted.Fare;FareBreakdown=$quoted.FareBreakdown}
        $events.Add($diagnostic);$events.ToArray()|ConvertTo-Json -Depth 12|Set-Content -LiteralPath $evidence
        $rules=Call 'GetFareRule' $selection; Record 'FareRule' $rules
        if($rules.HTTP -ne 200){throw 'Fare rule verification failed before booking.'}
        $ssr=Call 'GetSSR' $selection; Record 'SSR' $ssr
        $selections+=@{Index=$selection.ResultIndex;Quote=$quoted}
    }
    $passengerData=Get-Content -LiteralPath $PassengerJsonPath -Raw|ConvertFrom-Json
    $passenger=@{};foreach($property in $passengerData.PSObject.Properties){$passenger[$property.Name]=$property.Value}
    if(@($selections|Where-Object {$_.Quote.GSTAllowed -or $_.Quote.IsGSTMandatory}).Count -eq 0 -or
        ($OmitOptionalGst -and @($selections|Where-Object {$_.Quote.IsGSTMandatory}).Count -eq 0)){
        foreach($field in @('GSTNumber','GSTCompanyName','GSTCompanyAddress','GSTCompanyContactNumber','GSTCompanyEmail')){$passenger.Remove($field)}
    }
    $body=@{TraceId=$trace;TokenId=('session:'+$trace);Passengers=@($passenger)}
    $operation=if($JourneyType -eq 2){'BookFlightRoundTrip'}elseif($JourneyType -eq 3){'BookFlightMultiCity'}else{'BookFlight'}
    if($JourneyType -eq 2){$body.OnwardResultIndex=$selections[0].Index;$body.ReturnResultIndex=$selections[1].Index}else{$body.ResultIndex=$selections[0].Index}
    $existing=Call ('attempts?traceId='+$trace) $null
    if($existing.HTTP -ne 200 -or @($existing.Data).Count -gt 0){throw 'Existing or unverifiable attempt: mutation was not sent.'}
    AssertTest
    # Exactly one booking submission; uncertainty is recovered through read-only status calls.
    $booking=Call $operation $body (([guid]::NewGuid().ToString())+':book')
    Record 'Booking' $booking
    $attempts=Call ('attempts?traceId='+$trace) $null
    foreach($attempt in @($attempts.Data)){
        $lookup=@{TokenId=('session:'+$trace);TraceId=$trace;FirstName=$passenger.FirstName;LastName=$passenger.LastName}
        if($attempt.PNR){$lookup.PNR=$attempt.PNR}
        if($attempt.SupplierBookingId){$lookup.BookingId=[string]$attempt.SupplierBookingId}
        $details=Call 'SyncBooking' $lookup
        Record 'BookingDetails' $details
        if($details.Data.bookingState -eq 'Held' -and $attempt.Stage -eq 'Book'){
            AssertTest
            $ticketBody=@{};foreach($key in $lookup.Keys){$ticketBody[$key]=$lookup[$key]};$ticketBody.Passengers=@($passenger)
            $ticket=Call 'ConfirmTicket' $ticketBody (([guid]::NewGuid().ToString())+':ticket:'+$attempt.SupplierBookingId)
            Record 'Ticket' $ticket
            $details=Call 'SyncBooking' $lookup
            Record 'TicketBookingDetails' $details
        }
        if($details.Data.data){
            $verified=$details.Data.data
            $tickets=@($verified.FlightItinerary.Passenger|ForEach-Object {$_.Ticket.TicketNumber}|Where-Object {$_})
            $summary=[pscustomobject]@{Journey=$JourneyType;Stage='VerifiedBooking';TraceId=$trace;PNR=$verified.PNR;BookingId=$verified.BookingId;BookingState=$details.Data.bookingState;TicketNumbers=$tickets}
            $events.Add($summary);$events.ToArray()|ConvertTo-Json -Depth 8|Set-Content -LiteralPath $evidence
            $summary|ConvertTo-Json -Depth 8 -Compress|Write-Output
        }
    }
    if(@($attempts.Data).Count -eq 0){Write-Output 'No durable supplier mutation attempt exists. Inspect the recorded preflight/validation failure.'}
}finally{$client.Dispose()}
