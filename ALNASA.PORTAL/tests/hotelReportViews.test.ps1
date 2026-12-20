param([switch]$Isolated)

# Loaded .NET assemblies remain locked until PowerShell exits. Use a child process.
if (-not $Isolated) {
    & (Join-Path $PSHOME 'powershell.exe') -NoProfile -NonInteractive -File $PSCommandPath -Isolated
    if ($LASTEXITCODE -ne 0) { throw 'Razor view verification failed in the isolated process.' }
    return
}
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$bin = Join-Path $projectRoot 'ALNASA.PORTAL.UI/bin'
Add-Type -Path (Join-Path $bin 'System.Web.Razor.dll')
$razorHost = New-Object System.Web.Razor.RazorEngineHost((New-Object System.Web.Razor.CSharpRazorCodeLanguage))
$razorHost.DefaultBaseClass = 'System.Web.Mvc.WebViewPage'
$razorHost.DefaultNamespace = 'ReportViewCheck'
foreach ($ns in @('System','System.Linq','System.Collections.Generic','System.Web.Mvc','System.Web.Mvc.Ajax','System.Web.Mvc.Html','System.Web.Routing','ALNASA.PORTAL.UI')) { [void]$razorHost.NamespaceImports.Add($ns) }
$engine = New-Object System.Web.Razor.RazorTemplateEngine($razorHost)
$provider = New-Object Microsoft.CSharp.CSharpCodeProvider
$parameters = New-Object System.CodeDom.Compiler.CompilerParameters
$parameters.GenerateInMemory = $true
[void]$parameters.ReferencedAssemblies.Add([object].Assembly.Location)
foreach ($ref in @('System.dll','System.Core.dll','System.Web.dll','System.Data.dll','System.Xml.dll','System.Configuration.dll','Microsoft.CSharp.dll')) { [void]$parameters.ReferencedAssemblies.Add($ref) }
$facade = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies/Microsoft/Framework/.NETFramework/v4.5.2/Facades/System.Runtime.dll'
[void]$parameters.ReferencedAssemblies.Add($facade)
Get-ChildItem $bin -Filter '*.dll' | ForEach-Object { [void]$parameters.ReferencedAssemblies.Add($_.FullName) }
foreach ($file in @('ALNASA.PORTAL.UI/Views/AdminHotelReports/SyncReport.cshtml','ALNASA.PORTAL.UI/Views/AdminHotelReports/BookingReport.cshtml','ALNASA.PORTAL.UI/Views/Shared/_sidebar.cshtml')) {
    $reader = New-Object System.IO.StringReader((Get-Content (Join-Path $projectRoot $file) -Raw))
    try { $generated = $engine.GenerateCode($reader) } finally { $reader.Dispose() }
    if (-not $generated.Success) { $generated.ParserErrors | Format-List; throw "Razor parsing failed: $file" }
    $result = $provider.CompileAssemblyFromDom($parameters, $generated.GeneratedCode)
    $errors = @($result.Errors | Where-Object { -not $_.IsWarning })
    if ($errors.Count) { $errors | Select-Object ErrorNumber,ErrorText,Line | Format-List; throw "Razor compile failed: $file" }
    Write-Output "PASS Razor compile: $file"
}
$provider.Dispose()

