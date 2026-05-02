#!/usr/bin/env pwsh
[CmdletBinding()]
param(
    [string]$RestoreGraph = 'restoregraph.json'
)


function git {
    $repoRoot = Get-GitRoot
    /usr/bin/git "--work-tree=$repoRoot" "--git-dir=$repoRoot/.git" @args
}

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'


function Get-GitRoot {
    /usr/bin/git rev-parse --show-toplevel 2> $null
    if ($LASTEXITCODE -ne 0) {
        Write-Error 'Unable to resolve git repository root.'
    }

}

function Get-GitStatus {
    (& git status  "--porcelain=v2" -z "--untracked-files=all") -split "`0" | ForEach-Object {
        $record = $_

        switch -Regex ($record) {
            '^1 ' {
                # 1 <XY> <sub> <mH> <mI> <mW> <hH> <hI> <path>
                ($record -split ' ', 9)[8]
                continue
            }

            '^2 ' {
                # 2 ... <score> <path><NUL><origPath>
                # In -z porcelain v2, the next record is original path; ignore it.
                ($record -split ' ', 10)[9]
                continue
            }

            '^u ' {
                # u <XY> <sub> <m1> <m2> <m3> <mW> <h1> <h2> <h3> <path>
                ($record -split ' ', 11)[10]
                continue
            }

            '^\? ' {
                $record.Substring(2)
                continue
            }
        }
    }
}

if (-not (Test-Path -LiteralPath $RestoreGraph -PathType Leaf)) {
    Write-Error "Restore graph not found: $RestoreGraph`nGenerate it with: dotnet msbuild /t:GenerateRestoreGraphFile -maxcpucount:1 /p:RestoreGraphOutputPath=$RestoreGraph"
}



$changedPaths = Get-GitStatus | Resolve-Path -RelativeBasePath (Get-GitRoot) -Relative

if ($changedPaths.Count -eq 0) {
    Write-Output 'No changed files found.'
    exit 0
}

$projectPaths = jq -r '.projects | keys[]'  $RestoreGraph | Resolve-Path -RelativeBasePath (Get-GitRoot) -Relative

$baseToProject = $projectPaths | Group-Object -AsHashTable { (Split-Path $_ -Parent) }

$projectBases = @($baseToProject.Keys | Sort-Object { $_.Length } -Descending)

[hashtable]$changedPathsGroupedByProject = $changedPaths | Group-Object -AsHashTable {
    $changedPath = $_
    ($projectBases | ForEach-Object {
        $basePath = $_
        if ($changedPath.StartsWith("$basePath/")) {
            "$basePath"
        }
    }) ?? ":not-a-project:"
}


$changedPathFormProjects = $changedPathsGroupedByProject.GetEnumerator() | Where-Object Key -NE ":not-a-project:"


if ($changedPathFormProjects.Count -eq 0) {
    Write-Output 'No changed projects detected from changed files.'
    exit 0
}

$orderedChangedProjects = $changedPathFormProjects | ForEach-Object {
    $baseToProject[$_.Key] | Select-Object -First 1
} | Sort-Object

Write-Output 'Changed projects:'
$orderedChangedProjects | ForEach-Object { Write-Output $_ }
Write-Output ''

$repoRoot = Get-GitRoot

& (Join-Path -Path $repoRoot -ChildPath 'scripts/impacted-tests-from-graph.ps1') @orderedChangedProjects
