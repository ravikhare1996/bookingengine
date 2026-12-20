$matches = Select-String -Path "ALNASA.PORTAL.UI\Views\Shared\_LayoutPortal.cshtml" -Pattern 'href="/[a-zA-Z0-9_]+/[a-zA-Z0-9_]+'
foreach ($m in $matches) {
    Write-Host $m.Line.Trim()
}
