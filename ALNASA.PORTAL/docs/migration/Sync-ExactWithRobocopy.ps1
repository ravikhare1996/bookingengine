$ErrorActionPreference = "Stop"

$workspaceRoot = "C:\Users\flyal\OneDrive\Desktop\27082026\ALNASA.UNIFIED\ALNASA.PORTAL"
Set-Location $workspaceRoot

# Robocopy exit codes: 0-7 are successful, >=8 is error
function Invoke-RoboMirror {
    param([string]$src, [string]$dst, [string[]]$excludeDirs = @())
    
    $args = @($src, $dst, "/MIR", "/R:1", "/W:1", "/NP", "/NFL", "/NDL")
    if ($excludeDirs.Count -gt 0) {
        $args += "/XD"
        $args += $excludeDirs
    }
    
    Write-Host "Mirroring $src -> $dst..."
    & robocopy.exe @args | Out-Null
    $code = $LASTEXITCODE
    if ($code -ge 8) {
        throw "Robocopy failed with exit code $code"
    }
    Write-Host "Mirrored $dst successfully (exit code $code)."
}

# 1. Lib
Invoke-RoboMirror -src "net8\lib" -dst "lib"

# 2. MVCGrid
Invoke-RoboMirror -src "net8\MVCGrid" -dst "MVCGrid" -excludeDirs @("bin", "obj")

# 3. ALNASA.PORTAL.Common
Invoke-RoboMirror -src "net8\ALNASA.PORTAL.Common" -dst "ALNASA.PORTAL.Common" -excludeDirs @("bin", "obj")

# 4. ALNASA.PORTAL.BOL
Invoke-RoboMirror -src "net8\ALNASA.PORTAL.BOL" -dst "ALNASA.PORTAL.BOL" -excludeDirs @("bin", "obj")

# 5. ALNASA.PORTAL.DAL
Invoke-RoboMirror -src "net8\ALNASA.PORTAL.DAL" -dst "ALNASA.PORTAL.DAL" -excludeDirs @("bin", "obj")

# 6. ALNASA.PORTAL.BLL
Invoke-RoboMirror -src "net8\ALNASA.PORTAL.BLL" -dst "ALNASA.PORTAL.BLL" -excludeDirs @("bin", "obj")

# 7. ALNASA.PORTAL.UI code folders (exclude static asset stores and build artifacts)
$uiCodeFolders = @("Controllers", "Areas", "Views", "Models", "Infrastructure", "App_Start", "ActionFilters", "APIClass", "APIDB", "APIFlightDestination")
foreach ($f in $uiCodeFolders) {
    if (Test-Path "net8\ALNASA.PORTAL.UI\$f") {
        Invoke-RoboMirror -src "net8\ALNASA.PORTAL.UI\$f" -dst "ALNASA.PORTAL.UI\$f" -excludeDirs @("bin", "obj")
    }
}

# UI single files
Copy-Item "net8/ALNASA.PORTAL.UI/Program.cs" "ALNASA.PORTAL.UI/Program.cs" -Force
Copy-Item "net8/ALNASA.PORTAL.UI/_ViewImports.cshtml" "ALNASA.PORTAL.UI/_ViewImports.cshtml" -Force
Copy-Item "net8/ALNASA.PORTAL.UI/GlobalUsings.cs" "ALNASA.PORTAL.UI/GlobalUsings.cs" -Force
Copy-Item "net8/ALNASA.PORTAL.UI/Properties/launchSettings.json" "ALNASA.PORTAL.UI/Properties/launchSettings.json" -Force

# UI csproj
Copy-Item "net8/ALNASA.PORTAL.UI/ALNASA.PORTAL.UI.csproj" "ALNASA.PORTAL.UI/ALNASA.PORTAL.UI.csproj" -Force

# Clean legacy AssemblyInfo.cs in Properties of all projects
Get-ChildItem -Path "ALNASA.PORTAL.*", "MVCGrid" -Filter "AssemblyInfo.cs" -Recurse | Where-Object { $_.FullName -notmatch '\\obj\\' } | ForEach-Object {
    Remove-Item $_.FullName -Force
    Write-Host "Removed legacy AssemblyInfo: $($_.FullName)"
}

Write-Host "Robocopy mirror completed!"
