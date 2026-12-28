using UnityEngine;
using UnityEngine.InputSystem;

// A place at camp that takes one kind of find for the research contact, such as the bug bin.
// Hold left click to drop off. The site with the letter is also where the morning letter lies.
// To add a site, see DepositSetup in the Editor folder.
// Runs after BugCatcher, CampGrabber and CampWork, so their clicks always win.
[DefaultExecutionOrder(35)]
public sealed class DepositSite : MonoBehaviour
{
    public ItemKind kind;
    [Tooltip("What the messages call it.")]
    public string siteName = "bug bin";
    [Tooltip("Shown when it's empty and the player has nothing for it.")]
    public string emptyPrompt = "Catch some bugs to put in here";
    [Tooltip("How many finds it takes each day.")]
    [Min(1)] public int spacesPerDay = 6;

    public ForestWalker walker;
    public CampSetup camp;
    public BugCatcher catcher;
    public ResearchLog research;
    // The part you can see. It stays hidden until camp is ready.
    public GameObject model;
    // Only one site has these two.
    public GameObject letter;
    public LetterPage page;
    [Min(.1f)] public float holdSeconds = 1;
    [Min(1)] public float messageSeconds = 6;

    // The site won't appear while the player stands this close to its spot, in metres.
    const float ClearSpace = 1.2f;

    bool aimed;
    bool holding;
    float progress;
    // The day the letter message was last shown on. 0 means it hasn't been shown.
    int toldDay;

    // Everything here asks this for the limit, so an upgrade can add to it later.
    int Spaces => spacesPerDay;
    // An older save can hold more than the limit, so this never goes below 0.
    int Room => Mathf.Max(0, Spaces - research.WaitingCount(kind));
    // How many the player could drop off right now.
    int Ready => Mathf.Min(Room, research.inventory.Count(kind));
    bool HasLetter => letter != null && research.HasLetter;

    void Update()
    {
        if (walker.testing)
        {
            return;
        }
        ShowModel();
        if (letter != null)
        {
            letter.SetActive(research.HasLetter);
            TellAboutLetter();
        }

        Mouse mouse = Mouse.current;
        aimed = mouse != null && IsAimedAt();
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
            if (HasLetter)
            {
                page.Open(research.TakeLetter(), research.Credits);
                camp.objectives.Add(CampTask.ReadLetter, 1);
                aimed = false;
                return;
            }
            // Only a new press counts, so another job can't flow straight into this one.
            holding = Ready > 0;
        }
        if (holding)
        {
            progress += Time.deltaTime / holdSeconds;
            if (progress >= 1)
            {
                DropOff();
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
            camp.ShowMessage("A letter is waiting on the " + siteName + ".", messageSeconds);
        }
    }

    bool IsAimedAt()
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
        return found && hit.collider.gameObject == model;
    }

    void StopHolding()
    {
        holding = false;
        progress = 0;
    }

    // Takes as many as fit today. The rest wait in the inventory.
    void DropOff()
    {
        int count = Ready;
        string text = ResearchLog.CountText(kind, count) + " dropped off. ";
        research.DropOff(kind, count);
        if (kind == ItemKind.Bug)
        {
            camp.objectives.Add(CampTask.PackCrate, count);
            camp.objectives.Add(CampTask.PackMore, count);
        }
        StopHolding();
        if (Room == 0)
        {
            text += "The " + siteName + " is full for today.";
        }
        else
        {
            text += "Expect a letter in the morning.";
        }
        camp.ShowMessage(text, messageSeconds);
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !aimed)
        {
            return;
        }
        string today = " (" + research.WaitingCount(kind) + "/" + Spaces + " today)";
        if (HasLetter)
        {
            GameHud.AimText("Read the letter");
        }
        else if (Room == 0)
        {
            GameHud.AimText("Full for today (" + research.WaitingCount(kind) + "/" + Spaces + ")");
        }
        else if (Ready > 0)
        {
            GameHud.WorkRing(progress, "Hold to drop off " + ResearchLog.CountText(kind, Ready) + today);
        }
        else if (research.WaitingCount(kind) > 0)
        {
            GameHud.AimText("Ready for tonight" + today);
        }
        else
        {
            GameHud.AimText(emptyPrompt);
        }
    }

    void OnDisable()
    {
        StopHolding();
        aimed = false;
    }
}
