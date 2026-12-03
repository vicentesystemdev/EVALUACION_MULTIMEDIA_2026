param([switch]$Editor)
$ErrorActionPreference='Stop'
$taskRoot=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Set-Location -LiteralPath $taskRoot
$taskUnity='C:\Program Files\Unity\Hub\Editor\6000.3.16f1\Editor\Data'
$taskOut=Join-Path $taskRoot 'Logs/V2Compile'
New-Item -ItemType Directory -Path $taskOut -Force | Out-Null
$taskAssembly=if($Editor){'Assembly-CSharp-Editor'}else{'Assembly-CSharp'}
$taskRsp=Get-ChildItem Library/Bee/artifacts -Recurse -Filter "$taskAssembly.rsp" | Where-Object { (Get-Content -LiteralPath $_.FullName -Raw) -match '(?m)^-define:.*\bUNITY_EDITOR\b' } | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if(!$taskRsp){throw 'Falta respuesta del compilador Unity; abrir/importar el proyecto primero.'}
$taskLines=Get-Content -LiteralPath $taskRsp.FullName | Where-Object { $_ -notmatch '^(-out:|-refout:|-analyzer:|-additionalfile:)' -and $_ -notmatch '^"?(Assets/.*\.cs)"?$' }
$taskLines+=('-out:"'+(Join-Path $taskOut "$taskAssembly.dll")+'"')
if($Editor){$taskSources=Get-ChildItem Assets/CampusGlitch/Editor -Recurse -Filter *.cs}
else{$taskSources=Get-ChildItem Assets -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '[\\/]Editor[\\/]' }}
foreach($taskSource in $taskSources){$taskLines+='"'+$taskSource.FullName+'"'}
if($Editor){$taskLines=$taskLines | ForEach-Object { $_ -replace '^-r:"?Library/Bee/artifacts/[^/]+/Assembly-CSharp\.ref\.dll"?$',('-r:"'+(Join-Path $taskOut 'Assembly-CSharp.dll')+'"') }}
$taskTarget=Join-Path $taskOut "$taskAssembly.rsp"
[System.IO.File]::WriteAllLines($taskTarget,[string[]]$taskLines)
& "$taskUnity/NetCoreRuntime/dotnet.exe" "$taskUnity/DotNetSdkRoslyn/csc.dll" "@$taskTarget"
exit $LASTEXITCODE
