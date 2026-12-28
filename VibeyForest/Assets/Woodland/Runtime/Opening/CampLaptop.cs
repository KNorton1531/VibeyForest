using UnityEngine;
using UnityEngine.InputSystem;

// The laptop at camp. Hold left click to set it up, then click it to order upgrades.
// Runs after BugCatcher, CampGrabber and CampWork, so their clicks always win.
[DefaultExecutionOrder(37)]
public sealed class CampLaptop : MonoBehaviour
{
    public CampSetup camp;
    public BugCatcher catcher;
    public LaptopPage page;
    public GameObject model;
    // The see-through outline that shows where it goes.
    public GameObject ghost;
    [Min(.1f)] public float holdSeconds = 1.5f;

    // It's solid, so it won't appear while the player stands this close.
    const float ClearSpace = 1;

    bool aimed;
    bool holding;
    float progress;

    void Update()
    {
        if (camp.walker.testing)
        {
            return;
        }
        bool placing = camp.objectives.IsCurrent(CampTask.PlaceLaptop);
        bool placed = camp.objectives.IsDone(CampTask.PlaceLaptop);
        ghost.SetActive(placing);
        ShowModel(placed);

        Mouse mouse = Mouse.current;
        aimed = mouse != null && (placing || model.activeSelf) && IsAimedAt();
        if (aimed)
        {
            camp.walker.UseAim();
        }
        if (!aimed || !mouse.leftButton.isPressed)
        {
            StopHolding();
        }
        if (!aimed)
        {
            return;
        }
        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (placed)
            {
                aimed = false;
                page.Open();
                camp.objectives.Complete(CampTask.UseLaptop);
                return;
            }
            holding = true;
        }
        if (holding)
        {
            progress += Time.deltaTime / holdSeconds;
            if (progress >= 1)
            {
                StopHolding();
                camp.objectives.Complete(CampTask.PlaceLaptop);
            }
        }
    }

    void ShowModel(bool placed)
    {
        if (!placed)
        {
            model.SetActive(false);
        }
        else if (!model.activeSelf)
        {
            Vector3 gap = camp.walker.transform.position - transform.position;
            gap.y = 0;
            if (gap.magnitude > ClearSpace)
            {
                model.SetActive(true);
            }
        }
    }

    bool IsAimedAt()
    {
        if (camp.grabber.Held)
        {
            return false;
        }
        if (!holding && catcher.UsingClick)
        {
            return false;
        }
        return camp.walker.IsLookingAt(transform.position + Vector3.up * .5f, 3, .5f);
    }

    void StopHolding()
    {
        holding = false;
        progress = 0;
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !aimed)
        {
            return;
        }
        if (model.activeSelf)
        {
            GameHud.AimText("Use the laptop");
        }
        else
        {
            GameHud.WorkRing(progress, "Hold to set up the laptop");
        }
    }
}
