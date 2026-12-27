using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

static partial class Woodland
{
    static void Tree(V p,float h,bool birch,bool distant)
    {
        float r=h*(birch?.018f:.024f);
        V up=V.up*h;
        var bark=C(birch?0xe7e3ce:0x614335,R(.8f,1.15f));
        Stem(p-V.up*.45f,p+up*.91f,r,r*.36f,bark,7);
        if(!distant)
        {
            var trunk=Child(birch?"Birch":"Pine",p+V.up*2).AddComponent<CapsuleCollider>();
            trunk.radius=r; trunk.height=6;
        }
        if(birch)
        {
            for(int i=0;i<17;i++)
            {
                float t=R(.01f,.65f);
                V d=Rad(R(0,6.28f)),side=V.Cross(d,V.up)*r*.68f;
                V a=p+up*t+d*r*(1.04f-.68f*t);
                Tri(a-side,a+side,a+V.up*R(.04f,.19f),C(0x443c38));
            }
            for(int i=0;i<5;i++)
            {
                V a=p+up*(.32f+.093f*i);
                V b=a+Rad(i*2.4f)*h*(.19f-.04f*i)+up*.22f;
                Stem(a,b,r*.49f,.035f,bark,5);
                Boulder(b,new V(.17f,.21f,.17f)*h*R(.78f,1.18f),C(i<2?0x78a443:0xaaca52,R(.85f,1.12f),i%2==0?Surface.Leaves:Surface.Buds));
            }
        }
        else
        {
            float brightness=R(.68f,1.2f);
            V lean=Rad(R(0,6))*h*.036f;
            for(int i=0;i<4;i++)
            {
                V a=p+up*(.32f+.142f*i)+lean*(i*.25f);
                Stem(a,a+up*(.36f-.019f*i)+lean*.3f,h*(.216f-.031f*i),0,
                    C(i==0?0x16483c:i==1?0x205e48:i==2?0x307253:0x42875b,brightness,Surface.Pine),9,1);
            }
            if(!distant)
            for(int i=0;i<4;i++)
            {
                V a=p+up*R(.21f,.42f);
                Stem(a,a+Rad(i*2.4f)*h*.089f+up*.036f,r*.33f,.01f,bark,4);
            }
        }
    }
    static void Forest()
    {
        for(int i=-22;i<=22;i++)
        for(int j=-17;j<=14;j++)
        {
            float x=i*4.1f+R(-1.65f,1.65f),z=j*4.1f+R(-1.65f,1.65f);
            bool far=Abs(x)>60 || z< -48;
            if(z>Shore(x)-R(3,9) || x*x+z*z<51 || Trail(x,z)<2.35f) continue;
            if(z>0 && Abs(x-.36f*z)<2.2f+.055f*z || z>32 && x>2 && x<36) continue;
            if(!far && R()<.31f) continue;
            Tree(P(x,z),R(7,15),R()<(x< -6 && z>6?.8f:.066f),far);
        }
        Tree(P(-.7f,8),12,false,false);
        Tree(P(6.6f,8),13,false,false);
        Bake("Canopy");
        for(int i=0;i<5300;i++)
        {
            float x=R(-62,62),z=R(-48,58);
            V p=P(x,z);
            float path=Trail(x,z);
            if(p.y<-.16f || x*x+z*z<23 || path<1.38f) continue;
            if(i%11==0 || p.y<.24f)
            {
                float r=Min(path-1,R(.27f,1.46f));
                Boulder(p,new V(1,.79f,.84f)*r,C(0x747978,R(.62f,1.28f),Surface.Stone));
                if(r>.52f)
                {
                    var rock=Child("Granite",p).AddComponent<SphereCollider>();
                    rock.radius=r*.83f;
                    if(p.y>1) Boulder(p+V.up*r*.45f,new V(.69f,.38f,.61f)*r,C(0x79933b,1,Surface.Moss));
                }
                continue;
            }
            float height=R(.15f,.54f);
            Color blade=C(p.y<.65f?0xb7b453:i%2==0?0x91b841:0x56923b,R(.72f,1.18f),Surface.Grass);
            for(int k=0;k<8;k++)
            {
                V d=Rad(R(0,6.28f)),a=p+d*R(.02f,.35f)-V.up*.095f;
                V w=V.Cross(d,V.up)*height*.24f;
                Tri(a-w,a+w,a+(V.up*R(.63f,1.55f)+d*.52f)*height,blade);
            }
        }
        Bake("Granite and sedges");
    }
    static void Camp()
    {
        CampCanvas();
        Bake("Canvas and lantern");
        V tent=P(-2.2f,2.55f)+new V(-.61f,0,.79f)*1.6f;
        Block("Tent",tent+V.up,new(3.25f,2,3.3f),-38);
    }

    static void CampCanvas()
    {
        CampTent();
        CampRing();
    }

