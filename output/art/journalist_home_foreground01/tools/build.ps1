$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Web.Extensions
Add-Type -ReferencedAssemblies System.Drawing,System.Web.Extensions -Path (Join-Path $PSScriptRoot 'PrepareForeground.cs')
[PrepareForeground]::Run((Split-Path $PSScriptRoot -Parent))
