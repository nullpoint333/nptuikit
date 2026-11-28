# 打包并投递 Npt.UiKit
#
#   powershell -ExecutionPolicy Bypass -File build\pack.ps1              # 只打包
#   powershell -ExecutionPolicy Bypass -File build\pack.ps1 -Version 0.2.0
#   powershell -ExecutionPolicy Bypass -File build\pack.ps1 -Push        # 打包并推到 Gitea（需要 token）
#
# 产物：
#   dist\Npt.UiKit.<version>.nupkg（+ .snupkg）
#   ..\..\nuget-local\Npt.UiKit.<version>.nupkg   两个仓库共用的本地包源

[CmdletBinding()]
param(
    [string]$Version,
    [switch]$Push,
    [switch]$NuGetOrg,
    [string]$Server = 'https://git.6704040.xyz:333',
    [string]$Owner = 'blacksnipe',
    [string]$Token = $env:GITEA_TOKEN
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src\NptUiKit\NptUiKit.csproj'
$outDir = Join-Path $root 'dist'
$localFeed = Resolve-Path (Join-Path $root '..\nuget-local') -ErrorAction SilentlyContinue
if (-not $localFeed) {
    $localFeed = Join-Path (Split-Path -Parent $root) 'nuget-local'
}

if (-not $Version) {
    # 不用 [xml] 解析：Windows PowerShell 5.1 会按 ANSI 读 UTF-8 的 csproj，中文注释会把标签吃掉
    $projectText = [System.IO.File]::ReadAllText($project)
    $match = [regex]::Match($projectText, '<Version>([^<]+)</Version>')
    $Version = $match.Groups[1].Value.Trim()
}

if ([string]::IsNullOrWhiteSpace($Version)) {
    throw '没有版本号：请用 -Version 指定，或在 csproj 里写 <Version>。'
}

Write-Host "打包 Npt.UiKit $Version" -ForegroundColor Cyan

New-Item -ItemType Directory -Force -Path $outDir, $localFeed | Out-Null

dotnet pack $project -c Release -p:Version=$Version -o $outDir --nologo
if ($LASTEXITCODE -ne 0) {
    throw "dotnet pack 失败（退出码 $LASTEXITCODE）"
}

$nupkg = Join-Path $outDir "Npt.UiKit.$Version.nupkg"
if (-not (Test-Path $nupkg)) {
    throw "没有找到产物：$nupkg"
}

Copy-Item $nupkg $localFeed -Force
$snupkg = Join-Path $outDir "Npt.UiKit.$Version.snupkg"
if (Test-Path $snupkg) {
    Copy-Item $snupkg $localFeed -Force
}

Write-Host "已投递到本地源：$localFeed" -ForegroundColor Green

if ($Push) {
    if (-not $Token) {
        throw '推送需要令牌：设置环境变量 GITEA_TOKEN，或传 -Token（Gitea → 设置 → 应用 → 生成，需 write:package）'
    }

    $source = "$Server/api/packages/$Owner/nuget/index.json"
    Write-Host "推送到 $source" -ForegroundColor Cyan

    dotnet nuget push $nupkg --source $source --api-key $Token --skip-duplicate --nologo
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet nuget push 失败（退出码 $LASTEXITCODE）"
    }

    Write-Host '推送完成' -ForegroundColor Green
}

if ($NuGetOrg) {
    $key = $env:NUGET_API_KEY
    if (-not $key) {
        throw '推送 nuget.org 需要 API Key：把 key 放进环境变量 NUGET_API_KEY（nuget.org → 账户 → API Keys，范围 Push new packages）'
    }

    # 本机 api.nuget.org 可能被代理劫持，官方也支持从 v2 端点推送
    foreach ($src in @('https://api.nuget.org/v3/index.json', 'https://www.nuget.org/api/v2/package')) {
        Write-Host "推送到 $src" -ForegroundColor Cyan
        dotnet nuget push $nupkg --source $src --api-key $key --skip-duplicate --nologo

        if ($LASTEXITCODE -eq 0) {
            Write-Host "推送成功：$src" -ForegroundColor Green
            break
        }

        Write-Warning "推送失败（退出码 $LASTEXITCODE），换下一个端点重试"
    }
}

Write-Host "`n产物：$nupkg"
