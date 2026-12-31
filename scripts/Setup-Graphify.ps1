$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$tools = Join-Path $root '.graphify-tools'
$venv = Join-Path $tools 'venv'
New-Item -ItemType Directory -Force $tools | Out-Null

$uv = Get-ChildItem $tools -Filter uv.exe -Recurse -File | Select-Object -First 1
if (-not $uv) {
    $installedUv = Get-Command uv -ErrorAction SilentlyContinue
    if ($installedUv) {
        $uv = Get-Item $installedUv.Source
    } else {
        $archive = Join-Path $tools 'uv-x86_64-pc-windows-msvc.zip'
        if (-not (Test-Path $archive)) {
            gh release download 0.14.0 --repo astral-sh/uv --pattern 'uv-x86_64-pc-windows-msvc.zip' --dir $tools
            if ($LASTEXITCODE -ne 0) { throw 'Cannot download uv.' }
        }
        Expand-Archive -LiteralPath $archive -DestinationPath $tools -Force
        $uv = Get-ChildItem $tools -Filter uv.exe -Recurse -File | Select-Object -First 1
    }
}

$env:UV_PYTHON_INSTALL_DIR = Join-Path $tools 'python'
$env:UV_PYTHON_BIN_DIR = Join-Path $tools 'bin'
$env:UV_CACHE_DIR = Join-Path $tools 'cache'
$env:PYTHONUTF8 = '1'
$env:GRAPHIFY_MAX_WORKERS = '2'

& $uv.FullName python install 3.12
if ($LASTEXITCODE -ne 0) { throw 'Python installation failed.' }
if (-not (Test-Path (Join-Path $venv 'Scripts/python.exe'))) {
    & $uv.FullName venv --python 3.12 $venv
    if ($LASTEXITCODE -ne 0) { throw 'Virtual environment creation failed.' }
}

& $uv.FullName pip install --python (Join-Path $venv 'Scripts/python.exe') 'graphifyy[sql]==0.9.139' 'tiktoken==0.14.0'
if ($LASTEXITCODE -ne 0) { throw 'Graphify installation failed.' }

$graphify = Join-Path $venv 'Scripts/graphify.exe'
$package = Join-Path $venv 'Lib/site-packages/graphify'
$skill = Join-Path $root '.codex/skills/graphify'
New-Item -ItemType Directory -Force (Join-Path $skill 'references') | Out-Null
Copy-Item (Join-Path $package 'skill-codex.md') (Join-Path $skill 'SKILL.md') -Force
Copy-Item (Join-Path $package 'skills/codex/references/*') (Join-Path $skill 'references') -Force

Push-Location $root
try {
    if (Test-Path 'graphify-out/graph.json') {
        & $graphify update .
    } else {
        & $graphify extract . --code-only --max-workers 2
    }
    if ($LASTEXITCODE -ne 0) { throw 'Graphify extraction failed.' }
    & $graphify cluster-only . --no-label
    if ($LASTEXITCODE -ne 0) { throw 'Graphify clustering failed.' }
    $hadAttributes = Test-Path '.gitattributes'
    & $graphify hook install
    if ($LASTEXITCODE -ne 0) { throw 'Graphify hook installation failed.' }
    # The vendor's interpreter pin can be empty when a Windows repository path
    # contains spaces and non-ASCII characters. Hooks change to the repo root
    # before probing, so use a portable relative interpreter path instead.
    $hooksPath = git rev-parse --git-path hooks
    foreach ($hookName in 'post-commit', 'post-checkout', 'post-merge', 'post-rewrite') {
        $hookPath = Join-Path $hooksPath $hookName
        if (Test-Path $hookPath) {
            $hookText = Get-Content -LiteralPath $hookPath -Raw
            if ($hookText -match '(?m)^_PINNED=.*$') {
                $updated = $hookText -replace '(?m)^_PINNED=[^\r\n]*', "_PINNED='./.graphify-tools/venv/Scripts/python.exe'"
                $updated = $updated -replace '(?m)^export PYTHONHASHSEED=0\r?$', "export PYTHONHASHSEED=0`nexport PYTHONUTF8=1"
                [IO.File]::WriteAllText((Resolve-Path $hookPath).Path, ($updated -replace "`r`n", "`n"))
            }
        }
    }
    if (-not $hadAttributes -and (Test-Path '.gitattributes') -and
        (Get-Content '.gitattributes' -Raw).Trim() -eq 'graphify-out/graph.json merge=graphify') {
        Remove-Item -LiteralPath '.gitattributes'
    }
    & $graphify hook status
    if ($LASTEXITCODE -ne 0) { throw 'Graphify hook status failed.' }
} finally {
    Pop-Location
}
