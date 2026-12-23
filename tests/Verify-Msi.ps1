$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
$target=Join-Path $PWD ("build\extract-"+[guid]::NewGuid().ToString('N').Substring(0,6))
[void](New-Item -ItemType Directory -Path $target)
$pkg=(Resolve-Path 'dist\SideSignal-Companion-x64.msi').Path
$msi=Start-Process -FilePath "$env:WINDIR\System32\msiexec.exe" -ArgumentList ('/a "'+$pkg+'" /qn /norestart TARGETDIR="'+$target+'" /L*v "'+$target+'\extract.log"') -WindowStyle Hidden -Wait -PassThru
"Administrative extraction exit " + $msi.ExitCode
if($msi.ExitCode){Get-Content -LiteralPath "$target\extract.log" -Tail 16;throw 'Unable to extract MSI'}
foreach($original in @('build\SideSignal.exe','docs\Privacy.html','docs\Setup.html')){
 $item=Get-ChildItem -LiteralPath $target -File -Recurse -Filter (Split-Path $original -Leaf)
 if(!$item -or (Get-FileHash -LiteralPath $item.FullName).Hash -ne (Get-FileHash -LiteralPath $original).Hash){throw "Different $original"}
 Write-Output "Verified $original"
}
}finally{Pop-Location}
