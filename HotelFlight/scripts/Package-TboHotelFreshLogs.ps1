$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$source=Join-Path $root 'tbohoteltestcases'
$report=Get-Content "$source/report.json" -Raw|ConvertFrom-Json
$summary=@();$total=[decimal]0;$additional=[decimal]0
foreach($entry in $report){
 $folder=(Get-ChildItem $source -Directory -Filter ('case-{0:00}-*' -f $entry.case)|Select-Object -First 1).FullName
 $request=Get-Content "$folder/Search.request.json" -Raw|ConvertFrom-Json
 $bookFile=Get-ChildItem $folder -File -Filter 'Book.request*.json'|Select-Object -First 1
 $detailFile=Get-ChildItem $folder -File -Filter 'GetBookingDetails.response*.json'|Select-Object -First 1
 $book=Get-Content $bookFile.FullName -Raw|ConvertFrom-Json
 $detail=(Get-Content $detailFile.FullName -Raw|ConvertFrom-Json).GetBookingDetailResult
 $bookResult=(Get-Content "$folder/Book.response.json" -Raw|ConvertFrom-Json).BookResult
 if($entry.certificationComplete -and ($detail.ResponseStatus -ne 1 -or $detail.HotelBookingStatus -ne 'Confirmed' -or $bookResult.BookingId -ne $detail.BookingId)){throw 'Booking confirmation mismatch'}
 if(@($book.HotelRoomsDetails).Count -ne @($request.PaxRooms).Count -or ($entry.certificationComplete -and $detail.NoOfRooms -ne @($request.PaxRooms).Count)){throw 'Room count mismatch'}
 for($i=0;$i -lt @($request.PaxRooms).Count;$i++){
  $pax=@($book.HotelRoomsDetails[$i].HotelPassenger);$wanted=$request.PaxRooms[$i]
  if(@($pax|Where-Object PaxType -eq 1).Count -ne $wanted.Adults -or @($pax|Where-Object PaxType -eq 2).Count -ne $wanted.Children -or @($pax|Where-Object LeadPassenger).Count -ne 1){throw 'Passenger occupancy mismatch'}
  $ages=@($pax|Where-Object PaxType -eq 2|ForEach-Object Age|Sort-Object)
  if(($ages -join ',') -ne (@($wanted.ChildrenAges|Sort-Object) -join ',')){throw 'Child age mismatch'}
 }
 $amount=[decimal]$book.NetAmount;$total+=$amount;if($entry.case -ne 5){$additional+=$amount}
 $hotel=(Get-Content "$folder/HotelDetails.response.json" -Raw|ConvertFrom-Json).HotelDetails[0]
 $summary+=[pscustomobject]@{Case=$entry.case;Destination=$entry.destination;Hotel=$hotel.HotelName;CheckIn=$request.CheckIn;CheckOut=$request.CheckOut;Rooms=@($request.PaxRooms).Count;BookingId=$detail.BookingId;ConfirmationNo=$detail.ConfirmationNo;Status=$entry.status;NetAmountINR=$amount;TraceId=$bookResult.TraceId;Error=$bookResult.Error.ErrorMessage}
}
if($additional -gt [decimal]69784.30){throw 'Additional bookings exceed approved total'}
$confirmed=@($summary|Where-Object Status -eq 'Confirmed')
if(@($confirmed.BookingId|Select-Object -Unique).Count -ne $confirmed.Count){throw 'Duplicate confirmed booking IDs'}
$confirmedTotal=($confirmed|Measure-Object NetAmountINR -Sum).Sum
$summary|ConvertTo-Json -Depth 10|Set-Content "$source/Booking-Summary.json"
$summary|Export-Csv "$source/Booking-Summary.csv" -NoTypeInformation
$rows=@($summary|ForEach-Object {"| $($_.Case) | $($_.Hotel) | $($_.Rooms) | $($_.BookingId) | $($_.ConfirmationNo) | $([math]::Round($_.NetAmountINR,2)) | $($_.Status) |"})
$readme=@"
# Fresh TBO hotel staging certification logs - 4 November 2026

All 8 test cases were run through Search -> PreBook -> Book -> GetBookingDetails.
$($confirmed.Count)/8 bookings are Confirmed; their Book/GetBookingDetails ResponseStatus is 1.
Cases 6/7/8 returned supplier XML errors (ResponseStatus 2, BookingId 0). Initial lookup and a fresh authenticated status recheck could not retrieve booking details. Their outcome remains unconfirmed. Full certification is INCOMPLETE; TBO must reconcile their TraceIds before another Book attempt.
Stay for all cases: 15-17 November 2026. Test agency credentials.

