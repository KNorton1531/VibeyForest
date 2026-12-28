using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class TaskSave
{
    public CampTask task;
    public int count;
}

[Serializable]
public sealed class OpeningSave
{
    public int day = 1;
    public List<TaskSave> tasks = new();
}

// The box in the top right, and how far the player has got. It shows one page of objectives at a time
// and strikes them out. The objectives themselves are in OpeningTasks.
public sealed class CampObjectives : MonoBehaviour
{
    const string FileName = "opening";

    public ForestPreview preview;
    [Tooltip("How long a finished page stays up before the next one.")]
    [Min(0)] public float holdSeconds = 1.6f;

    OpeningPage[] pages = OpeningTasks.Make();
    bool started;
    int page;
    // The page on screen. It stays behind while the box fades, so the words don't change on the way out.
    int shownPage;
    float pageStarted;
    float alpha;
    int savedDay = 1;

    // The day the player had reached when it was last saved.
    public int SavedDay => savedDay;

    // The first day this page can show.
    public int PageDay
    {
        get
        {
            // Pages without their own day follow on from the ones before.
            int day = 1;
            for (int i = 0; i <= page && i < pages.Length; i++)
            {
                day = Mathf.Max(day, pages[i].day);
            }
            return day;
        }
    }

    bool PageIsOpen
    {
        get
        {
            return started && page < pages.Length && preview.clock.Day >= pages[page].day;
        }
    }

    public CompassTarget Compass
    {
        get
        {
            if (PageIsOpen)
            {
                foreach (CampObjective objective in pages[page].objectives)
                {
                    if (!objective.Done && objective.compass != CompassTarget.None)
                    {
                        return objective.compass;
                    }
                }
            }
            return CompassTarget.None;
        }
    }

    CampObjective Find(CampTask task)
    {
        foreach (OpeningPage each in pages)
        {
            foreach (CampObjective objective in each.objectives)
            {
                if (objective.task == task)
                {
                    return objective;
                }
            }
        }
        return null;
    }

    public bool IsDone(CampTask task)
    {
        return Find(task).Done;
    }

    // True while it's on screen and still needs doing.
    public bool IsCurrent(CampTask task)
    {
        return PageIsOpen && !IsDone(task) && Array.Exists(pages[page].objectives, o => o.task == task);
    }

    // Start from the boat.
    public void Begin()
    {
        JumpTo(CampTask.WearBackpack);
        Save();
    }

    // Finish everything before this objective, and nothing after it.
    public void JumpTo(CampTask task)
    {
        bool before = true;
        for (int i = 0; i < pages.Length; i++)
        {
            if (Array.Exists(pages[i].objectives, o => o.task == task))
            {
                before = false;
                page = i;
            }
            foreach (CampObjective objective in pages[i].objectives)
            {
                objective.doneAt = 0;
                objective.count = 0;
                if (before)
                {
                    objective.count = objective.goal;
                }
            }
        }
        ShowPage();
    }

    public void FinishAll()
    {
        foreach (OpeningPage each in pages)
        {
            foreach (CampObjective objective in each.objectives)
            {
                objective.count = objective.goal;
            }
        }
        page = pages.Length;
        ShowPage();
    }

    void ShowPage()
    {
        started = true;
        pageStarted = Time.time;
        alpha = 0;
    }

    // Finish an objective, even if its page is only just about to show.
    public void Complete(CampTask task)
    {
        CampObjective objective = Find(task);
        if (!objective.Done)
        {
            objective.count = objective.goal;
            objective.doneAt = Time.time;
            Save();
        }
    }

    // Count towards an objective. This does nothing unless it's on screen, so it's safe to call every time.
    public void Add(CampTask task, int amount)
    {
        if (!IsCurrent(task))
        {
            return;
        }
        CampObjective objective = Find(task);
        objective.count = Mathf.Min(objective.count + amount, objective.goal);
        if (objective.Done)
        {
            objective.doneAt = Time.time;
        }
        Save();
    }

