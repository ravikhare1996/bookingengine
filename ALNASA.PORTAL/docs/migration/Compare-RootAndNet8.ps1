$projects = @("ALNASA.PORTAL.Common", "ALNASA.PORTAL.BOL", "ALNASA.PORTAL.DAL", "ALNASA.PORTAL.BLL", "ALNASA.PORTAL.UI")

foreach ($p in $projects) {
    $rootFiles = (Get-ChildItem -Path $p -Recurse -File -Include "*.cs", "*.cshtml" -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' }).Count
    $net8Files = (Get-ChildItem -Path "net8/$p" -Recurse -File -Include "*.cs", "*.cshtml" -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' }).Count
    Write-Host "$p -> Root: $rootFiles | Net8: $net8Files"
}
