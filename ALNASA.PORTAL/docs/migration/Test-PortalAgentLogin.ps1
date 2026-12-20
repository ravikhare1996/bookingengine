try {
    $r = Invoke-WebRequest -Uri "http://127.0.0.1:5188/Portal/Agent/Login" -UseBasicParsing -MaximumRedirection 0 -ErrorAction SilentlyContinue
    Write-Host "Status: $($r.StatusCode)"
    Write-Host "Location: $($r.Headers['Location'])"
    Write-Host "Body: $($r.Content.Substring(0, [System.Math]::Min(300, $r.Content.Length)))"
} catch {
    Write-Host "Error: $($_.Exception.Message)"
}
