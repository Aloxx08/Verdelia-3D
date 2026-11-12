# Bake 512px R8 layers, preserving the original model colors in the shader.
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$project=Join-Path $PSScriptRoot '..'
$paths=@('Wood049','Bricks001','Plaster001','Metal032','Fabric001','RoofingTiles001','Concrete030','ThatchedRoof001A') | ForEach-Object {Join-Path $PSScriptRoot "CityTextureSources/${_}_1K-JPG_Color.jpg"}
$paths+=Join-Path $project 'Assets/Resources/Terrain/Rock030_1K-JPG_Color.jpg'
$paths+=Join-Path $project 'Assets/Resources/Shelter/Leather001_1K-JPG_Color.jpg'
$size=512
$bytes=[byte[]]::new($size*$size*12)
for($layer=0;$layer -lt $paths.Count;$layer++){
 $img=[Drawing.Bitmap]::new((Resolve-Path $paths[$layer]).Path)
 $tile=[Drawing.Bitmap]::new($img,$size,$size)
 $lum=[double[]]::new($size*$size);$sum=0.0
 for($y=0;$y -lt $size;$y++){for($x=0;$x -lt $size;$x++){
  $c=$tile.GetPixel($x,$y);$v=$c.R*.30+$c.G*.59+$c.B*.11;$lum[$y*$size+$x]=$v;$sum+=$v
 }}
 $mean=$sum/$lum.Length
 for($i=0;$i -lt $lum.Length;$i++){$bytes[$layer*$lum.Length+$i]=[byte][Math]::Clamp([Math]::Round(128+($lum[$i]-$mean)*1.9),12,244)}
 $tile.Dispose();$img.Dispose()
}
# Fine skin pores and directional hair fibres, generated specifically for the residents.
$rng=[Random]::new(911)
for($y=0;$y -lt $size;$y++){for($x=0;$x -lt $size;$x++){
 $i=$y*$size+$x
 $bytes[10*$size*$size+$i]=[byte](132+$rng.Next(-12,13)-$(if($rng.Next(19) -eq 0){29}else{0}))
 $bytes[11*$size*$size+$i]=[byte](128+39*[Math]::Sin(2*[Math]::PI*($x*47/$size+.14*[Math]::Sin(2*[Math]::PI*$y/$size)))+$rng.Next(-9,10))
}}
[IO.File]::WriteAllBytes((Join-Path (Resolve-Path $project) 'Assets/Resources/CitySurfaces/Grain.bytes'),$bytes)
