#!/usr/bin/env pwsh
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true, Position = 0, ValueFromRemainingArguments = $true)]
    [string[]]$ChangedProjects,
    [string]$RestoreGraph = 'restoregraph.json'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $RestoreGraph -PathType Leaf)) {
    Write-Error "Restore graph not found: $RestoreGraph`nGenerate it with: dotnet msbuild /t:GenerateRestoreGraphFile -maxcpucount:1 /p:RestoreGraphOutputPath=$RestoreGraph"
}

$graphPath = (Resolve-Path -LiteralPath $RestoreGraph).Path

$normalizedChanged = $ChangedProjects | ForEach-Object {
    Resolve-Path $_
} | Sort-Object -Unique

if ($normalizedChanged.Count -eq 0) {
    Write-Output 'No changed projects provided.'
    exit 0
}

$visited = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
$queue = [System.Collections.Generic.Queue[string]]::new()

$normalizedChanged | ForEach-Object {
    if ($visited.Add($_)) {
        $queue.Enqueue($_)
    }
}

while ($queue.Count -gt 0) {
    $current = $queue.Dequeue()

    $directDependents = jq -r --arg target $current '
      .projects
      | to_entries[]
      | select(any((.value.restore.frameworks // {})[]?.projectReferences? // {}; has($target)))
      | .key
    ' $graphPath

    foreach ($dependent in $directDependents) {
        if ([string]::IsNullOrWhiteSpace($dependent)) { continue }

        if ($visited.Add($dependent)) {
            $queue.Enqueue($dependent)
        }
    }
}

$impactedProjects = $visited | Sort-Object
$impactedTests = $impactedProjects | Where-Object { $_ -match 'Tests\.csproj$' }

Write-Output 'Impacted projects (including changed):'
$impactedProjects | ForEach-Object { Write-Output $_ }
Write-Output ''
Write-Output 'Impacted test projects:'
$impactedTests | ForEach-Object { Write-Output $_ }
