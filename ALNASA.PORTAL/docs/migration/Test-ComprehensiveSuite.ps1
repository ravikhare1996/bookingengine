param(
    [string]$BaseUrl = "http://127.0.0.1:5188"
)

$results = [System.Collections.Generic.List[PSCustomObject]]::new()
$cookieContainer = New-Object System.Net.CookieContainer

function Test-Endpoint {
    param(
        [string]$Name,
        [string]$Url,
        [string]$Method = "Get",
        [hashtable]$Headers = @{},
        [hashtable]$Body = $null,
        [int]$ExpectedStatus = 200,
        [string]$ExpectedRedirect = $null,
        [string]$ContentPattern = $null,
        [switch]$UseSession
    )

    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $status = 0
    $bodyText = ""
    $redirectLoc = ""
    $success = $false
    $details = ""

    try {
        $req = [System.Net.HttpWebRequest]::Create($Url)
        $req.Method = $Method
        $req.AllowAutoRedirect = $false
        $req.Timeout = 15000
        if ($UseSession) {
            $req.CookieContainer = $cookieContainer
        }

        foreach ($k in $Headers.Keys) {
            if ($k -eq "X-Requested-With") {
                $req.Headers.Add("X-Requested-With", $Headers[$k])
            } elseif ($k -eq "Cookie") {
                $req.Headers.Add("Cookie", $Headers[$k])
            } else {
                $req.Headers.Add($k, $Headers[$k])
            }
        }

        if ($Body -and $Method -eq "Post") {
            $req.ContentType = "application/x-www-form-urlencoded"
            $bodyPairs = foreach ($k in $Body.Keys) {
                "$([System.Uri]::EscapeDataString($k))=$([System.Uri]::EscapeDataString($Body[$k]))"
            }
            $bodyStr = $bodyPairs -join "&"
            $bytes = [System.Text.Encoding]::UTF8.GetBytes($bodyStr)
            $req.ContentLength = $bytes.Length
            $stream = $req.GetRequestStream()
            $stream.Write($bytes, 0, $bytes.Length)
            $stream.Close()
        }

        $resp = $req.GetResponse()
        $httpResp = [System.Net.HttpWebResponse]$resp
        $status = [int]$httpResp.StatusCode
        $redirectLoc = $httpResp.Headers["Location"]
        $reader = New-Object System.IO.StreamReader($httpResp.GetResponseStream())
        $bodyText = $reader.ReadToEnd()
        $reader.Close()
        $httpResp.Close()
    }
    catch [System.Net.WebException] {
        if ($_.Exception.Response) {
            $httpResp = [System.Net.HttpWebResponse]$_.Exception.Response
            $status = [int]$httpResp.StatusCode
            $redirectLoc = $httpResp.Headers["Location"]
            $reader = New-Object System.IO.StreamReader($httpResp.GetResponseStream())
            $bodyText = $reader.ReadToEnd()
            $reader.Close()
            $httpResp.Close()
        } else {
            $details = $_.Exception.Message
        }
    }
    catch {
        $details = $_.Exception.Message
    }
    $sw.Stop()

    # Evaluation
    $statusOk = ($status -eq $ExpectedStatus)
    $redirectOk = $true
    if ($ExpectedRedirect) {
        $redirectOk = ($redirectLoc -match $ExpectedRedirect)
    }
    $contentOk = $true
    if ($ContentPattern) {
        $contentOk = ($bodyText -match $ContentPattern)
    }

    $success = ($statusOk -and $redirectOk -and $contentOk)
    if (-not $success) {
        if (-not $statusOk) { $details += " Expected status $ExpectedStatus, got $status." }
        if (-not $redirectOk) { $details += " Expected redirect to '$ExpectedRedirect', got '$redirectLoc'." }
        if (-not $contentOk) { $details += " Content pattern '$ContentPattern' not matched." }
    }

    $res = [PSCustomObject]@{
        Test = $Name
        Success = $success
        Status = $status
        DurationMs = $sw.ElapsedMilliseconds
        Details = $details
    }
    $results.Add($res)

    $marker = if ($success) { "[PASS]" } else { "[FAIL]" }
    $color = if ($success) { "Green" } else { "Red" }
    Write-Host "$marker $Name (Status: $status, Duration: $($sw.ElapsedMilliseconds)ms)$(if($details){' - ' + $details})" -ForegroundColor $color
}

