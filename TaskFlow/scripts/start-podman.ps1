$ErrorActionPreference = 'Stop'

$projectRoot = Split-Path -Parent $PSScriptRoot
$environmentFile = Join-Path $projectRoot '.env'
$exampleEnvironmentFile = Join-Path $projectRoot '.env.example'

if (-not (Get-Command podman -ErrorAction SilentlyContinue)) {
    throw 'Podman CLI was not found. Install Podman Desktop and make sure podman is on PATH.'
}

if (-not (Test-Path -LiteralPath $environmentFile)) {
    Copy-Item -LiteralPath $exampleEnvironmentFile -Destination $environmentFile
    throw 'Created .env from .env.example. Set the SQL Server credentials in .env, then run this script again.'
}

$connectionEntry = Get-Content -LiteralPath $environmentFile |
    Where-Object { $_ -match '^\s*TASKFLOW_CONNECTION_STRING\s*=' } |
    Select-Object -First 1

if (-not $connectionEntry) {
    throw 'TASKFLOW_CONNECTION_STRING is missing from .env.'
}

$connectionString = $connectionEntry -replace '^\s*TASKFLOW_CONNECTION_STRING\s*=\s*', ''
$connectionString = $connectionString.Trim()
if ($connectionString.StartsWith('"') -and $connectionString.EndsWith('"')) {
    $connectionString = $connectionString.Substring(1, $connectionString.Length - 2)
}
elseif ($connectionString.StartsWith("'") -and $connectionString.EndsWith("'")) {
    $connectionString = $connectionString.Substring(1, $connectionString.Length - 2)
}

if ($connectionString -match '(?i)(?:Password|Pwd)\s*=\s*(?:CHANGE_ME|<[^>]+>)') {
    throw 'Replace the SQL Server password placeholder in .env before starting the API.'
}

$machineOutput = & podman machine list --format json 2>&1
if ($LASTEXITCODE -ne 0) {
    throw 'Could not list Podman machines.'
}

$machines = @(($machineOutput -join "`n") | ConvertFrom-Json)
if ($machines.Count -eq 0) {
    throw 'No Podman machine exists. Create one with Podman Desktop, then run this script again.'
}

$runningMachines = @($machines | Where-Object { $_.Running })
if ($runningMachines.Count -eq 1) {
    $machine = $runningMachines[0]
}
elseif ($runningMachines.Count -gt 1) {
    $defaultRunningMachine = @($runningMachines | Where-Object { $_.Default })
    if ($defaultRunningMachine.Count -eq 1) {
        $machine = $defaultRunningMachine[0]
    }
    else {
        $namedRunningMachine = @($runningMachines | Where-Object { $_.Name -eq 'podman-machine-default' })
        if ($namedRunningMachine.Count -ne 1) {
            throw 'More than one Podman machine is running and no unique default was found.'
        }
        $machine = $namedRunningMachine[0]
    }
}
else {
    $defaultMachine = @($machines | Where-Object { $_.Default })
    if ($defaultMachine.Count -eq 1) {
        $machine = $defaultMachine[0]
    }
    else {
        $namedMachine = @($machines | Where-Object { $_.Name -eq 'podman-machine-default' })
        if ($namedMachine.Count -ne 1) {
            throw 'No running Podman machine or unique default machine was found.'
        }
        $machine = $namedMachine[0]
    }

    & podman machine start $machine.Name --no-info
    if ($LASTEXITCODE -ne 0) {
        throw "Could not start Podman machine '$($machine.Name)'."
    }
}

$routeOutput = & podman machine ssh $machine.Name 'ip -4 route show default' 2>&1
if ($LASTEXITCODE -ne 0) {
    throw 'Could not read the Podman machine route. Start the Podman machine and try again.'
}

$routeMatch = [regex]::Match(($routeOutput -join "`n"), '\bdefault\s+via\s+(?<gateway>(?:\d{1,3}\.){3}\d{1,3})\b')
if (-not $routeMatch.Success) {
    throw 'Could not discover the Podman machine gateway from its default IPv4 route.'
}
$gateway = $routeMatch.Groups['gateway'].Value
Write-Host "Using Podman machine '$($machine.Name)' gateway $gateway for the Windows-hosted SQL Server."

$serverPattern = '(?i)(?<prefix>\b(?:Server|Data Source)\s*=\s*)(?<host>[^,;]+)'
if (-not [regex]::IsMatch($connectionString, $serverPattern)) {
    throw 'The connection string in .env must contain a Server or Data Source value.'
}

$connectionString = [regex]::Replace(
    $connectionString,
    $serverPattern,
    [System.Text.RegularExpressions.MatchEvaluator]{
        param($match)
        $match.Groups['prefix'].Value + $gateway
    },
    1)

$previousConnectionString = [Environment]::GetEnvironmentVariable('TASKFLOW_CONNECTION_STRING', 'Process')
try {
    [Environment]::SetEnvironmentVariable('TASKFLOW_CONNECTION_STRING', $connectionString, 'Process')
    Push-Location $projectRoot
    try {
        & podman compose up -d --build
        if ($LASTEXITCODE -ne 0) {
            throw 'podman compose failed to start the TaskFlow API.'
        }
    }
    finally {
        Pop-Location
    }
}
finally {
    [Environment]::SetEnvironmentVariable('TASKFLOW_CONNECTION_STRING', $previousConnectionString, 'Process')
}
