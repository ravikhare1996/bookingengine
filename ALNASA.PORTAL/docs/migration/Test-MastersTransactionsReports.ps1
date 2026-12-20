$ErrorActionPreference = 'Stop'
$baseUrl = "http://127.0.0.1:5188"
$results = @()

function Test-Endpoint($category, $subType, $name, $url, $method = "GET", $expectedCode = 200) {
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $status = 0
    $redirectLocation = ""
    $len = 0
    try {
        $req = [System.Net.HttpWebRequest]::Create("$baseUrl$url")
        $req.Method = $method
        $req.AllowAutoRedirect = $false
        $req.Timeout = 10000

        $resp = $req.GetResponse()
        $httpResp = [System.Net.HttpWebResponse]$resp
        $status = [int]$httpResp.StatusCode
        $redirectLocation = $httpResp.Headers["Location"]
        $len = $httpResp.ContentLength
        $httpResp.Close()
        $sw.Stop()
    } catch [System.Net.WebException] {
        $sw.Stop()
        if ($_.Exception.Response) {
            $httpResp = [System.Net.HttpWebResponse]$_.Exception.Response
            $status = [int]$httpResp.StatusCode
            $redirectLocation = $httpResp.Headers["Location"]
            $len = $httpResp.ContentLength
            $httpResp.Close()
        }
    } catch {
        $sw.Stop()
    }

    $passed = ($status -eq $expectedCode)
    return [PSCustomObject]@{
        Category = $category
        Type = $subType
        Name = $name
        Url = $url
        Status = $status
        Expected = $expectedCode
        Location = $redirectLocation
        Length = $len
        DurationMs = $sw.ElapsedMilliseconds
        Passed = $passed
    }
}

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "AUDITING MASTERS, TRANSACTIONS & REPORTS IN .NET 8.0" -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan

# --- 1. MASTERS ---
Write-Host "`n--- 1. MASTER FORMS & VIEWS (Protected by Auth -> 302 Found) ---" -ForegroundColor Yellow
$masters = @(
    # Finance Masters
    @("Masters", "Finance", "Branch Master", "/Finance/Branch/Branch", 302),
    @("Masters", "Finance", "Chart of Accounts Master", "/Finance/Chart/Chart", 302),
    @("Masters", "Finance", "Cost Center Master", "/Finance/CostCenter/CostCenter", 302),
    @("Masters", "Finance", "Financial Year Master", "/Finance/FinancialYear/FinancialYear", 302),
    @("Masters", "Finance", "Opening Balance Master", "/Finance/OpeningBalance/OpeningBalance", 302),
    # Sales Masters
    @("Masters", "Sales", "Customer Master", "/Sales/Customer/Customer", 302),
    @("Masters", "Sales", "Supplier Master", "/Sales/Supplier/Supplier", 302),
    @("Masters", "Sales", "Item Master", "/Sales/Item/Item", 302),
    @("Masters", "Sales", "Item Category Master", "/Sales/ItemCategory/ItemCategory", 302),
    @("Masters", "Sales", "Unit Master", "/Sales/Unit/Unit", 302),
    # HR Masters
    @("Masters", "HR", "Employee Master", "/HR/Employee/Employee", 302),
    @("Masters", "HR", "Job Title Master", "/HR/JobTitle/JobTitle", 302),
    @("Masters", "HR", "Grade Master", "/HR/Grade/Grade", 302),
    @("Masters", "HR", "Document Type Master", "/HR/DocumentType/DocumentType", 302),
    @("Masters", "HR", "Leave Type Master", "/HR/LeaveType/LeaveType", 302),
    @("Masters", "HR", "Salary Type Master", "/HR/SalaryType/SalaryType", 302),
    # Travel Masters
    @("Masters", "Travel", "Airline Master", "/Travel/AirLine/AirLine", 302),
    @("Masters", "Travel", "Airline Block Master", "/Travel/AirlineBlock/AirlineBlock", 302),
    @("Masters", "Travel", "Location Master", "/Travel/Location/Location", 302),
    @("Masters", "Travel", "Staff Master", "/Travel/Staff/Staff", 302),
    @("Masters", "Travel", "SubAgent Master", "/Travel/SubAgent/SubAgent", 302),
    @("Masters", "Travel", "Mofa Group Master", "/Travel/MofaGroupEntry/MofaGroupEntry", 302),
    # Portal Masters
    @("Masters", "Portal", "Hotel Master", "/Portal/Hotel/Hotel", 302),
    @("Masters", "Portal", "Hotel Amenity Master", "/Portal/HotelAmenity/HotelAmenity", 302),
    @("Masters", "Portal", "Hotel Type Master", "/Portal/HotelType/HotelType", 302),
    @("Masters", "Portal", "Hotel Season Master", "/Portal/HotelSeason/HotelSeason", 302),
    @("Masters", "Portal", "Hotel Rate Master", "/Portal/HotelRate/HotelRate", 302),
    @("Masters", "Portal", "Room Type Master", "/Portal/RoomType/RoomType", 302),
    @("Masters", "Portal", "Room Detail Master", "/Portal/RoomDetail/RoomDetail", 302),
    @("Masters", "Portal", "Room Amenity Master", "/Portal/RoomAmenity/RoomAmenity", 302),
    @("Masters", "Portal", "Agent Master", "/Portal/Agent/Agent", 302),
    @("Masters", "Portal", "Agent Markup Master", "/Portal/AgentMarkUp/AgentFlightMarkUp", 302),
    @("Masters", "Portal", "Flight Markup Master", "/Portal/FlightMarkUp/FlightMarkUp", 302),
    @("Masters", "Portal", "Representative Master", "/Portal/Representative/Representative", 302)
)

