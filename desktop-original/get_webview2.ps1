$ErrorActionPreference = 'Stop'
try {
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    $root = Split-Path -Parent $MyInvocation.MyCommand.Path
    $lib  = Join-Path $root 'WebStudio\lib\webview2'
    $tmp  = Join-Path $env:TEMP ('wv2_' + [guid]::NewGuid())
    New-Item -ItemType Directory -Force $lib, "$lib\x86", "$lib\x64", $tmp | Out-Null
    Write-Host 'Downloading Microsoft.Web.WebView2 from nuget.org ...'
    (New-Object Net.WebClient).DownloadFile('https://www.nuget.org/api/v2/package/Microsoft.Web.WebView2', "$tmp\wv2.zip")
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::ExtractToDirectory("$tmp\wv2.zip", "$tmp\x")
    $net = Get-ChildItem "$tmp\x\lib" -Directory | Where-Object { $_.Name -like 'net4*' } | Sort-Object Name | Select-Object -First 1
    if (-not $net) { throw 'No .NET Framework build found in the package.' }
    Copy-Item "$($net.FullName)\Microsoft.Web.WebView2.WinForms.dll" $lib -Force
    Copy-Item "$($net.FullName)\Microsoft.Web.WebView2.Core.dll" $lib -Force
    Copy-Item "$tmp\x\runtimes\win-x86\native\WebView2Loader.dll" "$lib\x86" -Force
    Copy-Item "$tmp\x\runtimes\win-x64\native\WebView2Loader.dll" "$lib\x64" -Force
    Get-ChildItem $lib -Recurse -Filter *.dll | ForEach-Object { Unblock-File $_.FullName }
    # copy next to the program so Preview finds them
    foreach ($cfg in 'Debug', 'Release') {
        $out = Join-Path $root "WebStudio\bin\$cfg"
        New-Item -ItemType Directory -Force $out, "$out\x86", "$out\x64" | Out-Null
        Copy-Item "$lib\*.dll" $out -Force
        Copy-Item "$lib\x86\*.dll" "$out\x86" -Force
        Copy-Item "$lib\x64\*.dll" "$out\x64" -Force
    }
    Write-Host 'Done. Preview now opens with the Microsoft Edge engine inside the app.' -ForegroundColor Green
    Write-Host 'If you ever clean the project, run this again (or copy the files from WebStudio\lib\webview2 next to WebStudio.exe).'
    Write-Host 'The Edge WebView2 Runtime comes with Windows 11 and most Windows 10 PCs. If Preview still shows the basic engine, install it from https://go.microsoft.com/fwlink/p/?LinkId=2124703'
} catch {
    Write-Host "Failed: $($_.Exception.Message)" -ForegroundColor Red
}
