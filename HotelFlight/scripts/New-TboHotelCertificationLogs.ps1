param([string]$CheckIn = '2026-11-15', [string]$CheckOut = '2026-11-17')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$target = Join-Path $root 'tbohoteltestcases'
$settings = Get-Content (Join-Path $root 'WebApi/appsettings.Local.json') -Raw | ConvertFrom-Json
$config = $settings.Tbo.Hotel
if ($config.CredentialMode -ne 'Test') { throw 'Test agency credentials required.' }
if (!$config.AgencyCredentials.UserName -or !$config.AgencyCredentials.Password) { throw 'Agency credentials missing.' }
foreach ($url in @($config.HotelSearchUrl, $config.HotelPreBookUrl)) {
    $uri = [Uri]$url
    if ($uri.Scheme -ne 'https' -or $uri.Host -ne 'affiliate.tektravels.com') { throw 'Unexpected supplier endpoint.' }
}
if ([DateTime]::Parse($CheckIn) -le [DateTime]::Today -or [DateTime]::Parse($CheckOut) -le [DateTime]::Parse($CheckIn)) { throw 'Future stay dates required.' }
if (Test-Path $target) { throw 'Output folder already exists; preserve prior booking evidence before replacing it.' }
New-Item -ItemType Directory -Path $target | Out-Null
$utf8 = [Text.UTF8Encoding]::new($false)
function Save-Json($value, $path) { [IO.File]::WriteAllText($path, ($value | ConvertTo-Json -Depth 80), $utf8) }
Add-Type -AssemblyName System.Net.Http
$http = [System.Net.Http.HttpClient]::new()
$http.Timeout = [TimeSpan]::FromSeconds(65)
$pair = $config.AgencyCredentials.UserName + ':' + $config.AgencyCredentials.Password
$http.DefaultRequestHeaders.Authorization = [System.Net.Http.Headers.AuthenticationHeaderValue]::new('Basic', [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($pair)))
function Call-Supplier($method, $url, $payload, $folder) {
    $json = $payload | ConvertTo-Json -Depth 30
    [IO.File]::WriteAllText((Join-Path $folder "$method.request.json"), $json, $utf8)
    $meta = [ordered]@{ method=$method; url=$url; requestedAtUtc=[DateTime]::UtcNow.ToString('o'); credentialMode='Test'; httpStatus=$null; receivedAtUtc=$null; requestSent=$false }
    $content = [System.Net.Http.StringContent]::new($json, [Text.Encoding]::UTF8, 'application/json')
    try {
        $meta.requestSent = $true
        $response = $http.PostAsync($url, $content).GetAwaiter().GetResult()
        try {
            $raw = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
            $meta.httpStatus = [int]$response.StatusCode
            $meta.receivedAtUtc = [DateTime]::UtcNow.ToString('o')
            [IO.File]::WriteAllText((Join-Path $folder "$method.response.json"), $raw, $utf8)
            return ($raw | ConvertFrom-Json)
        } finally { $response.Dispose() }
    } finally {
        Save-Json $meta (Join-Path $folder "$method.metadata.json")
        $content.Dispose()
    }
}
$report = @()
try {
    for ($case=1; $case -le 8; $case++) {
        $destination = if ($case -le 4) { 'domestic' } else { 'international' }
        $folder = Join-Path $target ('case-{0:00}-{1}' -f $case,$destination)
        New-Item -ItemType Directory -Path $folder | Out-Null
        $template = Join-Path $root ('artifacts/hotel-certification/20260921-015257/verified-test-host/case-{0}-search-request.json' -f $(if($case -le 4){1}else{5}))
        $request = Get-Content $template -Raw | ConvertFrom-Json
        $retired = Get-ChildItem (Join-Path $root 'artifacts') -Directory -Filter 'hotel-certification-retired-*' | Sort-Object Name | Select-Object -Last 1
        if ($retired) {
            $priorCase = Get-ChildItem (Join-Path $retired.FullName 'tbohoteltestcases') -Directory -Filter ('case-{0:00}-*' -f $case) | Select-Object -First 1
            if ($priorCase) {
                $prior = Get-Content (Join-Path $priorCase.FullName 'Search.api.response.json') -Raw | ConvertFrom-Json
                $codes = @($prior.hotels | ForEach-Object { $_.hotelCode } | Where-Object { $_ } | Select-Object -Unique -First 100)
                if ($codes.Count) { $request.HotelCodes = $codes -join ',' }
            }
        }
        $request.CheckIn = $CheckIn; $request.CheckOut = $CheckOut
        $request.PaxRooms = switch (($case-1)%4) {
            0 { ,@(@{Adults=1;Children=0;ChildrenAges=@()}) }
            1 { ,@(@{Adults=2;Children=2;ChildrenAges=@(5,8)}) }
            2 { ,@(@{Adults=1;Children=0;ChildrenAges=@()},@{Adults=1;Children=0;ChildrenAges=@()}) }
            3 { ,@(@{Adults=1;Children=2;ChildrenAges=@(5,8)},@{Adults=2;Children=0;ChildrenAges=@()}) }
        }
        $entry = [ordered]@{ case=$case; destination=$destination; status='Started'; searchStatus=$null; prebookStatus=$null; bookingSubmitted=$false; certificationComplete=$false; reason=$null }
        Write-Output "Case $case Search started"
        try {
            $search = Call-Supplier 'Search' $config.HotelSearchUrl $request $folder
            $entry.searchStatus = $search.Status.Code
            if ($search.Status.Code -ne 200) { throw 'Search did not return success; see raw response.' }
            $offers = @($search.HotelResult | ForEach-Object { $_.Rooms } | Where-Object { @($_.Name).Count -eq $request.PaxRooms.Count } | Select-Object -First 3)
            if (!$offers.Count) { throw 'No offer matched requested room count.' }
            $attempt = 0
            foreach ($offer in $offers) {
                $attempt++
                $attemptFolder = Join-Path $folder "prebook-attempt-$attempt"
                New-Item -ItemType Directory $attemptFolder | Out-Null
                $prebook = Call-Supplier 'PreBook' $config.HotelPreBookUrl @{BookingCode=$offer.BookingCode} $attemptFolder
                $entry.prebookStatus = $prebook.Status.Code
                if ($prebook.Status.Code -eq 200) {
                    Copy-Item (Join-Path $attemptFolder 'PreBook.*') $folder
                    break
                }
            }
            if ($entry.prebookStatus -ne 200) { throw 'PreBook did not return success; see raw attempt responses.' }
            $entry.status = 'SearchPreBookPassed'
            $entry.reason = 'Book and GetBookingDetails not executed. Full certification is pending.'
        } catch { $entry.status='Blocked'; $entry.reason=$_.Exception.Message }
        Save-Json $entry (Join-Path $folder 'STATUS.json')
        $report += [pscustomobject]$entry
        Save-Json $report (Join-Path $target 'report.json')
        Write-Output "Case $case $($entry.status); Search=$($entry.searchStatus); PreBook=$($entry.prebookStatus)"
    }
} finally { $http.Dispose() }
[IO.File]::WriteAllText((Join-Path $target 'README.md'), @"
# TBO hotel supplier logs

Fresh supplier Search and PreBook run. Stay: $CheckIn through $CheckOut.
Requests are exact serialized outbound bodies. Responses are original supplier text, without application envelopes.
Each metadata file records the actual endpoint, HTTP status and UTC timestamps. No authentication header or password is exported.
Requested destinations: cases 1-4 Delhi; cases 5-8 Dubai. Destination-to-hotel mapping from the old lists has NOT been freshly verified; verify HotelDetails before booking or submitting destination-specific certification.
Occupancies repeat: 1 adult; 2 adults + children aged 5 and 8; two rooms with 1 adult each; room 1 with 1 adult + 2 children and room 2 with 2 adults.
HotelCodes are drawn from previously saved search results where available, otherwise older supplier request lists. No CityId is sent in Search.
Check report.json and case STATUS.json for actual results. This package is NOT completed certification: no new Book or GetBookingDetails calls were submitted.
Previous confirmed booking evidence is retained separately under artifacts; it is not represented as part of this fresh session.
API version acceptance remains subject to TBO confirmation of the endpoints recorded in metadata.
Documentation: https://apidoc.tektravels.com/hotelnew/HotelSearch.aspx
"@, $utf8)
Compress-Archive -Path (Join-Path $target '*') -DestinationPath (Join-Path $root 'output/TBOHotel-New-Supplier-Logs.zip') -Force
