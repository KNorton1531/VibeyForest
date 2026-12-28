using UnityEngine;
using UnityEngine.InputSystem;

// Hold Q to open the wheel, move the mouse towards a tool and let go to hold it.
// Runs before ForestWalker, so the camera stops turning on the same frame.
[DefaultExecutionOrder(-10)]
public sealed class ToolWheel : MonoBehaviour
{
    public ForestWalker walker;
    public CampGrabber grabber;
    public HeldTools tools;
    [Tooltip("How far the mouse has to move before it picks something.")]
    [Min(1)] public float deadZone = 25;
    [Tooltip("The furthest the pointer can get from the middle.")]
    [Min(1)] public float furthest = 70;

    const float Radius = 92;
    const float BoxWidth = 104;
    const float BoxHeight = 74;

    bool open;
    // From the middle of the wheel. Up is positive, like the mouse.
    Vector2 pointer;

    void Update()
    {
        Keyboard keys = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keys == null || mouse == null || walker.testing)
        {
            Close();
            return;
        }
        if (!open)
        {
            // CanInteract is false in the books and menus, where Q does something else.
            if (keys.qKey.wasPressedThisFrame && walker.CanInteract && tools.HasTools && !grabber.Held)
            {
                open = true;
                walker.choosing = true;
                pointer = Vector2.zero;
            }
            return;
        }
        bool cancelled = keys.escapeKey.wasPressedThisFrame || keys.f1Key.wasPressedThisFrame;
        if (cancelled || !walker.InControl || !tools.HasTools)
        {
            Close();
            return;
        }
        pointer = Vector2.ClampMagnitude(pointer + mouse.delta.ReadValue(), furthest);
        if (!keys.qKey.isPressed)
        {
            ToolType choice = Choice();
            if (choice != null)
            {
                tools.Select(choice.kind);
            }
            Close();
        }
    }

    // The tool the pointer is towards, or null while it's still in the middle.
    ToolType Choice()
    {
        if (pointer.magnitude < deadZone)
        {
            return null;
        }
        ToolType best = null;
        float bestMatch = 0;
        for (int i = 0; i < ToolBook.Wheel.Length; i++)
        {
            float match = Vector2.Dot(pointer.normalized, Direction(i));
            if (match > bestMatch)
            {
                best = ToolBook.Wheel[i];
                bestMatch = match;
            }
        }
        return best;
    }

    // Clockwise from the top.
    static Vector2 Direction(int index)
    {
        float angle = index * Mathf.PI * 2 / ToolBook.Wheel.Length;
        return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
    }

    void Close()
    {
        if (open)
        {
            open = false;
            walker.choosing = false;
        }
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused)
        {
            Close();
        }
    }

    void OnDisable()
    {
        Close();
    }

    void OnGUI()
    {
        if (!open || Event.current.type != EventType.Repaint)
        {
            return;
        }
        // In front of the other boxes.
        GUI.depth = -1;
        float scale = GameHud.Scale();
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Vector2 middle = new(Screen.width / scale * .5f, Screen.height / scale * .5f);
        ToolType choice = Choice();
        for (int i = 0; i < ToolBook.Wheel.Length; i++)
        {
            Vector2 direction = Direction(i);
            // The screen counts down from the top, so up has to be turned over.
            // The boxes are wider than they are tall, so the sides sit a little further out.
            float x = middle.x + direction.x * (Radius + 20);
            float y = middle.y - direction.y * Radius;
            Rect box = new(x - BoxWidth * .5f, y - BoxHeight * .5f, BoxWidth, BoxHeight);
            DrawTool(ToolBook.Wheel[i], box, ToolBook.Wheel[i] == choice);
        }
        GameHud.Fill(new Rect(middle.x + pointer.x * .5f - 3, middle.y - pointer.y * .5f - 3, 6, 6),
            GameHud.Accent, 1);
        GUI.matrix = oldMatrix;
    }

    void DrawTool(ToolType tool, Rect box, bool chosen)
    {
        Color colour = GameHud.Muted;
        GameHud.Panel(box, 1);
        if (chosen)
        {
            colour = GameHud.Accent;
            GameHud.Fill(new Rect(box.x + 6, box.y + 6, box.width - 12, box.height - 12), GameHud.Accent, .18f);
        }
        GameHud.Icon(tool.icon, box.center.x - 18, box.y + 11, 3, colour);
        GameHud.Text(new Rect(box.x, box.yMax - 25, box.width, 18), tool.name, 12, colour, 1,
            TextAnchor.MiddleCenter);
        if (tool.kind == tools.Selected)
        {
            // A small square in the corner marks what you're holding now.
            GameHud.Fill(new Rect(box.x + 10, box.y + 10, 5, 5), GameHud.Accent, 1);
        }
    }
}
