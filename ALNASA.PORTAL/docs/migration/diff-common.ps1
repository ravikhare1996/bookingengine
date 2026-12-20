$diff = Compare-Object (Get-ChildItem -Path "ALNASA.PORTAL.Common" -Recurse -File | Select-Object -ExpandProperty Name) `
                       (Get-ChildItem -Path "net8/ALNASA.PORTAL.Common" -Recurse -File | Select-Object -ExpandProperty Name)
$diff | Format-Table -AutoSize
