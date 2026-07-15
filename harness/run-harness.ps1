[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
. (Join-Path $PSScriptRoot 'checks/Harness.Common.ps1')
$temp = Join-Path ([IO.Path]::GetTempPath()) ("holidayhub-harness-" + [guid]::NewGuid().ToString('N'))
$db = Join-Path $temp 'holidayhub.sqlite'
$apiProcess = $null; $workerProcess = $null; $fakeProcess = $null
$apiPort = Get-FreeTcpPort; $fakePort = Get-FreeTcpPort; $apiUrl = "http://127.0.0.1:$apiPort"
$apiExe = Join-Path $repo 'src/HolidayHub.Api/bin/Debug/net8.0/HolidayHub.Api.exe'
$workerExe = Join-Path $repo 'src/HolidayHub.Worker/bin/Debug/net8.0/HolidayHub.Worker.exe'

function Start-Api {
    $script:apiProcess = Start-HarnessProcess -FilePath $apiExe -Arguments @('--urls', $apiUrl) -Environment @{
        'ASPNETCORE_ENVIRONMENT'='Development'; 'ConnectionStrings__HolidayHubDatabase'="Data Source=$db;Pooling=False"
    } -Stdout (Join-Path $temp 'api.out.log') -Stderr (Join-Path $temp 'api.err.log')
    Wait-HttpReady "$apiUrl/health"
}
function Stop-Api { Stop-HarnessProcess $script:apiProcess; $script:apiProcess=$null }
function Start-WorkerCycle {
    $log = Join-Path $temp ("worker-" + [guid]::NewGuid().ToString('N') + '.log')
    $script:workerProcess = Start-HarnessProcess -FilePath $workerExe -Arguments @() -Environment @{
        'DOTNET_ENVIRONMENT'='Development'; 'ConnectionStrings__HolidayHubDatabase'="Data Source=$db;Pooling=False";
        'Worker__SyncIntervalHours'='24'; 'Worker__ExternalApi__BaseUrl'="http://127.0.0.1:$fakePort/holidays";
        'Worker__ExternalApi__MaxRetryAttempts'='1'; 'Worker__ExternalApi__RetryBackoffSeconds'='0.01'
    } -Stdout $log -Stderr ("$log.err")
    $limit=[Diagnostics.Stopwatch]::StartNew()
    do { Start-Sleep -Milliseconds 200; $text = if (Test-Path $log) { Get-Content $log -Raw } else { '' } }
    while ($text -notmatch 'cycle completed' -and -not $script:workerProcess.HasExited -and $limit.Elapsed.TotalSeconds -lt 30)
    Stop-HarnessProcess $script:workerProcess; $script:workerProcess=$null
    Assert-Harness ($text -match 'cycle completed') "Worker cycle did not complete. $text"
    return $text
}
function Get-Collection([string]$query='page=1&pageSize=50') { (Invoke-JsonRequest GET "$apiUrl/api/holidays?$query" $null).Body }
function New-Holiday([string]$name,[string]$date,[string]$description='Harness') {
    Invoke-JsonRequest POST "$apiUrl/api/holidays" @{name=$name;date=$date;description=$description;legislation='Harness law';type='Harness'}
}

New-Item -ItemType Directory -Path $temp | Out-Null
Push-Location $repo
try {
    Write-Host "HolidayHub consolidated Harness (HC-001..HC-019)"
    Invoke-HarnessCheck HC-017 'Solution builds without errors' {
        $output=& dotnet build HolidayHub.sln --no-restore --nologo --verbosity minimal 2>&1
        Assert-Harness ($LASTEXITCODE -eq 0) ("dotnet build failed: " + ($output | Select-Object -Last 5 | Out-String)); 'dotnet build exit code 0'
    }
    Invoke-HarnessCheck HC-015 'Frontend build succeeds' {
        Push-Location 'frontend/holiday-hub-web'; try { & npm.cmd run build; Assert-Harness ($LASTEXITCODE -eq 0) 'Frontend build failed.' } finally { Pop-Location }
        'Angular production build exit code 0 (budget warnings are non-fatal)'
    }
    Invoke-HarnessCheck HC-018 'Backend automated suite passes' {
        $projects=@('tests/HolidayHub.Domain.Tests/HolidayHub.Domain.Tests.csproj','tests/HolidayHub.Application.Tests/HolidayHub.Application.Tests.csproj','tests/HolidayHub.Infrastructure.Tests/HolidayHub.Infrastructure.Tests.csproj','tests/HolidayHub.Api.Tests/HolidayHub.Api.Tests.csproj')
        foreach($project in $projects) { $output=& dotnet test $project --no-build --nologo --verbosity minimal 2>&1; Assert-Harness ($LASTEXITCODE -eq 0) ("Backend test suite failed for ${project}: " + ($output | Select-Object -Last 8 | Out-String)) }
        'all four backend test projects returned exit code 0; expected count is not hard-coded'
    }
    Invoke-HarnessCheck HC-016 'Frontend automated suite passes' {
        Push-Location 'frontend/holiday-hub-web'; try { & npm.cmd test -- --watch=false; Assert-Harness ($LASTEXITCODE -eq 0) 'Frontend tests failed.' } finally { Pop-Location }
        'frontend test command exit code 0'
    }

    Assert-Harness $script:HarnessResults['HC-017'].Passed 'Runtime checks were blocked because HC-017 (solution build) failed.'
    Start-Api
    Invoke-HarnessCheck HC-007 'API starts and answers real HTTP' { $r=Invoke-JsonRequest GET "$apiUrl/" $null; Assert-Harness ($r.Status -eq 200) "Expected 200, got $($r.Status)."; 'GET / returned HTTP 200 from the real API process' }
    Invoke-HarnessCheck HC-019 'Health check is healthy with SQLite available' { $r=Invoke-JsonRequest GET "$apiUrl/health" $null; Assert-Harness ($r.Status -eq 200 -and $r.Content -match 'Healthy') "Unexpected health response: $($r.Status) $($r.Content)"; "HTTP 200, $($r.Content), SQLite database created at an isolated temporary path" }

    $year=[DateTime]::UtcNow.Year
    $payload = @(
        @{date='25/12';title='Harness Synced Holiday';description='External original';legislation='Harness external law';type='National';startTime='';endTime='';variableDates=@{}},
        @{date='';title='Harness Variable Holiday';description='Variable';legislation='Harness external law';type='National';startTime='';endTime='';variableDates=@{"$year"='03/04'}},
        @{date='';title='Harness Unresolved Holiday';description='Unresolved';legislation='';type='';startTime='';endTime='';variableDates=@{}}
    ) | ConvertTo-Json -Depth 8
    Set-Content -LiteralPath (Join-Path $temp 'holidays') -Value $payload -Encoding UTF8
    $fakeScript=Join-Path $temp 'fake-server.ps1'
    @'
param([int]$Port,[string]$Root)
$listener=[Net.HttpListener]::new(); $listener.Prefixes.Add("http://127.0.0.1:$Port/"); $listener.Start()
try { while ($listener.IsListening) { $ctx=$listener.GetContext(); $bytes=[IO.File]::ReadAllBytes((Join-Path $Root 'holidays')); $ctx.Response.ContentType='application/json'; $ctx.Response.StatusCode=200; $ctx.Response.OutputStream.Write($bytes,0,$bytes.Length); $ctx.Response.Close() } } finally { $listener.Close() }
'@ | Set-Content -LiteralPath $fakeScript -Encoding UTF8
    $powershell=(Get-Command powershell.exe -ErrorAction Stop).Source
    $fakeProcess=Start-HarnessProcess -FilePath $powershell -Arguments @('-NoProfile','-ExecutionPolicy','Bypass','-File',$fakeScript,'-Port',"$fakePort",'-Root',$temp) -Environment @{} -Stdout (Join-Path $temp 'fake.out.log') -Stderr (Join-Path $temp 'fake.err.log')
    $fakeReady=$false; for($i=0;$i -lt 50;$i++){ try{$tcp=[Net.Sockets.TcpClient]::new('127.0.0.1',$fakePort);$tcp.Dispose();$fakeReady=$true;break}catch{Start-Sleep -Milliseconds 100} }
    Assert-Harness $fakeReady 'Controlled external API did not start.'

    $workerLog1=Start-WorkerCycle
    $synced=(Get-Collection 'page=1&pageSize=50&name=Harness%20Synced%20Holiday').items
    Invoke-HarnessCheck HC-004 'Worker populates current syncYear at startup' { Assert-Harness ($synced.Count -eq 1 -and $synced[0].date -eq "$year-12-25") 'Current-year synced holiday was not observed.'; "real Worker inserted Harness Synced Holiday on $year-12-25" }
    Invoke-HarnessCheck HC-006 'Unresolvable holiday is warned and ignored' { Assert-Harness ($workerLog1 -match 'Harness Unresolved Holiday' -and $workerLog1 -match 'warn') 'Expected structured warning was not captured.'; 'Worker remained alive through completion; warning identifies Harness Unresolved Holiday' }
    $countBefore=(Get-Collection).totalCount; $workerLog2=Start-WorkerCycle; $countAfter=(Get-Collection).totalCount
    Invoke-HarnessCheck HC-005 'Repeated synchronization is idempotent' { Assert-Harness ($countBefore -eq $countAfter) "Count changed from $countBefore to $countAfter."; "totalCount remained $countAfter after a second real Worker cycle" }
    Invoke-HarnessCheck HC-003 'Natural key remains unique after repeated sync' { $items=(Get-Collection 'page=1&pageSize=50&name=Harness%20Synced%20Holiday').items; Assert-Harness ($items.Count -eq 1) "Expected one natural-key occurrence, got $($items.Count)."; 'one Date + Name occurrence after two synchronization cycles' }

    $persist=New-Holiday 'Harness Persistence' '2031-01-02'; Assert-Harness ($persist.Status -eq 201) 'Persistence seed creation failed.'; $persistId=$persist.Body.id
    Stop-Api; Start-Api
    Invoke-HarnessCheck HC-002 'Data persists across API process restart' { $r=Invoke-JsonRequest GET "$apiUrl/api/holidays/$persistId" $null; Assert-Harness ($r.Status -eq 200 -and $r.Body.name -eq 'Harness Persistence') 'Persisted record was not recovered after restart.'; "id $persistId recovered from the same SQLite file after API restart" }

    $created=New-Holiday 'Harness CRUD' '2032-05-06'; $crudId=$created.Body.id
    Invoke-HarnessCheck HC-008 'POST creates a recoverable holiday' { Assert-Harness ($created.Status -eq 201 -and $crudId -gt 0) "POST returned $($created.Status)."; "HTTP 201 created id $crudId" }
    Invoke-HarnessCheck HC-009 'GET by id returns an existing holiday' { $r=Invoke-JsonRequest GET "$apiUrl/api/holidays/$crudId" $null; Assert-Harness ($r.Status -eq 200 -and $r.Body.name -eq 'Harness CRUD') 'GET did not return the created holiday.'; "HTTP 200 returned id $crudId" }
    $updated=Invoke-JsonRequest PUT "$apiUrl/api/holidays/$crudId" @{name='Harness CRUD';date='2032-05-06';description='Manual description';legislation='Harness law';type='Harness'}
    Invoke-HarnessCheck HC-010 'PUT updates and marks manual modification' { Assert-Harness ($updated.Status -eq 200 -and $updated.Body.isManuallyModified -eq $true -and $updated.Body.description -eq 'Manual description') 'Manual update contract was not observed.'; 'HTTP 200 returned isManuallyModified=true and updated description' }
    $deleteSeed=New-Holiday 'Harness Delete' '2033-06-07'; $deleteId=$deleteSeed.Body.id; $deleted=Invoke-JsonRequest DELETE "$apiUrl/api/holidays/$deleteId" $null; $afterDelete=Invoke-JsonRequest GET "$apiUrl/api/holidays/$deleteId" $null
    Invoke-HarnessCheck HC-011 'DELETE removes the holiday' { Assert-Harness ($deleted.Status -eq 204 -and $afterDelete.Status -eq 404) "DELETE/GET statuses were $($deleted.Status)/$($afterDelete.Status)."; 'HTTP 204 followed by HTTP 404' }

    1..12 | ForEach-Object { $null=New-Holiday ("Harness Page {0:D2}" -f $_) ("2034-07-{0:D2}" -f $_) }
    Invoke-HarnessCheck HC-012 'Name filter returns only matches' { $r=Get-Collection 'page=1&pageSize=50&name=Harness%20Page%2001'; Assert-Harness ($r.items.Count -eq 1 -and $r.items[0].name -eq 'Harness Page 01') 'Name filter returned unexpected items.'; 'name query returned exactly Harness Page 01' }
    Invoke-HarnessCheck HC-013 'Date filter returns only matches' { $r=Get-Collection 'page=1&pageSize=50&date=2034-07-02'; Assert-Harness ($r.items.Count -eq 1 -and $r.items[0].date -eq '2034-07-02') 'Date filter returned unexpected items.'; 'date query returned exactly 2034-07-02' }
    Invoke-HarnessCheck HC-014 'Pagination returns exactly five items' { $r=Get-Collection 'page=2&pageSize=5&name=Harness%20Page'; Assert-Harness ($r.items.Count -eq 5 -and $r.page -eq 2 -and $r.pageSize -eq 5 -and $r.totalCount -eq 12) 'Paged response did not contain the expected contract.'; 'page=2, pageSize=5, items=5, totalCount=12' }

    $syncItem=(Get-Collection 'page=1&pageSize=50&name=Harness%20Synced%20Holiday').items[0]
    $manual=Invoke-JsonRequest PUT "$apiUrl/api/holidays/$($syncItem.id)" @{name=$syncItem.name;date=$syncItem.date;description='Protected manual value';legislation=$syncItem.legislation;type=$syncItem.type}
    $null=Start-WorkerCycle; $protected=Invoke-JsonRequest GET "$apiUrl/api/holidays/$($syncItem.id)" $null
    Invoke-HarnessCheck HC-001 'Manual edit survives subsequent synchronization' { Assert-Harness ($manual.Status -eq 200 -and $protected.Body.description -eq 'Protected manual value' -and $protected.Body.isManuallyModified -eq $true) 'Manual precedence was not preserved.'; 'manual description and isManuallyModified=true remained after a subsequent real Worker cycle' }
}
catch { Write-Host "Harness infrastructure failure: $($_.Exception.Message)`n$($_.ScriptStackTrace)" }
finally {
    Stop-HarnessProcess $workerProcess; Stop-Api
    Stop-HarnessProcess $fakeProcess
    Pop-Location
    if (Test-Path $temp) { Remove-Item -LiteralPath $temp -Recurse -Force }
}

foreach($id in 1..19 | ForEach-Object { 'HC-{0:D3}' -f $_ }) { if (-not $script:HarnessResults.Contains($id)) { Add-HarnessResult $id $false 'Check was not executed' 'blocked by an earlier infrastructure failure' } }
$passed=@($script:HarnessResults.Values | Where-Object Passed).Count; $failed=19-$passed
Write-Host "HARNESS SUMMARY: executed=19 passed=$passed failed=$failed"
if ($failed -gt 0) { exit 1 }
exit 0
