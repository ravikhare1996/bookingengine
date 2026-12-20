param(
    [string]$BaseUrl = "http://127.0.0.1:5188"
)

$results = [System.Collections.Generic.List[PSCustomObject]]::new()

function Test-Route {
    param(
        [string]$Area,
        [string]$Controller,
        [string]$Action,
        [int]$ExpectedStatus = 302,
        [string]$ExpectedRedirect = "Account/Login|Home/Index",
        [bool]$IsAjax = $false,
        [string]$ContentCheck = $null
    )

    $url = if ($Area) { "$BaseUrl/$Area/$Controller/$Action" } else { "$BaseUrl/$Controller/$Action" }
    $testName = if ($Area) { "[$Area] $Controller/$Action" } else { "[Root] $Controller/$Action" }
    if ($IsAjax) { $testName += " (AJAX)" }

    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $status = 0
    $bodyText = ""
    $redirectLoc = ""
    $success = $false
    $details = ""

    try {
        $req = [System.Net.HttpWebRequest]::Create($url)
        $req.Method = "GET"
        $req.AllowAutoRedirect = $false
        $req.Timeout = 10000

        if ($IsAjax) {
            $req.Headers.Add("X-Requested-With", "XMLHttpRequest")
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

    $statusOk = ($status -eq $ExpectedStatus)
    $redirectOk = $true
    if ($ExpectedRedirect) {
        $redirectOk = ($redirectLoc -match $ExpectedRedirect)
    }
    $contentOk = $true
    if ($ContentCheck) {
        $contentOk = ($bodyText -match $ContentCheck)
    }

    $success = ($statusOk -and $redirectOk -and $contentOk)
    if (-not $success) {
        if (-not $statusOk) { $details += " Status was $status, expected $ExpectedStatus." }
        if (-not $redirectOk) { $details += " Redirect was '$redirectLoc', expected '$ExpectedRedirect'." }
        if (-not $contentOk) { $details += " Content missing pattern '$ContentCheck'." }
    }

    $res = [PSCustomObject]@{
        Test = $testName
        Success = $success
        Status = $status
        DurationMs = $sw.ElapsedMilliseconds
        Details = $details
    }
    $results.Add($res)

    $marker = if ($success) { "[PASS]" } else { "[FAIL]" }
    $color = if ($success) { "Green" } else { "Red" }
    Write-Host "$marker $testName (Status: $status, Duration: $($sw.ElapsedMilliseconds)ms)$(if($details){' - ' + $details})" -ForegroundColor $color
}

Write-Host "================================================================" -ForegroundColor Cyan
Write-Host "AUDITING ALL CONTROLLERS, FORMS & AREAS IN .NET 8" -ForegroundColor Cyan
Write-Host "================================================================" -ForegroundColor Cyan

Write-Host "`n--- 1. Root Public Forms & Endpoints ---" -ForegroundColor Yellow
Test-Route -Area "" -Controller "B2C" -Action "Home" -ExpectedStatus 200 -ExpectedRedirect $null -ContentCheck "ALNASA|Flyzone"
Test-Route -Area "" -Controller "Account" -Action "Login" -ExpectedStatus 200 -ExpectedRedirect $null -ContentCheck "form action=""/Account/CheckLoginCredentials"""
Test-Route -Area "" -Controller "Account" -Action "SessionExpired" -ExpectedStatus 200 -ExpectedRedirect $null
Test-Route -Area "" -Controller "Account" -Action "MultipleTabs" -ExpectedStatus 200 -ExpectedRedirect $null
Test-Route -Area "" -Controller "Account" -Action "Error" -ExpectedStatus 200 -ExpectedRedirect $null
Test-Route -Area "" -Controller "HttpErrors" -Action "NotFound" -ExpectedStatus 404 -ExpectedRedirect $null

Write-Host "`n--- 2. Finance Area Controllers & Forms ---" -ForegroundColor Yellow
Test-Route -Area "Finance" -Controller "Voucher" -Action "PaymentVoucher"
Test-Route -Area "Finance" -Controller "Voucher" -Action "ReceiptVoucher"
Test-Route -Area "Finance" -Controller "Voucher" -Action "JournalVoucher"
Test-Route -Area "Finance" -Controller "Branch" -Action "Branch"
Test-Route -Area "Finance" -Controller "Chart" -Action "Chart"
Test-Route -Area "Finance" -Controller "CostCenter" -Action "CostCenter"
Test-Route -Area "Finance" -Controller "FinancialYear" -Action "FinancialYear"
Test-Route -Area "Finance" -Controller "OpeningBalance" -Action "OpeningBalance"
Test-Route -Area "Finance" -Controller "Reports" -Action "BalanceSheet"
Test-Route -Area "Finance" -Controller "Reports" -Action "CostCenterBalance"
Test-Route -Area "Finance" -Controller "Reports" -Action "LedgerBalanceRPT"
Test-Route -Area "Finance" -Controller "Reports" -Action "IncomeStatement"
Test-Route -Area "Finance" -Controller "Reports" -Action "LedgerRPT"
Test-Route -Area "Finance" -Controller "Reports" -Action "ProfitLossStatement"
Test-Route -Area "Finance" -Controller "Reports" -Action "TrailBalance"
Test-Route -Area "Sales" -Controller "Reports" -Action "StockSummary"

Write-Host "`n--- 3. Sales Area Controllers & Forms ---" -ForegroundColor Yellow
Test-Route -Area "Sales" -Controller "Customer" -Action "Customer"
Test-Route -Area "Sales" -Controller "Customer" -Action "List"
Test-Route -Area "Sales" -Controller "Item" -Action "Item"
Test-Route -Area "Sales" -Controller "Item" -Action "OpeningStock"
Test-Route -Area "Sales" -Controller "ItemCategory" -Action "ItemCategory"
Test-Route -Area "Sales" -Controller "PurchaseInvoice" -Action "PurchaseInvoice"
Test-Route -Area "Sales" -Controller "PurchaseOrder" -Action "PurchaseOrder"
Test-Route -Area "Sales" -Controller "SalesInvoice" -Action "SalesInvoice"
Test-Route -Area "Sales" -Controller "SalesOrder" -Action "SalesOrder"
Test-Route -Area "Sales" -Controller "Supplier" -Action "Supplier"
Test-Route -Area "Sales" -Controller "Unit" -Action "Unit"

Write-Host "`n--- 4. Travel Area Controllers & Forms ---" -ForegroundColor Yellow
Test-Route -Area "Travel" -Controller "TicketBooking" -Action "TicketBooking"
Test-Route -Area "Travel" -Controller "AirlineBlock" -Action "AirlineBlock"
Test-Route -Area "Travel" -Controller "AirLine" -Action "AirLine"
Test-Route -Area "Travel" -Controller "Location" -Action "Location"
Test-Route -Area "Travel" -Controller "MofaGroupEntry" -Action "MofaGroupEntry"
Test-Route -Area "Travel" -Controller "Staff" -Action "Staff"
Test-Route -Area "Travel" -Controller "SubAgent" -Action "SubAgent"

Write-Host "`n--- 5. HR Area Controllers & Forms ---" -ForegroundColor Yellow
Test-Route -Area "HR" -Controller "Employee" -Action "Employee"
Test-Route -Area "HR" -Controller "DocumentType" -Action "DocumentType"
Test-Route -Area "HR" -Controller "Grade" -Action "Grade"
Test-Route -Area "HR" -Controller "JobTitle" -Action "JobTitle"
Test-Route -Area "HR" -Controller "LeaveType" -Action "LeaveType"
Test-Route -Area "HR" -Controller "SalaryType" -Action "SalaryType"

Write-Host "`n--- 6. Portal Area Controllers & Forms ---" -ForegroundColor Yellow
Test-Route -Area "Portal" -Controller "Hotel" -Action "Hotel"
Test-Route -Area "Portal" -Controller "Agent" -Action "Agent"
Test-Route -Area "Portal" -Controller "AgentMarkUp" -Action "AgentFlightMarkUp"
Test-Route -Area "Portal" -Controller "AgentMarkUp" -Action "AgentHotelMarkUp"
Test-Route -Area "Portal" -Controller "FlightMarkUp" -Action "FlightMarkUp"
Test-Route -Area "Portal" -Controller "HotelAmenity" -Action "HotelAmenity"
Test-Route -Area "Portal" -Controller "HotelMarkUp" -Action "HotelMarkUp"
Test-Route -Area "Portal" -Controller "HotelRate" -Action "HotelRate"
Test-Route -Area "Portal" -Controller "HotelSeason" -Action "HotelSeason"
Test-Route -Area "Portal" -Controller "HotelType" -Action "HotelType"
Test-Route -Area "Portal" -Controller "Representative" -Action "Representative"
Test-Route -Area "Portal" -Controller "RoomAmenity" -Action "RoomAmenity"
Test-Route -Area "Portal" -Controller "RoomDetail" -Action "RoomDetail"
Test-Route -Area "Portal" -Controller "RoomMarkUp" -Action "RoomMarkUp"
Test-Route -Area "Portal" -Controller "RoomType" -Action "RoomType"
Test-Route -Area "Portal" -Controller "Supplier" -Action "Supplier"

Write-Host "`n--- 7. AJAX Protected Form Modals Verification ---" -ForegroundColor Yellow
Test-Route -Area "Sales" -Controller "Customer" -Action "Add" -ExpectedStatus 200 -ExpectedRedirect $null -IsAjax $true -ContentCheck "SessionExpired"
Test-Route -Area "Sales" -Controller "Item" -Action "Add" -ExpectedStatus 200 -ExpectedRedirect $null -IsAjax $true -ContentCheck "SessionExpired"
Test-Route -Area "Travel" -Controller "TicketBooking" -Action "Add" -ExpectedStatus 200 -ExpectedRedirect $null -IsAjax $true -ContentCheck "SessionExpired"
Test-Route -Area "HR" -Controller "Employee" -Action "Add" -ExpectedStatus 200 -ExpectedRedirect $null -IsAjax $true -ContentCheck "SessionExpired"
Test-Route -Area "Portal" -Controller "Hotel" -Action "Add" -ExpectedStatus 200 -ExpectedRedirect $null -IsAjax $true -ContentCheck "SessionExpired"

$failures = ($results | Where-Object { -not $_.Success }).Count
Write-Host "`n================================================================"
Write-Host "CONTROLLER & FORM AUDIT SUMMARY" -ForegroundColor Cyan
Write-Host "Total Endpoints Audited: $($results.Count) | Passed: $($results.Count - $failures) | Failed: $failures" -ForegroundColor $(if ($failures -eq 0) { "Green" } else { "Red" })
Write-Host "================================================================"

if ($failures -gt 0) {
    exit 1
}
