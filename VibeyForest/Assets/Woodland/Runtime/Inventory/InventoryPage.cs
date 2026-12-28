using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Press Tab to see everything you're carrying in a grid, with your tools underneath.
public sealed class InventoryPage : MonoBehaviour
{
    public Inventory inventory;
    public CampSetup camp;
    public HeldTools tools;
    public CollectionLog log;

    const int Columns = 9;
    // How many rows fit on the screen. The mouse wheel shows the rest.
    const int Rows = 4;
    const float Cell = 50;
    const float Gap = 6;
    const float Step = Cell + Gap;
    const float Edge = 22;
    const float GridWidth = Columns * Step - Gap;
    const float GridHeight = Rows * Step - Gap;
    const float GridTop = 60;
    // One line under the grid for whatever the pointer is over.
    const float DetailTop = GridTop + GridHeight + 10;
    const float ToolsTop = DetailTop + 40;
    // The right side has a little more room, for the scroll bar.
    const float Width = Edge * 2 + GridWidth + 8;
    const float Height = ToolsTop + Cell + Edge;

    readonly Dictionary<string, Texture2D> pictures = new();
    bool open;
    int firstRow;

    void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null || camp.walker.testing)
        {
            return;
        }
        if (!open)
        {
            // There's nowhere to put anything until the backpack is on.
            if (keys.tabKey.wasPressedThisFrame && camp.walker.CanInteract && camp.HasBackpack)
            {
                Open();
            }
            return;
        }
        if (keys.f1Key.wasPressedThisFrame)
        {
            // The F1 panel is opening and takes over the mouse, so just put the inventory away.
            open = false;
        }
        else if (keys.tabKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
        else
        {
            Scroll();
        }
    }

    void Open()
    {
        firstRow = 0;
        // Draw each picture once, the first time it's needed.
        foreach (InventoryItem item in inventory.Items)
        {
            if (!pictures.ContainsKey(item.id))
            {
                pictures.Add(item.id, MakePicture(item));
            }
        }
        open = true;
        // Stops walking and shows the mouse pointer.
        camp.walker.SetMenu(true);
    }

    void Close()
    {
        open = false;
        camp.walker.SetMenu(false);
    }

    // Null if it's no longer in the game.
    static Texture2D MakePicture(InventoryItem item)
    {
        BugType bug = ResearchPay.FindBug(item.id);
        BoneType bone = BoneBook.Find(item.id);
        if (bug != null)
        {
            return BugPicture.Draw(bug);
        }
        else if (bone != null)
        {
            return BonePicture.DrawCard(bone);
        }
        else
        {
            return null;
        }
    }

    // There are always enough rows to fill the grid, so the empty cells show.
    int RowCount()
    {
        int needed = Mathf.CeilToInt(inventory.Items.Count / (float)Columns);
        return Mathf.Max(Rows, needed);
    }

    void Scroll()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }
        float wheel = mouse.scroll.ReadValue().y;
        if (wheel > 0)
        {
            firstRow--;
        }
        else if (wheel < 0)
        {
            firstRow++;
        }
        firstRow = Mathf.Clamp(firstRow, 0, RowCount() - Rows);
    }

    void OnGUI()
    {
        if (!open)
        {
            return;
        }
        // Sit in front of the other boxes and the centre dot, like the collection books.
        GUI.depth = -5;
        float scale = Mathf.Min(GameHud.Scale(), Screen.width / (Width + 30));
        scale = Mathf.Min(scale, Screen.height / (Height + 30));
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        float screenWidth = Screen.width / scale;
        float screenHeight = Screen.height / scale;
        Rect sheet = new((screenWidth - Width) * .5f, (screenHeight - Height) * .5f, Width, Height);
        Rect close = new(sheet.x + Edge + GridWidth - 30, sheet.y + 16, 30, 28);

        if (Event.current.type == EventType.Repaint)
        {
            GameHud.Fill(new Rect(0, 0, screenWidth, screenHeight), Color.black, .5f);
            GameHud.Fill(new Rect(sheet.x + 3, sheet.y + 3, sheet.width - 6, sheet.height - 6), GameHud.Ink, 1);
            GameHud.Panel(sheet, 1);
            GameHud.Text(new Rect(sheet.x + Edge, sheet.y + 16, 200, 28), "Inventory", 20, GameHud.Cream, 1,
                TextAnchor.MiddleLeft);
            GameHud.Text(new Rect(close.x - 212, sheet.y + 16, 200, 28), ItemCountText(), 13, GameHud.Accent, 1,
                TextAnchor.MiddleRight);
            GameHud.Panel(close, 1);
            GameHud.Text(close, "X", 13, GameHud.Accent, 1, TextAnchor.MiddleCenter);
            DrawGrid(sheet);
            DrawTools(sheet);
        }
        if (GUI.Button(close, GUIContent.none, GUIStyle.none))
        {
            Close();
        }
        GUI.matrix = oldMatrix;
    }

    string ItemCountText()
    {
        if (inventory.Items.Count == 1)
        {
            return "1 item";
        }
        else
        {
            return inventory.Items.Count + " items";
        }
    }

    void DrawGrid(Rect sheet)
    {
        InventoryItem pointedAt = null;
        for (int i = 0; i < Rows * Columns; i++)
        {
            float x = sheet.x + Edge + i % Columns * Step;
            float y = sheet.y + GridTop + i / Columns * Step;
            Rect cell = new(x, y, Cell, Cell);
            int index = firstRow * Columns + i;
            if (index >= inventory.Items.Count)
            {
                GameHud.Fill(cell, GameHud.Muted, .1f);
                continue;
            }
            float brightness = .24f;
            if (cell.Contains(Event.current.mousePosition))
            {
                pointedAt = inventory.Items[index];
                brightness = .5f;
            }
            GameHud.Fill(cell, GameHud.Muted, brightness);
            DrawPicture(inventory.Items[index], cell);
        }
        DrawScrollBar(new Rect(sheet.x + Edge + GridWidth + 8, sheet.y + GridTop, 4, GridHeight));
        DrawDetail(pointedAt, new Rect(sheet.x + Edge, sheet.y + DetailTop, GridWidth, 22));
    }

    void DrawPicture(InventoryItem item, Rect cell)
    {
        if (pictures.TryGetValue(item.id, out Texture2D picture) && picture != null)
        {
            GUI.DrawTexture(new Rect(cell.x + 5, cell.y + 5, 40, 40), picture);
        }
        else
        {
            GameHud.Text(cell, "?", 24, GameHud.Muted, 1, TextAnchor.MiddleCenter);
        }
    }

    // Only there when something is out of view.
    void DrawScrollBar(Rect area)
    {
        int rows = RowCount();
        if (rows == Rows)
        {
            return;
        }
        GameHud.Fill(area, GameHud.Muted, .15f);
        float rowHeight = area.height / rows;
        GameHud.Fill(new Rect(area.x, area.y + firstRow * rowHeight, area.width, Rows * rowHeight),
            GameHud.Accent, 1);
    }

    // The name, size and rarity, or the animal for a bone.
    void DrawDetail(InventoryItem item, Rect area)
    {
        if (item == null)
        {
            string hint = "Point at something for a closer look.";
            if (inventory.Items.Count == 0)
            {
                hint = "Nothing in here yet.";
            }
            GameHud.Text(area, hint, 13, GameHud.Muted, 1, TextAnchor.MiddleLeft);
            return;
        }
        string name = "Something forgotten";
        string kind = "";
        Color colour = GameHud.Cream;
        BugType bug = ResearchPay.FindBug(item.id);
        BoneType bone = BoneBook.Find(item.id);
        if (bug != null)
        {
            name = bug.name;
            kind = bug.rarity.ToString();
            colour = BookDrawing.RarityColour(bug.rarity);
        }
        else if (bone != null)
        {
            name = bone.name;
            kind = BoneBook.AnimalName(bone.animal, log);
        }
        GameHud.Text(new Rect(area.x, area.y, 240, area.height), name, 16, GameHud.Accent, 1,
            TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(area.x + 250, area.y, 100, area.height), CollectionLog.SizeText(item.size), 13,
            GameHud.Cream, 1, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(area.x + 350, area.y, area.width - 350, area.height), kind, 13, colour, 1,
            TextAnchor.MiddleRight);
    }

    // The cells stay empty until the first supply crate is open.
    void DrawTools(Rect sheet)
    {
        float y = sheet.y + ToolsTop;
        GameHud.Fill(new Rect(sheet.x + Edge, y - 9, GridWidth, 1), GameHud.Muted, .4f);
        GameHud.Text(new Rect(sheet.x + Edge, y, 60, Cell), "Tools", 14, GameHud.Cream, 1, TextAnchor.MiddleLeft);
        for (int i = 0; i < ToolBook.All.Length; i++)
        {
            Rect cell = new(sheet.x + Edge + 64 + i * Step, y, Cell, Cell);
            GameHud.Fill(cell, GameHud.Muted, .1f);
            if (tools.HasTools)
            {
                GameHud.Icon(ToolBook.All[i].icon, cell.x + 7, cell.y + 7, 3, GameHud.Accent);
            }
        }
        string words = "They come out by themselves.";
        if (!tools.HasTools)
        {
            words = "None yet.";
        }
        GameHud.Text(new Rect(sheet.x + Edge + 72 + ToolBook.All.Length * Step, y, 250, Cell), words, 12,
            GameHud.Muted, 1, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(sheet.x + Edge + GridWidth - 120, y, 120, Cell), "Tab  Close", 12, GameHud.Cream, 1,
            TextAnchor.MiddleRight);
    }

    void OnDisable()
    {
        if (open && camp != null && camp.walker != null)
        {
            Close();
        }
    }

    // Pictures made from code stay in memory until they are destroyed.
    void OnDestroy()
    {
        foreach (Texture2D picture in pictures.Values)
        {
            if (picture != null)
            {
                Destroy(picture);
            }
        }
    }
}
