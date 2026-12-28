using UnityEngine;
using UnityEngine.InputSystem;

// Hold left click to put on the backpack, put it down, unpack it, and then pitch or build what was inside.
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
        if (aimed)
        {
            walker.UseAim();
        }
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
            if (!supply.settled && !supply.worn)
            {
                continue;
            }
            Vector3 gap = supply.WorkPosition - eyes.position;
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
        GameHud.WorkRing(aimed.progress, aimed.prompt);
    }

    void OnDisable()
    {
        Cancel();
    }
}
