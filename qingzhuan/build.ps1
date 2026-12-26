param([string]$FFmpegPath)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$out = New-Item -ItemType Directory -Force -Path dist
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $csc /nologo /target:winexe /win32icon:Flow.ico /out:dist\轻转.exe Flow.cs
if ($LASTEXITCODE) { throw '编译失败' }
Copy-Item Flow.ico,使用说明.txt -Destination $out.FullName
if ($FFmpegPath) {
    Copy-Item -LiteralPath $FFmpegPath -Destination dist\ffmpeg.exe
}
if (!(Test-Path dist\ffmpeg.exe)) {
    Write-Warning '运行前请将 ffmpeg.exe 放入 dist 文件夹。'
}
