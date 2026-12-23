$ErrorActionPreference='Stop'
$project=Split-Path $PSScriptRoot -Parent
$folder=Join-Path $project '.tools'
$dest=Join-Path $folder 'wix'
if(Test-Path -LiteralPath "$dest\tools\light.exe"){Write-Output "WiX already present in $dest";return}
[void][IO.Directory]::CreateDirectory($folder)
$file=Join-Path $folder 'wix-3.14.1.zip'
Invoke-WebRequest -Uri 'https://api.nuget.org/v3-flatcontainer/wix/3.14.1/wix.3.14.1.nupkg' -OutFile $file
if((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne '15D50463C73DCE31FBEA5440AC33AF47E92D54D4188166D207E9E39577B8FE0F'){throw 'Unexpected WiX archive'}
Expand-Archive -LiteralPath $file -DestinationPath $dest
Write-Output "WiX 3.14.1 available in $dest"