    static void CampTent()
    {
        V t=P(-2.2f,2.55f), right=new(.79f,0,.61f),back=new(-.61f,0,.79f);
        V peak=t+V.up*2.24f, rear=back*3.3f;
        var canvas=C(0xda8343);
        var trim=C(0x613d30);
        foreach(int s in new[]{-1,1})
        {
            V basePt=t+right*1.65f*s;
            Quad(basePt,peak,peak+rear,basePt+rear,canvas);
            Tri(basePt,peak,t+right*s*.92f,C(0xffb762));
            Stem(basePt,peak,.045f,.045f,trim);
            Stem(basePt,basePt+rear,.085f,.085f,trim);
            Stem(peak+rear*.6f,basePt+rear*.6f+right*s*.86f,.016f,.016f,C(0xefd197));
        }
        Tri(t-right*.98f+back*.04f,peak+back*.04f,t+right*.98f+back*.04f,C(0x382638));
        Stem(peak,peak+rear,.065f,.065f,trim);
    }

    static void CampRing()
    {
        V ring=P(2.9f,1.5f);
        Stem(ring,ring+V.up*.04f,.79f,.79f,C(0x49392f),14);
        for(int i=0;i<12;i++) Boulder(ring+Rad(i*PI/6)*.81f,new(.24f,.22f,.24f),C(0x776860,R(.7f,1.22f)),5);
    }

    static Transform CampLantern()
    {
        var trim=C(0x613d30);
        V post=P(-.37f,2.65f);
        Stem(post,post+V.up*.17f,.23f,.18f,C(0x666c62,1,Surface.Stone),8);
        Stem(post,post+V.up*1.78f,.075f,.064f,trim);
        Stem(post+V.up*1.72f-V.right*.12f,post+V.up*1.72f+V.right*.54f,.055f,.05f,trim);
        var stand=Bake("Anchored lamppost",origin:post);
        stand.isStatic=true;
        ColliderBox(stand,V.up*.085f,new(.42f,.17f,.42f));
        ColliderBox(stand,V.up*.93f,new(.16f,1.7f,.16f));
        ColliderBox(stand,V.up*1.72f+V.right*.20f,new(.68f,.10f,.11f));

        V hinge=post+V.up*1.67f+V.right*.41f;
        V lamp=hinge-V.up*.92f;
        Color chain=C(0x655a47);
        for(int link=0;link<5;link++)
        {
            V middle=hinge-V.up*(.034f+.071f*link);
            V side=link%2==0?V.right:V.forward;
            for(int edge=0;edge<8;edge++)
            {
                float a=edge*PI/4, b=(edge+1)*PI/4;
                Stem(middle+side*(.031f*Sin(a))+V.up*(.044f*Cos(a)),
                    middle+side*(.031f*Sin(b))+V.up*(.044f*Cos(b)),.009f,.009f,chain,4);
            }
        }
        LanternBody(lamp,C(0xffdf78,1,Surface.Flame));
        var go=Bake("Swinging lantern",origin:hinge);
        ColliderBox(go,lamp-hinge+V.up*.23f,new(.38f,.59f,.38f));
        var body=CampBody(go,2.4f);
        body.angularDamping=.55f;
        body.maxAngularVelocity=6;
        var joint=go.AddComponent<CharacterJoint>();
        joint.autoConfigureConnectedAnchor=false;
        joint.anchor=V.zero;
        joint.connectedAnchor=hinge;
        joint.lowTwistLimit=new SoftJointLimit { limit=-45 };
        joint.highTwistLimit=new SoftJointLimit { limit=45 };
        joint.swing1Limit=new SoftJointLimit { limit=45 };
        joint.swing2Limit=new SoftJointLimit { limit=45 };
        joint.enableProjection=true;
        joint.projectionDistance=.035f;
        var glow=new GameObject("Lantern glow anchor").transform;
        glow.SetParent(go.transform,false);
        glow.localPosition=lamp-hinge+V.up*.18f;
        return glow;
    }

    static void LanternBody(V lamp,Color glass)
    {
        var trim=C(0x613d30);
        Stem(lamp,lamp+V.up*.36f,.144f,.144f,glass,8);
        Stem(lamp-V.up*.06f,lamp,.18f,.18f,trim,8);
        Stem(lamp+V.up*.34f,lamp+V.up*.49f,.22f,.05f,trim,8);
        Stem(lamp+V.up*.48f,lamp+V.up*.59f,.022f,.022f,trim);
        for(int i=0;i<4;i++)
        {
            V a=lamp+Rad(i*PI/2)*.143f;
            Stem(a,a+V.up*.36f,.016f,.016f,trim,4);
        }
    }

    static void ColliderBox(GameObject go,V center,V size)
    {
        var block=go.AddComponent<BoxCollider>();
        block.center=center;
        block.size=size;
    }

    static Rigidbody CampBody(GameObject go,float kg)
    {
        var body=go.AddComponent<Rigidbody>();
        body.mass=kg;
        body.interpolation=RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
        body.angularDamping=.9f;
        return body;
    }

    static void CampRock(string name,float x,float z,float radius,float kg)
    {
        V p=P(x,z)+V.up*(radius*.72f+.035f);
        Boulder(p,new V(1,.72f,.86f)*radius,C(0x858782,1,Surface.Stone));
        var go=Bake(name,origin:p);
        var collider=go.AddComponent<MeshCollider>();
        collider.sharedMesh=go.GetComponent<MeshFilter>().sharedMesh;
        collider.convex=true;
        CampBody(go,kg);
    }
}
