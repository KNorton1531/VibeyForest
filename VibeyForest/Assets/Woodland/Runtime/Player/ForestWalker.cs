using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class ForestWalker : MonoBehaviour
{
    public float speed = 3, sensitivity = .105f;
    [Min(0)] public float sprintSpeed = 4.8f;
    [Min(0)] public float jumpHeight = .41f;
    [Range(45,95)] public float fieldOfView = 68;
    public Camera eyes;
    public Handheld picture = new();
    void OnEnable() => picture.Attach(eyes);
    CharacterController body;
    float pitch = 7, vertical;
    public bool testing { get; private set; }
    // On while TentSleep fades to the next day. The player can't move, look or use anything.
    internal bool asleep;
    internal ForestFootsteps Footsteps { get; private set; }

    void Awake()
    {
        body = GetComponent<CharacterController>();
        eyes.fieldOfView = fieldOfView;
        Footsteps = new ForestFootsteps(this);
        testing = System.Array.Exists(System.Environment.GetCommandLineArgs(), a => a == "-checkWalk");
        if (!testing) Capture(true);
    }

    bool menuOpen;
    int menuFrame = -1;
    // On while the tool wheel is open. The player can still walk, but the mouse moves the wheel instead.
    internal bool choosing;
    int aimFrame = -1;
    // True when the player is in control, even if the tool wheel is open.
    internal bool InControl => isActiveAndEnabled && !asleep && !menuOpen && menuFrame!=Time.frameCount &&
        Cursor.lockState == CursorLockMode.Locked && Application.isFocused;
    public bool CanInteract => InControl && !choosing;

    // Anything that shows its own text under the dot, or wants the click, calls this every frame.
    // It stops the held tool from swinging at things like the crate and the tent.
    internal void UseAim()
    {
        aimFrame = Time.frameCount;
    }

    internal bool AimIsUsed => aimFrame == Time.frameCount;

    // True when the centre dot is within radius metres of this spot and the spot is close enough to use.
    public bool IsLookingAt(Vector3 spot, float reach, float radius)
    {
        if (!CanInteract)
        {
            return false;
        }
        Vector3 gap = spot - eyes.transform.position;
        float forward = Vector3.Dot(gap, eyes.transform.forward);
        float miss = (gap - eyes.transform.forward * forward).magnitude;
        return forward > 0 && gap.magnitude < reach && miss < radius;
    }

    public void SetMenu(bool open)
    {
        menuOpen = open;
        menuFrame = Time.frameCount;
        Capture(!open);
    }

    // Move without the controller blocking the jump to a new place.
    public void Teleport(Vector3 position)
    {
        body.enabled = false;
        transform.position = position;
        body.enabled = true;
        vertical = 0;
    }

    public void StartAt(Transform spot)
    {
        Teleport(spot.position);
        transform.rotation = spot.rotation;
        pitch = 7;
        eyes.transform.localRotation = Quaternion.Euler(pitch,0,0);
    }

    void Capture(bool active)
    {
        Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !active;
    }

    void OnDisable()
    {
        picture.Detach();
        if (!testing) Capture(false);
    }

    void Update()
    {
        if (testing) return;
        float dt=Mathf.Min(Time.deltaTime,.05f);
        if (menuOpen || menuFrame == Time.frameCount)
        {
            if(!body.isGrounded) Step(Vector3.zero,dt);
            return;
        }
        var keys = Keyboard.current;
        var mouse = Mouse.current;
        if (keys == null || mouse == null) return;
        if (keys.escapeKey.wasPressedThisFrame) Capture(false);
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                menuFrame=Time.frameCount;
                Capture(true);
            }
            if(!body.isGrounded) Step(Vector3.zero,dt);
            return;
        }
        if (asleep)
        {
            if (!body.isGrounded)
            {
                Step(Vector3.zero, dt);
            }
            return;
        }
        if (!choosing)
        {
            var delta = mouse.delta.ReadValue() * sensitivity;
            transform.Rotate(0, delta.x, 0);
            pitch = Mathf.Clamp(pitch - delta.y, -82, 82);
            eyes.transform.localRotation = Quaternion.Euler(pitch,0,0);
        }
        float x = keys.dKey.ReadValue() - keys.aKey.ReadValue();
        float z = keys.wKey.ReadValue() - keys.sKey.ReadValue();
        bool sprinting=keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed;
        Step(transform.TransformDirection(new Vector3(x,0,z).normalized),dt,keys.spaceKey.wasPressedThisFrame,sprinting);
    }

    public bool Step(Vector3 direction, float dt, bool jump=false, bool sprint=false)
    {
        const float gravity=18;
        bool wasGrounded=body.isGrounded && vertical<=0;
        if(wasGrounded)
            vertical=jump ? Mathf.Sqrt(2*gravity*jumpHeight) : -4;
        else
            vertical-=gravity*dt;
        Vector3 before=transform.position;
        float fallingSpeed=vertical;
        var hit=body.Move((direction*(sprint?sprintSpeed:speed)+Vector3.up*vertical)*dt);
        if((hit&CollisionFlags.Above)!=0 && vertical>0) vertical=0;
        if(!testing)
        {
            Vector3 delta=transform.position-before;
            delta.y=0;
            bool landed=!wasGrounded && body.isGrounded && fallingSpeed<-2.4f;
            Footsteps.Advance(direction.sqrMagnitude>0?delta.magnitude:0,sprint,body.isGrounded,landed);
        }
        return body.isGrounded;
    }
}

