[CmdletBinding()]
param([string]$WixTools="$PSScriptRoot\.tools\wix\tools", [switch]$ExeOnly)
$ErrorActionPreference='Stop'
function Assert-Step([string]$name){
    if($LASTEXITCODE -ne 0){throw "$name failed ($LASTEXITCODE)"}
}
Push-Location $PSScriptRoot
try{
    $version=(Get-Content -Raw VERSION).Trim()
    if($version -notmatch '^\d+\.\d+\.\d+$'){throw 'Check VERSION'}
    foreach($dir in 'build','dist'){[void][IO.Directory]::CreateDirectory("$PSScriptRoot\$dir")}
    $csc="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    $flags=@('/nologo','/codepage:65001','/optimize+','/platform:x64','/r:System.Web.Extensions.dll','/r:System.Windows.Forms.dll','/r:System.Drawing.dll','/r:Microsoft.CSharp.dll','/resource:docs\Setup.html,Setup.html','/resource:docs\Privacy.html,Privacy.html')
    & $csc @flags /target:winexe /win32icon:companion\AgentWatch.ico /out:build\AgentWatch.exe companion\*.cs
    Assert-Step 'Companion build'
    if((Get-Item build\AgentWatch.exe).VersionInfo.FileVersion -ne "$version.0"){throw 'Version mismatch'}
    & $csc @flags /target:exe /main:Probe /out:build\Probe.exe companion\*.cs tests\Probe.cs
    Assert-Step 'Test runner build'
    & node.exe --no-warnings tests\check-data.cjs
    Assert-Step 'Synthetic activity tests'
    & $csc @flags /target:exe /main:FormPreview /win32icon:companion\AgentWatch.ico /out:build\FormPreview.exe companion\*.cs tests\FormPreview.cs
    Assert-Step 'Settings test build'
    & .\build\FormPreview.exe
    Assert-Step 'Settings tests'
    Copy-Item -LiteralPath build\AgentWatch.exe -Destination dist\AgentWatch.exe -Force
    $files=@('dist\AgentWatch.exe')
    if(!$ExeOnly){
        if(([xml](Get-Content installer\AgentWatch.wxs -Raw)).Wix.Product.Version -ne $version){throw 'MSI version mismatch'}
        & "$WixTools\candle.exe" -nologo -arch x64 -ext "$WixTools\WixUIExtension.dll" -out build\AgentWatch.wixobj installer\AgentWatch.wxs
        Assert-Step 'Installer compiler'
        & "$WixTools\light.exe" -nologo -ext "$WixTools\WixUIExtension.dll" -cultures:en-us -out dist\AgentWatch-Companion-x64.msi -pdbout build\AgentWatch.wixpdb build\AgentWatch.wixobj
        Assert-Step 'Installer linker'
        & .\tests\Verify-Msi.ps1
        $files+='dist\AgentWatch-Companion-x64.msi'
    }
    Get-FileHash -Algorithm SHA256 -LiteralPath $files | ForEach-Object {
        $_.Hash.ToLowerInvariant()+'  '+(Split-Path $_.Path -Leaf)
    } | Set-Content -Encoding ascii -LiteralPath dist\SHA256SUMS.txt
    Write-Output "AgentWatch Companion $version compiled and tested. Binaries are unsigned."
}finally{Pop-Location}
