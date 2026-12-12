param([string]$OutputDirectory = (Join-Path ([System.IO.Path]::GetTempPath()) 'Ravenfall-Compile'))
$ErrorActionPreference = 'Stop'
$assetRoot = Split-Path $PSScriptRoot -Parent
$repository = Split-Path (Split-Path $assetRoot -Parent) -Parent
[xml]$project = Get-Content (Join-Path $repository 'Assembly-CSharp.csproj') -Raw
$dotnet = (Get-Command dotnet -ErrorAction Stop).Source
$sdkEntry = & $dotnet --list-sdks | Select-Object -Last 1
if ($sdkEntry -notmatch '^([^ ]+) \[(.+)\]$') { throw 'Cannot locate .NET SDK.' }
$csc = Join-Path $Matches[2] "$($Matches[1])/Roslyn/bincore/csc.dll"
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$argsList = @('/nologo', '/nostdlib+', '/target:library', '/langversion:9.0', '/nowarn:0649', ('/out:"{0}"' -f (Join-Path $OutputDirectory 'Ravenfall.Refactored.dll')))
foreach ($reference in $project.SelectNodes('//HintPath'))
{
    $referencePath = $reference.InnerText
    if (![System.IO.Path]::IsPathRooted($referencePath)) { $referencePath = Join-Path $repository $referencePath }
    if (Test-Path -LiteralPath $referencePath) { $argsList += '/reference:"{0}"' -f $referencePath }
}
$argsList += Get-ChildItem (Join-Path $assetRoot 'Scripts'), (Join-Path $assetRoot 'ScriptableObject') -Recurse -Filter '*.cs' | ForEach-Object { '"{0}"' -f $_.FullName }
$responseFile = Join-Path $OutputDirectory 'compile.rsp'
$argsList | Set-Content -LiteralPath $responseFile -Encoding utf8
& $dotnet $csc "@$responseFile"
if ($LASTEXITCODE -ne 0) { throw 'Unity reference compilation failed.' }
Write-Output 'PASS: all project scripts compile against the installed Unity references.'
