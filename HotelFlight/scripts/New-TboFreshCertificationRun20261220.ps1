param(
    [string]$CheckIn = '2027-01-20',
    [string]$CheckOut = '2027-01-22',
    [string]$Pan = '',
    [string]$HolderFirst = 'Ravi',
    [string]$HolderLast = 'Khare',
    [string]$SampleZip = 'C:\Users\flyal\.gemini\antigravity\brain\34186864-e0ad-47fd-af98-e535d32f154f\.user_uploaded\media_1797771486667_09939fdb.zip'
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$root = Split-Path $PSScriptRoot -Parent
$repoRoot = Split-Path $root -Parent
$outDir = Join-Path $repoRoot 'outputs\TBO-Fresh-Logs-20261220'
$zipOut = Join-Path $repoRoot 'outputs\TBO-Fresh-Logs-20261220.zip'
$settings = Get-Content (Join-Path $root 'WebApi\appsettings.Local.json') -Raw | ConvertFrom-Json
$config = $settings.Tbo.Hotel

if ($config.CredentialMode -ne 'Test') { throw 'Test agency mode required.' }
if (!$config.AgencyCredentials.UserName -or !$config.AgencyCredentials.Password) { throw 'Agency credentials missing.' }

# Read PAN / holder from parameter or DPAPI if available
$private = Join-Path $root '.local-private'
$pan = if ($Pan) { $Pan.Trim().ToUpperInvariant() } else { 'ABCDE1234F' }
$holderFirst = $HolderFirst
$holderLast = $HolderLast
try {
    if (!$Pan -and (Test-Path (Join-Path $private 'tbo-hotel-pan.dpapi'))) {
        $sec = Get-Content (Join-Path $private 'tbo-hotel-pan.dpapi') | ConvertTo-SecureString
        $ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($sec)
        try { $pan = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr) } finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
    }
    if (Test-Path (Join-Path $private 'tbo-hotel-holder.dpapi')) {
        $sec = Get-Content (Join-Path $private 'tbo-hotel-holder.dpapi') | ConvertTo-SecureString
        $ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($sec)
        try {
            $h = ([Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)) | ConvertFrom-Json
            if ($h.FirstName) { $holderFirst = $h.FirstName }
            if ($h.LastName) { $holderLast = $h.LastName }
        } finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
    }
} catch {
    Write-Warning "Could not read DPAPI holder/PAN, using fallback synthetic test values."
}

$domSearchTemplate = Get-Content (Join-Path $root 'artifacts\hotel-certification\20260921-015257\verified-test-host\case-1-search-request.json') -Raw | ConvertFrom-Json
$intlSearchTemplate = Get-Content (Join-Path $root 'artifacts\hotel-certification\20260921-015257\verified-test-host\case-5-search-request.json') -Raw | ConvertFrom-Json

if (Test-Path $outDir) { Remove-Item $outDir -Recurse -Force }
New-Item -ItemType Directory -Path $outDir -Force | Out-Null
$utf8 = [Text.UTF8Encoding]::new($false)

$pair = $config.AgencyCredentials.UserName + ':' + $config.AgencyCredentials.Password
$headers = @{ Authorization = 'Basic ' + [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($pair)) }
$ip = (Invoke-WebRequest -UseBasicParsing -Uri 'https://api.ipify.org' -TimeoutSec 20).Content.Trim()

$authBody = @{ ClientId = 'ApiIntegrationNew'; UserName = $config.AgencyCredentials.UserName; Password = $config.AgencyCredentials.Password; EndUserIp = $ip } | ConvertTo-Json
$auth = (Invoke-WebRequest -UseBasicParsing -Uri $config.AuthenticateUrl -Method Post -ContentType 'application/json' -Body $authBody -TimeoutSec 45).Content | ConvertFrom-Json
if (!$auth.TokenId) { throw 'TBO Authenticate failed.' }

$bookUrl = if ($config.HotelBookUrl) { $config.HotelBookUrl } else { 'https://hotelbe.tektravels.com/hotelservice.svc/rest/book/' }
$detailUrl = if ($config.HotelBookingDetailUrl) { $config.HotelBookingDetailUrl } else { 'https://hotelbe.tektravels.com/hotelservice.svc/rest/Getbookingdetail' }

function Call-Tbo($url, $payload, $folder, $prefix) {
    $json = $payload | ConvertTo-Json -Depth 40
    [IO.File]::WriteAllText((Join-Path $folder "$prefix.api.request.json"), $json, $utf8)
    $resp = Invoke-WebRequest -UseBasicParsing -Uri $url -Method Post -Headers $headers -ContentType 'application/json' -Body $json -TimeoutSec 120
    [IO.File]::WriteAllText((Join-Path $folder "$prefix.api.response.json"), $resp.Content, $utf8)
    return ($resp.Content | ConvertFrom-Json)
}

