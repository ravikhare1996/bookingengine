$ErrorActionPreference = 'Stop'

Write-Host "=== TESTING /Agent/Login ===" -ForegroundColor Cyan
try {
    $resLogin = Invoke-WebRequest -Uri "http://127.0.0.1:5188/Agent/Login" -UseBasicParsing -TimeoutSec 10
    Write-Host "GET /Agent/Login -> Status: $($resLogin.StatusCode), ContentLength: $($resLogin.Content.Length)" -ForegroundColor Green
    $hasForm = $resLogin.Content.Contains('CheckLoginCredentials')
    $hasCSS = $resLogin.Content.Contains('agentlogin.css')
    $hasLayout = $resLogin.Content.Contains('navbar') -or $resLogin.Content.Contains('footer') -or $resLogin.Content.Contains('header')
    Write-Host "  Contains CheckLoginCredentials Form: $hasForm"
    Write-Host "  Contains agentlogin.css: $hasCSS"
    Write-Host "  Contains Layout elements: $hasLayout"
} catch {
    Write-Host "GET /Agent/Login FAILED: $_" -ForegroundColor Red
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        Write-Host "Error Body: $($reader.ReadToEnd().Substring(0, [Math]::Min(1000, $reader.ReadToEnd().Length)))"
    }
}

Write-Host ""
Write-Host "=== TESTING /Agent/Register ===" -ForegroundColor Cyan
try {
    $resReg = Invoke-WebRequest -Uri "http://127.0.0.1:5188/Agent/Register" -UseBasicParsing -TimeoutSec 10
    Write-Host "GET /Agent/Register -> Status: $($resReg.StatusCode), ContentLength: $($resReg.Content.Length)" -ForegroundColor Green
    $hasSaveAction = $resReg.Content.Contains('action="/Agent/Save"') -or $resReg.Content.Contains('/Save')
    $hasAjax = $resReg.Content.Contains('data-ajax="true"')
    $hasCountries = $resReg.Content.Contains('lstCountries') -or $resReg.Content.Contains('CountryId')
    $hasLayout = $resReg.Content.Contains('navbar') -or $resReg.Content.Contains('footer') -or $resReg.Content.Contains('header')
    Write-Host "  Contains Save Form Action: $hasSaveAction"
    Write-Host "  Contains Ajax attributes: $hasAjax"
    Write-Host "  Contains Country/State logic: $hasCountries"
    Write-Host "  Contains Layout elements: $hasLayout"
} catch {
    Write-Host "GET /Agent/Register FAILED: $_" -ForegroundColor Red
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $body = $reader.ReadToEnd()
        Write-Host "Error Body: $($body.Substring(0, [Math]::Min(1500, $body.Length)))"
    }
}

Write-Host ""
Write-Host "=== TESTING POST /Agent/CheckLoginCredentials ===" -ForegroundColor Cyan
try {
    $body = @{
        UserName = "testuser"
        Password = "wrongpassword"
    }
    $postRes = Invoke-WebRequest -Uri "http://127.0.0.1:5188/Agent/CheckLoginCredentials" -Method POST -Body $body -UseBasicParsing -TimeoutSec 10
    Write-Host "POST /Agent/CheckLoginCredentials -> Status: $($postRes.StatusCode), ContentLength: $($postRes.Content.Length)" -ForegroundColor Green
    $hasErrMsg = $postRes.Content.Contains("Invalid UserName/Password") -or $postRes.Content.Contains("divServerError")
    Write-Host "  Returns validation message on invalid credentials: $hasErrMsg"
} catch {
    Write-Host "POST /Agent/CheckLoginCredentials FAILED: $_" -ForegroundColor Red
}

Write-Host ""
Write-Host "=== TESTING /Portal/Agent/Login & /Portal/Agent/Register (Area routing parity) ===" -ForegroundColor Cyan
try {
    $pLogin = Invoke-WebRequest -Uri "http://127.0.0.1:5188/Portal/Agent/Login" -UseBasicParsing -TimeoutSec 10
    Write-Host "GET /Portal/Agent/Login -> Status: $($pLogin.StatusCode), ContentLength: $($pLogin.Content.Length)" -ForegroundColor Green
    $pReg = Invoke-WebRequest -Uri "http://127.0.0.1:5188/Portal/Agent/Register" -UseBasicParsing -TimeoutSec 10
    Write-Host "GET /Portal/Agent/Register -> Status: $($pReg.StatusCode), ContentLength: $($pReg.Content.Length)" -ForegroundColor Green
} catch {
    Write-Host "Area parity check FAILED: $_" -ForegroundColor Red
}
