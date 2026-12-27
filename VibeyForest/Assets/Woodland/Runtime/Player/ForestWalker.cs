using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class ForestWalker : MonoBehaviour
{
    public float speed = 3, sensitivity = .105f;
    [Range(45,95)] public float fieldOfView = 68;
    public Camera eyes;
    public Handheld picture = new();
    void OnEnable() => picture.Attach(eyes);
    CharacterController body;
    float pitch = 7, vertical;
    public bool testing { get; private set; }

    void Awake()
    {
        body = GetComponent<CharacterController>();
        eyes.fieldOfView = fieldOfView;
        testing = System.Array.Exists(System.Environment.GetCommandLineArgs(), a => a == "-checkWalk");
        if (!testing) Capture(true);
    }

    bool menuOpen;
    int menuFrame = -1;
    public bool CanInteract => isActiveAndEnabled && !menuOpen && menuFrame!=Time.frameCount &&
        Cursor.lockState == CursorLockMode.Locked && Application.isFocused;

    public void SetMenu(bool open)
    {
        menuOpen = open;
        menuFrame = Time.frameCount;
        Capture(!open);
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
        if (testing || menuOpen || menuFrame == Time.frameCount) return;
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
            return;
        }
        var delta = mouse.delta.ReadValue() * sensitivity;
        transform.Rotate(0, delta.x, 0);
        pitch = Mathf.Clamp(pitch - delta.y, -82, 82);
        eyes.transform.localRotation = Quaternion.Euler(pitch,0,0);
        float x = keys.dKey.ReadValue() - keys.aKey.ReadValue();
        float z = keys.wKey.ReadValue() - keys.sKey.ReadValue();
        Step(transform.TransformDirection(new Vector3(x,0,z).normalized), Mathf.Min(Time.deltaTime,.05f));
    }

    public bool Step(Vector3 direction, float dt)
    {
        vertical = body.isGrounded ? -4 : vertical - 18 * dt;
        body.Move((direction * speed + Vector3.up * vertical) * dt);
        return body.isGrounded;
    }
}