function ResponseTimeFor($hotelCodesCsv) {
    $count = @($hotelCodesCsv -split ',' | Where-Object { $_.Trim() }).Count
    $bounded = [Math]::Min([Math]::Max($count, 0), 100)
    $rt = 5 + [int][Math]::Ceiling($bounded * 18.0 / 100.0)
    return [Math]::Min([Math]::Max($rt, 5), 23)
}

$cases = @(
    @{ Id = 1; Name = 'case-01-domestic-adult1'; Intl = $false; Pax = @(@{ Adults = 1; Children = 0; ChildrenAges = @() }) },
    @{ Id = 2; Name = 'case-02-domestic-adult2-child2'; Intl = $false; Pax = @(@{ Adults = 2; Children = 2; ChildrenAges = @(5, 8) }) },
    @{ Id = 3; Name = 'case-03-domestic-two-rooms-adult1-each'; Intl = $false; Pax = @(@{ Adults = 1; Children = 0; ChildrenAges = @() }, @{ Adults = 1; Children = 0; ChildrenAges = @() }) },
    @{ Id = 4; Name = 'case-04-domestic-room1-adult1-child2-room2-adult2'; Intl = $false; Pax = @(@{ Adults = 1; Children = 2; ChildrenAges = @(5, 8) }, @{ Adults = 2; Children = 0; ChildrenAges = @() }) },
    @{ Id = 5; Name = 'case-05-international-adult1'; Intl = $true; Pax = @(@{ Adults = 1; Children = 0; ChildrenAges = @() }) },
    @{ Id = 6; Name = 'case-06-international-adult2-child2'; Intl = $true; Pax = @(@{ Adults = 2; Children = 2; ChildrenAges = @(5, 8) }) },
    @{ Id = 7; Name = 'case-07-international-two-rooms-adult1-each'; Intl = $true; Pax = @(@{ Adults = 1; Children = 0; ChildrenAges = @() }, @{ Adults = 1; Children = 0; ChildrenAges = @() }) },
    @{ Id = 8; Name = 'case-08-international-room1-adult1-child2-room2-adult2'; Intl = $true; Pax = @(@{ Adults = 1; Children = 2; ChildrenAges = @(5, 8) }, @{ Adults = 2; Children = 0; ChildrenAges = @() }) }
)

$firstNames = @('Aarav', 'Priya', 'Vikram', 'Neha', 'Rohan', 'Ananya', 'Karan', 'Meera', 'Siddharth', 'Pooja')
$lastNames  = @('Sharma', 'Verma', 'Patel', 'Gupta', 'Singh', 'Mehta', 'Kapoor', 'Joshi', 'Nair', 'Rao')

