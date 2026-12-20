$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$delivery=Join-Path $root 'TBO-Fresh-Logs-2026-11-04'
if(Test-Path $delivery){
 if((Resolve-Path $delivery).Path -ne (Join-Path $root 'TBO-Fresh-Logs-2026-11-04')){throw 'Unexpected delivery target'}
 Move-Item -LiteralPath $delivery -Destination (Join-Path $root ('artifacts/tbo-clean-delivery-before-update-'+[DateTime]::UtcNow.ToString('yyyyMMddHHmmss')))
}
$logs=Join-Path $delivery 'Case-Wise-Logs'
New-Item -ItemType Directory $logs -Force|Out-Null
$summary=@()
foreach($case in 1..8){
 $src=(Get-ChildItem "$root/tbohoteltestcases" -Directory -Filter ('case-{0:00}-*' -f $case)|Select-Object -First 1).FullName
 $label=if($case -le 4){'Domestic'}else{'International'}
 $dest=Join-Path $logs ('Case-{0:00}-{1}' -f $case,$label)
 New-Item -ItemType Directory $dest|Out-Null
 $steps=@('Search','PreBook','Book','GetBookingDetails')
 for($i=0;$i -lt $steps.Count;$i++){
  $method=$steps[$i]
  foreach($kind in @('request','response')){
   $files=@(Get-ChildItem $src -File -Filter "$method.$kind*.json")
   if($files.Count -ne 1){throw "Expected one final $method $kind for case $case"}
   $suffix=if($files[0].Name -match 'redacted'){'redacted.json'}else{'json'}
   Copy-Item -LiteralPath $files[0].FullName -Destination (Join-Path $dest ('{0:00}-{1}.{2}.{3}' -f ($i+1),$method,$kind,$suffix))
  }
 }
 $book=(Get-Content "$src/Book.response.json" -Raw|ConvertFrom-Json).BookResult
 $detailFile=Get-ChildItem $src -File -Filter 'GetBookingDetails.response*.json'|Select-Object -First 1
 $detail=(Get-Content $detailFile.FullName -Raw|ConvertFrom-Json).GetBookingDetailResult
 $confirmed=$book.HotelBookingStatus -eq 'Confirmed' -and $detail.HotelBookingStatus -eq 'Confirmed' -and $book.BookingId -eq $detail.BookingId
 $summary+=[pscustomobject]@{Case=$case;Destination=$label;Hotel=$detail.HotelName;CheckIn=$detail.CheckInDate;CheckOut=$detail.CheckOutDate;Rooms=$detail.NoOfRooms;Status=if($confirmed){'Confirmed'}else{'Unconfirmed - supplier error'};BookingId=$book.BookingId;ConfirmationNo=$book.ConfirmationNo;TraceId=$book.TraceId;SupplierError=$book.Error.ErrorMessage}
}
$summary|Export-Csv (Join-Path $logs 'Case-Status.csv') -NoTypeInformation
$confirmedCount=@($summary|Where-Object Status -eq 'Confirmed').Count
@"
TBO Hotel test logs | Stay: 15-17 November 2026 | Test agency
Each case folder contains only the latest Search, PreBook, Book and GetBookingDetails requests/responses.
$confirmedCount/8 confirmed. See Case-Status.csv for current outcomes and TraceIds.
PAN/TokenId are masked. Prior attempts and private credentials are excluded.
"@|Set-Content (Join-Path $logs 'README.txt')
Compress-Archive -Path "$logs/*" -DestinationPath (Join-Path $delivery 'TBO-Case-Wise-Request-Response.zip')
$summary|Format-Table Case,Status,BookingId,TraceId

