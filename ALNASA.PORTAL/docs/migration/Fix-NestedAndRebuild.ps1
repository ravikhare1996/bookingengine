# Remove nested Resources/Resources in UI if present
if (Test-Path "ALNASA.PORTAL.UI/Resources/Resources") {
    Remove-Item "ALNASA.PORTAL.UI/Resources/Resources" -Recurse -Force
    Write-Host "Removed ALNASA.PORTAL.UI/Resources/Resources"
}

# Mirror net8/ALNASA.PORTAL.UI/Resources to ALNASA.PORTAL.UI/Resources
& robocopy.exe "net8\ALNASA.PORTAL.UI\Resources" "ALNASA.PORTAL.UI\Resources" /MIR /R:1 /W:1 /NP /NFL /NDL | Out-Null
Write-Host "Mirrored Resources cleanly."

# Remove any other nested directory matching pattern */<name>/<name>
Get-ChildItem -Directory -Recurse -Depth 3 | Where-Object { 
    $_.FullName -notmatch '\\(bin|obj|\.git)\\' -and $_.Name -eq $_.Parent.Name 
} | ForEach-Object {
    Write-Host "Found duplicate nested folder: $($_.FullName)"
    Remove-Item $_.FullName -Recurse -Force
}
