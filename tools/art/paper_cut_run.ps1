param([string]$cmd)
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -Path (Join-Path $PSScriptRoot "cut.cs")
Invoke-Expression $cmd