foreach ($m in $masters) {
    $r = Test-Endpoint $m[0] $m[1] $m[2] $m[3] "GET" $m[4]
    $results += $r
    $clr = if ($r.Passed) { "Green" } else { "Red" }
    Write-Host "[$($r.Status)] [$($r.Type)] $($r.Name) ($($r.DurationMs)ms)" -ForegroundColor $clr
}

# --- 2. TRANSACTIONS ---
Write-Host "`n--- 2. TRANSACTION FORMS & OPERATIONS ---" -ForegroundColor Yellow
$transactions = @(
    # Public Transactions / Auth (200 OK)
    @("Transactions", "Auth", "Agent Login Form", "/Agent/Login", 200),
    @("Transactions", "Auth", "Agent Register Form", "/Agent/Register", 200),
    @("Transactions", "Auth", "Portal Agent Login Parity", "/Portal/Agent/Login", 200),
    @("Transactions", "Auth", "Portal Agent Register Parity", "/Portal/Agent/Register", 200),
    @("Transactions", "Auth", "Account Login Form", "/Account/Login", 200),
    @("Transactions", "B2C", "B2C Home Search Portal", "/B2C/Home", 200),
    @("Transactions", "B2C", "Root Home Portal", "/", 200),
    # Finance Transactions (302)
    @("Transactions", "Finance", "Payment Voucher Transaction", "/Finance/Voucher/PaymentVoucher", 302),
    @("Transactions", "Finance", "Receipt Voucher Transaction", "/Finance/Voucher/ReceiptVoucher", 302),
    @("Transactions", "Finance", "Journal Voucher Transaction", "/Finance/Voucher/JournalVoucher", 302),
    # Sales Transactions (302)
    @("Transactions", "Sales", "Sales Invoice Transaction", "/Sales/SalesInvoice/SalesInvoice", 302),
    @("Transactions", "Sales", "Sales Order Transaction", "/Sales/SalesOrder/SalesOrder", 302),
    @("Transactions", "Sales", "Purchase Invoice Transaction", "/Sales/PurchaseInvoice/PurchaseInvoice", 302),
    @("Transactions", "Sales", "Purchase Order Transaction", "/Sales/PurchaseOrder/PurchaseOrder", 302),
    @("Transactions", "Sales", "Opening Stock Transaction", "/Sales/Item/OpeningStock", 302),
    # Travel Transactions (302)
    @("Transactions", "Travel", "Ticket Booking Transaction", "/Travel/TicketBooking/TicketBooking", 302)
)

foreach ($t in $transactions) {
    $r = Test-Endpoint $t[0] $t[1] $t[2] $t[3] "GET" $t[4]
    $results += $r
    $clr = if ($r.Passed) { "Green" } else { "Red" }
    Write-Host "[$($r.Status)] [$($r.Type)] $($r.Name) ($($r.DurationMs)ms)" -ForegroundColor $clr
}

# --- 3. REPORTS ---
Write-Host "`n--- 3. REPORT FORMS & VIEWS (Protected by Auth -> 302 Found) ---" -ForegroundColor Yellow
$reports = @(
    # Finance Reports
    @("Reports", "Finance", "Balance Sheet Report", "/Finance/Reports/BalanceSheet", 302),
    @("Reports", "Finance", "Income Statement Report", "/Finance/Reports/IncomeStatement", 302),
    @("Reports", "Finance", "Profit & Loss Statement", "/Finance/Reports/ProfitLossStatement", 302),
    @("Reports", "Finance", "Trial Balance Report", "/Finance/Reports/TrailBalance", 302),
    @("Reports", "Finance", "Ledger Report", "/Finance/Reports/LedgerRPT", 302),
    @("Reports", "Finance", "Ledger Balance Report", "/Finance/Reports/LedgerBalanceRPT", 302),
    @("Reports", "Finance", "Cost Center Balance Report", "/Finance/Reports/CostCenterBalance", 302),
    # Sales Reports
    @("Reports", "Sales", "Stock Summary Report", "/Sales/Reports/StockSummary", 302),
    # Hotel & Portal Reports
    @("Reports", "Hotel", "Admin Hotel Booking Report", "/AdminHotelReports/BookingReport", 302),
    @("Reports", "Hotel", "Admin Hotel Sync Report", "/AdminHotelReports/SyncReport", 302),
    @("Reports", "Portal", "Agent Queue Report", "/Portal/AgentQueue/AgentQueue", 302)
)

foreach ($rp in $reports) {
    $r = Test-Endpoint $rp[0] $rp[1] $rp[2] $rp[3] "GET" $rp[4]
    $results += $r
    $clr = if ($r.Passed) { "Green" } else { "Red" }
    Write-Host "[$($r.Status)] [$($r.Type)] $($r.Name) ($($r.DurationMs)ms)" -ForegroundColor $clr
}

# --- 4. SUMMARY & BULLET-PROOF AUDIT ---
$total = $results.Count
$passed = ($results | Where-Object { $_.Passed }).Count
$failed = ($results | Where-Object { -not $_.Passed }).Count

Write-Host "`n=================================================================" -ForegroundColor Cyan
Write-Host "SUMMARY: Total: $total | Passed: $passed | Failed: $failed" -ForegroundColor $(if ($failed -eq 0) { "Green" } else { "Red" })
Write-Host "=================================================================" -ForegroundColor Cyan

if ($failed -gt 0) {
    Write-Host "Failures:" -ForegroundColor Red
    $results | Where-Object { -not $_.Passed } | Format-Table -Property Type, Name, Url, Status, Expected
    exit 1
}
exit 0
