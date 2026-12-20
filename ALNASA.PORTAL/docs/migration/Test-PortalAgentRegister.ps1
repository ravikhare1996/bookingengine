try {
    $r = Invoke-WebRequest -Uri "http://127.0.0.1:5188/Portal/Agent/Register" -UseBasicParsing -MaximumRedirection 0 -ErrorAction SilentlyContinue
    Write-Host "Status: $($r.StatusCode)"
    Write-Host "Location: $($r.Headers['Location'])"
    Write-Host "Body: $($r.Content.Substring(0, [System.Math]::Min(300, $r.Content.Length)))"
} catch {
    Write-Host "Error: $($_.Exception.Message)"
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        Write-Host "Response: $($reader.ReadToEnd())"
    }
}
