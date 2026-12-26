[CmdletBinding()]
param([switch]$Test, [string]$CacheFixture)
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { throw 'Requires .NET Framework 4.x on Windows x64.' }
$out = Join-Path $PSScriptRoot 'out'
[void][IO.Directory]::CreateDirectory($out)
$sources = Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' -File | Sort-Object Name | ForEach-Object { $_.FullName }
function Invoke-LocalBuild([string[]]$Options) {
    & $compiler /nologo /codepage:65001 /optimize+ /warnaserror+ /r:System.Windows.Forms.dll /r:System.Drawing.dll @Options @sources
    if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
}
$exe = Join-Path $out 'THX_Log_Fix.exe'
Invoke-LocalBuild @('/target:winexe', "/out:$exe")
$info = (Get-Item -LiteralPath $exe).VersionInfo
$label = $info.ProductVersion
if ($label -cne "v$($info.FileMajorPart).$($info.FileMinorPart)") {
    throw 'Product and file versions do not match.'
}
Write-Host "Razer THX Log Fix $label"
if ($Test) {
    $tests = @('BackupTests','LanguageTests')
    if ($CacheFixture) { $tests += 'CacheTest' }
    foreach ($name in $tests) {
        $testExe = Join-Path $out "$name.exe"
        $options = @('/target:exe', "/main:$name", "/out:$testExe", (Join-Path $PSScriptRoot "tests\$name.cs"))
        if ($name -eq 'CacheTest') { $options += (Join-Path $PSScriptRoot "tests\LanguageTests.cs") }
        Invoke-LocalBuild $options
        if ($name -eq 'CacheTest') { & $testExe $CacheFixture (Join-Path $out 'screenshots') } else { & $testExe }
        if ($LASTEXITCODE -ne 0) { throw "$name failed." }
    }
}
Get-FileHash -LiteralPath $exe -Algorithm SHA256
