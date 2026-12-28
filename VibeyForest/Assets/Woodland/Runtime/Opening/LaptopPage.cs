using UnityEngine;
using UnityEngine.InputSystem;

// The laptop's screen, with a list of upgrades to order. CampLaptop opens it.
public sealed class LaptopPage : MonoBehaviour
{
    public ForestWalker walker;
    public CampUpgrades upgrades;

    const float Width = 480;
    const float TopHeight = 66;
    const float RowHeight = 58;
    const float BottomHeight = 54;

    bool open;

    public void Open()
    {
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
            // The F1 panel is opening and takes over the mouse, so just close the laptop.
            open = false;
        }
        else if (keys.escapeKey.wasPressedThisFrame || keys.tabKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    void OnGUI()
    {
        if (!open)
        {
            return;
        }
        // Sit in front of the other boxes and the centre dot.
        GUI.depth = -5;
        float height = TopHeight + UpgradeBook.All.Length * RowHeight + BottomHeight;
        float scale = Mathf.Min(GameHud.Scale(), Screen.height / (height + 30));
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        float screenWidth = Screen.width / scale;
        float screenHeight = Screen.height / scale;
        Rect sheet = new((screenWidth - Width) * .5f, (screenHeight - height) * .5f, Width, height);

        if (Event.current.type == EventType.Repaint)
        {
            GameHud.Fill(new Rect(0, 0, screenWidth, screenHeight), Color.black, .5f);
            GameHud.Fill(sheet, GameHud.Ink, 1);
            GameHud.Panel(sheet, 1);
            GameHud.Text(new Rect(sheet.x + 22, sheet.y + 18, 240, 28), "Camp upgrades", 20, GameHud.Cream, 1,
                TextAnchor.MiddleLeft);
            GameHud.Text(new Rect(sheet.xMax - 222, sheet.y + 18, 200, 28),
                upgrades.research.Credits + " credits", 14, GameHud.Accent, 1, TextAnchor.MiddleRight);
        }
        float y = sheet.y + TopHeight;
        foreach (UpgradeType upgrade in UpgradeBook.All)
        {
            DrawUpgrade(upgrade, new Rect(sheet.x + 22, y, Width - 44, RowHeight - 8));
            y += RowHeight;
        }
        if (Button(new Rect(sheet.center.x - 70, sheet.yMax - 44, 140, 30), "Close", true))
        {
            Close();
        }
        GUI.matrix = oldMatrix;
    }

    void DrawUpgrade(UpgradeType upgrade, Rect row)
    {
        if (Event.current.type == EventType.Repaint)
        {
            GameHud.Fill(row, GameHud.Muted, .12f);
            GameHud.Text(new Rect(row.x + 12, row.y + 6, 290, 20), upgrade.name, 15, GameHud.Cream, 1,
                TextAnchor.MiddleLeft);
            GameHud.Text(new Rect(row.x + 12, row.y + 27, 300, 16), upgrade.about, 12, GameHud.Muted, 1,
                TextAnchor.MiddleLeft);
        }
        Rect button = new(row.xMax - 116, row.y + 10, 104, 30);
        if (upgrades.Has(upgrade.id))
        {
            Button(button, "Owned", false);
        }
        else if (!upgrades.IsUnlocked(upgrade))
        {
            Button(button, "Locked", false);
        }
        else
        {
            bool canAfford = upgrades.research.Credits >= upgrade.cost;
            if (Button(button, upgrade.cost + " credits", canAfford))
            {
                upgrades.Buy(upgrade);
            }
        }
    }

    // Returns true when it's clicked. A button that is off is only a label.
    bool Button(Rect area, string text, bool on)
    {
        if (Event.current.type == EventType.Repaint)
        {
            Color colour = GameHud.Muted;
            if (on)
            {
                colour = GameHud.Accent;
            }
            GameHud.Panel(area, 1);
            GameHud.Text(area, text, 13, colour, 1, TextAnchor.MiddleCenter);
        }
        if (!on)
        {
            return false;
        }
        return GUI.Button(area, GUIContent.none, GUIStyle.none);
    }

    void OnDisable()
    {
        if (open && walker != null)
        {
            Close();
        }
    }
}
