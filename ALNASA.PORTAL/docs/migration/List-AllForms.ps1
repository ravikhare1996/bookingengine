$views = Get-ChildItem -Path "net8/ALNASA.PORTAL.UI/Views", "net8/ALNASA.PORTAL.UI/Areas" -Recurse -Filter "*.cshtml"
$formViews = [System.Collections.Generic.List[PSCustomObject]]::new()

foreach ($v in $views) {
    $matches = Select-String -Path $v.FullName -Pattern '<form|Html\.BeginForm'
    if ($matches) {
        $rel = $v.FullName.Replace("C:\Users\flyal\OneDrive\Desktop\27082026\ALNASA.UNIFIED\ALNASA.PORTAL\net8\ALNASA.PORTAL.UI\", "")
        $lines = ($matches | ForEach-Object { $_.Line.Trim() }) -join " ; "
        $formViews.Add([PSCustomObject]@{
            View = $rel
            FormsCount = $matches.Count
            FormLines = $lines
        })
    }
}

Write-Host "Total Views containing forms: $($formViews.Count)"
$formViews | Format-Table -Property View, FormsCount -AutoSize
