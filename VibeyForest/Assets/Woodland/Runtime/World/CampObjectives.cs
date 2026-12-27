using System;
using UnityEngine;

public enum CampTask { FindCamp, Unpack, PitchTent, BuildFire, HangLantern }

[Serializable]
public sealed class CampObjective
{
    public CampTask task;
    [Tooltip("Objectives with the same page number are shown together.")]
    public int page;
    public string title;
    public string detail;
    public bool showCompass;
    [HideInInspector] public bool done;
    [HideInInspector] public float doneAt;
}

// The box in the top right. It shows one page of objectives at a time and strikes them out.
public sealed class CampObjectives : MonoBehaviour
{
    public ForestPreview preview;
    [Tooltip("How long a finished page stays up before the next one.")]
    [Min(0)] public float holdSeconds = 1.6f;
    public string[] pageHeadings = { "OBJECTIVE", "OBJECTIVE", "SET UP CAMP" };
    public CampObjective[] objectives =
    {
        new() { task = CampTask.FindCamp, page = 0, title = "Find a spot for camp",
            detail = "Drag your backpack. It's far too heavy to put on.", showCompass = true },
        new() { task = CampTask.Unpack, page = 1, title = "Unpack your backpack",
            detail = "Hold left click. Everything's wedged in tight." },
        new() { task = CampTask.PitchTent, page = 2, title = "Pitch the tent",
            detail = "Mind the bent pole." },
        new() { task = CampTask.BuildFire, page = 2, title = "Build a fire",
            detail = "The wood's only slightly damp." },
        new() { task = CampTask.HangLantern, page = 2, title = "Hang the lantern",
            detail = "It'll be dark soon." }
    };

    bool showing;
    int page;
    float pageStarted;
    float alpha;

    public bool CompassWanted
    {
        get
        {
            if (!showing)
            {
                return false;
            }
            foreach (CampObjective objective in objectives)
            {
                if (objective.page == page && objective.showCompass && !objective.done)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public void Begin()
    {
        foreach (CampObjective objective in objectives)
        {
            objective.done = false;
        }
        page = 0;
        pageStarted = Time.time;
        showing = true;
        alpha = 0;
    }

    public void Clear()
    {
        showing = false;
        alpha = 0;
    }

    public void Complete(CampTask task)
    {
        foreach (CampObjective objective in objectives)
        {
            if (objective.task == task && !objective.done)
            {
                objective.done = true;
                objective.doneAt = Time.time;
            }
        }
    }

    void Update()
    {
        float target = 0;
        if (showing)
        {
            target = 1;
        }
        alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * 2.5f);
        if (showing && PageIsFinished())
        {
            if (page < pageHeadings.Length - 1)
            {
                page++;
                pageStarted = Time.time;
            }
            else
            {
                // Everything is done, so let the box fade away.
                showing = false;
            }
        }
    }

    bool PageIsFinished()
    {
        float lastStrike = pageStarted;
        foreach (CampObjective objective in objectives)
        {
            if (objective.page != page)
            {
                continue;
            }
            if (!objective.done)
            {
                return false;
            }
            lastStrike = Mathf.Max(lastStrike, objective.doneAt);
        }
        return Time.time > lastStrike + holdSeconds;
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || alpha <= 0)
        {
            return;
        }
        const float width = 300;
        const float margin = 12;
        const float rowHeight = 42;
        float scale = GameHud.Scale();
        float top = margin;
        if (preview.Readout.enabled)
        {
            // Sit underneath the F8 readout, which uses the same corner.
            top = (FrameRateReadout.Bottom + 8) / scale;
        }
        int rows = 0;
        foreach (CampObjective objective in objectives)
        {
            if (objective.page == page)
            {
                rows++;
            }
        }

        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Rect box = new(Screen.width / scale - width - margin, top, width, 36 + rows * rowHeight);
        GameHud.Panel(box, alpha);
        GameHud.Text(new Rect(box.x + 14, box.y + 9, width - 28, 16), pageHeadings[page], 11,
            GameHud.Accent, alpha, TextAnchor.MiddleLeft);
        float y = box.y + 30;
        foreach (CampObjective objective in objectives)
        {
            if (objective.page == page)
            {
                DrawObjective(objective, box.x + 14, y);
                y += rowHeight;
            }
        }
        GUI.matrix = oldMatrix;
    }

    void DrawObjective(CampObjective objective, float x, float y)
    {
        const int titleSize = 15;
        Color titleColour = GameHud.Cream;
        GameHud.Fill(new Rect(x, y + 4, 11, 11), GameHud.Muted, alpha);
        GameHud.Fill(new Rect(x + 1, y + 5, 9, 9), GameHud.Ink, alpha);
        if (objective.done)
        {
            titleColour = GameHud.Muted;
            GameHud.Fill(new Rect(x + 3, y + 7, 5, 5), GameHud.Accent, alpha);
        }
        x += 19;
        GameHud.Text(new Rect(x, y, 250, 19), objective.title, titleSize, titleColour, alpha, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(x, y + 19, 250, 16), objective.detail, 11, GameHud.Muted, alpha, TextAnchor.MiddleLeft);
        if (objective.done)
        {
            // Draw the line across from left to right.
            float started = Mathf.Max(objective.doneAt, pageStarted);
            float drawn = Mathf.Clamp01((Time.time - started) / .35f);
            float length = GameHud.TextWidth(objective.title, titleSize) + 6;
            GameHud.Fill(new Rect(x - 3, y + 9, length * drawn, 2), GameHud.Accent, alpha);
        }
    }
}
