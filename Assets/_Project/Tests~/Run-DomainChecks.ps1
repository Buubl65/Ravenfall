param([string]$OutputDirectory = (Join-Path ([System.IO.Path]::GetTempPath()) 'Ravenfall-DomainChecks'))
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$dotnet = (Get-Command dotnet -ErrorAction Stop).Source
$sdkEntry = & $dotnet --list-sdks | Select-Object -Last 1
if ($sdkEntry -notmatch '^([^ ]+) \[(.+)\]$') { throw 'Cannot locate .NET SDK.' }
$sdkVersion = $Matches[1]
$dotnetRoot = Split-Path $Matches[2] -Parent
$csc = Join-Path $dotnetRoot "sdk/$sdkVersion/Roslyn/bincore/csc.dll"
$refPack = Get-ChildItem (Join-Path $dotnetRoot 'packs/Microsoft.NETCore.App.Ref') -Directory | Sort-Object { [version]$_.Name } | Select-Object -Last 1
$refFolder = Get-ChildItem (Join-Path $refPack.FullName 'ref') -Directory | Select-Object -First 1
$runtime = & $dotnet --list-runtimes | Where-Object { $_ -like 'Microsoft.NETCore.App *' } | Select-Object -Last 1
$runtimeVersion = ($runtime -split ' ')[1]
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$assembly = Join-Path $OutputDirectory 'DomainChecks.dll'
$arguments = @('/nologo', '/target:exe', '/langversion:9.0', ('/out:"{0}"' -f $assembly))
$arguments += Get-ChildItem $refFolder.FullName -Filter '*.dll' | ForEach-Object { '/reference:"{0}"' -f $_.FullName }
$sources = @('Scripts/MainCharacterScript/Inventory/Inventory.cs', 'Scripts/MainCharacterScript/Inventory/DocumentLog.cs', 'Scripts/Interface/IItemInventory.cs', 'Scripts/Puzzle/SequenceMatcher.cs', 'Scripts/System/GamePause.cs', 'Tests~/TestDoubles.cs', 'Tests~/DomainChecks.cs')
$arguments += $sources | ForEach-Object { '"{0}"' -f (Join-Path $projectRoot $_) }
$responseFile = Join-Path $OutputDirectory 'tests.rsp'
$arguments | Set-Content -LiteralPath $responseFile -Encoding utf8
& $dotnet $csc "@$responseFile"
if ($LASTEXITCODE -ne 0) { throw 'Domain test compilation failed.' }
@{ runtimeOptions = @{ tfm = $refFolder.Name; framework = @{ name = 'Microsoft.NETCore.App'; version = $runtimeVersion } } } | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $OutputDirectory 'DomainChecks.runtimeconfig.json')
& $dotnet $assembly
if ($LASTEXITCODE -ne 0) { throw 'Domain checks failed.' }
