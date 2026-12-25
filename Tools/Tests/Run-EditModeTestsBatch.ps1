<#
.SYNOPSIS
    Runs a bounded selection of Edit Mode tests in Unity batch mode, without opening the Editor window.

.DESCRIPTION
    Use it while the project is closed in the Editor; with an open Editor use Run-EditModeTests.ps1.
    A filter is required: the script never runs the whole suite and never runs Play Mode tests.

.EXAMPLE
    pwsh -File Tools/Tests/Run-EditModeTestsBatch.ps1 -Filter "SoulsLike.Editor.Tests.Architecture;EnemyCatalogTests"

.NOTES
    Exit codes: 0 all passed, 1 test failures, 2 infrastructure problem (compile error, no tests matched, timeout).
#>
[CmdletBinding()]
param(
    # Test, fixture or namespace names separated by ';'. Unity also matches parts of names.
    [Parameter(Mandatory)][string]$Filter,
    [int]$TimeoutMinutes = 5
)

$ErrorActionPreference = 'Stop'
$projectPath = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$results = Join-Path $projectPath 'Logs\batch-tests.xml'
$log = Join-Path $projectPath 'Logs\batch-tests.log'

if (Test-Path (Join-Path $projectPath 'Temp\UnityLockfile')) {
    Write-Output 'BLOCKED: the Editor has this project open. Use Run-EditModeTests.ps1.'
    exit 2
}

$versionLine = Get-Content (Join-Path $projectPath 'ProjectSettings\ProjectVersion.txt') -TotalCount 1
$version = $versionLine -replace '^m_EditorVersion: ', ''
$unity = $env:UNITY_EDITOR ? $env:UNITY_EDITOR : "F:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe"

New-Item -ItemType Directory -Force (Split-Path $results) | Out-Null
if (Test-Path $results) { Remove-Item $results }

$arguments = "-batchmode -projectPath `"$projectPath`" -runTests -testPlatform EditMode " +
    "-testFilter `"$Filter`" -testResults `"$results`" -logFile `"$log`""
$process = Start-Process $unity -ArgumentList $arguments -PassThru
if (-not $process.WaitForExit($TimeoutMinutes * 60000)) {
    $process.Kill($true)
    Write-Output "TIMEOUT after $TimeoutMinutes min. Log: $log"
    exit 2
}

if (-not (Test-Path $results)) {
    Write-Output "No test results. Log: $log"
    Select-String $log -Pattern 'error CS' | ForEach-Object Line | Sort-Object -Unique | Select-Object -First 30
    exit 2
}

$run = ([xml](Get-Content $results -Raw)).'test-run'
Write-Output "$($run.result): $($run.passed)/$($run.total) passed, $($run.failed) failed, $($run.skipped) skipped"
foreach ($case in Select-Xml $results -XPath '//test-case[@result="Failed"]') {
    Write-Output "FAILED $($case.Node.fullname)`n$($case.Node.failure.message.InnerText)"
}
if ([int]$run.total -eq 0) { exit 2 }
exit ([int]$run.failed -gt 0 ? 1 : 0)
