using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

static partial class Woodland
{
    static readonly Vector2[] bends={
        new(0,0),new(4,12),new(14,20),new(16,30),new(29,39),new(31,49),
        new(20,53),new(5,49),new(-6,42),new(-19,39),new(-30,28),
        new(-27,16),new(-18,6),new(-8,0)
    };
    static Vector2[] route;
    static void Trace()
    {
        int n=bends.Length;
        route=new Vector2[n*6];
        for(int i=0;i<n;i++)
        for(int j=0;j<6;j++)
        {
            Vector2 a=bends[(i+n-1)%n], b=bends[i], c=bends[(i+1)%n], d=bends[(i+2)%n];
            float t=j/6f;
            route[i*6+j]=b+.5f*t*((c-a)+t*((2*a-5*b+4*c-d)+t*(3*b-a-3*c+d)));
        }
    }
    static float Trail(float x,float z)
    {
        Vector2 p=new(x,z);
        float best=10000;
        Vector2 a=route[^1];
        foreach(var b in route)
        {
            var v=b-a;
            best=Min(best,(p-a-v*Clamp01(Vector2.Dot(p-a,v)/v.sqrMagnitude)).sqrMagnitude);
            a=b;
        }
        return Sqrt(best);
    }
    static float Shore(float x)=>55+3*Sin(x*.095f)+1.2f*Cos(x*.24f);
    static float H(float x,float z)
    {
        float bank=Shore(x)-z;
        float hill=4.8f+.95f*Sin(.13f*x+.08f*z)+.7f*Cos(.21f*z)
            +4*Exp(-((x+23)*(x+23)+(z-25)*(z-25))/320);
        float ground=Min(bank*.21f,hill*SmoothStep(.15f,1,bank/29));
        return Lerp(5.7f,ground,SmoothStep(0,1,(Sqrt(x*x+z*z)-6)/9));
    }
    static V P(float x,float z)=>new(x,H(x,z),z);
    static void Land()
    {
        for(int i=-150;i<150;i++)
        for(int j=-115;j<125;j++)
        {
            float x=i*.5f,z=j*.5f;
            float trail=Trail(x,z);
            float noise=PerlinNoise(47+x*.18f,80+z*.18f);
            float camp=Sqrt(x*x+z*z);
            int tint=Shore(x)-z<2?0xc7bb94:
                trail<.77f+.56f*noise || camp<4+noise?0xb99a70:
                trail<1.6f || camp<5.6f?0x9a985d:
                noise>.63f?0x96ac58:noise<.37f?0x608349:0x789a4b;
            Quad(P(x,z),P(x,z+.5f),P(x+.5f,z+.5f),P(x+.5f,z),C(tint,R(.94f,1.06f),tint==0xb99a70?Surface.Path:tint==0xc7bb94?Surface.Shore:Surface.Ground));
        }
        Bake("Moss and trail",true);
        for(int i=-61;i<61;i++)
        {
            float slope=Shore(i+1)-Shore(i);
            Block("Waterline",new(i+.5f,1,Shore(i+.5f)-.1f),new(1.25f,6,.22f),-Atan(slope)*Rad2Deg);
        }
        Block("South",new(0,5,-48),new(122,30,1));
        foreach(int sign in new[]{-1,1}) Block("Slope",new(60*sign,5,5),new(1,30,130));
        for(int i=0;i<32;i++)
        {
            V a=Rad(i*PI/16)*300,b=Rad((i+1)*PI/16)*300;
            Quad(a-V.up*160,b-V.up*160,b+V.up*240,a+V.up*240,C(0,1,Surface.Sky));
            Tri(a+V.up*240,b+V.up*240,V.up*240,C(0,1,Surface.Sky));
        }
        Bake("Sky",false,false);
        Quad(new(-240,0,40),new(-240,0,250),new(240,0,250),new(240,0,40),C(0x64b7c0,1,Surface.Lake));
        for(int i=0;i<1100;i++)
        {
            float x=R(-110,110);
            V a=new(x,.018f,R(Shore(x),140));
            V b=a+V.right*R(.4f,5);
            Quad(a,b,b+V.forward*.12f,a+V.forward*.05f,C(i%3==0?0xc3eddb:0x499db1,1,Surface.Glint));
        }
        Bake("Lake",false,false);
        for(int i=-13;i<=13;i++)
        {
            V p=new(i*13,-3,R(119,145));
            Boulder(p,new(31,R(9,22),28),C(0x356661,1,Surface.Stone));
            for(int k=0;k<38;k++)
            {
                V f=p+new V(R(-12,12),2,R(-24,-16));
                Stem(f,f+V.up*R(6,16),R(1,3),0,C(0x174841,1,Surface.Pine),5);
            }
        }
        Bake("Far shore");
    }
}
