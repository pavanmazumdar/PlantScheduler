<#
Start both backend (ASP.NET Core API) and frontend (React) for local development.

Usage (from repository root in PowerShell):
    .\start-dev.ps1

What it does:
- Sets ASPNETCORE_ENVIRONMENT=Development and PLANTSCHEDULER_USE_INMEMORY=true so the app uses the in-memory Cosmos client.
- Sets ASPNETCORE_URLS to ensure the API listens on https://localhost:5001 (the React proxy expects this).
- Launches two new PowerShell windows, one running the API and one running the UI (npm start).

Requires: PowerShell on Windows, .NET SDK, Node.js + npm.
#>

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition

# Project paths (relative to repo root)
$apiProj = Join-Path $scriptDir 'PlantSchedulerAPI\PlantSchedulerAPI.csproj'
$uiDir = Join-Path $scriptDir 'plantschedulerui'

Write-Host "Starting dev environment..."

# Environment variables for dev
$envVars = @{
    'ASPNETCORE_ENVIRONMENT' = 'Development'
    # Use the JSON file-backed store by default for local development so data persists across restarts.
    'PLANTSCHEDULER_USE_FILESTORE' = 'true'
    'PLANTSCHEDULER_USE_INMEMORY' = 'false'
    'ASPNETCORE_URLS' = 'https://localhost:5001'
}

# Helper to build env string for the child process
function Get-EnvAssignmentString($envHash) {
    $pairs = @()
    foreach ($k in $envHash.Keys) { $pairs += "`$env:$k='$($envHash[$k])'" }
    return $pairs -join "; "
}

$envAssignment = Get-EnvAssignmentString $envVars

# Start API in a new PowerShell window
$apiCmd = "$envAssignment; dotnet run --project `"$apiProj`""

# Prefer pwsh (PowerShell Core) if available, otherwise use Windows PowerShell
$pwshCmdObj = Get-Command pwsh -ErrorAction SilentlyContinue | Select-Object -First 1
if ($pwshCmdObj -ne $null) {
    $pwshCmd = $pwshCmdObj.Source
} else {
    $pwshCmd = $null
}

$psCmdObj = Get-Command powershell -ErrorAction SilentlyContinue | Select-Object -First 1
if ($psCmdObj -ne $null) {
    $psCmd = $psCmdObj.Source
} else {
    $psCmd = $null
}

if ($pwshCmd) {
    Start-Process -FilePath $pwshCmd -ArgumentList "-NoExit","-Command",$apiCmd -WindowStyle Normal -WorkingDirectory $scriptDir
} elseif ($psCmd) {
    Start-Process -FilePath $psCmd -ArgumentList "-NoExit","-Command",$apiCmd -WindowStyle Normal -WorkingDirectory $scriptDir
} else {
    Write-Host "Warning: no pwsh or powershell executable found to start a new window. Run the following manually:`n$apiCmd" -ForegroundColor Yellow
}

# Ensure node_modules exists (optional install)
if (-Not (Test-Path (Join-Path $uiDir 'node_modules'))) {
    Write-Host "Installing frontend dependencies (this may take a minute)..."
    Push-Location $uiDir
    npm install
    Pop-Location
}

# Start UI in a new PowerShell window
$uiCmd = "`$env:HTTPS='true'; cd `"$uiDir`"; npm start"
if ($pwshCmd) {
    Start-Process -FilePath $pwshCmd -ArgumentList "-NoExit","-Command",$uiCmd -WindowStyle Normal -WorkingDirectory $uiDir
} elseif ($psCmd) {
    Start-Process -FilePath $psCmd -ArgumentList "-NoExit","-Command",$uiCmd -WindowStyle Normal -WorkingDirectory $uiDir
} else {
    Write-Host "Warning: no pwsh or powershell executable found to start a new window. Run the UI manually in:`ncd $uiDir`n$envAssignment; npm start" -ForegroundColor Yellow
}

Write-Host "Launched API and UI in separate windows. API: https://localhost:5001, UI: https://localhost:3000"
