$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$root=Split-Path $PSScriptRoot -Parent
$b=New-Object Drawing.Bitmap(2048,2048)
$g=[Drawing.Graphics]::FromImage($b)
$g.Clear([Drawing.Color]::FromArgb(149,112,75))
$v=@(-2,2,-1,3,-3,1,0,2)
$ends=@(640,1536,1024,384,1408,768,1728,1152)
$pen=New-Object Drawing.Pen([Drawing.Color]::FromArgb(119,91,62),3)
for($i=0;$i -lt 8;$i++){
 $br=New-Object Drawing.SolidBrush([Drawing.Color]::FromArgb(149+$v[$i],112+$v[$i],75+$v[$i]))
 $g.FillRectangle($br,0,($i*256),2048,256)
 $br.Dispose()
 $g.DrawLine($pen,0,($i*256),2048,($i*256))
 $g.DrawLine($pen,$ends[$i],($i*256),$ends[$i],(($i+1)*256))
}
$b.Save((Join-Path $root 'source/eight_board_layout.png'))
$g.Dispose();$pen.Dispose()
$sm=New-Object Drawing.Bitmap(512,512)
$gg=[Drawing.Graphics]::FromImage($sm);$gg.DrawImage($b,0,0,512,512)
$sm.Save((Join-Path $root 'source/eight_board_layout_preview.png'))
$gg.Dispose();$sm.Dispose();$b.Dispose()
