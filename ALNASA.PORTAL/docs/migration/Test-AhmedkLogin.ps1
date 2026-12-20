$loginPage = Invoke-WebRequest -Uri "http://127.0.0.1:5188/Account/Login" -SessionVariable sess -UseBasicParsing
$tokenMatch = [regex]::Match($loginPage.Content, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
$csrfToken = $tokenMatch.Groups[1].Value

$body = @{
    UserName = "ahmedk"
    Password = "123"
    __RequestVerificationToken = $csrfToken
}

$sw = [System.Diagnostics.Stopwatch]::StartNew()
$resp = Invoke-WebRequest -Uri "http://127.0.0.1:5188/Account/CheckLoginCredentials" -Method Post -Body $body -WebSession $sess -UseBasicParsing -MaximumRedirection 0 -ErrorAction SilentlyContinue
$sw.Stop()

Write-Host "StatusCode: $($resp.StatusCode) in $($sw.ElapsedMilliseconds)ms"
Write-Host "Location header: $($resp.Headers['Location'])"
if ($resp.Content -match "Invalid UserName/Password") {
    Write-Host "Result: Invalid UserName/Password (Authentication rejected invalid password, DB query passed)"
} else {
    Write-Host "Result: Authenticated / Redirected!"
}
