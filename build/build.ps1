$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$dist = Join-Path $root 'dist'

if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }

# 1. Les tests d'abord : un build qui casse une règle ne doit pas produire de ressource
dotnet test (Join-Path $root 'Afov.Metabolism.slnx') -c Release
if ($LASTEXITCODE -ne 0) { throw 'Tests failed' }

# 2. Les DLL serveur et client
dotnet publish (Join-Path $root 'src/Afov.Metabolism.Server') -c Release -o (Join-Path $dist 'server')
dotnet publish (Join-Path $root 'src/Afov.Metabolism.Client') -c Release -o (Join-Path $dist 'client')
if ($LASTEXITCODE -ne 0) { throw 'Publish failed' }

# 3. L'UI
npm --prefix (Join-Path $root 'ui') ci
npm --prefix (Join-Path $root 'ui') run build
if ($LASTEXITCODE -ne 0) { throw 'UI build failed' }
Copy-Item (Join-Path $root 'ui/dist') (Join-Path $dist 'ui') -Recurse

# 4. Config et manifeste
Copy-Item (Join-Path $root 'config') (Join-Path $dist 'config') -Recurse
Copy-Item (Join-Path $root 'fxmanifest.lua') $dist

Write-Host "Resource built in $dist"