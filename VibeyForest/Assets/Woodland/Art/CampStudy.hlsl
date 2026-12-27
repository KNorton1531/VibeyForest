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
        return glint?.15:pebble?-.17:0;
    }
    if(surface==1 || surface==12) {
        bool tuft=pos.y==0 && abs(pos.x)<=1 || pos.y==1 && abs(pos.x)==1;
        bool tip=pos.y==2 && pos.x==1;
        return tip?.36:tuft?(seed>.65?-.28:.23):0;
    }
    if(surface==7) {
        return pos.x==floor(pos.y*.5) && abs(pos.y)<3 ? -.25 :
               pos.x==1 && pos.y==1 ? .17 : 0;
    }
    if(surface==3 || surface==4 || surface==5) {
        return pos.y==abs(pos.x) && abs(pos.x)<3 ? .25 :
               pos.y==abs(pos.x)-1 && abs(pos.x)<3 ? -.15 : 0;
    }
    // Sparse vertical grain for trunks and fine diagonal weave for fabric.
    return pos.x==0 && abs(pos.y)<3 ? -.22 : pos.x==1 && pos.y==2 ? .13 : 0;
}

float3 CampSurface(float3 colour,float3 p,float3 n,int id,float weight,float cold)
{
    if(id==8 || id==9 || id==10 || id==11 || id==6) return colour;
    // Existing meshes share coordinates. Project details in world space so they stay on the asset.
    float2 uv=(id==1 || id==2 || id==12) ? p.xz*22 :
        (abs(n.x)>abs(n.z) ? p.zy : p.xy)*18;
    if(id==255) uv.y*=.53;
    float footprint=max(length(ddx(uv)),length(ddy(uv)));
    float detail=1-smoothstep(.7,2,footprint);
    // At distance the base colour gradually takes over. Near the camera the texels stay crisp.
    float motif=CampMotif(uv,id);
    return colour*(1+motif*detail*weight*lerp(1,.57,cold));
}
#endif
