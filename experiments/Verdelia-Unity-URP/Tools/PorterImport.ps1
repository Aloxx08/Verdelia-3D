param([string]$name,[string]$source)
if($name -eq 'ResidentModels.cs'){
 $source=$source.Replace('internal static void ResidentUncached(Mesh m,AmbientActor actor,int age,bool detailed=false)', 'internal static void ResidentUncached(Mesh m,AmbientActor actor,int age,bool detailed=false,PorterPose porter=null)')
 $source=$source.Replace('float bob=moving?', 'if(porter!=null)gait*=porter.Motion;'+[Environment]::NewLine+'   float bob=moving?').Replace('+bob;', '+bob*(porter==null?1:porter.Motion);')
 $source=$source.Replace('    m.Material=7;'+[Environment]::NewLine+'    m.Taper(hip', '    m.Material=7;'+[Environment]::NewLine+'    m.Taper(hip')
 $source=$source.Replace('    m.Taper(hip,knee', '    if(porter!=null){float lift=(float)Math.Max(0,side*Math.Cos(actor.Phase))*porter.Motion;ankle.Y=swing*(.089f-.022f*porter.Load);ankle.Z=.04f+.034f*lift;knee.Y=.016f+ankle.Y*.48f+.021f*lift;knee.Z=.147f+.018f*lift;}'+[Environment]::NewLine+'    m.Taper(hip,knee')
 $source=$source.Replace('    if(actor.Working)', '    if(porter!=null)porter.Arms(side,ref elbow,ref wrist);'+[Environment]::NewLine+'    if(actor.Working)')
}
if($name -eq 'LogisticsModels.cs'){
 $source=$source.Replace('foreach(Porter p in world.Data.Porters){AmbientActor','foreach(Porter p in world.Data.Porters){if(PorterPilot){DrawPilotPorter(m,world,p);continue;}AmbientActor')
}
$source
