Shader "Vibey/Canopy"
{
 Properties {
   [HideInInspector] _TerrainBlend("Terrain Blend", 2D) = "black" {}
   [HideInInspector] _HasTerrainBlend("Has Terrain Blend", Float) = 0
   [HideInInspector] _PropLocalDetail("Prop Local Detail", Float) = 0
 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 #include "CampStudy.hlsl"
 float4 _ForestTime; // daylight, twilight, season, clock active
 float4 _WoodlandWeather; // precipitation, cloud cover, wind, winter
 float _WeatherCloudTravel;
 float _WeatherPuddles;
 float4 _ForestVisibility; // ground mist, exceptional clarity
 float3 _ForestSun, _ForestLamp;
 float4 _ForestFire; // position, brightness. Zero until the campfire is lit.
 TEXTURE2D(_TerrainBlend);
 SAMPLER(sampler_TerrainBlend);
 CBUFFER_START(UnityPerMaterial)
 float _HasTerrainBlend;
 float _PropLocalDetail;
 CBUFFER_END
 // IDs baked by Woodland.Surface. Collapse the same faces in all three passes.
 #define SKY 0
 #define GROUND 1
 #define PATH 2
 #define PINE 3
 #define LEAVES 4
 #define BUDS 5
 #define GRASS 6
 #define STONE 7
 #define LAKE 8
 #define GLINT 9
 #define FLAME 10
 #define SHORE 11
 #define MOSS 12
 #define EMBER 13
 struct V {
   float4 pos:SV_POSITION;
   float3 world:TEXCOORD0;
   float3 n:TEXCOORD1;
   float3 detailPosition:TEXCOORD2;
   float3 detailNormal:TEXCOORD3;
   float4 c:COLOR;
 };
 int SeasonIndex() { return _ForestTime.w>0 ? (int)_ForestTime.z : 2; }
 V vert(float4 p:POSITION,float3 n:NORMAL,float4 c:COLOR){
   V o;
   int id=(int)round(c.a*255);
   int season=SeasonIndex();
   bool hidden = (season==3 && (id==LEAVES || id==BUDS || id==GRASS)) || (season==0 && id==BUDS);
   if(hidden) p.xyz=0;
   o.world=TransformObjectToWorld(p.xyz);
   if(!hidden && _CampStudy.z>0 && (id==GRASS || id==LEAVES || id==BUDS || id==PINE))
   {
       float phase=dot(o.world.xz,float2(.58,.42));
       float gust=sin(CampBeat()*1.8+phase)*.7+sin(CampBeat()*3.1-phase*.44)*.3;
       float amplitude=id==GRASS?.13:id==PINE?.046:.084;
       float sway=(.17*CampWeight(o.world)+_WoodlandWeather.z*.82)*_CampStudy.z;
       o.world.xz+=float2(1,.34)*gust*amplitude*sway;
   }
   o.pos=TransformWorldToHClip(o.world);
   o.n=TransformObjectToWorldNormal(n);
   o.detailPosition=lerp(o.world,p.xyz,_PropLocalDetail);
   o.detailNormal=lerp(o.n,n,_PropLocalDetail);
   o.c=c;
   return o;
 }
 ENDHLSL
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex pictureVert
 #pragma fragment frag
 V pictureVert(float4 p:POSITION,float3 n:NORMAL,float4 c:COLOR)
 {
     V o=vert(p,n,c);
     int id=(int)round(c.a*255);
     if(_CampStudy.y>0 && o.pos.w>.5 && (id==PINE || id==LEAVES || id==BUDS || id==GRASS))
     {
         // Quantize a fraction of one low-resolution pixel in the visible colour pass.
         float2 grid=float2(_ScaledScreenParams.x/_ScaledScreenParams.y,1)*_CampStudy.w*2;
         float2 pixel=o.pos.xy/o.pos.w*grid;
         o.pos.xy+=(round(pixel)-pixel)/grid*o.pos.w*(_CampStudy.y*CampWeight(o.world));
     }
     return o;
 }
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE

 float CloudNoise(float2 p)
 {
   float2 cell=floor(p);
   float2 f=frac(p);
   f=f*f*(3-2*f);
   return lerp(lerp(CampHash(cell),CampHash(cell+float2(1,0)),f.x),
       lerp(CampHash(cell+float2(0,1)),CampHash(cell+1),f.x),f.y);
 }

 float3 skyColor(float3 v,float3 sun,float3 haze,float day,float dusk,float cold){
   float3 top=lerp(float3(.006,.012,.055),lerp(float3(.09,.41,.74),float3(.22,.49,.75),cold),day);
   top=lerp(top,float3(.15,.105,.32),dusk*.83);
   float3 sky=lerp(haze,top,smoothstep(-.08,.66,v.y));
   float s=saturate(dot(v,sun)), m=saturate(dot(v,-sun));
   sky+=float3(1,.49,.17)*pow(s,13)*dusk*.57;
   sky+=float3(1,.82,.51)*(pow(s,230)*.58+smoothstep(.9984,.9987,s)*2);
   sky+=float3(.47,.68,1)*(pow(m,130)*.22+smoothstep(.999,.9992,m))*(1-day);
   float2 cell=v.xz/(v.y+1.1)*155;
   float sparkle=frac(sin(dot(floor(cell),float2(72.41,19.33)))*438.71);
   float star=1-smoothstep(.035,.16,length(frac(cell)-.5));
   sky+=step(.966,sparkle)*star*(1-day)*smoothstep(.03,.33,v.y)*.87;
   float2 cloudUV=v.xz/max(.18,v.y+.14)*2.3-float2(1,.34)*_WeatherCloudTravel;
   float cloudPattern=CloudNoise(cloudUV)*.69+CloudNoise(cloudUV*2.8+9)*.31;
   float cloudCover=_WoodlandWeather.y;
   float threshold=lerp(.83,.31,cloudCover);
   float cloudEdge=smoothstep(threshold-.06,threshold+.07,cloudPattern);
   float cloudAlpha=cloudEdge*smoothstep(.025,.20,v.y)*saturate(cloudCover*5);
   float3 cloudColour=lerp(float3(.046,.067,.12),float3(.74,.81,.85),day);
   cloudColour=lerp(cloudColour,float3(.59,.39,.33),dusk*.56);
   cloudColour*=lerp(.98,.58,saturate(cloudCover*.57+_WoodlandWeather.x*.43));
   cloudColour+=saturate(pow(s,8))*dusk*float3(.23,.09,.025);
   sky=lerp(sky,cloudColour,cloudAlpha*lerp(.68,.98,cloudCover));
   return sky;
 }

 float3 surface(float3 c,int id,int season,float3 p,float3 n){
   float3 snow=float3(.79,.89,.97);
   if (id==PATH) {
       if(season==3) return float3(.30,.40,.49)*c.r*2;
       if(season==0) return c*float3(.83,.82,.9);
       return c;
   }
   if (id==GROUND || id==MOSS || id==GRASS || id==SHORE) {
       if(season==3) return snow*(.86+.34*c.g);
       if(id==SHORE) return c;
       if(season==0) return lerp(c*float3(1.15,1.4,.98),float3(.31,.205,.098),
            smoothstep(.4,1.3,sin(.72*p.x)+cos(1.2*p.z))*.74);
       if(season==1) return c*float3(.56,.95,1.25);
       float patch=saturate(.46+.32*sin(p.x*.63+p.z*.37)+.27*cos(p.z*.93));
       return lerp(c*float3(1.4,.78,.56),float3(.73,.235,.031)*(.4+c.g),patch);
   }
   if(id==LEAVES || id==BUDS){
       if(season==0) return c*float3(1.5,1.45,.62);
       if(season==1) return c*float3(.32,.80,1.05);
       return lerp(float3(.82,.147,.014),float3(1,.59,.034),saturate(c.g*1.95-.51));
   }
   if(id==PINE){
       if(season==3) return n.y>.26 ? snow*(.71+c.g) : c*float3(.7,.85,1.2);
       if(season==0) return c*float3(1.16,1.15,.83);
       return c;
   }
   if(id==STONE && season==3 && n.y>.45) return snow;
   return c;
 }

 float2 TerrainCoverage(float2 world, float2 uv, float2 softCoverage)
 {
   // World-aligned texels give the edge small steps without following the terrain mesh grid.
   const float cellsPerMetre=9;
   float2 cell=floor(world*cellsPerMetre);
   float2 origin=(cell+.5)/cellsPerMetre;
   float2 footprintX=ddx(uv), footprintY=ddy(uv);
   float2 snappedUV=uv+(origin-world)/float2(150,120);
   float2 coverage=SAMPLE_TEXTURE2D_GRAD(_TerrainBlend,sampler_TerrainBlend,snappedUV,
       footprintX,footprintY).rg;
   coverage=smoothstep(.11,.89,coverage);
   float2 variation=float2(CampHash(cell),CampHash(cell+31))-.5;
   float2 bands=floor(coverage*4+.5+variation*.92)*.25;
   float footprint=max(length(ddx(world)),length(ddy(world)))*cellsPerMetre;
   float strength=.72*(1-smoothstep(.65,1.75,footprint));
   return lerp(softCoverage,saturate(bands),strength);
 }

 float3 PuddleColour(float3 ground, float3 world, float3 normal, float3 viewRay,
                     float3 haze, float daylight, float onTrail)
 {
   // Stable shallow pools on flat ground, with pixel-shaped rims.
   float2 texel=(floor(world.xz*18)+.5)/18;
   float2 cell=floor(texel/2.1);
   float seed=CampHash(cell+103);
   if(seed>lerp(.36,.75,onTrail) || normal.y<.95) return ground;
   float2 offset=(float2(CampHash(cell+17),CampHash(cell-42))-.5)*.44;
   float2 p=texel-(cell+.5)*2.1-offset;
   p=float2(p.x+p.y*(seed-.5),p.y*1.55);
   float radius=lerp(.10,.69,_WeatherPuddles)*lerp(.61,1.1,seed);
   float edge=length(p)+.047*CampHash(floor(texel*18)+37);
   float pool=(1-smoothstep(radius-.035,radius+.025,edge))*smoothstep(.025,.18,_WeatherPuddles);
   if(pool<=0) return ground;
   float grazing=pow(1-saturate(-viewRay.y),3);
   float ripple=sin(texel.x*8+texel.y*22-CampBeat()*7);
   float lightLine=step(.94,ripple)*_WoodlandWeather.x*.031;
   float3 reflected=haze*lerp(.17,.44,daylight)+lightLine;
   float3 water=lerp(ground*.54,reflected,.32+.48*grazing);
   return lerp(ground,water,pool*.88);
 }

 float MistLayer(float height)
 {
   // The bank and lake retain more mist than the ridge.
   return .23+.77*exp(-max(height-.8,0)*.19);
 }

 half4 frag(V i):SV_Target {
   float3 ray=i.world-_WorldSpaceCameraPos;
   float3 v=normalize(ray);
   int id=(int)round(i.c.a*255);
   int season=SeasonIndex();
   float cold=season==3?1:0;
   float day=_ForestTime.w>0?_ForestTime.x:1;
   float dusk=_ForestTime.y;
   float3 sun=_ForestTime.w>0?_ForestSun:float3(-.5,.8,.32);
   float3 haze=lerp(float3(.046,.082,.165),float3(.68,.825,.83),day);
   if(season==0) haze=lerp(haze,float3(.91,.86,.68),.54*day);
   if(season==1) haze=lerp(haze,float3(.32,.74,.94),.46*day);
   haze=lerp(haze,float3(.94,.367,.22),dusk*.83);
   haze=lerp(haze,lerp(float3(.06,.082,.13),float3(.49,.57,.62),day),
       _WoodlandWeather.y*.26+_WoodlandWeather.x*.24);
   float3 mistTint=lerp(float3(.075,.112,.176),
       lerp(float3(.65,.76,.76),float3(.73,.72,.64),dusk*.6),day);
   if(id==SKY)
   {
       float3 sky=skyColor(v,sun,haze,day,dusk,cold);
       float horizon=1-smoothstep(.015,.28,abs(v.y));
       return half4(lerp(sky,mistTint,horizon*_ForestVisibility.x*.78),1);
   }

   Light light=GetMainLight(TransformWorldToShadowCoord(i.world));
   float3 ambient=lerp(float3(.092,.149,.29),float3(.46,.56,.65),day);
   ambient=lerp(ambient,float3(.34,.235,.34),.58*dusk);
   ambient=lerp(ambient,ambient*float3(.85,.91,1),_WoodlandWeather.y);
   float area=CampWeight(i.world);
   float art=_CampStudy.x*area;
   ambient=lerp(ambient,ambient*float3(.86,.86,1.24),art);
   float3 c;
   float pathWeight=id==PATH?1:0;
   float textureWeight=_CampStudy.x*lerp(.52,1,area);
   bool terrain=id==GROUND || id==PATH || id==SHORE;
   if(terrain && _HasTerrainBlend>.5)
   {
       float2 uv=(i.world.xz+float2(75,57.5))/float2(150,120);
       float3 blend=SAMPLE_TEXTURE2D(_TerrainBlend,sampler_TerrainBlend,uv).rgb;
       blend.rg=TerrainCoverage(i.world.xz,uv,blend.rg);
       pathWeight=blend.r*(1-blend.g);
       float3 mossBase=lerp(float3(.117,.231,.064),float3(.294,.414,.103),blend.b);
       float3 dirtBase=float3(.485,.328,.165)*lerp(.91,1.09,blend.b);
       float3 moss=surface(mossBase,GROUND,season,i.world,i.n);
       float3 dirt=surface(dirtBase,PATH,season,i.world,i.n);
       float3 sand=surface(float3(.572,.497,.294),SHORE,season,i.world,i.n);
       if(textureWeight>0)
       {
           moss=CampSurface(moss,i.world,i.n,GROUND,textureWeight,cold);
           dirt=CampSurface(dirt,i.world,i.n,PATH,textureWeight,cold);
           sand=CampSurface(sand,i.world,i.n,PATH,textureWeight*.55,cold);
       }
       c=lerp(lerp(moss,dirt,blend.r),sand,blend.g);
   }
   else
   {
       c=surface(i.c.rgb,id,season,i.world,i.detailNormal);
       if(textureWeight>0) c=CampSurface(c,i.detailPosition,i.detailNormal,id,textureWeight,cold);
   }
   if(terrain || id==STONE)
       c*=lerp(1,.73,_WoodlandWeather.x*(1-_WoodlandWeather.w));
   float3 rgb=c*(ambient*(.85+.15*i.n.y)+light.color*saturate(dot(i.n,light.direction))*light.shadowAttenuation);
   if(season!=3) rgb+=float3(.039,.057,.092)*(1-day)*pathWeight;
   if(terrain && _WeatherPuddles>.025)
       rgb=PuddleColour(rgb,i.world,i.n,v,haze,day,pathWeight);
   if(id==LAKE || id==GLINT){
       float3 lake=season==0?float3(.234,.61,.61):season==1?float3(.057,.37,.54):
                   season==2?float3(.116,.405,.45):float3(.25,.406,.56);
       float gleam=pow(saturate(dot(reflect(v,float3(0,1,0)),sun)),40);
       rgb=lerp(float3(.022,.083,.15),lake,day);
       rgb=lerp(rgb,haze,lerp(.28,.16,_ForestVisibility.y)*saturate(1+v.y*3)+.31*dusk);
       rgb+=float3(1,.59,.27)*gleam*(.24+dusk*.55);
       if(id==GLINT) rgb*=i.c.r>.3?1.65:.76;
   }
   float3 lampDelta=i.world-_ForestLamp;
   float flicker=1+_CampStudy.z*(.048*sin(CampBeat()*7)+.024*sin(CampBeat()*13));
   float warmth=(1-day*.9)*flicker;
   float r2=dot(lampDelta,lampDelta);
   rgb+=c*float3(1,.355,.07)*warmth*max(0,5/(.55+r2)-.13)*_ForestTime.w;
   float3 fireDelta=i.world-_ForestFire.xyz;
   rgb+=c*float3(1,.33,.06)*(1-day*.88)*max(0,4.2/(.7+dot(fireDelta,fireDelta))-.13)*_ForestFire.w;
   if(id==FLAME) rgb=float3(1.6,.76,.19)*flicker;
   // Cracks that glow by themselves and slowly breathe. Dimmer at night, when little else is lit.
   if(id==EMBER) rgb=i.c.rgb*lerp(.8,1.9,day)*(1+.16*sin(CampBeat()*2+i.world.x));
   // Warm light scattered around the lantern, only when the view reaches it.
   float3 toLamp=_ForestLamp-_WorldSpaceCameraPos;
   float t=clamp(dot(v,toLamp),0,length(ray));
   float3 miss=toLamp-v*t;
   rgb+=float3(1,.34,.065)*exp(-dot(miss,miss)*7)*warmth*.49*_ForestTime.w;
   float d=length(ray);
   float baseline=(.004*d+.000054*d*d)*lerp(1,.31,_ForestVisibility.y);
   float rainDepth=.006*_WoodlandWeather.x*d;
   rgb=lerp(rgb,haze,1-exp(-baseline-rainDepth));
   if(_ForestVisibility.x>0)
   {
       float eyeHeight=_WorldSpaceCameraPos.y;
       float layer=(MistLayer(eyeHeight)+4*MistLayer((eyeHeight+i.world.y)*.5)+MistLayer(i.world.y))/6;
       float mistDepth=max(0,d-3.5)*.037*_ForestVisibility.x*layer;
       rgb=lerp(rgb,mistTint,1-exp(-mistDepth));
   }
   return half4(rgb,1);
 }
 ENDHLSL
 }
 Pass {
   Tags { "LightMode"="ShadowCaster" }
   ColorMask 0
   HLSLPROGRAM
   #pragma vertex shadowVert
   #pragma fragment empty
   float3 _LightDirection;
   float4 shadowVert(float4 p:POSITION,float3 n:NORMAL,float4 c:COLOR):SV_POSITION {
       V o=vert(p,n,c);
       return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.world,o.n,_LightDirection)));
   }
   half4 empty():SV_Target { return 0; }
   ENDHLSL
 }
 Pass {
   Tags { "LightMode"="DepthOnly" }
   Cull Off
   ColorMask R
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment depth
   float depth(V i):SV_Target { return i.pos.z; }
   ENDHLSL
 }
 }
}




