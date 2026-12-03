# Runs Black Screen from source, without an .exe, for PCs where Smart App Control blocks unsigned apps.
# Keep it next to BlackScreen.cs and start it with a shortcut whose target is:
#   powershell -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File BlackScreen.ps1
param([int]$TestSeconds = 0)

trap { # The console is hidden, so show startup errors instead of failing silently.
    Add-Type -AssemblyName System.Windows.Forms
    [void][System.Windows.Forms.MessageBox]::Show("$_", 'Black Screen could not start')
    exit 1
}

Add-Type -Path (Join-Path $PSScriptRoot 'BlackScreen.cs') -ReferencedAssemblies System.Windows.Forms, System.Drawing
$appArgs = if ($TestSeconds -gt 0) { @('--test-seconds', "$TestSeconds") } else { @() }
exit [Program]::Main([string[]]$appArgs)
