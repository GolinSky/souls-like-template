<#
.SYNOPSIS
    Runs a bounded selection of Unity Edit Mode tests through the Unity CLI without hanging.

.DESCRIPTION
    Implements AGENTS.md -> Test Execution and Unity Test Safety for Pipeline 1.1 command names.
    1. Waits until the Editor is ready: not compiling, no domain reload, Play Mode stopped.
    2. Refuses dirty scenes (they trigger save dialogs) and an already-active test run.
    3. Starts the run with --async-tests true and polls `test status`. An unreachable Pipeline
       or non-JSON output means a domain reload is in progress: keep waiting.
    4. Enforces -TimeoutMinutes itself, because the Pipeline async runner ignores --timeout:
       cancels once, then exits 2.
    5. Prints failed test names and messages.
    6. Keeps the unfocused Editor ticking during the run, then restores the previous auto-tick state.
    A selection is required: the script never runs the whole suite and never runs Play Mode tests.

.EXAMPLE
    pwsh -File Tools/Tests/Run-EditModeTests.ps1 -TestName CombatDefenseModelTests
.EXAMPLE
    pwsh -File Tools/Tests/Run-EditModeTests.ps1 -Assembly SoulsLike.Enemy.Runtime.Tests

.NOTES
    Exit codes: 0 all passed, 1 test failures, 2 Editor/infrastructure problem (nothing trustworthy ran).
#>
[CmdletBinding()]
param(
    # Fixture or test name. A name without a dot matches whole names only
    # (HealthModelTests does not select EnemyHealthModelTests).
    [string]$TestName = '',
    # Test assembly name, e.g. SoulsLike.Enemy.Runtime.Tests or Assembly-CSharp-Editor.
    [string]$Assembly = '',
    [int]$TimeoutMinutes = 4,
    [int]$PollSeconds = 2,
    [int]$ReadyTimeoutMinutes = 2
)

$ErrorActionPreference = 'Stop'
$PROJECT_PATH = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$TERMINAL_STATES = @('completed', 'error', 'cancelled', 'canceled', 'failed', 'aborted')

function Invoke-Unity {
    param([string[]]$Arguments)
    $output = & unity @Arguments '--project-path' $PROJECT_PATH '--json' 2>&1 | Out-String
    $json = $null
    $firstLine = ($output -split "`r?`n" | Where-Object { $_.Trim() } | Select-Object -First 1)
    foreach ($candidate in @($output, $firstLine)) {
        if ($null -eq $candidate) { continue }
        # Unparsable output is expected during a domain reload; the caller treats it as unreachable.
        try { $json = $candidate | ConvertFrom-Json; break } catch [System.ArgumentException] { }
    }
    [pscustomobject]@{ ExitCode = $LASTEXITCODE; Text = $output.Trim(); Json = $json }
}

function Test-Unreachable {
    param($Result)
    return ($null -eq $Result.Json) -or ($null -ne $Result.Json.PSObject.Properties['errors'] -and $Result.Json.errors)
}

function Get-EditorStatus {
    $result = Invoke-Unity @('command', 'editor', 'status')
    if (Test-Unreachable $result) { return $null }
    return $result.Json
}

function Wait-EditorReady {
    $deadline = (Get-Date).AddMinutes($ReadyTimeoutMinutes)
    while ((Get-Date) -lt $deadline) {
        $status = Get-EditorStatus
        if ($null -ne $status -and $status.status -eq 'ready' -and -not $status.compiling -and
            -not $status.domainReloadInProgress) {
            if ($status.playMode -ne 'stopped') {
                throw "The Editor is in Play Mode ($($status.playMode)). Stop it before running tests; this script never stops a session it did not start."
            }
            return $status
        }
        Start-Sleep -Seconds $PollSeconds
    }
    throw "The Editor did not become ready (not compiling, no domain reload) within $ReadyTimeoutMinutes min. Is it open on $PROJECT_PATH?"
}

function Get-TestStatus {
    param([string]$Detail = 'summary')
    $result = Invoke-Unity @('command', 'test', 'status', '--detail', $Detail)
    if (Test-Unreachable $result) { return $null }
    return $result.Json
}

function Assert-ScenesClean {
    $result = Invoke-Unity @('command', 'scene', 'list_open')
    # One JSON object per open scene, one per line.
    try {
        $scenes = @($result.Text -split "`r?`n" | Where-Object { $_.Trim() } | ForEach-Object { $_ | ConvertFrom-Json })
    }
    catch [System.ArgumentException] { throw "Could not read open scenes: $($result.Text)" }
    if ($result.ExitCode -ne 0 -or $scenes.Count -eq 0 -or (Test-Unreachable ([pscustomobject]@{ Json = $scenes[0] }))) {
        throw "Could not read open scenes: $($result.Text)"
    }
    $dirty = @($scenes | Where-Object { $_.isDirty })
    if ($dirty.Count -gt 0) {
        $untitled = @($dirty | Where-Object { [string]::IsNullOrEmpty($_.path) })
        if ($untitled.Count -gt 0) { throw "BLOCKED_DIRTY_UNTITLED_SCENE: $(($untitled | ForEach-Object { $_.name }) -join ', ')" }
        throw "BLOCKED_DIRTY_SCENE: $(($dirty | ForEach-Object { $_.path }) -join ', '). Save or discard them in Unity, then rerun."
    }
}

