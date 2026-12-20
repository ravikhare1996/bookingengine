$ErrorActionPreference = 'Stop'

Write-Host "=== 1. Testing GET http://127.0.0.1:5188/api/admin/master-sync/report ===" -ForegroundColor Cyan
try {
    $res = Invoke-RestMethod -Uri "http://127.0.0.1:5188/api/admin/master-sync/report" -Method GET -TimeoutSec 15
    Write-Host "[PASS] GET /api/admin/master-sync/report on Port 5188 responded successfully!" -ForegroundColor Green
    Write-Host "GeneratedAtUtc: $($res.generatedAtUtc)"
    Write-Host "Cities count: $($res.cities.Count)"
    if ($res.cities.Count -gt 0) {
        $first = $res.cities[0]
        Write-Host "Sample City: $($first.cityName) (ID: $($first.cityId)) | Hotels: $($first.hotelCount)"
    }
} catch {
    Write-Host "[FAIL] GET Port 5188: $_" -ForegroundColor Red
}

Write-Host "`n=== 2. Testing POST http://127.0.0.1:5188/api/admin/master-sync/report with JSON Body ===" -ForegroundColor Cyan
try {
    $body = @{ cityIds = @(418069, 144306) } | ConvertTo-Json
    $resPost = Invoke-RestMethod -Uri "http://127.0.0.1:5188/api/admin/master-sync/report" -Method POST -Body $body -ContentType "application/json" -TimeoutSec 15
    Write-Host "[PASS] POST /api/admin/master-sync/report on Port 5188 responded successfully!" -ForegroundColor Green
    Write-Host "Cities count: $($resPost.cities.Count)"
} catch {
    Write-Host "[FAIL] POST Port 5188: $_" -ForegroundColor Red
}

Write-Host "`n=== 3. Testing Direct GET http://localhost:5248/api/admin/master-sync/report ===" -ForegroundColor Cyan
try {
    $resDirect = Invoke-RestMethod -Uri "http://localhost:5248/api/admin/master-sync/report" -Method GET -TimeoutSec 15
    Write-Host "[PASS] Direct GET /api/admin/master-sync/report on Port 5248 responded successfully!" -ForegroundColor Green
    Write-Host "GeneratedAtUtc: $($resDirect.generatedAtUtc)"
} catch {
    Write-Host "[FAIL] Direct Port 5248: $_" -ForegroundColor Red
}
