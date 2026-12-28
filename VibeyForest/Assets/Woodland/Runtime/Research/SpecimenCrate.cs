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
                aimed = false;
                return;
            }
            // Only a new press counts, so another job can't flow straight into packing.
            holding = research.BagCount > 0;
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
        string packed = ResearchLog.BugCountText(research.BagCount);
        research.PackCrate();
        StopHolding();
        camp.ShowMessage(packed + " packed. Expect a letter in the morning.", messageSeconds);
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !aimed)
        {
            return;
        }
        if (research.HasLetter)
        {
            Label("Read the letter");
        }
        else if (research.BagCount > 0)
        {
            GameHud.WorkRing(progress, "Hold to pack " + ResearchLog.BugCountText(research.BagCount));
        }
        else if (research.CrateCount > 0)
        {
            Label(ResearchLog.BugCountText(research.CrateCount) + " packed for tonight");
        }
        else
        {
            Label("Catch some bugs to pack in here");
        }
    }

    void Label(string text)
    {
        float scale = GameHud.Scale();
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Rect area = new(Screen.width / scale * .5f - 150, Screen.height / scale * .5f + 14, 300, 20);
        GameHud.ShadowText(area, text, 14, GameHud.Cream, 1);
        GUI.matrix = oldMatrix;
    }

    void OnDisable()
    {
        StopHolding();
        aimed = false;
    }
}
