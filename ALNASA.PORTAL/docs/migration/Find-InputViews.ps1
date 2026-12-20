$views = Get-ChildItem -Path "net8/ALNASA.PORTAL.UI/Views", "net8/ALNASA.PORTAL.UI/Areas" -Recurse -Filter "*.cshtml"
$inputViews = [System.Collections.Generic.List[PSCustomObject]]::new()

foreach ($v in $views) {
    $content = Get-Content $v.FullName -Raw
    $hasInput = $content -match '<input|<select|<textarea|Html\.TextBox|Html\.DropDownList|Html\.Editor'
    $hasForm = $content -match '<form|Html\.BeginForm'
    $hasAjax = $content -match '\$\.ajax|\$\.post|\$\.get'
    if ($hasInput -or $hasForm) {
        $rel = $v.FullName.Replace("C:\Users\flyal\OneDrive\Desktop\27082026\ALNASA.UNIFIED\ALNASA.PORTAL\net8\ALNASA.PORTAL.UI\", "")
        $inputViews.Add([PSCustomObject]@{
            View = $rel
            HasForm = $hasForm
            HasInput = $hasInput
            HasAjax = $hasAjax
        })
    }
}

Write-Host "Total Views containing inputs/forms: $($inputViews.Count)"
$inputViews | Group-Object { $_.View.Split('\')[0] } | ForEach-Object {
    Write-Host "$($_.Name): $($_.Count) views"
}
