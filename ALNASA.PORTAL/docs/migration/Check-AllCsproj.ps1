$files = Get-ChildItem -Path ".." -Filter "*.csproj" -Recurse
foreach ($f in $files) {
    $content = Get-Content $f.FullName -Raw
    $tf = "Unknown"
    if ($content -match '<TargetFramework>([^<]+)</TargetFramework>') {
        $tf = $matches[1]
    } elseif ($content -match '<TargetFrameworkVersion>([^<]+)</TargetFrameworkVersion>') {
        $tf = $matches[1]
    } else {
        # Check Directory.Build.props
        $props = Get-ChildItem -Path $f.Directory -Filter "Directory.Build.props"
        if (-not $props -and (Test-Path "$($f.Directory.Parent.FullName)/Directory.Build.props")) {
            $props = "$($f.Directory.Parent.FullName)/Directory.Build.props"
        }
        if (-not $props -and (Test-Path "Directory.Build.props")) {
            $props = "Directory.Build.props"
        }
        if ($props) {
            $propContent = Get-Content $props -Raw
            if ($propContent -match '<TargetFramework>([^<]+)</TargetFramework>') {
                $tf = "$($matches[1]) (Directory.Build.props)"
            }
        }
    }
    $rel = $f.FullName.Replace("C:\Users\flyal\OneDrive\Desktop\27082026\ALNASA.UNIFIED\", "")
    Write-Host "$rel -> $tf"
}
