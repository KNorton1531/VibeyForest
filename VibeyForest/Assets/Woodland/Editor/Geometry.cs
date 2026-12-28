using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

// Bake flat-shaded triangles by scenery group. Alpha stores surface IDs shared with Canopy.shader.
static partial class Woodland
{
    static readonly List<V> points = new();
    static readonly List<Color32> colors = new();
    static Transform root;
    static Material material;
    static System.Random random;
    static float R(float a=0,float b=1) => a+(b-a)*(float)random.NextDouble();
    enum Surface { Sky, Ground, Path, Pine, Leaves, Buds, Grass, Stone, Lake, Glint, Flame, Shore, Moss, Ember, Plain=255 }
    static Color C(int hex,float value=1,Surface surface=Surface.Plain)
    {
        var c = new Color((hex>>16)/255f, ((hex>>8)&255)/255f, (hex&255)/255f).linear * value;
        c.a=(byte)surface/255f;
        return c;
    }
    static GameObject Child(string name,V p)
    {
        var go=new GameObject(name);
        go.transform.SetParent(root);
        go.transform.position=p;
        return go;
    }
    static void Block(string name,V p,V size,float yaw=0)
    {
        var go=Child(name,p);
        go.transform.rotation=Quaternion.Euler(0,yaw,0);
        go.AddComponent<BoxCollider>().size=size;
    }
    static void Tri(V a,V b,V c,Color tint)
    {
        points.Add(a); points.Add(b); points.Add(c);
        Color32 col=tint;
        colors.Add(col); colors.Add(col); colors.Add(col);
    }
    static void Quad(V a,V b,V c,V d,Color tint)
    {
        Tri(a,b,c,tint); Tri(a,c,d,tint);
    }
    static GameObject Bake(string name,bool ground=false,bool shadow=true,V origin=default)
    {
        var mesh=BakeMesh(name,origin);
        var go=Child(name,origin);
        go.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        if(!shadow) renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        if(ground) go.AddComponent<MeshCollider>().sharedMesh=mesh;
        return go;
    }

    static Mesh BakeMesh(string name,V origin=default)
    {
        string path=Gen+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool fresh=!mesh;
        if(fresh) mesh=new Mesh {name=name};
        mesh.Clear();
        mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        if(origin!=V.zero)
            for(int i=0;i<points.Count;i++) points[i]-=origin;
        mesh.SetVertices(points); mesh.SetColors(colors);
        var indices=new int[points.Count];
        for(int i=0;i<indices.Length;i++) indices[i]=i;
        mesh.SetTriangles(indices,0);
        mesh.RecalculateNormals();
        if(fresh) AssetDatabase.CreateAsset(mesh,path);
        else EditorUtility.SetDirty(mesh);
        points.Clear(); colors.Clear();
        return mesh;
    }
    static V Rad(float a) => new V(Sin(a),0,Cos(a));
    static void Stem(V start,V end,float bottom,float top,Color col,int sides=6,float ragged=0)
    {
        V axis=(end-start).normalized;
        V right=V.Cross(axis,Abs(axis.z)<.9f?V.forward:V.right).normalized;
        V front=V.Cross(right,axis);
        V first=default,last=default,prev=default;
        for(int i=0;i<=sides;i++)
        {
            float angle=i*PI*2/sides;
            V dir=right*Sin(angle)+front*Cos(angle);
            V a=start+dir*bottom*(1+ragged*R(-.22f,.19f))+axis*ragged*bottom*R(-.22f,.14f);
            if(i==0) first=a;
            if(i==sides) a=first;
            V b=end+dir*top;
            if(i>0)
            {
                Tri(last,a,b,col);
                if(top>0) {Tri(last,b,prev,col); Tri(end,prev,b,col);}
                if(ragged>0) Tri(start-axis*bottom*.27f,a,last,col*new Color(.83f,.83f,.83f,1));
            }
            last=a; prev=b;
        }
    }
    static void Boulder(V p,V size,Color col,int n=7)
    {
        V tip=p+V.up*size.y;
        V lower=default,upper=default;
        float phase=R(0,6);
        for(int i=0;i<=n;i++)
        {
            V d=Rad(phase+2*PI*i/n);
            V lo=p+V.Scale(d-V.up*.22f,size);
            V hi=p+V.Scale(d*.74f+V.up*(.59f+.13f*d.x),size);
            if(i>0)
            {
                Tri(p-V.up*size.y,lo,lower,col);
                Quad(lower,lo,hi,upper,col);
                Tri(upper,hi,tip,col);
            }
            lower=lo; upper=hi;
        }
    }
}
