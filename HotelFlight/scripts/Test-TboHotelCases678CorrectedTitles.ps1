param([string]$SecretsDirectory)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$private=Join-Path $root '.local-private'
$config=(Get-Content "$root/WebApi/appsettings.Local.json" -Raw|ConvertFrom-Json).Tbo.Hotel
if($config.CredentialMode -ne 'Test'){throw 'Test credentials required'}
function Reveal($name){
 $secure=Get-Content (Join-Path $SecretsDirectory $name)|ConvertTo-SecureString -Key ([IO.File]::ReadAllBytes((Join-Path $SecretsDirectory 'session.key')))
 $ptr=[Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
 try{[Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)}finally{[Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)}
}
$pan=Reveal 'tbo-hotel-pan.dpapi'
$holder=Reveal 'tbo-hotel-holder.dpapi'|ConvertFrom-Json
$pair=$config.AgencyCredentials.UserName+':'+$config.AgencyCredentials.Password
$headers=@{Authorization='Basic '+[Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($pair))}
function Save($value,$path){$value|ConvertTo-Json -Depth 70|Set-Content $path}
function Call($method,$url,$payload){
 $raw=$payload|ConvertTo-Json -Depth 50
 $safe=$raw.Replace($pan,'[REDACTED-PAN]')
 if($payload.TokenId){$safe=$safe.Replace($payload.TokenId,'[REDACTED-TOKEN]')}
 $suffix=if($safe -ne $raw){'request.redacted.json'}else{'request.json'}
 $safe|Set-Content "$folder/$method.$suffix"
 $meta=[ordered]@{method=$method;url=$url;credentialMode='Test';requestedAtUtc=[DateTime]::UtcNow.ToString('o');httpStatus=$null;receivedAtUtc=$null}
 try{
  if($method -eq 'Book'){
   $stream=[IO.File]::Open($lock,[IO.FileMode]::CreateNew);$stream.Dispose()
   $payload.ClientReferenceId|Set-Content $lock
  }
  $response=Invoke-WebRequest -UseBasicParsing -Uri $url -Method Post -Headers $headers -ContentType application/json -Body $raw -TimeoutSec 65
  $meta.httpStatus=[int]$response.StatusCode;$meta.receivedAtUtc=[DateTime]::UtcNow.ToString('o')
  $safeResponse=$response.Content.Replace($pan,'[REDACTED-PAN]')
  if($payload.TokenId){$safeResponse=$safeResponse.Replace($payload.TokenId,'[REDACTED-TOKEN]')}
  $suffix=if($safeResponse -ne $response.Content){'response.redacted.json'}else{'response.json'}
  [IO.File]::WriteAllText("$folder/$method.$suffix",$safeResponse)
  return ($response.Content|ConvertFrom-Json)
 }finally{Save $meta "$folder/$method.metadata.json"}
}
$ip=(Invoke-WebRequest -UseBasicParsing 'https://api.ipify.org' -TimeoutSec 20).Content.Trim()
$authBody=@{ClientId='ApiIntegrationNew';UserName=$config.AgencyCredentials.UserName;Password=$config.AgencyCredentials.Password;EndUserIp=$ip}|ConvertTo-Json
$auth=(Invoke-WebRequest -UseBasicParsing $config.AuthenticateUrl -Method Post -ContentType application/json -Body $authBody -TimeoutSec 45).Content|ConvertFrom-Json
if(!$auth.TokenId){throw 'Authentication failed'}
$retired=Get-ChildItem "$root/artifacts" -Directory -Filter 'hotel-certification-retired-*'|Sort-Object Name|Select-Object -Last 1
$prior=Get-Content (Join-Path $retired.FullName 'tbohoteltestcases/case-01-domestic-adult1/Book.api.request.json') -Raw|ConvertFrom-Json
$contact=$prior.hotelRoomsDetails[0].hotelPassenger[0]
$report=Get-Content "$root/tbohoteltestcases/report.json" -Raw|ConvertFrom-Json
$remaining=[decimal]69784.30 - [decimal]35271.3480000000006
foreach($existing in $report){
 if($existing.case -eq 5){continue}
 $existingFolder=(Get-ChildItem "$root/tbohoteltestcases" -Directory -Filter ('case-{0:00}-*' -f $existing.case)|Select-Object -First 1).FullName
 $existingLock=Join-Path $private ('case-{0:00}-fresh-20261104-book-attempt4.lock' -f $existing.case)
 if($existing.certificationComplete){
  $bookFile=Get-ChildItem $existingFolder -Filter 'Book.request*.json'|Select-Object -First 1
  if(!$bookFile){throw 'Cannot account for existing booking attempt'}
  $remaining-=[decimal](Get-Content $bookFile.FullName -Raw|ConvertFrom-Json).NetAmount
 }
}
foreach($entry in $report){
 if($entry.certificationComplete){continue}
 $case=[int]$entry.case
 $folder=(Get-ChildItem "$root/tbohoteltestcases" -Directory -Filter ('case-{0:00}-*' -f $case)|Select-Object -First 1).FullName
 $lock=Join-Path $private ('case-{0:00}-fresh-20261104-book-attempt4.lock' -f $case)
 if(Test-Path $lock){Write-Output "Case $case already attempted; skipped";continue}
 Write-Output "Case $case fresh flow started"
 try{
  $backup=Join-Path $folder ('prior-prebook-'+[DateTime]::UtcNow.ToString('yyyyMMddHHmmss'))
  New-Item -ItemType Directory $backup|Out-Null
  Copy-Item "$folder/Search.*" $backup;Copy-Item "$folder/PreBook.*" $backup
  $request=Get-Content "$folder/Search.request.json" -Raw|ConvertFrom-Json
  $search=Call 'Search' $config.HotelSearchUrl $request
  $entry.searchStatus=$search.Status.Code
  if($search.Status.Code -ne 200){throw 'Fresh Search failed'}
  $offers=@($search.HotelResult|ForEach-Object {$_.Rooms}|Where-Object {@($_.Name).Count -eq @($request.PaxRooms).Count}|Sort-Object TotalFare|Select-Object -First 5)
  $prebook=$null
  foreach($offer in $offers){
   $prebook=Call 'PreBook' $config.HotelPreBookUrl @{BookingCode=$offer.BookingCode;PaymentMode='Limit'}
   if($prebook.Status.Code -eq 200){break}
  }
  $entry.prebookStatus=$prebook.Status.Code
  if($prebook.Status.Code -ne 200){throw 'Fresh PreBook failed'}
  $room=$prebook.HotelResult[0].Rooms[0];$rules=$prebook.ValidationInfo
  if(!$room.NetAmount -or $room.BookingCode -ne $offer.BookingCode){throw 'Invalid verified offer'}
  if([decimal]$room.NetAmount -gt $remaining){throw "Fresh amount exceeds remaining approved total INR $remaining; Book not submitted"}
  $details=Call 'HotelDetails' 'https://affiliate.tektravels.com/HotelAPI/HotelDetails' @{HotelCodes=[string]$prebook.HotelResult[0].HotelCode;Language='EN';IsRoomDetailRequired=$true}
  if($details.Status.Code -ne 200){throw 'HotelDetails failed'}
  $hotel=$details.HotelDetails[0]
  if($case -le 4 -and ($hotel.CountryCode -ne 'IN' -or $hotel.CityName -notmatch 'Delhi')){throw 'Delhi hotel mapping not verified'}
  if($case -ge 5 -and ($hotel.CountryCode -ne 'AE' -or $hotel.CityName -notmatch 'Dubai')){throw 'Dubai hotel mapping not verified'}
  if($rules.PassportMandatory -or $rules.PackageDetailsMandatory -or $rules.DepartureDetailsMandatory -or $rules.PanCountRequired -gt 1){throw 'Additional required data unavailable'}
  if(!$rules.SamePaxNameAllowed -and (($request.PaxRooms|Measure-Object Adults -Sum).Sum -gt 1 -or ($request.PaxRooms|Measure-Object Children -Sum).Sum -gt 0)){throw 'Repeated guest names not permitted'}
  $rooms=@()
  foreach($paxRoom in $request.PaxRooms){
   $lead=$true
   $passengers=@()
   for($i=0;$i -lt [int]$paxRoom.Adults;$i++){
    $p=@{Title='Mr';FirstName=$holder.FirstName;MiddleName='';LastName=$holder.LastName;Email=$contact.email;Phoneno=$contact.phoneno;PaxType=1;LeadPassenger=$lead;Age=0;PaxId=0}
    if($rules.PanMandatory -or $rules.PanCountRequired -gt 0){$p.PAN=$pan}
    $passengers+=$p;$lead=$false
   }
   foreach($age in $paxRoom.ChildrenAges){
    $child=@{Title='Mr';FirstName=$holder.FirstName;MiddleName='';LastName=$holder.LastName;PaxType=2;LeadPassenger=$false;Age=[int]$age;PaxId=0}
    if($rules.PanMandatory){$child.PAN=$pan}
    $passengers+=$child
   }
   $rooms+=@{HotelPassenger=$passengers}
  }
  $payload=@{BookingCode=$room.BookingCode;IsVoucherBooking=$true;GuestNationality='IN';EndUserIp=$ip;RequestedBookingMode=5;NetAmount=$room.NetAmount;ClientReferenceId=('C{0:00}-' -f $case)+[Guid]::NewGuid().ToString('N').Substring(0,20);HotelRoomsDetails=$rooms}
  foreach($guestRoom in $rooms){
   foreach($guest in $guestRoom.HotelPassenger){
    if($guest.Title -notin @('Mr','Mrs','Miss','Ms')){throw 'Passenger title is outside documented Book values'}
    if($guest.PaxType -eq 2 -and ($guest.Age -lt 0 -or $guest.Age -gt 12)){throw 'Child age is outside documented Book range'}
   }
  }
  $entry.bookingSubmitted=$true
  $remaining-=[decimal]$room.NetAmount
  $book=Call 'Book' 'https://hotelbe.tektravels.com/hotelservice.svc/rest/book/' $payload
  $result=$book.BookResult
  $lookup=@{TokenId=$auth.TokenId;EndUserIp=$ip}
  if($result.BookingId){$lookup.BookingId=$result.BookingId}elseif($result.TraceId){$lookup.TraceId=$result.TraceId}else{throw 'Book response has no lookup identifier; do not retry'}
  $detail=Call 'GetBookingDetails' 'https://hotelbe.tektravels.com/hotelservice.svc/rest/Getbookingdetail' $lookup
  $d=$detail.GetBookingDetailResult
  if($d.ResponseStatus -eq 1 -and $d.HotelBookingStatus -eq 'Confirmed'){
   $entry.status='Confirmed';$entry.certificationComplete=$true
   $entry.reason="Confirmed BookingId $($d.BookingId); confirmation $($d.ConfirmationNo); hotel $($d.HotelName); net INR $($room.NetAmount). Repeated Ravi guest names used as user-authorized staging test data; children retain requested ages."
  }else{throw "Booking unconfirmed: $($result.Error.ErrorMessage) $($d.Error.ErrorMessage); do not retry"}
 }catch{$entry.status=if(Test-Path $lock){'BookAttemptNeedsReview'}else{'Blocked'};$entry.reason=$_.Exception.Message}
 Save $entry "$folder/STATUS.json";Save $report "$root/tbohoteltestcases/report.json"
 Write-Output "Case $case $($entry.status): $($entry.reason)"
}




