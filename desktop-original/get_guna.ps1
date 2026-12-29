$ErrorActionPreference = 'Stop'
try {
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    $root = Split-Path -Parent $MyInvocation.MyCommand.Path
    $lib  = Join-Path $root 'WebStudio\lib'
    $tmp  = Join-Path $env:TEMP ('guna_' + [guid]::NewGuid())
    New-Item -ItemType Directory -Force $lib, $tmp | Out-Null
    Write-Host 'Downloading Guna.UI2.WinForms 2.0.4.7 from nuget.org ...'
    (New-Object Net.WebClient).DownloadFile('https://www.nuget.org/api/v2/package/Guna.UI2.WinForms/2.0.4.7', "$tmp\guna.zip")
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::ExtractToDirectory("$tmp\guna.zip", "$tmp\x")
    $all = Get-ChildItem "$tmp\x\lib" -Recurse -Filter Guna.UI2.dll
    $dll = $null
    foreach ($n in 'net45','net40','net461','net472','net48') {
        if (-not $dll) { $dll = $all | Where-Object { $_.Directory.Name -eq $n } | Select-Object -First 1 }
    }
    if (-not $dll) { throw 'No .NET Framework version of Guna.UI2.dll found in the package.' }
    Copy-Item $dll.FullName $lib -Force
    Unblock-File (Join-Path $lib 'Guna.UI2.dll')
    Write-Host "Done. Saved to $lib" -ForegroundColor Green
} catch {
    Write-Host "Failed: $($_.Exception.Message)" -ForegroundColor Red
}