    // Carry on from the last run. CampSetup decides whether to use it.
    public void Load()
    {
        OpeningSave save = SaveFile.Read<OpeningSave>(FileName);
        savedDay = Mathf.Max(1, save.day);
        foreach (TaskSave saved in save.tasks)
        {
            // Older saves have objectives that are gone now. Those are left out.
            CampObjective objective = Find(saved.task);
            if (objective != null)
            {
                objective.count = saved.count;
            }
        }
        FinishEarlierPages();
        page = 0;
        while (page < pages.Length && Array.TrueForAll(pages[page].objectives, o => o.Done))
        {
            page++;
        }
        ShowPage();
    }

    // An objective added since the last run would send the player back to its page.
    // So once any page has been started, everything before it counts as done.
    void FinishEarlierPages()
    {
        bool reached = false;
        for (int i = pages.Length - 1; i >= 0; i--)
        {
            foreach (CampObjective objective in pages[i].objectives)
            {
                if (reached)
                {
                    objective.count = objective.goal;
                }
            }
            if (Array.Exists(pages[i].objectives, o => o.count > 0))
            {
                reached = true;
            }
        }
    }

    public void Save()
    {
        // The automated walk check must not touch the player's save.
        if (preview.clock.walker.testing)
        {
            return;
        }
        OpeningSave save = new();
        savedDay = preview.clock.Day;
        save.day = savedDay;
        foreach (OpeningPage each in pages)
        {
            foreach (CampObjective objective in each.objectives)
            {
                TaskSave task = new();
                task.task = objective.task;
                task.count = objective.count;
                save.tasks.Add(task);
            }
        }
        SaveFile.Write(FileName, save);
    }

    void Update()
    {
        float target = 0;
        if (PageIsOpen)
        {
            shownPage = page;
            target = 1;
        }
        alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * 2.5f);
        if (PageIsOpen && PageIsFinished())
        {
            page++;
            pageStarted = Time.time;
        }
        if (started && preview.clock.Day != savedDay)
        {
            Save();
        }
    }

    bool PageIsFinished()
    {
        float lastStrike = pageStarted;
        foreach (CampObjective objective in pages[page].objectives)
        {
            if (!objective.Done)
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
        OpeningPage shown = pages[shownPage];
        int rows = shown.objectives.Length;

        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Rect box = new(Screen.width / scale - width - margin, top, width, 36 + rows * rowHeight);
        GameHud.Panel(box, alpha);
        GameHud.Text(new Rect(box.x + 14, box.y + 9, width - 28, 16), shown.heading, 11,
            GameHud.Accent, alpha, TextAnchor.MiddleLeft);
        float y = box.y + 30;
        foreach (CampObjective objective in shown.objectives)
        {
            DrawObjective(objective, box.x + 14, y);
            y += rowHeight;
        }
        GUI.matrix = oldMatrix;
    }

    void DrawObjective(CampObjective objective, float x, float y)
    {
        const int titleSize = 15;
        Color titleColour = GameHud.Cream;
        string title = objective.title;
        if (objective.goal > 1)
        {
            title += "  " + objective.count + "/" + objective.goal;
        }
        GameHud.Fill(new Rect(x, y + 4, 11, 11), GameHud.Muted, alpha);
        GameHud.Fill(new Rect(x + 1, y + 5, 9, 9), GameHud.Ink, alpha);
        if (objective.Done)
        {
            titleColour = GameHud.Muted;
            GameHud.Fill(new Rect(x + 3, y + 7, 5, 5), GameHud.Accent, alpha);
        }
        x += 19;
        GameHud.Text(new Rect(x, y, 250, 19), title, titleSize, titleColour, alpha, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(x, y + 19, 250, 16), objective.detail, 11, GameHud.Muted, alpha, TextAnchor.MiddleLeft);
        if (objective.Done)
        {
            // Draw the line across from left to right.
            float started = Mathf.Max(objective.doneAt, pageStarted);
            float drawn = Mathf.Clamp01((Time.time - started) / .35f);
            float length = GameHud.TextWidth(title, titleSize) + 6;
            GameHud.Fill(new Rect(x - 3, y + 9, length * drawn, 2), GameHud.Accent, alpha);
        }
    }
}