Write-Host "`n=== 1. Public Endpoints, Home & Error Pages ===" -ForegroundColor Cyan
Test-Endpoint -Name "Root URL / (B2C/Home default route)" -Url "$BaseUrl/" -ExpectedStatus 200 -ContentPattern "ALNASA|Flyzone"
Test-Endpoint -Name "B2C/Home explicitly" -Url "$BaseUrl/B2C/Home" -ExpectedStatus 200 -ContentPattern "ALNASA|Flyzone"
Test-Endpoint -Name "Account/Login (GET)" -Url "$BaseUrl/Account/Login" -ExpectedStatus 200 -ContentPattern "form action=""/Account/CheckLoginCredentials"""
Test-Endpoint -Name "Account/SessionExpired" -Url "$BaseUrl/Account/SessionExpired" -ExpectedStatus 200
Test-Endpoint -Name "Account/MultipleTabs" -Url "$BaseUrl/Account/MultipleTabs" -ExpectedStatus 200
Test-Endpoint -Name "Account/Error" -Url "$BaseUrl/Account/Error" -ExpectedStatus 200
Test-Endpoint -Name "HttpErrors/NotFound (returns 404 view)" -Url "$BaseUrl/HttpErrors/NotFound" -ExpectedStatus 404
Test-Endpoint -Name "Non-Existent Route (404)" -Url "$BaseUrl/DefinitelyDoesNotExist/RandomAction" -ExpectedStatus 404

Write-Host "`n=== 2. Authentication & Authorization Protection ===" -ForegroundColor Cyan
Test-Endpoint -Name "Home/Index anonymous redirect" -Url "$BaseUrl/Home/Index" -ExpectedStatus 302 -ExpectedRedirect "Account/Login"
Test-Endpoint -Name "Finance/Voucher anonymous redirect" -Url "$BaseUrl/Finance/Voucher/PaymentVoucher" -ExpectedStatus 302 -ExpectedRedirect "Account/Login|Home/Index"
Test-Endpoint -Name "Sales/Customer anonymous redirect" -Url "$BaseUrl/Sales/Customer/Customer" -ExpectedStatus 302 -ExpectedRedirect "Account/Login|Home/Index"
Test-Endpoint -Name "Sales/Item anonymous redirect" -Url "$BaseUrl/Sales/Item/Item" -ExpectedStatus 302 -ExpectedRedirect "Account/Login|Home/Index"
Test-Endpoint -Name "Travel/TicketBooking anonymous redirect" -Url "$BaseUrl/Travel/TicketBooking/TicketBooking" -ExpectedStatus 302 -ExpectedRedirect "Account/Login|Home/Index"
Test-Endpoint -Name "HR/Employee anonymous redirect" -Url "$BaseUrl/HR/Employee/Employee" -ExpectedStatus 302 -ExpectedRedirect "Account/Login|Home/Index"
Test-Endpoint -Name "Portal/Hotel anonymous redirect" -Url "$BaseUrl/Portal/Hotel/Hotel" -ExpectedStatus 302 -ExpectedRedirect "Account/Login|Home/Index"

Write-Host "`n=== 3. AJAX Unauthorized Handling ===" -ForegroundColor Cyan
Test-Endpoint -Name "AJAX anonymous call returns SessionExpired partial" -Url "$BaseUrl/Sales/Customer/Add" -Headers @{"X-Requested-With" = "XMLHttpRequest"} -ExpectedStatus 200 -ContentPattern "SessionExpired"

