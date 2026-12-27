using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(20)]
public sealed class CampGrabber : MonoBehaviour
{
    public ForestWalker walker;
    public Transform props;
    [Min(1)] public float reach = 3.1f;
    [Min(1)] public float pullForce = 195;

    Rigidbody held;
    Vector3 grip;
    float holdDistance;
    bool canGrab;
    Texture2D hand;

    // The grab hint is drawn at the display resolution, after the handheld effect.
    void Awake()
    {
        string[] rows = {
            ".....##.........", "....####........", "....####........", "....####........",
            "....####.##.....", "....########....", "....##########..", "....###########.",
            ".##.###########.", "###############.", ".##############.", "..#############.",
            "...###########..", "....##########..", ".....########...", ".....########..."
        };
        hand = new Texture2D(16,16,TextureFormat.RGBA32,false) { filterMode=FilterMode.Point };
        var pixels = new Color32[256];
        for (int y=0;y<16;y++)
        for (int x=0;x<16;x++)
            pixels[(15-y)*16+x] = rows[y][x]=='#' ? new Color32(255,246,218,255) : new Color32(0,0,0,0);
        hand.SetPixels32(pixels);
        hand.Apply(false,true);
    }

    void Update()
    {
        if (walker.testing) return;
        var mouse=Mouse.current;
        if (!walker.CanInteract || mouse==null)
        {
            Release();
            canGrab=false;
            return;
        }

        canGrab = !held && TryTarget(out _);
        if (mouse.middleButton.wasPressedThisFrame && !held) TryGrab();
        if (held && !mouse.middleButton.isPressed) Release();
    }

    internal bool TryTarget(out RaycastHit hit)
    {
        var eyes=walker.eyes.transform;
        hit=default;
        return props && Physics.Raycast(eyes.position,eyes.forward,out hit,reach,Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore) && hit.rigidbody && hit.rigidbody.transform.IsChildOf(props);
    }

    internal bool TryGrab()
    {
        if (held || !TryTarget(out var hit)) return false;
        held=hit.rigidbody;
        grip=held.transform.InverseTransformPoint(hit.point);
        holdDistance=Mathf.Clamp(hit.distance,1.2f,2.5f);
        held.WakeUp();
        return true;
    }

    internal void Release() => held=null;
    internal Rigidbody Held => held;

    void FixedUpdate()
    {
        if (!held) return;
        if (!walker.testing && (!walker.CanInteract || Mouse.current?.middleButton.isPressed != true))
        {
            Release();
            return;
        }
        var eyes=walker.eyes.transform;
        Vector3 anchor=held.transform.TransformPoint(grip);
        if ((anchor-eyes.position).sqrMagnitude > (reach+1.2f)*(reach+1.2f))
        {
            Release();
            return;
        }

        float distance=holdDistance;
        if (Physics.Raycast(eyes.position,eyes.forward,out var blocker,distance,Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore) && blocker.rigidbody!=held)
            distance=Mathf.Max(.35f,blocker.distance-.22f);

        Vector3 target=eyes.position+eyes.forward*distance;
        Vector3 force=(target-anchor)*245-held.GetPointVelocity(anchor)*31;
        // Heavy props stay partly loaded against the ground. Looking up still helps them slide or tip.
        if (held.mass>=16)
            force.y=Mathf.Min(force.y,held.mass*Physics.gravity.magnitude*.58f);
        force=Vector3.ClampMagnitude(force,pullForce);
        // A fixed force budget makes a heavier body slower and limits what can be lifted.
        Vector3 lever=anchor-held.worldCenterOfMass;
        held.AddForce(force,ForceMode.Force);
        held.AddTorque(Vector3.Cross(lever,force)*.46f-held.angularVelocity*2.8f,ForceMode.Force);
    }

    void OnDisable() => Release();
    void OnApplicationFocus(bool focused) { if (!focused) Release(); }
    void OnDestroy() { if (hand) Destroy(hand); }

    void OnGUI()
    {
        if (Event.current.type!=EventType.Repaint || !walker.CanInteract) return;
        var center=new Vector2(Screen.width*.5f,Screen.height*.5f);
        Color old=GUI.color;
        if (held || canGrab)
        {
            int size=Mathf.Clamp(Mathf.RoundToInt(Screen.height/38f),16,34);
            var rect=new Rect(center.x-size*.5f,center.y-size*.5f,size,size);
            GUI.color=new Color(0,0,0,.8f);
            GUI.DrawTexture(new Rect(rect.x+1,rect.y+2,size,size),hand);
            GUI.color=held ? new Color(1,.79f,.44f) : Color.white;
            GUI.DrawTexture(rect,hand);
        }
        else
        {
            GUI.color=new Color(0,0,0,.7f);
            GUI.DrawTexture(new Rect(center.x-2,center.y-2,5,5),Texture2D.whiteTexture);
            GUI.color=new Color(1,1,1,.86f);
            GUI.DrawTexture(new Rect(center.x-1,center.y-1,3,3),Texture2D.whiteTexture);
        }
        GUI.color=old;
    }
}
