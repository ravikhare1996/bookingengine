param([switch]$Apply)
$ErrorActionPreference='Stop'
if(-not $Apply) { throw 'Review this script and use -Apply to initialize missing profiles from the existing local Test configuration.' }
$backendRoot=Split-Path -Parent $PSScriptRoot
$options=@{}
$connectionText=$null
$passwordReference=$null
foreach($file in @('appsettings.json','appsettings.Development.json','appsettings.Local.json')) {
    $configPath=Join-Path $backendRoot ('WebApi\'+$file)
    if(-not(Test-Path -LiteralPath $configPath)) { continue }
    $config=[IO.File]::ReadAllText($configPath) | ConvertFrom-Json
    if($config.ConnectionStrings.ConnStr) { $connectionText=[string]$config.ConnectionStrings.ConnStr }
    foreach($sectionName in @('Credentials','Flight')) {
        $section=$config.Tbo.$sectionName
        if($section) {
            foreach($property in $section.PSObject.Properties) {
                if($property.Name -eq 'Password') {
                    if(-not[string]::IsNullOrWhiteSpace([string]$property.Value)) { $passwordReference='Tbo:'+$sectionName+':Password' }
                    continue
                }
                $options[$property.Name]=$property.Value
            }
        }
    }
}
if($env:ConnectionStrings__ConnStr) { $connectionText=$env:ConnectionStrings__ConnStr }
$allowedOptions=@('Environment','ClientId','UserName','EndUserIp','AuthenticateUrl','LogoutUrl','GetAgencyBalanceUrl',
    'BaseUrl','SearchUrl','FareRuleUrl','FareQuoteUrl','SsrUrl','BookUrl','TicketUrl','GetBookingDetailsUrl',
    'SendChangeRequestUrl','GetChangeRequestStatusUrl','GetCancellationChargesUrl','ReleasePnrUrl',
    'StandardTimeoutSeconds','SearchTimeoutSeconds','BookingTimeoutSeconds')
foreach($optionName in @($options.Keys)) { if($optionName -notin $allowedOptions) { $options.Remove($optionName) } }
if($options.Environment -and $options.Environment -ne 'Test') { throw 'This initializer only activates Test; the configured environment is different.' }
foreach($name in @('ClientId','UserName','EndUserIp','AuthenticateUrl','BaseUrl')) {
    if([string]::IsNullOrWhiteSpace([string]$options[$name])) { throw ('Existing local Test configuration is missing '+$name) }
}
if(-not$passwordReference) { throw 'Existing supplier password is missing. No profiles were created.' }
foreach($name in @('AuthenticateUrl','BaseUrl')) {
    $uri=New-Object Uri([string]$options[$name])
    if($uri.Host -notin @('api.tektravels.com','sharedapi.tektravels.com','apitest.tektravels.com')) {
        throw 'The existing configuration is not an approved Test host. No Live endpoint was inferred.'
    }
}
Add-Type -AssemblyName System.Data
$builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($connectionText)
if($builder.InitialCatalog -ne 'RAVI123') { throw 'Unexpected database. Initializer is scoped to RAVI123.' }
$builder['Connect Timeout']=15
$connection=New-Object System.Data.SqlClient.SqlConnection($builder.ConnectionString)
try {
    $connection.Open()
    $command=$connection.CreateCommand()
    $command.CommandText=@'
SET XACT_ABORT ON; BEGIN TRANSACTION;
IF NOT EXISTS(SELECT 1 FROM dbo.FlightSupplierProfiles WITH(UPDLOCK,HOLDLOCK) WHERE Environment='Test')
INSERT dbo.FlightSupplierProfiles(Environment,Version,OptionsJson,PasswordSecretName,IsEnabled)
VALUES('Test',1,@options,@passwordReference,1);
IF NOT EXISTS(SELECT 1 FROM dbo.FlightSupplierProfiles WHERE Environment='Live')
INSERT dbo.FlightSupplierProfiles(Environment,Version,OptionsJson,PasswordSecretName,IsEnabled)
VALUES('Live',1,N'{"ClientId":"","UserName":"","EndUserIp":"","AuthenticateUrl":"","BaseUrl":""}',N'Tbo:FlightSecrets:LivePassword',0);
COMMIT;
SELECT Environment,Version,IsEnabled FROM dbo.FlightSupplierProfiles ORDER BY Environment;
'@
    [void]$command.Parameters.AddWithValue('@options',($options | ConvertTo-Json -Depth 10 -Compress))
    [void]$command.Parameters.AddWithValue('@passwordReference',$passwordReference)
    $reader=$command.ExecuteReader()
    while($reader.Read()) { Write-Output ('Profile '+$reader.GetString(0)+': version='+$reader.GetInt32(1)+'; enabled='+$reader.GetBoolean(2)) }
    $reader.Close()
    Write-Output 'Existing profiles were not overwritten. Test uses the existing server secret reference; Live remains disabled until confirmed configuration is supplied.'
} finally { $connection.Dispose() }
