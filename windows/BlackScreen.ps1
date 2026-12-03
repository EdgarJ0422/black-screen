# Runs Black Screen from source, without an .exe, for PCs where Smart App Control blocks unsigned apps.
# Keep it next to BlackScreen.cs and start it with a shortcut whose target is:
#   powershell -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File BlackScreen.ps1
param([int]$TestSeconds = 0)

trap { # The console is hidden, so show startup errors instead of failing silently.
    Add-Type -AssemblyName System.Windows.Forms
    $err = $_.Exception.ToString() # Full chain, so the failing line is visible.
    Set-Content (Join-Path $env:TEMP 'BlackScreen-error.txt') $err
    [void][System.Windows.Forms.MessageBox]::Show($err, 'Black Screen could not start')
    exit 1
}

Add-Type -Path (Join-Path $PSScriptRoot 'BlackScreen.cs') -ReferencedAssemblies System.Windows.Forms, System.Drawing
$appArgs = [string[]]@() # Assign directly: an empty array returned from an if-expression becomes $null.
if ($TestSeconds -gt 0) { $appArgs = [string[]]@('--test-seconds', "$TestSeconds") }
exit [Program]::Main([string[]]$appArgs)
