$ErrorActionPreference = 'Stop'
$baseUrl = 'http://127.0.0.1:5188'

Write-Host "Fetching login page from $baseUrl/Account/Login..."
$loginPage = Invoke-WebRequest -Uri "$baseUrl/Account/Login" -SessionVariable session -UseBasicParsing

$tokenMatch = [regex]::Match($loginPage.Content, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
if (-not $tokenMatch.Success) {
    Write-Error "Failed to extract __RequestVerificationToken from login page"
}
$token = $tokenMatch.Groups[1].Value
Write-Host "Anti-forgery token extracted successfully."

$body = @{
    UserName = "migration_test_user"
    Password = "wrong_password_to_test_sql"
    __RequestVerificationToken = $token
}

Write-Host "Posting login credentials to /Account/CheckLoginCredentials..."
$sw = [System.Diagnostics.Stopwatch]::StartNew()
try {
    $response = Invoke-WebRequest -Uri "$baseUrl/Account/CheckLoginCredentials" -Method Post -Body $body -WebSession $session -UseBasicParsing -MaximumRedirection 0 -ErrorAction SilentlyContinue
    $sw.Stop()
    Write-Host "Response StatusCode: $($response.StatusCode) in $($sw.ElapsedMilliseconds)ms"
    if ($response.Content -match "Invalid UserName/Password|خطا في اسم المستخدم") {
        Write-Host "SUCCESS: Database query executed and returned 'Invalid UserName/Password' as expected!" -ForegroundColor Green
    } else {
        Write-Host "Response Content snippet:"
        Write-Host ($response.Content.Substring(0, [System.Math]::Min(500, $response.Content.Length)))
    }
} catch {
    $sw.Stop()
    $ex = $_.Exception
    Write-Host "Exception occurred in $($sw.ElapsedMilliseconds)ms: $($ex.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        $stream = $_.Exception.Response.GetResponseStream()
        $reader = New-Object System.IO.StreamReader($stream)
        $respText = $reader.ReadToEnd()
        Write-Host "Response body preview: $($respText.Substring(0, [System.Math]::Min(500, $respText.Length)))"
    }
}
