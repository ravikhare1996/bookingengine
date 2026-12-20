$ErrorActionPreference = "Stop"

$workspaceRoot = "C:\Users\flyal\OneDrive\Desktop\27082026\ALNASA.UNIFIED\ALNASA.PORTAL"
Set-Location $workspaceRoot

# Stop any dotnet processes
Get-Process -Name dotnet, ALNASA* -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1

Write-Host "1. Copying Directory.Build.props to root..."
Copy-Item "net8/Directory.Build.props" "Directory.Build.props" -Force

Write-Host "2. Copying lib directory to root..."
if (-not (Test-Path "lib")) {
    New-Item -ItemType Directory -Path "lib" -Force | Out-Null
}
Copy-Item "net8/lib/*" "lib/" -Recurse -Force

Write-Host "3. Copying MVCGrid to root..."
Copy-Item "net8/MVCGrid" "MVCGrid" -Recurse -Force

# Helper function to sync a project
function Sync-Project {
    param([string]$name)
    Write-Host "Synchronizing $name..."
    $src = "net8/$name"
    $dst = "$name"
    
    # Clean old bin and obj in dst
    if (Test-Path "$dst/bin") { Remove-Item "$dst/bin" -Recurse -Force -ErrorAction SilentlyContinue }
    if (Test-Path "$dst/obj") { Remove-Item "$dst/obj" -Recurse -Force -ErrorAction SilentlyContinue }
    
    # Copy project file
    Copy-Item "$src/$name.csproj" "$dst/$name.csproj" -Force
    
    # Copy all items except bin and obj
    Get-ChildItem -Path $src -Exclude "bin", "obj", "$name.csproj" | ForEach-Object {
        Copy-Item -Path $_.FullName -Destination "$dst/$($_.Name)" -Recurse -Force
    }
}

Sync-Project -name "ALNASA.PORTAL.Common"
Sync-Project -name "ALNASA.PORTAL.BOL"
Sync-Project -name "ALNASA.PORTAL.DAL"
Sync-Project -name "ALNASA.PORTAL.BLL"
Sync-Project -name "ALNASA.PORTAL.UI"

Write-Host "Upgrade files synchronization complete!"
