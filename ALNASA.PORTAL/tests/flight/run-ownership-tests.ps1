$ErrorActionPreference = 'Stop'
$projectRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$testOutput = Join-Path $projectRoot 'tmp/flight-ownership-tests'
New-Item -ItemType Directory -Path $testOutput -Force | Out-Null
$ledgerPath = Join-Path $testOutput 'ledger'
New-Item -ItemType Directory -Path $ledgerPath -Force | Out-Null
$compilerPath = 'C:/Program Files/Microsoft Visual Studio/2022/Community/MSBuild/Current/Bin/Roslyn/csc.exe'
if (-not (Test-Path -LiteralPath $compilerPath)) { throw 'Set compilerPath to the installed .NET Framework C# compiler.' }
$jsonLibrary = Join-Path $projectRoot 'ALNASA.PORTAL.UI/bin/Newtonsoft.Json.dll'
if (-not (Test-Path -LiteralPath $jsonLibrary)) { throw 'Build the MVC UI project first.' }
Copy-Item -LiteralPath $jsonLibrary -Destination (Join-Path $testOutput 'Newtonsoft.Json.dll') -Force
$executable = Join-Path $testOutput 'FlightOwnershipStoreTests.exe'
$escapedLedger = [System.Security.SecurityElement]::Escape($ledgerPath)
Set-Content -LiteralPath ($executable + '.config') -Encoding UTF8 -Value ('<configuration><appSettings><add key="FlightOwnershipPath" value="' + $escapedLedger + '" /></appSettings></configuration>')
& $compilerPath /nologo ('/out:' + $executable) /r:System.Web.dll /r:System.Configuration.dll ('/r:' + $jsonLibrary) (Join-Path $projectRoot 'ALNASA.PORTAL.UI/Models/FlightOwnershipStore.cs') (Join-Path $PSScriptRoot 'FlightOwnershipStoreTests.cs')
if ($LASTEXITCODE -ne 0) { throw 'Ownership tests did not compile.' }
& $executable
if ($LASTEXITCODE -ne 0) { throw 'Ownership tests failed.' }
