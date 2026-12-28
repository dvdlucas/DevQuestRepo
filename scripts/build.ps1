param([switch]$Install)
$ErrorActionPreference = 'Stop'
Push-Location "$PSScriptRoot/.."
try {
    Push-Location src/frontend
    try {
        if ($Install -or !(Test-Path node_modules/.bin/ng.cmd)) {
            npm.cmd ci
            if ($LASTEXITCODE) { throw 'Falha no npm ci' }
        }
        npm.cmd run build
        if ($LASTEXITCODE) { throw 'Falha no Angular' }
    } finally { Pop-Location }

    dotnet publish src/backend/API/DevQuest.API -c Release -o artifacts/app
    if ($LASTEXITCODE) { throw 'Falha na publicação local da API' }
    New-Item -ItemType Directory -Force artifacts/app/wwwroot | Out-Null
    Copy-Item src/frontend/dist/devquest/browser/* artifacts/app/wwwroot -Recurse -Force
} finally { Pop-Location }
