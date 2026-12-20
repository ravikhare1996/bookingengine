param(
    [Parameter(Mandatory=$true)][string]$DomesticRequest,
    [Parameter(Mandatory=$true)][string]$InternationalRequest,
    [Parameter(Mandatory=$true)][string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$settings = Get-Content -LiteralPath (Join-Path $root 'WebApi/appsettings.Local.json') -Raw | ConvertFrom-Json
if (-not $settings.Tbo.Credentials.TestUsername -or -not $settings.Tbo.Credentials.TestPassword) { throw 'Test credentials required.' }
$pair = '{0}:{1}' -f $settings.Tbo.Credentials.TestUsername,$settings.Tbo.Credentials.TestPassword
$headers = @{ Authorization = 'Basic ' + [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($pair)) }
$base = 'https://api.tbotechnology.in/TBOHolidays_HotelAPI'
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$summary = @()
function Save-Json($value, $file) { $value | ConvertTo-Json -Depth 60 | Set-Content -LiteralPath (Join-Path $OutputDirectory $file) }
function Call-Supplier($method, $payload, $prefix) {
    Save-Json $payload "$prefix-request.json"
    $response = Invoke-WebRequest -UseBasicParsing -Uri "$base/$method" -Method Post -Headers $headers -ContentType 'application/json' -Body ($payload | ConvertTo-Json -Depth 20) -TimeoutSec 65
    $parsed = $response.Content | ConvertFrom-Json
    Save-Json $parsed "$prefix-response.json"
    Save-Json ([pscustomobject]@{ httpStatus = [int]$response.StatusCode; sessionId = $response.Headers['sessionId']; traceId = $parsed.TraceId }) "$prefix-metadata.json"
    return $parsed
}
for ($case = 1; $case -le 8; $case++) {
    $requestPath = if ($case -le 4) { $DomesticRequest } else { $InternationalRequest }
    $request = Get-Content -LiteralPath $requestPath -Raw | ConvertFrom-Json
    $pattern = ($case - 1) % 4
    $rooms = switch ($pattern) {
        0 { ,@(@{ Adults=1; Children=0; ChildrenAges=@() }) }
        1 { ,@(@{ Adults=2; Children=2; ChildrenAges=@(5,8) }) }
        2 { ,@(@{ Adults=1; Children=0; ChildrenAges=@() },@{ Adults=1; Children=0; ChildrenAges=@() }) }
        3 { ,@(@{ Adults=1; Children=2; ChildrenAges=@(5,8) },@{ Adults=2; Children=0; ChildrenAges=@() }) }
    }
    $request.PaxRooms = $rooms
    $request.Filters.NoOfRooms = 0
    $entry = [ordered]@{ case=$case; destination=$(if ($case -le 4) { 'Domestic' } else { 'International' }); rooms=$rooms; status='Running'; searchStatus=$null; prebookStatus=$null; availableHotels=0; bookingSubmitted=$false; reason=$null }
    Write-Output "Case $case Search started"
    try {
        $search = Call-Supplier 'Search' $request "case-$case-search"
        $entry.searchStatus = $search.Status.Code
        if ($search.Status.Code -ne 200) { throw 'Supplier Search rejected the request; see response JSON.' }
        $entry.availableHotels = @($search.HotelResult).Count
        $offers = @($search.HotelResult | ForEach-Object { $_.Rooms } | Where-Object { @($_.Name).Count -eq $rooms.Count } | Select-Object -First 3)
        $verified = $false
        $attempt = 0
        foreach ($offer in $offers) {
            $attempt++
            $prebook = Call-Supplier 'PreBook' @{ BookingCode=$offer.BookingCode } "case-$case-prebook-$attempt"
            $entry.prebookStatus = $prebook.Status.Code
            if ($prebook.Status.Code -eq 300 -and $prebook.Status.Description -match 'Insufficient Balance') {
                $entry.status='PreBookBlocked'; $entry.reason='TBO test account returned Insufficient Balance (300).'; break
            }
            if ($prebook.Status.Code -eq 200 -and @($prebook.HotelResult[0].Rooms[0].Name).Count -eq $rooms.Count -and $prebook.HotelResult[0].Rooms[0].BookingCode -eq $offer.BookingCode) {
                $verified = $true
                break
            }
        }
        if ($verified) { $entry.status='SearchPreBookVerified'; $entry.reason='Booking and GetBookingDetail not executed; this is not a certification pass.' }
        elseif ($entry.status -ne 'PreBookBlocked') { $entry.status='NoVerifiedOffer'; $entry.reason='No matching offer passed PreBook.' }
    }
    catch { $entry.status='Blocked'; $entry.reason=$_.Exception.Message }
    $summary += [pscustomobject]$entry
    Save-Json ([pscustomobject]@{ generatedAtUtc=[DateTime]::UtcNow.ToString('o'); endpoint=$base; credentialMode='Test'; cases=$summary }) 'offer-readiness-report.json'
    Write-Output "Case $case $($entry.status); hotels=$($entry.availableHotels); Search=$($entry.searchStatus); PreBook=$($entry.prebookStatus)"
}
