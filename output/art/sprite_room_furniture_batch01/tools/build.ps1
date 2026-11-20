$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Web.Extensions
Add-Type -ReferencedAssemblies System.Drawing,System.Web.Extensions -Path (Join-Path $PSScriptRoot 'BuildFurniture.cs')
[BuildFurniture]::Run((Split-Path $PSScriptRoot -Parent))
Write-Output 'Three modular furniture sprites assembled.'
