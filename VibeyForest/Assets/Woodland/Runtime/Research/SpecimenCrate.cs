using UnityEngine;
using UnityEngine.InputSystem;

// The crate at camp. Hold left click to pack your bugs, and click to read the letter in the morning.
// Runs after BugCatcher, CampGrabber and CampWork, so their clicks always win.
[DefaultExecutionOrder(35)]
public sealed class SpecimenCrate : MonoBehaviour
{
    public ForestWalker walker;
    public CampSetup camp;
    public BugCatcher catcher;
    public ResearchLog research;
    public LetterPage page;
    // The part you can see. It stays hidden until camp is ready.
    public GameObject model;
    public GameObject letter;
    public BoxCollider box;
    [Min(.1f)] public float holdSeconds = 1;
    [Min(1)] public float messageSeconds = 6;

    // The crate won't appear while the player stands this close to its spot, in metres.
    const float ClearSpace = 1.2f;

    bool aimed;
    bool holding;
    float progress;
    // The day the letter message was last shown on. 0 means it hasn't been shown.
    int toldDay;

    void Update()
    {
        if (walker.testing)
        {
            return;
        }
        ShowModel();
        letter.SetActive(research.HasLetter);
        TellAboutLetter();

        Mouse mouse = Mouse.current;
        aimed = mouse != null && IsAimedAtCrate();
        if (aimed)
        {
            walker.UseAim();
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
            if (research.HasLetter)
            {
                page.Open(research.TakeLetter(), research.Credits);
                camp.objectives.Add(CampTask.ReadLetter, 1);
                aimed = false;
                return;
            }
            // Only a new press counts, so another job can't flow straight into packing.
            holding = research.BagCount > 0 && research.CrateRoom > 0;
        }
        if (holding)
        {
            progress += Time.deltaTime / holdSeconds;
            if (progress >= 1)
            {
                Pack();
            }
        }
    }

    void ShowModel()
    {
        if (!camp.Ready)
        {
            model.SetActive(false);
        }
        else if (!model.activeSelf)
        {
            // It's solid, so wait until the player is out of the way.
            Vector3 gap = walker.transform.position - transform.position;
            gap.y = 0;
            if (gap.magnitude > ClearSpace)
            {
                model.SetActive(true);
            }
        }
    }

    void TellAboutLetter()
    {
        // CanInteract is false during the fade, so this waits until the player has woken up.
        if (research.HasLetter && model.activeSelf && walker.CanInteract && toldDay != camp.clock.Day)
        {
            toldDay = camp.clock.Day;
            camp.ShowMessage("A letter is waiting on your crate.", messageSeconds);
        }
    }

    bool IsAimedAtCrate()
    {
        if (!walker.CanInteract || !model.activeSelf || camp.grabber.Held)
        {
            return false;
        }
        // Once the hold has started, a passing bug doesn't interrupt it.
        if (!holding && catcher.UsingClick)
        {
            return false;
        }
        Transform eyes = walker.eyes.transform;
        bool found = Physics.Raycast(eyes.position, eyes.forward, out RaycastHit hit, camp.grabber.reach,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        return found && hit.collider == box;
    }

    void StopHolding()
    {
        holding = false;
        progress = 0;
    }

    void Pack()
    {
        // Only as many as fit. The rest stay in the bag.
        int count = research.PackCrate();
        string packed = ResearchLog.BugCountText(count);
        camp.objectives.Add(CampTask.PackCrate, count);
        camp.objectives.Add(CampTask.PackMore, count);
        StopHolding();
        if (research.CrateRoom == 0)
        {
            camp.ShowMessage(packed + " packed. The crate is full for today.", messageSeconds);
        }
        else
        {
            camp.ShowMessage(packed + " packed. Expect a letter in the morning.", messageSeconds);
        }
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !aimed)
        {
            return;
        }
        if (research.HasLetter)
        {
            GameHud.AimText("Read the letter");
        }
        else if (research.CrateRoom == 0)
        {
            GameHud.AimText("Full for today (" + CountText() + ")");
        }
        else if (research.BagCount > 0)
        {
            int count = Mathf.Min(research.BagCount, research.CrateRoom);
            GameHud.WorkRing(progress,
                "Hold to pack " + ResearchLog.BugCountText(count) + " (" + CountText() + " today)");
        }
        else if (research.CrateCount > 0)
        {
            GameHud.AimText("Packed for tonight (" + CountText() + ")");
        }
        else
        {
            GameHud.AimText("Catch some bugs to pack in here");
        }
    }

    string CountText()
    {
        return research.CrateCount + "/" + research.CrateSpaces;
    }

    void OnDisable()
    {
        StopHolding();
        aimed = false;
    }
}