Write-Host "`n=== 4. Language & Localization Flow ===" -ForegroundColor Cyan
Test-Endpoint -Name "Session init (English)" -Url "$BaseUrl/Account/Login" -UseSession -ExpectedStatus 200 -ContentPattern "Sign in to your Account"
Test-Endpoint -Name "Switch Language to Arabic" -Url "$BaseUrl/Account/ChangeLanguage?lang=ar" -UseSession -ExpectedStatus 200
Test-Endpoint -Name "Verify Arabic Login (RTL & Arabic Title)" -Url "$BaseUrl/Account/Login" -UseSession -ExpectedStatus 200 -ContentPattern "dir=""rtl""|<title>الدخول</title>"
Test-Endpoint -Name "Switch Language back to English" -Url "$BaseUrl/Account/ChangeLanguage?lang=en" -UseSession -ExpectedStatus 200
Test-Endpoint -Name "Verify English Login (LTR)" -Url "$BaseUrl/Account/Login" -UseSession -ExpectedStatus 200 -ContentPattern "dir=""ltr""|<title>Login</title>"

Write-Host "`n=== 5. Database Query & Authentication Flow ===" -ForegroundColor Cyan
# Extract CSRF token
$loginHtml = (Invoke-WebRequest -Uri "$BaseUrl/Account/Login" -SessionVariable sess -UseBasicParsing).Content
$tokenMatch = [regex]::Match($loginHtml, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
$csrfToken = $tokenMatch.Groups[1].Value

Test-Endpoint -Name "CheckLoginCredentials with invalid credentials (executes SQL query)" `
    -Url "$BaseUrl/Account/CheckLoginCredentials" `
    -Method "Post" `
    -Body @{ UserName = "audit_migration_user"; Password = "audit_password_999"; __RequestVerificationToken = $csrfToken } `
    -ExpectedStatus 200 `
    -ContentPattern "Invalid UserName/Password|خطا في اسم المستخدم"

Write-Host "`n=== 6. MVCGrid Handler & Grid Endpoints ===" -ForegroundColor Cyan
Test-Endpoint -Name "MVCGrid JavaScript protocol" -Url "$BaseUrl/MVCGridHandler.axd/script.js" -ExpectedStatus 200 -ContentPattern "MVCGrid"
Test-Endpoint -Name "Anonymous grid query rejected (401)" -Url "$BaseUrl/MVCGridHandler.axd?Name=UserGrid" -ExpectedStatus 401
Test-Endpoint -Name "Anonymous grid controller rejected (401)" -Url "$BaseUrl/MVCGrid/Grid?Name=UserGrid" -ExpectedStatus 401

Write-Host "`n=== 7. Static Assets Serving ===" -ForegroundColor Cyan
Test-Endpoint -Name "Bootstrap CSS" -Url "$BaseUrl/Content/bootstrap/css/bootstrap.css" -ExpectedStatus 200
Test-Endpoint -Name "FontAwesome CSS (App)" -Url "$BaseUrl/Content/app/css/font-awesome.css" -ExpectedStatus 200
Test-Endpoint -Name "FontAwesome CSS (Portal Plugin)" -Url "$BaseUrl/Content/portal/plugins/font-awesome/css/font-awesome.min.css" -ExpectedStatus 200
Test-Endpoint -Name "jQuery JS" -Url "$BaseUrl/Content/app/js/jquery-2.2.3.min.js" -ExpectedStatus 200
Test-Endpoint -Name "PayU Logo PNG" -Url "$BaseUrl/Content/portal/img/payu.png" -ExpectedStatus 200

$failures = ($results | Where-Object { -not $_.Success }).Count
Write-Host "`n======================================================="
Write-Host "Total Tests: $($results.Count) | Passed: $($results.Count - $failures) | Failed: $failures" -ForegroundColor $(if ($failures -eq 0) { "Green" } else { "Red" })
Write-Host "======================================================="

if ($failures -gt 0) {
    exit 1
}
