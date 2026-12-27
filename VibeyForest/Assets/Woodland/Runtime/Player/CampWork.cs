using UnityEngine;
using UnityEngine.InputSystem;

// Hold left click on something that has settled at its outline to unpack, pitch or build it.
// Runs after CampGrabber, so picking up a loose item always wins.
[DefaultExecutionOrder(30)]
public sealed class CampWork : MonoBehaviour
{
    public ForestWalker walker;
    public CampGrabber grabber;
    public CampSetup setup;
    [Min(1)] public float reach = 4;
    [Tooltip("How far the centre dot can be from the middle of the job, in metres.")]
    [Min(.1f)] public float aimRadius = 1.1f;

    CampSupply aimed;
    CampSupply working;

    internal CampSupply Working => working;
    internal CampSupply Aimed => aimed;

    void Update()
    {
        if (walker.testing)
        {
            return;
        }
        Mouse mouse = Mouse.current;
        // Escape, losing focus and opening F1 all end up here.
        if (mouse == null || !walker.CanInteract)
        {
            Cancel();
            return;
        }
        Work(mouse.leftButton.wasPressedThisFrame, mouse.leftButton.isPressed, Time.deltaTime);
    }

    internal void Work(bool pressed, bool down, float seconds)
    {
        aimed = null;
        if (!grabber.Held && !grabber.TryTarget(out _))
        {
            aimed = FindJob();
        }
        // Only a new press starts work, so dragging something here can't flow straight into it.
        if (pressed && aimed)
        {
            StopWorking();
            working = aimed;
        }
        if (!down)
        {
            StopWorking();
        }
        if (!working)
        {
            return;
        }
        if (working != aimed)
        {
            // Looking away pauses the job and keeps its progress.
            working.StopShaking();
            return;
        }
        working.AddProgress(seconds);
        if (working.progress >= 1)
        {
            CampSupply finished = working;
            Cancel();
            setup.FinishWork(finished);
        }
    }

    public void Cancel()
    {
        StopWorking();
        aimed = null;
    }

    void StopWorking()
    {
        if (working)
        {
            working.StopShaking();
        }
        working = null;
    }

    CampSupply FindJob()
    {
        CampSupply best = null;
        float bestMiss = aimRadius;
        Transform eyes = walker.eyes.transform;
        foreach (CampSupply supply in setup.Everything())
        {
            if (!supply.settled)
            {
                continue;
            }
            Vector3 gap = supply.transform.position - eyes.position;
            float forward = Vector3.Dot(gap, eyes.forward);
            float miss = (gap - eyes.forward * forward).magnitude;
            if (forward > 0 && gap.magnitude < reach && miss < bestMiss)
            {
                best = supply;
                bestMiss = miss;
            }
        }
        return best;
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !aimed)
        {
            return;
        }
        float scale = GameHud.Scale();
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Vector2 middle = new(Screen.width / scale * .5f, Screen.height / scale * .5f);

        // A ring of square dots that fills clockwise from the top.
        const int dots = 20;
        const float radius = 20;
        for (int i = 0; i < dots; i++)
        {
            float angle = i * Mathf.PI * 2 / dots;
            float x = middle.x + Mathf.Sin(angle) * radius;
            float y = middle.y - Mathf.Cos(angle) * radius;
            Color colour = GameHud.Muted;
            float strength = .6f;
            if (aimed.progress * dots > i)
            {
                colour = GameHud.Accent;
                strength = 1;
            }
            GameHud.Fill(new Rect(x - 2.5f, y - 2.5f, 5, 5), Color.black, .6f);
            GameHud.Fill(new Rect(x - 1.5f, y - 1.5f, 3, 3), colour, strength);
        }
        Rect label = new(middle.x - 120, middle.y + radius + 9, 240, 20);
        GameHud.Text(new Rect(label.x + 1, label.y + 1, 240, 20), aimed.prompt, 14, Color.black, .85f,
            TextAnchor.MiddleCenter);
        GameHud.Text(label, aimed.prompt, 14, GameHud.Cream, 1, TextAnchor.MiddleCenter);
        GUI.matrix = oldMatrix;
    }

    void OnDisable()
    {
        Cancel();
    }
}
