using UnityEngine;
using UnityEngine.InputSystem;

// Hold left click on the finished tent to fade to black and wake up on the next day.
// ForestPreview creates this component, so the scene does not need to know about it.
// Runs after BugCatcher, CampGrabber and CampWork, so their clicks always win.
[DefaultExecutionOrder(40)]
public sealed class TentSleep : MonoBehaviour
{
    public ForestTime clock;
    public CampSetup camp;
    public BugCatcher catcher;
    [Min(.1f)] public float holdSeconds = 1;
    [Min(.1f)] public float fadeSeconds = 1;
    [Min(0)] public float blackSeconds = .7f;
    [Min(1)] public float reminderSeconds = 8;

    bool aimed;
    bool holding;
    float progress;
    bool sleeping;
    bool newDayStarted;
    float sleepTime;
    // The day the bedtime reminder was last shown on. 0 means it hasn't been shown.
    int remindedDay;

    void Update()
    {
        if (camp == null || clock.walker.testing)
        {
            return;
        }
        if (sleeping)
        {
            // Limit each step, so a slow frame can't jump past the fade.
            Sleep(Mathf.Min(Time.deltaTime, .05f));
            return;
        }
        RemindAtBedtime();
        Mouse mouse = Mouse.current;
        aimed = mouse != null && IsAimedAtTent();
        if (aimed)
        {
            clock.walker.UseAim();
        }
        if (!aimed || !mouse.leftButton.isPressed)
        {
            StopHolding();
        }
        // Only a new press counts, so finishing the tent can't flow straight into sleeping.
        if (aimed && mouse.leftButton.wasPressedThisFrame)
        {
            holding = true;
        }
        if (holding)
        {
            progress += Time.deltaTime / holdSeconds;
            if (progress >= 1)
            {
                BeginSleep();
            }
        }
    }

    void RemindAtBedtime()
    {
        if (!clock.Bedtime)
        {
            remindedDay = 0;
        }
        else if (remindedDay != clock.Day && !clock.MenuOpen)
        {
            remindedDay = clock.Day;
            camp.ShowMessage("It's late. You should get some sleep.", reminderSeconds);
        }
    }

    bool IsAimedAtTent()
    {
        if (!clock.walker.CanInteract || !camp.Ready || camp.grabber.Held)
        {
            return false;
        }
        // Once the hold has started, a passing bug doesn't interrupt it.
        if (!holding && catcher != null && catcher.UsingClick)
        {
            return false;
        }
        Transform eyes = clock.walker.eyes.transform;
        bool found = Physics.Raycast(eyes.position, eyes.forward, out RaycastHit hit, camp.grabber.reach,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        return found && hit.collider == camp.tent;
    }

    void StopHolding()
    {
        holding = false;
        progress = 0;
    }

    void BeginSleep()
    {
        StopHolding();
        aimed = false;
        sleeping = true;
        newDayStarted = false;
        sleepTime = 0;
        clock.walker.asleep = true;
    }

    void Sleep(float seconds)
    {
        sleepTime += seconds;
        if (!newDayStarted && sleepTime >= fadeSeconds)
        {
            // The screen is fully black now, so nobody sees the light change.
            newDayStarted = true;
            camp.StartNewDay();
            // Clear the bedtime reminder if it was still showing.
            camp.ShowMessage("", 0);
        }
        if (sleepTime >= fadeSeconds + blackSeconds + fadeSeconds)
        {
            WakeUp();
        }
    }

    void WakeUp()
    {
        sleeping = false;
        if (clock != null && clock.walker != null)
        {
            clock.walker.asleep = false;
        }
    }

    float Darkness()
    {
        if (sleepTime < fadeSeconds)
        {
            return sleepTime / fadeSeconds;
        }
        else if (sleepTime < fadeSeconds + blackSeconds)
        {
            return 1;
        }
        else
        {
            return 1 - (sleepTime - fadeSeconds - blackSeconds) / fadeSeconds;
        }
    }

    void OnGUI()
    {
        // Draw the black screen in front of everything else.
        GUI.depth = -10;
        if (Event.current.type != EventType.Repaint)
        {
            return;
        }
        if (sleeping)
        {
            GameHud.Fill(new Rect(0, 0, Screen.width, Screen.height), Color.black, Darkness());
        }
        else if (aimed)
        {
            GameHud.WorkRing(progress, "Hold to sleep until morning");
        }
    }

    // Always give control back, even if this is switched off partway through.
    void OnDisable()
    {
        StopHolding();
        aimed = false;
        WakeUp();
    }
}
