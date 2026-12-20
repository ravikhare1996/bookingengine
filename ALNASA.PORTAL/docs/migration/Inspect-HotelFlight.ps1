$files = Get-ChildItem -Path "..\HotelFlight" -Filter "*.sln" -Recurse
foreach ($f in $files) {
    Write-Host "SLN: $($f.FullName)"
}
$projects = Get-ChildItem -Path "..\HotelFlight" -Filter "*.csproj" -Recurse
foreach ($p in $projects) {
    Write-Host "CSPROJ: $($p.FullName)"
}
