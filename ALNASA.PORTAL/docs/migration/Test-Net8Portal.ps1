param([string]$BaseUrl = 'http://127.0.0.1:5188')
$ErrorActionPreference = 'Stop'
$failures = 0
function Check([string]$Name, [scriptblock]$Test) {
    try { & $Test; Write-Output "PASS $Name" }
    catch { $script:failures++; Write-Output "FAIL ${Name}: $($_.Exception.Message)" }
}
function Require([bool]$Condition, [string]$Message) { if (!$Condition) { throw $Message } }
function Get-Status([string]$Path) {
    try { return [int](Invoke-WebRequest "$BaseUrl$Path" -UseBasicParsing -TimeoutSec 20).StatusCode }
    catch { if ($_.Exception.Response) { return [int]$_.Exception.Response.StatusCode }; throw }
}
$english = New-Object Microsoft.PowerShell.Commands.WebRequestSession
$arabic = New-Object Microsoft.PowerShell.Commands.WebRequestSession
Check 'Health endpoint' { Require ((Get-Status '/health') -eq 200) 'Health did not return 200.' }
Check 'Login view, form and CSRF token' {
    $response = Invoke-WebRequest "$BaseUrl/Account/Login" -UseBasicParsing -WebSession $english -TimeoutSec 20
    Require ($response.StatusCode -eq 200 -and $response.Content.Contains('UserName')) 'Login form was not rendered.'
    Require ($response.Content.Contains('__RequestVerificationToken')) 'Login antiforgery token is missing.'
    Require (!$response.Content.Contains('href="~/')) 'Static resource URLs were not resolved.'
}
Check 'Bootstrap static stylesheet' { Require ((Get-Status '/Content/bootstrap/css/bootstrap.css') -eq 200) 'Stylesheet was not served.' }
Check 'Grid JavaScript protocol' {
    $response = Invoke-WebRequest "$BaseUrl/MVCGridHandler.axd/script.js" -UseBasicParsing -TimeoutSec 20
    Require ($response.StatusCode -eq 200 -and $response.Content.Contains('MVCGrid')) 'Grid script is missing.'
    Require (!$response.Content.Contains('%%HANDLERPATH%%')) 'Grid handler URL placeholder was not replaced.'
    Require (!$response.Content.Contains('/script.js?')) 'Grid requests incorrectly target the script URL.'
}
Check 'Anonymous grid reads rejected before database access' {
    Require ((Get-Status '/MVCGridHandler.axd?Name=UserGrid') -eq 401) 'Anonymous grid request was not rejected.'
    Require ((Get-Status '/MVCGrid/Grid?Name=UserGrid') -eq 401) 'Anonymous grid controller request was not rejected.'
}
Check 'Anonymous flight gateway rejected before supplier access' {
    Require ((Get-Status '/FlightGateway/Call/Authenticate') -eq 401) 'Flight gateway allowed an anonymous request.'
}
Check 'Arabic language persists independently of English session' {
    Invoke-WebRequest "$BaseUrl/Account/Login" -UseBasicParsing -WebSession $arabic -TimeoutSec 20 | Out-Null
    Invoke-WebRequest "$BaseUrl/Account/ChangeLanguage?lang=ar" -UseBasicParsing -WebSession $arabic -TimeoutSec 20 | Out-Null
    $ar = Invoke-WebRequest "$BaseUrl/Account/Login" -UseBasicParsing -WebSession $arabic -TimeoutSec 20
    $en = Invoke-WebRequest "$BaseUrl/Account/Login" -UseBasicParsing -WebSession $english -TimeoutSec 20
    Require ($ar.Content -match 'dir\s*=\s*"rtl"') 'Arabic session did not render RTL.'
    Require ($en.Content -match 'dir\s*=\s*"ltr"') 'Arabic preference leaked into the English session.'
}
Check 'Finance area resolves and redirects anonymous users to login' {
    $response = Invoke-WebRequest "$BaseUrl/Finance/Voucher/PaymentVoucher" -UseBasicParsing -WebSession $english -TimeoutSec 20
    Require ($response.StatusCode -eq 200 -and $response.Content.Contains('UserName')) 'Area route did not reach the login flow.'
}
Check 'Unknown routes return 404' { Require ((Get-Status '/migration-check-missing-route') -eq 404) 'Unknown route did not return 404.' }
Write-Output "Portal HTTP checks finished: $failures failure(s)."
if ($failures -gt 0) { exit 1 }
