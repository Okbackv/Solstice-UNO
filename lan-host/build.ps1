# Rebuild the versioned SolsticeLanHost executable with the C# compiler that ships with Windows (.NET Framework 4.x).
# No NuGet packages, no Visual Studio and no internet access are required.
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$candidates = @(
  "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe",
  "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
)
$csc = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $csc) { throw "Cannot find csc.exe from .NET Framework 4.x. Run this on Windows 10/11 with .NET Framework 4.8 installed." }
$version = "1.6.0"
$out = Join-Path $here "SolsticeLanHost v$version.exe"
$icon = Join-Path $here "assets\solstice-icon.ico"
$iconArgs = @()
if (Test-Path -LiteralPath $icon) {
  $iconArgs += "/win32icon:$icon"
  $iconArgs += "/resource:$icon,SolsticeLanHost.solstice.ico"
}
$cscArgs = @(
  "/nologo", "/target:winexe", "/optimize+", "/platform:anycpu",
  "/r:System.dll", "/r:System.Core.dll", "/r:System.Drawing.dll", "/r:System.Windows.Forms.dll", "/r:System.Web.Extensions.dll", "/r:System.Net.Http.dll"
) + $iconArgs + @(
  "/out:$out", (Join-Path $here "src\HostLoc.cs"), (Join-Path $here "src\LanServer.cs"), (Join-Path $here "src\Program.cs")
)
& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }
Write-Host "Built $out"
