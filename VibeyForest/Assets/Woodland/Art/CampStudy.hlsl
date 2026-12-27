#ifndef VIBEY_CAMP_STUDY
#define VIBEY_CAMP_STUDY
// Fixed study area around the tent and the first turn in the trail.
float4 _CampStudy; // surface, shimmer, motion, grid height

float CampWeight(float3 p)
{
    return 1 - smoothstep(13,20,length(p.xz-float2(1,4)));
}

float CampBeat()
{
    return floor(_Time.y * 10) * .1;
}

float CampHash(float2 cell)
{
    float3 p=frac(float3(cell.xyx)*.1031);
    p+=dot(p,p.yzx+33.33);
    return frac((p.x+p.y)*p.z);
}

float CampMotif(float2 uv, int surface)
{
    // Each tile places a small cluster on its own 8 by 8 grid.
    float2 pixel=floor(uv);
    float2 tile=floor(pixel/8);
    float seed=CampHash(tile);
    float2 pos=pixel-tile*8-floor(float2(seed,frac(seed*13))*5)-1;
    if(surface==2) {
        bool pebble=abs(pos.x)+abs(pos.y*1.5)<1.9;
        bool glint=pos.y==1 && pos.x==0;
        float grit=step(.78,CampHash(pixel+17))*.055-.025;
        return grit+(glint?.17:pebble?-.19:0);
    }
    if(surface==1 || surface==12) {
        bool tuft=pos.y==0 && abs(pos.x)<=1 || pos.y==1 && abs(pos.x)==1;
        bool tip=pos.y==2 && pos.x==1;
        return tip?.36:tuft?(seed>.65?-.28:.23):0;
    }
    if(surface==7) {
        float fleck=CampHash(pixel+43);
        float mineral=fleck>.92?.18:fleck<.14?-.13:0;
        return mineral+(pos.x==floor(pos.y*.5) && abs(pos.y)<3 ? -.22 : 0);
    }
    if(surface==3 || surface==4 || surface==5) {
        float cluster=seed>.32?.24:.17;
        return pos.y==abs(pos.x) && abs(pos.x)<3 ? cluster :
               pos.y==abs(pos.x)-1 && abs(pos.x)<3 ? -.18 : 0;
    }
    // Stagger short marks beside the coarser vertical grain.
    float grain=pos.x==0 && abs(pos.y)<3 ? -.23 : pos.x==1 && pos.y==2 ? .16 : 0;
    return grain+(seed>.68 && pos.x==2 && abs(pos.y)<2 ? -.12 : 0);
}

float3 CampSurface(float3 colour,float3 p,float3 n,int id,float weight,float cold)
{
    if(id==8 || id==9 || id==10 || id==11) return colour;
    // Existing meshes share coordinates. Project details in world space so they stay on the asset.
    float2 uv=(id==1 || id==2 || id==12 || (id==7 && abs(n.y)>.58)) ? p.xz*22 :
        (abs(n.x)>abs(n.z) ? p.zy : p.xy)*18;
    bool canvas=id==255 && p.x<0 && p.x>-7 && p.z>1 && p.z<6 &&
        colour.r>colour.g*1.45 && colour.g>colour.b*1.35 && colour.r>.31;
    if(id==255) uv.y*=canvas?1.4:.53;
    float footprint=max(length(ddx(uv)),length(ddy(uv)));
    float detail=1-smoothstep(.7,2,footprint);
    // At distance the base colour gradually takes over. Near the camera the texels stay crisp.
    float motif=CampMotif(uv,id==6?4:id);
    if(canvas)
    {
        float2 cell=floor(uv);
        motif=lerp(motif,frac((cell.x+cell.y)*.5)>.1?.10:-.075,.72);
    }
    return colour*(1+motif*detail*weight*lerp(1,.57,cold));
}
#endif
