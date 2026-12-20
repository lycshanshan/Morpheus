#requires -Version 5.1
[CmdletBinding(DefaultParameterSetName = 'Publish')]
param(
    [Parameter(ParameterSetName = 'Check', Mandatory)]
    [switch]$Check,
    [Parameter(ParameterSetName = 'Status', Mandatory)]
    [switch]$Status
)
$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot 'src'
$build = Join-Path $PSScriptRoot 'artifacts/Morpheus'
$tools = Join-Path $PSScriptRoot 'artifacts/ModUploader'
$workspace = Join-Path $PSScriptRoot 'artifacts/workshop'
$content = Join-Path $workspace 'content'
$files = 'Morpheus.json', 'Morpheus.dll', 'Morpheus.pck'

function Get-MorpheusBuildIssue {
    foreach ($name in $files) {
        if (!(Test-Path -LiteralPath "$build/$name" -PathType Leaf)) { return "缺少 $name" }
        if ((Get-Item -LiteralPath "$build/$name").Length -eq 0) { return "$name 为空" }
    }
    $dll = Get-Item -LiteralPath "$build/Morpheus.dll"
    $pack = Get-Item -LiteralPath "$build/Morpheus.pck"
    $version = $dll.VersionInfo.ProductVersion -split '\+' | Select-Object -First 1
    if ($version -ne $manifest.version) { return "DLL 版本 $version，源码版本 $($manifest.version)" }
    if ([IO.File]::ReadAllText("$src/Morpheus.json") -cne [IO.File]::ReadAllText("$build/Morpheus.json")) {
        return '构建包中的 Morpheus.json 与源码不一致'
    }

    # Godot 导出与 .NET 编译各自保留时间戳，同版本修改也需重新打包。
    $code = Get-ChildItem -LiteralPath "$src/Code" -Recurse -File -Filter '*.cs'
    $project = Get-ChildItem -LiteralPath $src -File | Where-Object Extension -in '.csproj', '.props'
    $newer = ($code + $project) | Where-Object LastWriteTimeUtc -gt $dll.LastWriteTimeUtc | Select-Object -First 1
    if ($newer) { return "$($newer.Name) 比 DLL 更新" }
    $assets = Get-ChildItem -LiteralPath "$src/Morpheus", "$src/images" -File -Recurse
    $settings = Get-Item -LiteralPath "$src/project.godot", "$src/export_presets.cfg"
    $newer = ($assets + $settings) | Where-Object LastWriteTimeUtc -gt $pack.LastWriteTimeUtc | Select-Object -First 1
    if ($newer) { return "$($newer.Name) 比资源包更新" }
}

function Assert-WorkshopImage([IO.FileInfo]$File) {
    if ($File.Length -ge 1000000) { throw "$($File.Name) 必须小于 1 MB。" }
    $image = [System.Drawing.Image]::FromFile($File.FullName)
    try {
        $format = switch ($File.Extension) {
            '.png' { [System.Drawing.Imaging.ImageFormat]::Png }
            '.jpg' { [System.Drawing.Imaging.ImageFormat]::Jpeg }
            '.jpeg' { [System.Drawing.Imaging.ImageFormat]::Jpeg }
        }
        if (!$format -or $image.RawFormat.Guid -ne $format.Guid) { throw "请检查图片格式 $($File.Name)" }
        Write-Host "$($File.Name)  $($image.Width)×$($image.Height)  $($File.Length) 字节"
    } finally {
        $image.Dispose()
    }
}

function Assert-MorpheusWorkshop {
    if (Test-Path -LiteralPath $content) { throw "临时目录已存在，请先检查并移走 $content" }
    $config = Get-Content -Raw -Encoding UTF8 -LiteralPath "$workspace/workshop.json" | ConvertFrom-Json
    if ([string]::IsNullOrWhiteSpace($config.title)) { throw '请填写工坊标题。' }
    if ($config.visibility -cnotin 'private', 'public', 'unlisted', 'friends_only') { throw '请检查 visibility。' }
    if ($config.dependencies -isnot [array] -or 3747602295L -notin $config.dependencies) {
        throw 'dependencies 中缺少 RitsuLib 的工坊编号 3747602295。'
    }
    foreach ($id in $config.dependencies) {
        if (($id -isnot [int] -and $id -isnot [long]) -or $id -le 0) { throw 'dependencies 请使用正整数工坊编号。' }
    }
    $description = Get-Content -Raw -Encoding UTF8 -LiteralPath "$workspace/description.txt"
    if ([string]::IsNullOrWhiteSpace($description)) { throw '请填写 description.txt。' }
    Write-Host "$($config.title)  $($manifest.version)  $($config.visibility)"
    Write-Host "更新说明  $($config.changeNote)"
    Add-Type -AssemblyName System.Drawing
    Assert-WorkshopImage (Get-Item -LiteralPath "$workspace/image.png")
    if (Test-Path -LiteralPath "$workspace/previews") {
        $previews = @(Get-ChildItem -LiteralPath "$workspace/previews" -File -Force)
        if (!$previews.Count) { throw '空的 previews 会清空线上轮播图。请放入图片，或移走该目录以保留线上图片。' }
        foreach ($preview in $previews) { Assert-WorkshopImage $preview }
    }
}

