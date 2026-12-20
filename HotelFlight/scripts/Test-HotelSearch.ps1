param(
    [string]$BaseUrl = 'http://localhost:5248',
    [datetime]$CheckIn = ([datetime]::UtcNow.Date.AddDays(7)),
    [switch]$SyncMasters,
    [switch]$SyncPageDetails
)
$ErrorActionPreference = 'Stop'
$summary = @()
foreach ($cityId in @(130443, 144306)) {
    if ($SyncMasters) {
        Invoke-RestMethod "$BaseUrl/api/admin/master-sync/SyncHotelsForCity?City_Id=$cityId" -Method Post -TimeoutSec 120 | Out-Null
    }
    $request = @{
        cityId = $cityId; checkIn = $CheckIn.ToString('yyyy-MM-dd'); checkOut = $CheckIn.AddDays(1).ToString('yyyy-MM-dd')
        guestNationality = 'IN'; noOfRooms = 1
        rooms = @(@{ adults = 2; children = 0; childrenAges = @() })
        page = 1; pageSize = 20; sortBy = 'Price'
    }
    $body = $request | ConvertTo-Json -Depth 6
    $timer = [Diagnostics.Stopwatch]::StartNew()
    $result = Invoke-RestMethod "$BaseUrl/api/hotels/search" -Method Post -ContentType 'application/json' -Body $body -TimeoutSec 420
    if ($result.isPartial) { throw "City $cityId returned partial supplier results." }
    if ($result.searchedHotelCount -eq 0) { throw "City $cityId has no matching static hotels. Sync city first." }
    if ($SyncPageDetails) {
        foreach ($hotel in $result.hotels) {
            Invoke-RestMethod "$BaseUrl/api/admin/master-sync/SyncHotelsDetailsAsync?HotelCode=$($hotel.hotelCode)" -Method Post -TimeoutSec 120 | Out-Null
        }
    }
    $first = $result.hotels | Select-Object -First 1
    $detail = $null
    if ($first) {
        $detail = Invoke-RestMethod "$BaseUrl/api/hotels/$($first.hotelCode)/details" -Method Post -ContentType 'application/json' -Body $body -TimeoutSec 60
        if ($detail.availability.availabilityCheckFailed) { throw "Hotel $($first.hotelCode) availability check failed." }
    }
    $summary += [pscustomobject]@{
        CityId = $cityId; Searched = $result.searchedHotelCount; Available = $result.totalCount
        FailedBatches = $result.failedBatchCount; FirstHotel = $first.hotelName
        FirstPrice = $first.minPrice; Currency = $first.currency
        DetailImages = @($detail.hotel.images).Count; Seconds = [math]::Round($timer.Elapsed.TotalSeconds, 1)
    }
}
$summary | Format-List