$summary = @()
foreach ($c in $cases) {
    $folder = Join-Path $outDir $c.Name
    New-Item -ItemType Directory -Path $folder -Force | Out-Null
    $codes = if ($c.Intl) { $intlSearchTemplate.HotelCodes } else { $domSearchTemplate.HotelCodes }
    $searchPayload = [ordered]@{
        CheckIn            = $CheckIn
        CheckOut           = $CheckOut
        HotelCodes         = $codes
        GuestNationality   = 'IN'
        PaxRooms           = $c.Pax
        IsDetailedResponse = $true
        ResponseTime       = (ResponseTimeFor $codes)
        Filters            = @{ Refundable = $false; NoOfRooms = 0; MealType = 'All' }
    }
    Write-Output "Running $($c.Name)..."
    $search = Call-Tbo $config.HotelSearchUrl $searchPayload $folder 'Search'
    if ($search.Status.Code -ne 200) {
        Write-Warning "$($c.Name) Search failed: $($search.Status.Code) $($search.Status.Description)"
        $summary += [pscustomobject]@{ Case = $c.Name; Status = 'SearchFailed'; BookingId = $null }
        continue
    }

    $offers = @($search.HotelResult | ForEach-Object { $_.Rooms } | Where-Object { @($_.Name).Count -eq $c.Pax.Count } | Select-Object -First 8)
    $prebook = $null
    $selectedOffer = $null
    foreach ($offer in $offers) {
        $pb = Call-Tbo $config.HotelPreBookUrl @{ BookingCode = $offer.BookingCode; PaymentMode = 'Limit' } $folder 'PreBook'
        if ($pb.Status.Code -eq 200 -and $pb.HotelResult -and $pb.HotelResult[0].Rooms) {
            $prebook = $pb
            $selectedOffer = $offer
            break
        }
    }
    if (!$prebook) {
        Write-Warning "$($c.Name) PreBook failed for all sampled offers."
        $summary += [pscustomobject]@{ Case = $c.Name; Status = 'PreBookFailed'; BookingId = $null }
        continue
    }

    $pbRoom = $prebook.HotelResult[0].Rooms[0]
    $needPan = [bool]($prebook.ValidationInfo -and ($prebook.ValidationInfo.PanMandatory -or $prebook.ValidationInfo.PanCountRequired -gt 0))
    $panCount = if ($prebook.ValidationInfo -and $prebook.ValidationInfo.PanCountRequired -gt 0) { [int]$prebook.ValidationInfo.PanCountRequired } else { 1 }
    $panAssigned = 0
    $roomDetails = @()
    $gIdx = 0
    for ($r = 0; $r -lt $c.Pax.Count; $r++) {
        $roomPax = $c.Pax[$r]
        $paxList = @()
        for ($a = 0; $a -lt $roomPax.Adults; $a++) {
            $isLead = ($a -eq 0)
            $fn = if ($r -eq 0 -and $a -eq 0) { $holderFirst } else { $firstNames[$gIdx % $firstNames.Count] }
            $ln = if ($r -eq 0 -and $a -eq 0) { $holderLast } else { $lastNames[$gIdx % $lastNames.Count] }
            $p = [ordered]@{
                Title         = if ($a % 2 -eq 0) { 'Mr' } else { 'Ms' }
                FirstName     = $fn
                MiddleName    = ''
                LastName      = $ln
                Phoneno       = if ($isLead) { '9876543210' } else { $null }
                Email         = if ($isLead) { 'reservations@spacetravels.in' } else { $null }
                PaxType       = 1
                LeadPassenger = $isLead
                Age           = 30 + $a
            }
            if ($needPan) { $p.PAN = $pan }
            $paxList += $p
            $gIdx++
        }
        for ($ch = 0; $ch -lt $roomPax.Children; $ch++) {
            $fn = $firstNames[$gIdx % $firstNames.Count]
            $ln = $lastNames[$gIdx % $lastNames.Count]
            $p = [ordered]@{
                Title         = if ($ch % 2 -eq 0) { 'Mr' } else { 'Ms' }
                FirstName     = $fn
                MiddleName    = ''
                LastName      = $ln
                PaxType       = 2
                LeadPassenger = $false
                Age           = [int]$roomPax.ChildrenAges[$ch]
            }
            if ($needPan) { $p.PAN = $pan }
            $paxList += $p
            $gIdx++
        }
        $roomDetails += @{ HotelPassenger = $paxList }
    }

    $clientRef = ('C{0:00}-{1}' -f $c.Id, [Guid]::NewGuid().ToString('N').Substring(0, 16))
    $bookPayload = [ordered]@{
        BookingCode          = $pbRoom.BookingCode
        IsVoucherBooking     = $true
        GuestNationality     = 'IN'
        EndUserIp            = $ip
        RequestedBookingMode = 5
        NetAmount            = $pbRoom.NetAmount
        ClientReferenceId    = $clientRef
        HotelRoomsDetails    = $roomDetails
    }
    $book = Call-Tbo $bookUrl $bookPayload $folder 'Book'
    $bookRes = $book.BookResult
    $bookingId = if ($bookRes -and $bookRes.BookingId) { [int]$bookRes.BookingId } else { $null }
    if ($bookingId) {
        $detailPayload = [ordered]@{
            EndUserIp = $ip
            TokenId   = $auth.TokenId
            BookingId = $bookingId
        }
        $null = Call-Tbo $detailUrl $detailPayload $folder 'GetBookingDetails'
        Write-Output "$($c.Name) SUCCESS BookingId=$bookingId"
        $summary += [pscustomobject]@{ Case = $c.Name; Status = 'Confirmed'; BookingId = $bookingId }
    } else {
        Write-Warning "$($c.Name) Book returned no BookingId: $($book | ConvertTo-Json -Compress -Depth 5)"
        $summary += [pscustomobject]@{ Case = $c.Name; Status = 'BookFailed'; BookingId = $null }
    }
}

$summary | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $outDir 'summary.json')
if (Test-Path $zipOut) { Remove-Item $zipOut -Force }
Compress-Archive -Path (Join-Path $outDir '*') -DestinationPath $zipOut -Force
$summary | Format-Table -AutoSize
Write-Output "Saved logs to: $outDir"
Write-Output "Saved zip to:  $zipOut"
