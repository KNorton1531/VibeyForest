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
    Rigidbody hovered;
    CharacterJoint suspension;
    CampSupply heldSupply;
    int ignoredFrame = -1;
    Texture2D hand;
    GUIStyle weightStyle;

    // The grab hint is drawn at the display resolution, after the handheld effect.
    void Awake()
    {
        if (props)
        {
            var properties=new MaterialPropertyBlock();
            foreach(var body in props.GetComponentsInChildren<Rigidbody>(true))
            foreach(var renderer in body.GetComponentsInChildren<MeshRenderer>(true))
            {
                renderer.GetPropertyBlock(properties);
                properties.SetFloat("_PropLocalDetail",1);
                renderer.SetPropertyBlock(properties);
            }
        }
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
            hovered=null;
            return;
        }

        hovered = !held && TryTarget(out var target) ? target.rigidbody : null;
        if (mouse.leftButton.wasPressedThisFrame && !held && ignoredFrame != Time.frameCount) TryGrab();
        if (held && !mouse.leftButton.isPressed) Release();
    }

    internal bool TryTarget(out RaycastHit hit)
    {
        var eyes=walker.eyes.transform;
        hit=default;
        bool found=props && Physics.Raycast(eyes.position,eyes.forward,out hit,reach,Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore) && hit.rigidbody &&
            (hit.rigidbody.transform.IsChildOf(props) || hit.rigidbody.GetComponent<LooseStone>());
        if (found && hit.rigidbody.TryGetComponent<CampSupply>(out var supply) && supply.settled)
        {
            // It has reached its outline. CampWork takes over from here.
            return false;
        }
        return found;
    }

    internal bool TryGrab()
    {
        if (held || !TryTarget(out var hit)) return false;
        held=hit.rigidbody;
        suspension=held.GetComponent<CharacterJoint>();
        heldSupply=held.GetComponent<CampSupply>();
        grip=held.transform.InverseTransformPoint(hit.point);
        holdDistance=Mathf.Clamp(hit.distance,1.2f,2.5f);
        held.WakeUp();
        return true;
    }

    internal void Release()
    {
        held=null;
        suspension=null;
        heldSupply=null;
    }
    internal Rigidbody Held => held;

    // BugCatcher runs first and calls this when it has used the click.
    internal void IgnoreClick()
    {
        ignoredFrame = Time.frameCount;
    }

    void FixedUpdate()
    {
        if (!held) return;
        if (!walker.testing && (!walker.CanInteract || Mouse.current?.leftButton.isPressed != true))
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
        if (suspension)
        {
            // Pull across the chain's arc so the spring does not fight the fixed anchor.
            var chain=(held.worldCenterOfMass-suspension.connectedAnchor).normalized;
            held.AddForce(Vector3.ClampMagnitude(Vector3.ProjectOnPlane(force,chain),42),ForceMode.Force);
            return;
        }
        float strength=pullForce;
        float lift=.58f;
        if (heldSupply)
        {
            // The backpack is pulled harder as it falls behind, so it hops over bumps and rocks.
            float behind=Mathf.InverseLerp(.8f,2,(target-anchor).magnitude)*heldSupply.catchUp;
            strength+=pullForce*behind;
            lift+=behind;
        }
        // Heavy props stay partly loaded against the ground. Looking up still helps them slide or tip.
        if (held.mass>=16)
            force.y=Mathf.Min(force.y,held.mass*Physics.gravity.magnitude*lift);
        force=Vector3.ClampMagnitude(force,strength);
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
        if (Event.current.type!=EventType.Repaint) return;
        var center=new Vector2(Screen.width*.5f,Screen.height*.5f);
        Color old=GUI.color;
        GUI.color=new Color(0,0,0,.7f);
        GUI.DrawTexture(new Rect(center.x-2,center.y-2,5,5),Texture2D.whiteTexture);
        GUI.color=new Color(1,1,1,.9f);
        GUI.DrawTexture(new Rect(center.x-1,center.y-1,3,3),Texture2D.whiteTexture);
        var item=held ? held : hovered;
        if (walker.CanInteract && item)
        {
            int size=Mathf.Clamp(Mathf.RoundToInt(Screen.height/38f),16,34);
            var rect=new Rect(center.x-size*.5f,center.y+9,size,size);
            GUI.color=new Color(0,0,0,.8f);
            GUI.DrawTexture(new Rect(rect.x+1,rect.y+2,size,size),hand);
            GUI.color=held ? new Color(1,.79f,.44f) : Color.white;
            GUI.DrawTexture(rect,hand);
            var label=new Rect(center.x-150,rect.yMax+2,300,24);
            weightStyle ??= new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleCenter };
            weightStyle.fontSize=Mathf.Clamp(Mathf.RoundToInt(Screen.height/55f),12,20);
            string weight=item.mass.ToString("0.#",System.Globalization.CultureInfo.InvariantCulture)+" kg";
            if (item.TryGetComponent<CampSupply>(out var supply))
            {
                weight=supply.label+"  "+weight;
            }
            GUI.color=Color.white;
            weightStyle.normal.textColor=new Color(0,0,0,.88f);
            GUI.Label(new Rect(label.x+1,label.y+1,label.width,label.height),weight,weightStyle);
            weightStyle.normal.textColor=new Color(1,.96f,.85f);
            GUI.Label(label,weight,weightStyle);
        }
        GUI.color=old;
    }
}
