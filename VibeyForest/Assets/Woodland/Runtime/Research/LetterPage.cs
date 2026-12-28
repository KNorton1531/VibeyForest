using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// The morning letter from the research contact. The bug bin opens it. See DepositSite.
public sealed class LetterPage : MonoBehaviour
{
    public ForestWalker walker;

    const float Width = 460;
    const float Edge = 28;
    const float RowHeight = 24;
    // Everything above and below the rows.
    const float TopHeight = 124;
    const float BottomHeight = 158;
    // The rest are added up in one last row.
    const int MostRows = 10;

    readonly Color paper = new(.97f, .94f, .84f);
    readonly Color ink = new(.23f, .17f, .13f);
    readonly Color fadedInk = new(.48f, .39f, .3f);
    readonly Color newInk = new(.72f, .3f, .16f);

    List<StudyResult> lines;
    int balance;
    int total;
    int newKinds;
    bool open;

    public void Open(List<StudyResult> newLines, int newBalance)
    {
        lines = newLines;
        balance = newBalance;
        total = 0;
        newKinds = 0;
        foreach (StudyResult line in lines)
        {
            total += line.credits;
            if (line.isNew)
            {
                newKinds++;
            }
        }
        open = true;
        // Stops walking and shows the mouse pointer.
        walker.SetMenu(true);
    }

    void Close()
    {
        open = false;
        walker.SetMenu(false);
    }

    void Update()
    {
        Keyboard keys = Keyboard.current;
        if (!open || keys == null)
        {
            return;
        }
        if (keys.f1Key.wasPressedThisFrame)
        {
            // The F1 panel is opening and takes over the mouse, so just put the letter away.
            open = false;
        }
        else if (keys.escapeKey.wasPressedThisFrame || keys.tabKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    string Message()
    {
        if (newKinds == 1)
        {
            return "Your parcel arrived safely. One of these is completely new to me. What a find!";
        }
        else if (newKinds > 1)
        {
            return "Your parcel arrived safely. " + newKinds + " of these are completely new to me. I hardly slept!";
        }
        else
        {
            return "Your parcel arrived safely. I've met all of these before, but every one teaches me something.";
        }
    }

    void OnGUI()
    {
        if (!open)
        {
            return;
        }
        // Sit in front of the other boxes and the centre dot, like the collection book.
        GUI.depth = -5;
        int rows = Mathf.Min(lines.Count, MostRows);
        bool hasMore = lines.Count > MostRows;
        float height = TopHeight + rows * RowHeight + BottomHeight;
        if (hasMore)
        {
            height += RowHeight;
        }

        float scale = Mathf.Min(GameHud.Scale(), Screen.height / (height + 30));
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        float screenWidth = Screen.width / scale;
        float screenHeight = Screen.height / scale;
        Rect sheet = new((screenWidth - Width) * .5f, (screenHeight - height) * .5f, Width, height);
        Rect button = new(sheet.center.x - 70, sheet.yMax - 46, 140, 30);

        if (Event.current.type == EventType.Repaint)
        {
            GameHud.Fill(new Rect(0, 0, screenWidth, screenHeight), Color.black, .5f);
            GameHud.Fill(new Rect(sheet.x + 5, sheet.y + 6, sheet.width, sheet.height), Color.black, .35f);
            GameHud.Fill(sheet, paper, 1);
            DrawText(sheet, rows, hasMore);
            GameHud.Panel(button, 1);
            GameHud.Text(button, "Close", 14, GameHud.Accent, 1, TextAnchor.MiddleCenter);
        }
        if (GUI.Button(button, GUIContent.none, GUIStyle.none))
        {
            Close();
        }
        GUI.matrix = oldMatrix;
    }

    void DrawText(Rect sheet, int rows, bool hasMore)
    {
        float x = sheet.x + Edge;
        float width = Width - Edge * 2;
        GameHud.Text(new Rect(x, sheet.y + 20, width, 24), "Dear researcher,", 18, ink, 1, TextAnchor.MiddleLeft);
        GameHud.Paragraph(new Rect(x, sheet.y + 52, width, 44), Message(), 14, ink);
        GameHud.Fill(new Rect(x, sheet.y + TopHeight - 12, width, 1), fadedInk, .6f);

        float y = sheet.y + TopHeight - 4;
        int shown = 0;
        for (int i = 0; i < rows; i++)
        {
            DrawRow(lines[i], x, y, width);
            shown += lines[i].credits;
            y += RowHeight;
        }
        if (hasMore)
        {
            List<string> others = new();
            for (int i = rows; i < lines.Count; i++)
            {
                others.Add(lines[i].id);
            }
            string more = "And " + ResearchLog.FindCountText(others) + " more";
            GameHud.Text(new Rect(x, y, 200, RowHeight), more, 13, fadedInk, 1, TextAnchor.MiddleLeft);
            Credits(total - shown, x, y, width, 13);
            y += RowHeight;
        }

        GameHud.Fill(new Rect(x, y + 6, width, 1), fadedInk, .6f);
        y += 14;
        GameHud.Text(new Rect(x, y, 250, 24), "Research credits", 16, ink, 1, TextAnchor.MiddleLeft);
        Credits(total, x, y, width, 16);
        GameHud.Text(new Rect(x, y + 24, width, 18), "You now have " + balance, 12, fadedInk, 1,
            TextAnchor.MiddleRight);
        GameHud.Text(new Rect(x, y + 50, width, 20), "Your research contact", 14, ink, 1, TextAnchor.MiddleLeft);
    }

    void DrawRow(StudyResult line, float x, float y, float width)
    {
        string name;
        string kind;
        BugType bug = ResearchPay.FindBug(line.id);
        BoneType bone = BoneBook.Find(line.id);
        if (bug != null)
        {
            name = bug.name;
            kind = bug.rarity.ToString();
        }
        else if (bone != null)
        {
            name = bone.name;
            kind = "Bone";
        }
        else
        {
            // It was taken out of the game while the letter was waiting. The credits still count.
            return;
        }
        GameHud.Text(new Rect(x, y, 170, RowHeight), name, 13, ink, 1, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(x + 172, y, 60, RowHeight), CollectionLog.SizeText(line.size), 12, fadedInk, 1,
            TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(x + 234, y, 70, RowHeight), kind, 12, fadedInk, 1,
            TextAnchor.MiddleLeft);
        if (line.isNew)
        {
            GameHud.Text(new Rect(x + 306, y, 40, RowHeight), "New!", 12, newInk, 1, TextAnchor.MiddleLeft);
        }
        Credits(line.credits, x, y, width, 13);
    }

    void Credits(int amount, float x, float y, float width, int size)
    {
        GameHud.Text(new Rect(x + width - 60, y, 60, RowHeight), "+" + amount, size, ink, 1, TextAnchor.MiddleRight);
    }

    void OnDisable()
    {
        if (open && walker != null)
        {
            Close();
        }
    }
}
