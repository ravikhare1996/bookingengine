param([string]$SecretsDirectory)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$folder = Join-Path $root 'tbohoteltestcases/case-05-international'
$private = Join-Path $root '.local-private'
if (!$SecretsDirectory) { $SecretsDirectory = $private }
$config = (Get-Content (Join-Path $root 'WebApi/appsettings.Local.json') -Raw | ConvertFrom-Json).Tbo.Hotel
if ($config.CredentialMode -ne 'Test') { throw 'Test agency mode required.' }
$lock = Join-Path $private 'case-05-fresh-20261104-book-attempt.lock'
if (Test-Path $lock) { throw 'Booking already attempted; inspect response/check status instead of retrying.' }
function Reveal($path) {
    $secure = Get-Content $path | ConvertTo-SecureString -Key ([IO.File]::ReadAllBytes((Join-Path $SecretsDirectory 'session.key')))
    $ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
    try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
}
function Save-Secret($raw, $path) { $raw | ConvertTo-SecureString -AsPlainText -Force | ConvertFrom-SecureString | Set-Content $path }
$pan = Reveal (Join-Path $SecretsDirectory 'tbo-hotel-pan.dpapi')
$holder = Reveal (Join-Path $SecretsDirectory 'tbo-hotel-holder.dpapi') | ConvertFrom-Json
$pair = $config.AgencyCredentials.UserName + ':' + $config.AgencyCredentials.Password
$headers = @{ Authorization='Basic '+[Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($pair)) }
function Call($method, $url, $payload, [bool]$containsPan=$false) {
    $raw = $payload | ConvertTo-Json -Depth 40
    if ($containsPan -or $payload.TokenId) {
        Save-Secret $raw (Join-Path $private "case-05-$method.request.dpapi")
        $redacted = $raw.Replace($pan, '[REDACTED-PAN]')
        if ($payload.TokenId) { $redacted = $redacted.Replace($payload.TokenId, '[REDACTED-TOKEN]') }
        $redacted | Set-Content (Join-Path $folder "$method.request.redacted.json")
    } else { $raw | Set-Content (Join-Path $folder "$method.request.json") }
    $meta = [ordered]@{method=$method;url=$url;credentialMode='Test';requestedAtUtc=[DateTime]::UtcNow.ToString('o');httpStatus=$null;receivedAtUtc=$null}
    try {
        if ($method -eq 'Book') {
            [IO.File]::WriteAllText($lock, ($payload.ClientReferenceId + "`n" + [DateTime]::UtcNow.ToString('o')))
        }
        $response = Invoke-WebRequest -UseBasicParsing -Uri $url -Method Post -Headers $headers -ContentType application/json -Body $raw -TimeoutSec 65
        $meta.httpStatus=[int]$response.StatusCode; $meta.receivedAtUtc=[DateTime]::UtcNow.ToString('o')
        if ($response.Content.Contains($pan)) {
            Save-Secret $response.Content (Join-Path $private "case-05-$method.response.dpapi")
            $response.Content.Replace($pan,'[REDACTED-PAN]') | Set-Content (Join-Path $folder "$method.response.redacted.json")
        } else { [IO.File]::WriteAllText((Join-Path $folder "$method.response.json"), $response.Content) }
        return ($response.Content | ConvertFrom-Json)
    } finally { $meta | ConvertTo-Json | Set-Content (Join-Path $folder "$method.metadata.json") }
}
$ip = (Invoke-WebRequest -UseBasicParsing -Uri 'https://api.ipify.org' -TimeoutSec 20).Content.Trim()
$authBody = @{ClientId='ApiIntegrationNew';UserName=$config.AgencyCredentials.UserName;Password=$config.AgencyCredentials.Password;EndUserIp=$ip} | ConvertTo-Json
$auth = (Invoke-WebRequest -UseBasicParsing -Uri $config.AuthenticateUrl -Method Post -ContentType application/json -Body $authBody -TimeoutSec 45).Content | ConvertFrom-Json
if (!$auth.TokenId) { throw 'Authentication failed before booking; no Book submitted.' }
$old = Call 'PriorAttemptStatus' 'https://hotelbe.tektravels.com/hotelservice.svc/rest/Getbookingdetail' @{TraceId='bb20ce3c-d5ba-11f1-9094-aa6f2979e1b3';TokenId=$auth.TokenId;EndUserIp=$ip}
if ($old.GetBookingDetailResult.BookingId -or $old.GetBookingDetailResult.HotelBookingStatus -eq 'Confirmed') { throw 'Prior booking found; fresh Book stopped for duplicate review.' }
$current = Get-Content (Join-Path $folder 'PreBook.response.json') -Raw | ConvertFrom-Json
$hotelCode = [string]$current.HotelResult[0].HotelCode
if (!$hotelCode) { throw 'No fresh hotel available.' }
$null = Call 'HotelDetails' 'https://affiliate.tektravels.com/HotelAPI/HotelDetails' @{HotelCodes=$hotelCode;Language='EN';IsRoomDetailRequired=$true}
$details = Get-Content (Join-Path $folder 'HotelDetails.response.json') -Raw | ConvertFrom-Json
if ($details.HotelDetails[0].CityName -notmatch '^Dubai$' -or $details.HotelDetails[0].CountryCode -ne 'AE') { throw 'Dubai hotel mapping required.' }
# Preserve earlier evidence and obtain an offer from a new Search.
$backup = Join-Path $folder ('prior-prebook-'+[DateTime]::UtcNow.ToString('yyyyMMddHHmmss'))
New-Item -ItemType Directory $backup | Out-Null
Copy-Item (Join-Path $folder 'PreBook.*') $backup
Copy-Item (Join-Path $folder 'Search.*') $backup
$searchRequest = Get-Content (Join-Path $folder 'Search.request.json') -Raw | ConvertFrom-Json
$searchRequest.HotelCodes = [string]$details.HotelDetails[0].HotelCode
$search = Call 'Search' $config.HotelSearchUrl $searchRequest
if ($search.Status.Code -ne 200) { throw 'Fresh Search failed; no Book submitted.' }
$offers = @($search.HotelResult | ForEach-Object { $_.Rooms } | Where-Object { @($_.Name).Count -eq 1 } | Select-Object -First 5)
$attempt = 0
foreach ($offer in $offers) {
    $attempt++
    $prebook = Call 'PreBook' $config.HotelPreBookUrl @{BookingCode=$offer.BookingCode;PaymentMode='Limit'}
    if ($prebook.Status.Code -eq 200) { break }
    $failed = Join-Path $folder ('fresh-prebook-failed-'+[DateTime]::UtcNow.ToString('yyyyMMddHHmmss')+'-'+$attempt)
    New-Item -ItemType Directory $failed | Out-Null
    Copy-Item (Join-Path $folder 'PreBook.*') $failed
}
if (!$prebook -or $prebook.Status.Code -ne 200) { throw 'Fresh PreBook failed; no Book submitted.' }
$room = $prebook.HotelResult[0].Rooms[0]
if ($room.BookingCode -ne $offer.BookingCode -or @($room.Name).Count -ne 1 -or !$room.NetAmount) { throw 'Invalid single-room verified offer.' }
if ([decimal]$room.NetAmount -gt [decimal]13366.32) { throw 'Amount exceeds the reviewed booking ceiling; no Book submitted.' }
$rules=$prebook.ValidationInfo
if ($rules.PassportMandatory -or $rules.PackageDetailsMandatory -or $rules.DepartureDetailsMandatory -or $rules.PanCountRequired -gt 1) { throw 'Additional guest/travel data required; no Book submitted.' }
$retired = Get-ChildItem (Join-Path $root 'artifacts') -Directory -Filter 'hotel-certification-retired-*' | Sort-Object Name | Select-Object -Last 1
$prior = Get-Content (Join-Path $retired.FullName 'tbohoteltestcases/case-01-domestic-adult1/Book.api.request.json') -Raw | ConvertFrom-Json
$ip = (Invoke-WebRequest -UseBasicParsing -Uri 'https://api.ipify.org' -TimeoutSec 20).Content.Trim()
$address=$null
if (![Net.IPAddress]::TryParse($ip,[ref]$address) -or $address.AddressFamily -ne [Net.Sockets.AddressFamily]::InterNetwork) { throw 'Caller IPv4 unavailable.' }
$payload = [ordered]@{
    BookingCode=$room.BookingCode; IsVoucherBooking=$true; GuestNationality='IN'; EndUserIp=$ip
    RequestedBookingMode=5; NetAmount=$room.NetAmount; ClientReferenceId=('C05-'+[Guid]::NewGuid().ToString('N').Substring(0,20))
    HotelRoomsDetails=@(@{HotelPassenger=@(@{
        Title='Mr';FirstName=$holder.FirstName;MiddleName='';LastName=$holder.LastName
        Email=$prior.hotelRoomsDetails[0].hotelPassenger[0].email
        Phoneno=$prior.hotelRoomsDetails[0].hotelPassenger[0].phoneno
        PaxType=1;LeadPassenger=$true;Age=0;PaxId=0;PAN=$pan
    })})
}
$book = Call 'Book' 'https://hotelbe.tektravels.com/hotelservice.svc/rest/book/' $payload $true
$result=$book.BookResult
if (!$result.BookingId) {
    [pscustomobject]@{stage='Book';result=$result} | ConvertTo-Json -Depth 8
    exit
}
$authUri = [Uri]$config.AuthenticateUrl
if ($authUri.Scheme -ne 'https') { throw 'HTTPS authentication required; reconcile booking status separately.' }
$authBody = @{ClientId='ApiIntegrationNew';UserName=$config.AgencyCredentials.UserName;Password=$config.AgencyCredentials.Password;EndUserIp=$ip} | ConvertTo-Json
$authResponse = Invoke-WebRequest -UseBasicParsing -Uri $authUri -Method Post -ContentType application/json -Body $authBody -TimeoutSec 45
$auth = $authResponse.Content | ConvertFrom-Json
if (!$auth.TokenId) { throw 'Authentication failed; reconcile booking status separately.' }
$detail = Call 'GetBookingDetails' 'https://hotelbe.tektravels.com/hotelservice.svc/rest/Getbookingdetail' @{BookingId=$result.BookingId;EndUserIp=$ip;TokenId=$auth.TokenId}
[pscustomobject]@{stage='GetBookingDetails';bookingId=$result.BookingId;bookingStatus=$result.HotelBookingStatus;confirmation=$result.ConfirmationNo;detailResponseStatus=$detail.GetBookingDetailResult.ResponseStatus} | ConvertTo-Json




