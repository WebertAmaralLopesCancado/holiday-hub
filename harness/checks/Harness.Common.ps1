Set-StrictMode -Version Latest

$script:HarnessResults = [ordered]@{}

function Add-HarnessResult {
    param([string]$Id, [bool]$Passed, [string]$Description, [string]$Evidence)
    $script:HarnessResults[$Id] = [pscustomobject]@{ Id=$Id; Passed=$Passed; Description=$Description; Evidence=$Evidence }
    $status = if ($Passed) { 'PASS' } else { 'FAIL' }
    Write-Host "[$Id] $status - $Description - $Evidence"
}

function Invoke-HarnessCheck {
    param([string]$Id, [string]$Description, [scriptblock]$Action)
    try { Add-HarnessResult $Id $true $Description (& $Action) }
    catch { Add-HarnessResult $Id $false $Description $_.Exception.Message }
}

function Assert-Harness {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) { throw $Message }
}

function Get-FreeTcpPort {
    $listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, 0)
    $listener.Start(); $port = $listener.LocalEndpoint.Port; $listener.Stop(); return $port
}

function Wait-HttpReady {
    param([string]$Url, [int]$TimeoutSeconds = 30)
    $timer = [Diagnostics.Stopwatch]::StartNew()
    do {
        try { $response = Invoke-WebRequest -UseBasicParsing -Uri $Url -TimeoutSec 2; if ($response.StatusCode -eq 200) { return } } catch {}
        Start-Sleep -Milliseconds 200
    } while ($timer.Elapsed.TotalSeconds -lt $TimeoutSeconds)
    throw "Process did not become ready at $Url within $TimeoutSeconds seconds."
}

function Invoke-JsonRequest {
    param([string]$Method, [string]$Url, [object]$Body)
    try {
        $parameters = @{ Method=$Method; Uri=$Url; UseBasicParsing=$true; TimeoutSec=15 }
        if ($null -ne $Body) { $parameters.ContentType='application/json'; $parameters.Body=($Body | ConvertTo-Json -Depth 8) }
        $response = Invoke-WebRequest @parameters
        $json = if ($response.Content) { $response.Content | ConvertFrom-Json } else { $null }
        return [pscustomobject]@{ Status=[int]$response.StatusCode; Body=$json; Content=$response.Content }
    } catch [Net.WebException] {
        $response = $_.Exception.Response
        if ($null -eq $response) { throw }
        return [pscustomobject]@{ Status=[int]$response.StatusCode; Body=$null; Content='' }
    }
}

function Start-HarnessProcess {
    param([string]$FilePath, [string[]]$Arguments, [hashtable]$Environment, [string]$Stdout, [string]$Stderr)
    $info = [Diagnostics.ProcessStartInfo]::new()
    $info.FileName = $FilePath
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $info.Arguments = (($Arguments | ForEach-Object { if ($_ -match '\s') { '"' + $_.Replace('"','\"') + '"' } else { $_ } }) -join ' ')
    $previous = @{}
    foreach ($key in $Environment.Keys) { $previous[$key] = [Environment]::GetEnvironmentVariable($key, 'Process'); [Environment]::SetEnvironmentVariable($key, [string]$Environment[$key], 'Process') }
    $process = [Diagnostics.Process]::new(); $process.StartInfo = $info
    try { $null = $process.Start() }
    finally { foreach ($key in $Environment.Keys) { [Environment]::SetEnvironmentVariable($key, $previous[$key], 'Process') } }
    $process.BeginOutputReadLine(); $process.BeginErrorReadLine()
    $outEvent = "HolidayHubHarnessOut-$($process.Id)"
    $errEvent = "HolidayHubHarnessErr-$($process.Id)"
    Register-ObjectEvent $process OutputDataReceived -SourceIdentifier $outEvent -MessageData $Stdout -Action { if ($null -ne $EventArgs.Data) { Add-Content -LiteralPath $event.MessageData -Value $EventArgs.Data } } | Out-Null
    Register-ObjectEvent $process ErrorDataReceived -SourceIdentifier $errEvent -MessageData $Stderr -Action { if ($null -ne $EventArgs.Data) { Add-Content -LiteralPath $event.MessageData -Value $EventArgs.Data } } | Out-Null
    $process | Add-Member NoteProperty HarnessEventIds @($outEvent,$errEvent)
    return $process
}

function Stop-HarnessProcess {
    param($Process)
    if ($null -ne $Process) {
        if (-not $Process.HasExited) { Stop-Process -Id $Process.Id -Force; $Process.WaitForExit(5000) | Out-Null }
        if ($Process.PSObject.Properties.Name -contains 'HarnessEventIds') { foreach($id in $Process.HarnessEventIds) { Unregister-Event -SourceIdentifier $id -ErrorAction SilentlyContinue } }
    }
}
