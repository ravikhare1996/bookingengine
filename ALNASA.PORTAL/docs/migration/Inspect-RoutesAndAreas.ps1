$areas = Get-ChildItem -Directory "net8/ALNASA.PORTAL.UI/Areas"
foreach ($area in $areas) {
    $ctrls = Get-ChildItem "$($area.FullName)/Controllers" -Filter "*Controller.cs" -ErrorAction SilentlyContinue
    Write-Host "Area: $($area.Name) ($($ctrls.Count) controllers)"
    foreach ($c in $ctrls) {
        Write-Host "  - $($c.BaseName)"
    }
}

$rootCtrls = Get-ChildItem "net8/ALNASA.PORTAL.UI/Controllers" -Filter "*Controller.cs"
Write-Host "Root Controllers: ($($rootCtrls.Count))"
foreach ($c in $rootCtrls) {
    Write-Host "  - $($c.BaseName)"
}
