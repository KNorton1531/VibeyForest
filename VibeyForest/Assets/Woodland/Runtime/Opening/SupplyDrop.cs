using UnityEngine;
using UnityEngine.InputSystem;

// A crate of tools that floats down near camp on the first morning.
// Runs after BugCatcher, CampGrabber and CampWork, so their clicks always win.
[DefaultExecutionOrder(36)]
public sealed class SupplyDrop : MonoBehaviour
{
    public CampSetup camp;
    public BugCatcher catcher;
    public GameObject model;
    public GameObject parachute;
    public BoxCollider box;
    [Tooltip("Places on the trail where the crate can land.")]
    public Transform[] spots;
    [Min(1)] public float fallHeight = 40;
    [Min(1)] public float fallSeconds = 12;
    [Min(.1f)] public float holdSeconds = 1;
    [Min(1)] public float messageSeconds = 6;

    // The crate stays soft while the player stands this close, so it can't trap them.
    const float ClearSpace = 1.2f;

    // True from when it starts falling until it's opened.
    bool dropped;
    bool landed;
    float fallTime;
    bool aimed;
    bool holding;
    float progress;

    void Update()
    {
        if (camp.walker.testing)
        {
            return;
        }
        if (dropped && !camp.objectives.IsCurrent(CampTask.OpenTools))
        {
            // It was opened, or a debug button moved the opening somewhere else.
            Hide();
        }
        if (!dropped)
        {
            // CanInteract is false during the sleep fade, so this waits until the player has woken up.
            if (camp.walker.CanInteract && camp.objectives.IsCurrent(CampTask.OpenTools))
            {
                Drop();
            }
            return;
        }
        if (!landed)
        {
            Fall();
            return;
        }
        if (!box.enabled)
        {
            Vector3 gap = camp.walker.transform.position - transform.position;
            gap.y = 0;
            box.enabled = gap.magnitude > ClearSpace;
        }
        Open();
    }

    void Drop()
    {
        dropped = true;
        landed = false;
        fallTime = 0;
        transform.position = spots[Random.Range(0, spots.Length)].position;
        model.transform.localPosition = Vector3.up * fallHeight;
        box.enabled = false;
        parachute.SetActive(true);
        model.SetActive(true);
        camp.ShowMessage("Something is falling from the sky!", messageSeconds);
    }

    void Fall()
    {
        fallTime += Time.deltaTime;
        float fallen = Mathf.Clamp01(fallTime / fallSeconds);
        float height = fallHeight * (1 - fallen);
        // Swing gently, and straighten up just before the ground.
        float swing = Mathf.Sin(fallTime * 1.7f) * 7 * Mathf.Clamp01(height / 5);
        model.transform.localPosition = Vector3.up * height;
        model.transform.localRotation = Quaternion.Euler(swing, 0, swing * .6f);
        if (fallen >= 1)
        {
            landed = true;
            model.transform.localRotation = Quaternion.identity;
            parachute.SetActive(false);
        }
    }

    void Open()
    {
        aimed = IsAimedAt();
        if (aimed)
        {
            camp.walker.UseAim();
        }
        Mouse mouse = Mouse.current;
        if (!aimed || mouse == null || !mouse.leftButton.isPressed)
        {
            StopHolding();
        }
        if (aimed && mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            holding = true;
        }
        if (holding)
        {
            progress += Time.deltaTime / holdSeconds;
            if (progress >= 1)
            {
                Finish();
            }
        }
    }

    bool IsAimedAt()
    {
        if (camp.grabber.Held)
        {
            return false;
        }
        // Once the hold has started, a passing bug doesn't interrupt it.
        if (!holding && catcher.UsingClick)
        {
            return false;
        }
        return camp.walker.IsLookingAt(transform.position + Vector3.up * .3f, 3.2f, .6f);
    }

    void Finish()
    {
        camp.ShowMessage("A pickaxe, a bug net and a shovel! Click a bug to try the net.", messageSeconds);
        camp.objectives.Complete(CampTask.OpenTools);
        Hide();
    }

    void StopHolding()
    {
        holding = false;
        progress = 0;
    }

    void Hide()
    {
        dropped = false;
        aimed = false;
        StopHolding();
        model.SetActive(false);
    }

    void OnGUI()
    {
        if (Event.current.type == EventType.Repaint && aimed)
        {
            GameHud.WorkRing(progress, "Hold to open the crate");
        }
    }
}