function Invoke-MorpheusUploader([string]$Action) {
    Push-Location -LiteralPath $tools
    try {
        & "$tools/ModUploader.exe" $Action -w $workspace
    } finally {
        Pop-Location
    }
}

foreach ($file in 'ModUploader.exe', 'steam_api64.dll', 'steam_appid.txt') {
    if (!(Test-Path -LiteralPath "$tools/$file" -PathType Leaf)) { throw "请将官方发布工具解压到 $tools，缺少 $file" }
}
if ((Get-Content -Raw -LiteralPath "$tools/steam_appid.txt").Trim() -ne '2868840') {
    throw '上传工具的 Steam 应用编号与《杀戮尖塔 2》不符。'
}
$idFile = Join-Path $workspace 'mod_id.txt'
$hasRecord = Test-Path -LiteralPath "$workspace/uploaded_content.txt" -PathType Leaf
if (Test-Path -LiteralPath $idFile) {
    $itemId = (Get-Content -Raw -LiteralPath $idFile).Trim()
    if ($itemId -notmatch '^[1-9][0-9]*$') { throw 'mod_id.txt 应只包含工坊物品编号。' }
    Write-Host "工坊物品 $itemId"
} elseif ($hasRecord) {
    throw '已找到上传记录，请恢复 mod_id.txt 以免重复创建物品。'
} else {
    Write-Host '首次发布将创建新的工坊物品。'
}
if ($PSCmdlet.ParameterSetName -eq 'Status') {
    if (!$hasRecord) { throw '没有上次上传记录 uploaded_content.txt。' }
    Invoke-MorpheusUploader 'status'
    exit $LASTEXITCODE
}

$manifest = Get-Content -Raw -Encoding UTF8 -LiteralPath "$src/Morpheus.json" | ConvertFrom-Json
$projectVersion = ([xml](Get-Content -Raw -Encoding UTF8 -LiteralPath "$src/Morpheus.csproj")).Project.PropertyGroup.Version
if (!$manifest.version -or $manifest.version -ne $projectVersion) { throw '请统一 Morpheus.json 与 Morpheus.csproj 的版本号。' }
$issue = Get-MorpheusBuildIssue
if ($issue) {
    if ($PSCmdlet.ParameterSetName -eq 'Check') { throw "$issue。请先运行 .\build.ps1。" }
    if ((Read-Host "$issue。是否运行 build.ps1 并在检查通过后发布？[y/n]") -ne 'y') { return }
    & "$PSScriptRoot/build.ps1"
    $issue = Get-MorpheusBuildIssue
    if ($issue) { throw "构建后检查失败，$issue。" }
}
Assert-MorpheusWorkshop
if ($PSCmdlet.ParameterSetName -eq 'Check') {
    Write-Host '本地发布检查通过，未调用上传工具。'
    return
}

# 首发与更新使用同一工作区，上传器生成的物品编号和审核记录保留在 content 外。
New-Item -ItemType Directory -Path $content | Out-Null
try {
    foreach ($name in $files) { Copy-Item -LiteralPath "$build/$name" -Destination $content }
    Invoke-MorpheusUploader 'upload'
    if ($LASTEXITCODE) { throw "上传工具返回 $LASTEXITCODE，请查看 $tools/mod-uploader.log。首次上传失败时，重试前请核对工坊是否已创建物品。" }
    Write-Host "工坊页面 https://steamcommunity.com/sharedfiles/filedetails/?id=$((Get-Content -Raw -LiteralPath $idFile).Trim())"
} finally {
    foreach ($name in $files) {
        if (Test-Path -LiteralPath "$content/$name" -PathType Leaf) { Remove-Item -LiteralPath "$content/$name" }
    }
    [IO.Directory]::Delete($content)
}
