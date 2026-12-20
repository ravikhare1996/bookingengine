# Remove nested MVCGrid folder
if (Test-Path "MVCGrid/MVCGrid") {
    Remove-Item "MVCGrid/MVCGrid" -Recurse -Force
    Write-Host "Removed nested MVCGrid/MVCGrid"
}

# Remove legacy AssemblyInfo.cs files that conflict with SDK-style generated assembly attributes
$assemblyInfoFiles = Get-ChildItem -Path "ALNASA.PORTAL.Common", "ALNASA.PORTAL.BOL", "ALNASA.PORTAL.DAL", "ALNASA.PORTAL.BLL", "ALNASA.PORTAL.UI", "MVCGrid" -Filter "AssemblyInfo.cs" -Recurse
foreach ($ai in $assemblyInfoFiles) {
    if ($ai.FullName -notmatch '\\obj\\') {
        Remove-Item $ai.FullName -Force
        Write-Host "Removed legacy $($ai.FullName)"
    }
}

# Remove any old bin/obj across root projects
$projects = @("ALNASA.PORTAL.Common", "ALNASA.PORTAL.BOL", "ALNASA.PORTAL.DAL", "ALNASA.PORTAL.BLL", "ALNASA.PORTAL.UI", "MVCGrid")
foreach ($p in $projects) {
    if (Test-Path "$p/bin") { Remove-Item "$p/bin" -Recurse -Force -ErrorAction SilentlyContinue }
    if (Test-Path "$p/obj") { Remove-Item "$p/obj" -Recurse -Force -ErrorAction SilentlyContinue }
}

Write-Host "Clean completed."
