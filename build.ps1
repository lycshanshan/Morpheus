[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'

$src = Join-Path $PSScriptRoot 'src'
$local = [xml](Get-Content -Raw -LiteralPath (Join-Path $src 'local.props'))
$godot = $local.Project.PropertyGroup.GodotExe

$spineDll = 'libspine_godot.windows.editor.x86_64.dll'
$editor = Join-Path $src 'SpineEditor'
$spineTarget = Join-Path $editor $spineDll
if (!(Test-Path -LiteralPath $spineTarget -PathType Leaf)) {
    $spineSource = ([string]$local.Project.PropertyGroup.SpineEditorDll).Trim()
    if ($spineSource -and (Test-Path -LiteralPath $spineSource -PathType Container)) {
        $spineSource = Join-Path $spineSource $spineDll
    }
    if (!$spineSource -or !(Test-Path -LiteralPath $spineSource -PathType Leaf)) {
        throw "未找到 Spine 4.2 编辑器扩展 $spineDll。请按 README 的「从源码构建」下载扩展，将 DLL 放入 src/SpineEditor/，或在 src/local.props 的 SpineEditorDll 中指定其所在目录。"
    }
    New-Item -ItemType Directory -Path $editor -Force | Out-Null
    Copy-Item -LiteralPath $spineSource -Destination $spineTarget
}

$manifest = Get-Content -Raw -LiteralPath "$src/Morpheus.json" | ConvertFrom-Json
$folder = Join-Path $PSScriptRoot 'artifacts/Morpheus'
New-Item -ItemType Directory -Path $folder -Force | Out-Null

dotnet build "$src/Morpheus.csproj" -c Release -p:NuGetAudit=false
if ($LASTEXITCODE) { throw 'Morpheus 编译失败。' }

function Invoke-MorpheusExport([string]$Options, [string]$Stage) {
    $log = Join-Path $PSScriptRoot "artifacts/$Stage.log"
    $arguments = "--headless --path `"$src`" --log-file `"$log`" $Options"
    $proc = Start-Process -FilePath $godot -ArgumentList $arguments -WindowStyle Hidden -Wait -PassThru
    if ($proc.ExitCode -ne 0 -or (Select-String -LiteralPath $log -Pattern 'ERROR:' -Quiet)) {
        Get-Content -LiteralPath $log -Tail 35 | Out-Host
        throw "Godot 资源处理失败，详见 $log"
    }
}

$extension = Join-Path $editor 'spine.gdextension'
$extensionList = Join-Path $src '.godot/extension_list.cfg'
$spineEntry = 'res://SpineEditor/spine.gdextension'
# 卡图单独使用有损纹理压缩。首次导入前写入参数，避免 Godot 将 JPG 解码后再无损打包。
foreach ($card in Get-ChildItem -LiteralPath "$src/Morpheus/images/cards" -Filter '*.jpg' -File) {
    $settings = $card.FullName + '.import'
    if ((Test-Path -LiteralPath $settings) -and
        (Select-String -LiteralPath $settings -Pattern '^compress/mode=1$' -Quiet)) { continue }
    Set-Content -LiteralPath $settings -Encoding ascii -Value @'
[remap]
importer="texture"
type="CompressedTexture2D"

[params]
compress/mode=1
compress/lossy_quality=0.9
'@
}

# 图集依赖已导入的贴图。新增模型时也要暂时停用缓存中的编辑器扩展。
$actors = 'battle', 'base', 'kalton'
if ($actors | Where-Object { !(Test-Path -Path "$src/.godot/imported/$_.png-*.ctex") }) {
    $ignore = Join-Path $editor '.gdignore'
    New-Item -ItemType File -Path $ignore | Out-Null
    try {
        if (Test-Path -LiteralPath $extensionList) {
            $entries = @(Get-Content -LiteralPath $extensionList | Where-Object { $_ -ne $spineEntry })
            Set-Content -LiteralPath $extensionList -Value $entries
        }
        Invoke-MorpheusExport '--import' 'textures'
    } finally {
        Remove-Item -LiteralPath $ignore
    }
}
if (!(Test-Path -LiteralPath $extension)) {
    Set-Content -LiteralPath $extension -Value @"
[configuration]
entry_symbol = "spine_godot_library_init"
compatibility_minimum = "4.1"
[libraries]
windows.editor.x86_64 = "$spineDll"
"@
}
# 首次扫描骨骼前加载编辑器扩展，确保图集与骨骼导入器已经注册。
if (!(Test-Path -LiteralPath $extensionList)) {
    New-Item -ItemType Directory -Path (Split-Path -Parent $extensionList) -Force | Out-Null
    Set-Content -LiteralPath $extensionList -Value $spineEntry -Encoding ascii
} elseif ($spineEntry -notin (Get-Content -LiteralPath $extensionList)) {
    Add-Content -LiteralPath $extensionList -Value $spineEntry
}

Invoke-MorpheusExport '--import' 'import'
foreach ($actor in $actors) {
    foreach ($format in 'spine-json', 'atlas') {
        if (!(Test-Path -LiteralPath "$src/Morpheus/spine/$actor.$format.import")) {
            throw "Spine 资源未导入：$actor.$format"
        }
    }
}
Invoke-MorpheusExport "--export-pack `"Windows Desktop`" `"$folder/Morpheus.pck`"" 'export'
if ((Get-Item -LiteralPath "$folder/Morpheus.pck").Length -eq 0) { throw '资源包为空。' }
Copy-Item -LiteralPath "$src/.godot/mono/temp/bin/Release/Morpheus.dll", "$src/Morpheus.json" -Destination $folder
$zip = Join-Path $PSScriptRoot "artifacts/Morpheus-$($manifest.version)-sts2-$($manifest.min_game_version).zip"
Compress-Archive -LiteralPath $folder -DestinationPath $zip -Force
Get-Item -LiteralPath $zip | Select-Object FullName, Length
