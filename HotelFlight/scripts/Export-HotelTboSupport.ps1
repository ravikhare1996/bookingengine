param([string]$Root = (Split-Path $PSScriptRoot -Parent), [string]$HotelCode = '1217889')
$ErrorActionPreference = 'Stop'
# Search/PreBook only. Never submits Book, GenerateVoucher or cancellation.
$config = @{}
foreach ($file in @('appsettings.json', 'appsettings.Development.json', 'appsettings.Local.json')) {
    $path = Join-Path $Root "WebApi/$file"
    if (Test-Path -LiteralPath $path) {
        # ASP.NET configuration supports comments; Windows PowerShell JSON parsing does not.
        $settingsJson = Get-Content -LiteralPath $path -Raw
        $settings = ($settingsJson -replace '(?m)^\s*//[^\r\n]*', '') | ConvertFrom-Json
        foreach ($section in @($settings.Tbo.Credentials, $settings.Tbo.Hotel)) {
            if ($null -ne $section) { foreach ($property in $section.PSObject.Properties) { $config[$property.Name] = $property.Value } }
        }
    }
}
foreach ($entry in [Environment]::GetEnvironmentVariables().GetEnumerator()) {
    if ($entry.Key -match '^Tbo__(Credentials|Hotel)__(.+)$') { $config[$Matches[2]] = $entry.Value }
}
if ($config.CredentialMode -ne 'Test') { throw 'This diagnostic requires the configured Test credential mode.' }
if (!$config.TestUsername -or !$config.TestPassword) { throw 'Test credentials missing.' }
$outputDirectory = Join-Path $Root ('artifacts/tbo-hotel-support-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null
Add-Type -AssemblyName System.Net.Http
$http = [System.Net.Http.HttpClient]::new()
$http.Timeout = [TimeSpan]::FromSeconds(45)
$http.DefaultRequestHeaders.Authorization = [System.Net.Http.Headers.AuthenticationHeaderValue]::new('Basic',
    [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($config.TestUsername + ':' + $config.TestPassword)))
$utf8 = [Text.UTF8Encoding]::new($false)
function Invoke-TboReadOnlyStage([string]$Name, [string]$Url, $Payload) {
    if (([Uri]$Url).Scheme -ne 'https') { throw 'Expected HTTPS supplier URL.' }
    $json = $Payload | ConvertTo-Json -Depth 30
    [IO.File]::WriteAllText((Join-Path $outputDirectory "$Name.request.json"), $json, $utf8)
    $content = [System.Net.Http.StringContent]::new($json, [Text.Encoding]::UTF8, 'application/json')
    try {
        $response = $http.PostAsync($Url, $content).GetAwaiter().GetResult()
        try {
            $body = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
            [IO.File]::WriteAllText((Join-Path $outputDirectory "$Name.response.txt"), $body, $utf8)
            $metadata = [ordered]@{ Method=$Name; Url=$Url; HttpStatus=[int]$response.StatusCode; ReceivedAtUtc=[DateTime]::UtcNow.ToString('o'); CredentialMode='Test'; Username=$config.TestUsername }
            [IO.File]::WriteAllText((Join-Path $outputDirectory "$Name.metadata.json"), ($metadata | ConvertTo-Json), $utf8)
            return ($body | ConvertFrom-Json)
        } finally { $response.Dispose() }
    } finally { $content.Dispose() }
}
try {
    $search = Invoke-TboReadOnlyStage 'Search' $config.HotelSearchUrl ([ordered]@{
        CheckIn=[DateTime]::UtcNow.AddDays(7).ToString('yyyy-MM-dd')
        CheckOut=[DateTime]::UtcNow.AddDays(8).ToString('yyyy-MM-dd')
        HotelCodes=$HotelCode; GuestNationality='IN'
        PaxRooms=@(@{ Adults=2; Children=0; ChildrenAges=@() })
        ResponseTime=23; IsDetailedResponse=$true
        Filters=@{ Refundable=$false; NoOfRooms=0; MealType='All' }
    })
    $offer = @($search.HotelResult | ForEach-Object { $_.Rooms }) | Select-Object -First 1
    if ($search.Status.Code -ne 200 -or !$offer.BookingCode) { throw "Search did not return an offer. Actual response saved in $outputDirectory" }
    $prebook = Invoke-TboReadOnlyStage 'PreBook' $config.HotelPreBookUrl ([ordered]@{ BookingCode=$offer.BookingCode })
    [pscustomobject]@{ OutputDirectory=$outputDirectory; SearchStatus=$search.Status.Code; PreBookStatus=$prebook.Status.Code; Description=$prebook.Status.Description; BookingSubmitted=$false } | ConvertTo-Json
} finally { $http.Dispose() }