| Case | Hotel | Rooms | Booking ID | Confirmation | Net INR | Status |
| --- | --- | --- | --- | --- | --- | --- |
$($rows -join "`n")

Total NetAmount submitted across 8 final booking attempts: INR $([math]::Round($total,2)); this is not a debit statement.
Confirmed booking NetAmount total: INR $([math]::Round($confirmedTotal,2)).
Additional seven final attempts: INR $([math]::Round($additional,2)), within approved INR 69784.30.
Amounts above are rounded for display; request JSON preserves exact supplier NetAmount.

Cases 1-4: Delhi, India. Cases 5-8: Dubai, UAE. HotelDetails verified country/city before booking.
Occupancies per destination: 1 adult; 2 adults + children aged 5 and 8; 2 rooms with 1 adult each; 2 rooms with 1 adult + 2 children in room 1 and 2 adults in room 2.
Ravi's saved identity was reused as user-authorized staging test data, including repeated guest names where supplier SamePaxNameAllowed=true. Child ages remain 5 and 8. PAN was included wherever required and masked in this shareable package. These are test identities, not assertions about distinct real travelers.

Each case has current supplier Search, PreBook, Book, GetBookingDetails requests/responses, HotelDetails and endpoint/timestamp metadata. Current root Search/PreBook corresponds to the final submitted offer. Earlier fresh offers and validation-rejected attempts are clearly separated in subfolders. Cases 3/4/6/7/8 had initial validation rejections (ResponseStatus 3, BookingId 0); corrected attempts succeeded for 3/4 and reached supplier XML errors for 6/7/8. Initial rejections are retained for audit. Booking-Summary.json/csv includes the three unresolved TraceIds.

PAN and TokenId are masked. Authentication payloads/passwords/headers, encrypted private files and historical packages are excluded. No email was sent. TBO must review the logs and accept certification.
"@
$readme|Set-Content "$source/README.md"
$draft=@"
Subject: Hotel staging logs - 5 confirmed; supplier XML error in cases 6-8

Hello Himanshu,

Following your staging environment update, all eight hotel test cases were attempted through Search, PreBook, Book and GetBookingDetails for 15-17 November 2026. Cases 1-5 are Confirmed with ResponseStatus 1. Cases 6-8 pass Search/PreBook but Book returns ResponseStatus 2, BookingId 0: Error in Supplier Response: There is an error in XML document (1, 1697). Both initial and fresh authenticated TraceId lookups are unable to retrieve BookingDetail.

$($rows -join "`n")

The attached package contains actual supplier requests/responses, endpoint/timestamp metadata and a booking summary. PAN/TokenId are masked and authentication credentials are excluded. Repeated Ravi guest names were used as staging test data where permitted by SamePaxNameAllowed. Earlier validation rejections and later corrected attempts are clearly separated in the case folders.

Please verify the five successful cases, reconcile any reservation/debit for the three unresolved TraceIds listed in Booking-Summary.json/csv, and resolve the supplier XML error before advising another booking attempt. Full eight-case certification remains incomplete.

Regards
"@
$draft|Set-Content "$source/TBO-Support-Reply-Draft.txt"
$draft|Set-Content "$root/output/TBOHotel-Support-Reply-Draft.txt"
Compress-Archive -Path "$source/*" -DestinationPath "$root/output/TBOHotel-New-Supplier-Logs.zip" -Force
$delivery=Join-Path $root 'TBO-Fresh-Logs-2026-11-04'
$oldLogs=Join-Path $delivery 'Logs'
if(Test-Path $oldLogs){
 if((Resolve-Path $oldLogs).Path -ne (Join-Path $root 'TBO-Fresh-Logs-2026-11-04/Logs')){throw 'Unexpected delivery path'}
 Move-Item -LiteralPath $oldLogs -Destination (Join-Path $root ('artifacts/hotel-delivery-before-complete-'+[DateTime]::UtcNow.ToString('yyyyMMddHHmmss')))
}
Copy-Item -LiteralPath $source -Destination $oldLogs -Recurse
Copy-Item "$root/output/TBOHotel-New-Supplier-Logs.zip" $delivery -Force
Copy-Item "$source/TBO-Support-Reply-Draft.txt" $delivery -Force
Copy-Item "$source/Booking-Summary.csv" $delivery -Force
Copy-Item "$source/README.md" $delivery -Force
$summary|Format-Table Case,Hotel,BookingId,Status
Write-Output "Verified all 8 case logs; $($confirmed.Count) confirmed; final attempted NetAmount INR $total; additional INR $additional"

