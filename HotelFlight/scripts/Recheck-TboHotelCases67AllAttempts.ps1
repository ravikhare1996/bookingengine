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
foreach($case in @(6,7)){
 $folder=(Get-ChildItem "$root/tbohoteltestcases" -Directory -Filter ('case-{0:00}-*' -f $case)|Select-Object -First 1).FullName
 $responses=@(Get-ChildItem $folder -File -Recurse -Filter 'Book.response.json'|ForEach-Object {(Get-Content $_.FullName -Raw|ConvertFrom-Json).BookResult}|Where-Object {$_.ResponseStatus -eq 2 -and $_.TraceId}|Sort-Object TraceId -Unique)
 $i=0
 foreach($old in $responses){
  $i++
  $d=(Call ('PriorStatus-'+$i) 'https://hotelbe.tektravels.com/hotelservice.svc/rest/Getbookingdetail' @{TraceId=$old.TraceId;EndUserIp=$ip;TokenId=$auth.TokenId}).GetBookingDetailResult
  if($d.BookingId -or $d.HotelBookingStatus -in @('Confirmed','Pending','Vouchered')){throw "Case $case prior booking exists or pending; no fresh booking allowed"}
 }
 Write-Output "Case $case checked $i prior supplier-error TraceIds; no booking retrieved"
}
