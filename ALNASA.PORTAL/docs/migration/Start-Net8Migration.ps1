$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot)
$destination = Join-Path $root 'net8'
if (Test-Path $destination) { throw 'net8 already exists; this bootstrap must only run once.' }
New-Item -ItemType Directory $destination | Out-Null
foreach ($name in 'Common','BOL','DAL','BLL','UI') {
    $projectName = "ALNASA.PORTAL.$name"
    $source = Join-Path $root $projectName
    $target = Join-Path $destination $projectName
    New-Item -ItemType Directory $target | Out-Null
    [xml]$project = Get-Content (Join-Path $source "$projectName.csproj")
    $ns = New-Object System.Xml.XmlNamespaceManager($project.NameTable)
    $ns.AddNamespace('p', 'http://schemas.microsoft.com/developer/msbuild/2003')
    foreach ($node in $project.SelectNodes('//p:Compile|//p:EmbeddedResource', $ns)) {
        $relative = $node.Include
        if ($relative -eq 'Properties\AssemblyInfo.cs') { continue }
        $file = Join-Path $source $relative
        if (!(Test-Path -LiteralPath $file)) { throw "Missing source: $file" }
        $copy = Join-Path $target $relative
        New-Item -ItemType Directory (Split-Path $copy) -Force | Out-Null
        Copy-Item -LiteralPath $file -Destination $copy
    }
    if ($name -eq 'UI') {
        Get-ChildItem $source -Recurse -Filter '*.cshtml' | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' } | ForEach-Object {
            $copy = Join-Path $target $_.FullName.Substring($source.Length + 1)
            New-Item -ItemType Directory (Split-Path $copy) -Force | Out-Null
            Copy-Item -LiteralPath $_.FullName -Destination $copy
        }
    }
}
New-Item -ItemType Directory (Join-Path $destination 'lib') | Out-Null
Copy-Item (Join-Path $root 'ALNASA.PORTAL.UI\bin\Rijndael.dll') (Join-Path $destination 'lib\Rijndael.dll')
Get-ChildItem $destination -Recurse -Filter '*.cs' | ForEach-Object {
    $text = [IO.File]::ReadAllText($_.FullName)
    $text = $text.Replace('using System.Web.Mvc;', 'using Microsoft.AspNetCore.Mvc;'+[Environment]::NewLine+'using Microsoft.AspNetCore.Mvc.Rendering;')
    $text = $text.Replace('using System.Data.SqlClient;', 'using Microsoft.Data.SqlClient;')
    $text = $text.Replace('XFontStyle.', 'XFontStyleEx.')
    [IO.File]::WriteAllText($_.FullName, $text)
}
Write-Output 'Migration source copied; existing Framework projects are unchanged.'