function Stop-TestPlayMode {
    $status = Get-EditorStatus
    if ($null -ne $status -and $status.playMode -ne 'stopped') {
        Write-Warning 'Tests left the Editor in Play Mode; stopping it.'
        Invoke-Unity @('command', 'editor.playmode', 'stop') | Out-Null
    }
}

function Invoke-TestPass {
    param([string]$Label, [string[]]$FilterArguments)

    $active = Get-TestStatus
    # 'no_tests' = no run since the Editor started: idle, not active.
    if ($null -ne $active -and $active.status -notin $TERMINAL_STATES -and $active.status -ne 'no_tests') {
        throw "A test run is already active (status '$($active.status)'). Wait for it or run 'unity command test cancel'."
    }
    Assert-ScenesClean
    Invoke-Unity @('command', 'editor', 'set_auto_tick', '--enabled', 'true', '--persist', 'false') | Out-Null

    # Snapshot the previous run so a stale 'completed' status is not mistaken for this run's result.
    $previous = if ($null -ne $active) { $active | ConvertTo-Json -Compress -Depth 5 } else { '' }

    Write-Host "[$Label] starting"
    $arguments = @('command', 'test', 'run', '--mode', 'editor', '--async-tests', 'true',
        '--include-explicit', 'false', '--timeout', ($TimeoutMinutes * 60).ToString()) + $FilterArguments
    $start = Invoke-Unity $arguments
    if ($start.ExitCode -ne 0) { throw "[$Label] test run did not start (exit $($start.ExitCode)): $($start.Text)" }

    $timer = [Diagnostics.Stopwatch]::StartNew()
    $deadline = [TimeSpan]::FromMinutes($TimeoutMinutes)
    $lastState = ''
    $sawActive = $false
    while ($true) {
        Start-Sleep -Seconds $PollSeconds
        $status = Get-TestStatus
        if ($null -eq $status) {
            $state = 'unreachable (domain reload)'
        }
        else {
            $state = [string]$status.status
            $current = $status | ConvertTo-Json -Compress -Depth 5
            if ($state -notin $TERMINAL_STATES) { $sawActive = $true }
            $isStale = -not $sawActive -and $current -eq $previous -and $timer.Elapsed.TotalSeconds -lt 15
            if ($state -in $TERMINAL_STATES -and -not $isStale) { break }
        }
        if ($state -ne $lastState) {
            Write-Host ("[{0}] {1:mm\:ss} {2}" -f $Label, $timer.Elapsed, $state)
            $lastState = $state
        }
        if ($timer.Elapsed -gt $deadline) {
            Write-Warning "[$Label] exceeded $TimeoutMinutes min; cancelling once."
            Invoke-Unity @('command', 'test', 'cancel') | Out-Null
            Stop-TestPlayMode
            throw "[$Label] timed out. Inspect 'unity command test status', 'unity command console get --level error' and Editor.log before another run."
        }
    }

    $final = Get-TestStatus -Detail 'failures'
    Stop-TestPlayMode
    if ($null -eq $final) { $final = $status }
    $summary = $final.summary
    Write-Host ("[{0}] {1} in {2:N2}s: total {3}, passed {4}, failed {5}, skipped {6}" -f
        $Label, $final.status, $final.duration, $summary.total, $summary.passed, $summary.failed, $summary.skipped)
    if ($final.status -ne 'completed') {
        throw "[$Label] ended with status '$($final.status)': $($final.message)"
    }
    if ([int]$summary.total -eq 0) {
        throw "[$Label] the filter matched no tests (wrong name, or only explicit tests). Nothing ran."
    }
    foreach ($test in @($final.results | Where-Object { $_.status -eq 'Failed' })) {
        Write-Host "  FAILED $($test.fullName)" -ForegroundColor Red
        if ($test.message) { Write-Host ("    " + ($test.message.Trim() -replace "`r?`n", "`n    ")) }
    }
    return [int]$summary.failed
}

$passes = @()
if ($TestName) {
    # The CLI matches a substring of the full name; a leading dot anchors a bare name to a whole fixture or test name.
    $nameFilter = if ($TestName.Contains('.')) { $TestName } else { ".$TestName" }
    $passes += , @("test:$TestName", @('--filter-type', 'TestName', '--filter', $nameFilter))
}
if ($Assembly) {
    $passes += , @("assembly:$Assembly", @('--filter-type', 'Assembly', '--filter', $Assembly))
}
if ($passes.Count -eq 0) {
    Write-Host 'BLOCKED: pass -TestName or -Assembly. This script never runs the full suite (AGENTS.md -> Test Execution).' -ForegroundColor Yellow
    exit 2
}

$failed = 0
$blocked = $false
$initialAutoTick = $null
try {
    $initialAutoTick = (Wait-EditorReady).autoTick
    foreach ($pass in $passes) {
        Wait-EditorReady | Out-Null
        $failed += Invoke-TestPass -Label $pass[0] -FilterArguments $pass[1]
    }
}
catch {
    Write-Host "BLOCKED: $($_.Exception.Message)" -ForegroundColor Yellow
    $blocked = $true
}
if ($null -ne $initialAutoTick) {
    Invoke-Unity @('command', 'editor', 'set_auto_tick', '--enabled', ([bool]$initialAutoTick).ToString().ToLowerInvariant(), '--persist', 'false') | Out-Null
}
if ($blocked) { exit 2 }

if ($failed -gt 0) {
    Write-Host "$failed test(s) failed." -ForegroundColor Red
    exit 1
}
Write-Host 'All tests passed.' -ForegroundColor Green
exit 0
