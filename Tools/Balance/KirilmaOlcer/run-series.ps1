# Frozen, isolated copy of the verified test project. No sync while runs are in progress.
param([string]$UnityPath = 'C:\Program Files\Unity\Hub\Editor\6000.3.14f1\Editor\Unity.exe')
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..')).Path
$root = (Resolve-Path (Join-Path $repo 'Library\Resonance1000')).Path
$logs = Join-Path $root 'Logs'
New-Item -Path $logs -ItemType Directory -Force | Out-Null
$state = Join-Path $logs 'Durum.txt'
$lock = [IO.File]::Open((Join-Path $logs 'series.lock'),'OpenOrCreate','ReadWrite','None')
function Write-SeriesProgress([string]$message) {
    Set-Content -LiteralPath $state -Value "$message`r`n$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') | PID $PID" -Encoding UTF8
}
try {
    $seen = @{}
    $wins = 0
    for ($i=0; $i -lt 20; $i++) {
        $id = '{0:00}' -f $i
        $stem = Join-Path $logs "BalanceRuns_rezonansSeri_$id"
        $done = "$stem.ok"
        if (!(Test-Path -LiteralPath $done)) {
            $env:ERIGONE_BATCH = "$i"
            $verified = $false
            for ($attempt=1; $attempt -le 2; $attempt++) {
                $log = Join-Path $logs "batch-$id-$(Get-Date -Format 'yyyyMMdd-HHmmss').log"
                Write-SeriesProgress "$($seen.Count)/1000 | Dilim $($i+1)/20 | Unity aciliyor"
                $arguments = @('-batchmode','-projectPath',('"' + $root + '"'),'-executeMethod','BalanceRunMeasurement.RunResonanceBatch','-logFile',('"' + $log + '"'))
                $p = Start-Process -FilePath $UnityPath -ArgumentList $arguments -WorkingDirectory $root -WindowStyle Hidden -PassThru
                try {
                    $p.PriorityClass = 'BelowNormal'
                    if ([Environment]::ProcessorCount -ge 12) { $p.ProcessorAffinity = [IntPtr]3840 }
                } catch { Write-Warning $_ }
                while (!$p.WaitForExit(15000)) {
                    try {
                        $head = Get-Content -LiteralPath "$stem.txt" -TotalCount 1 -Encoding UTF8
                        if ($head -match '^RUNNING run (\d+)/50 round (\d+)') {
                            $count = $seen.Count + [int]$Matches[1] - 1
                            Write-SeriesProgress "$count/1000 tamamlandi | Dilim $($i+1)/20 | Tur $($Matches[2]) | Unity PID $($p.Id)"
                        }
                    } catch { continue }
                }
                if ($p.ExitCode -eq 0 -and (Test-Path -LiteralPath "$stem.txt") -and
                    (Get-Content -LiteralPath "$stem.txt" -TotalCount 1 -Encoding UTF8) -like 'DONE*') {
                    $verified = $true
                    break
                }
                Start-Sleep -Seconds 10
            }
            if (!$verified) { throw "Unity failed twice. See $log" }
        }
        $rows = @(Import-Csv -LiteralPath "${stem}_final.csv" -Encoding UTF8)
        if ($rows.Count -ne 50) { throw "Incomplete batch $id" }
        foreach ($row in $rows) {
            if ($seen.ContainsKey($row.seed) -or $row.outcome -notin @('KAZANDI','KOTA','BOSS')) { throw "Check $id seed $($row.seed) $($row.outcome)" }
            $seen[$row.seed] = $true
            if ($row.outcome -eq 'KAZANDI') { $wins++ }
        }
        Set-Content -LiteralPath $done -Value '50' -Encoding ASCII
        Write-SeriesProgress "$($seen.Count)/1000 tamamlandi | Dilim $($i+1)/20"
    }
    Write-SeriesProgress "1000/1000 tamamlandi | Kazanilan $wins | 1000 farkli tohum"
} catch {
    Write-SeriesProgress "DURDU | $($_.Exception.Message)"
    throw
} finally { $lock.Dispose() }
