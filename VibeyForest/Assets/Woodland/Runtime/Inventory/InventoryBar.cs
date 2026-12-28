using System.Collections.Generic;
using UnityEngine;

// The bar at the bottom of the screen: your tools on the left, then a box for each space.
public sealed class InventoryBar : MonoBehaviour
{
    public Inventory inventory;
    public CampSetup camp;
    public HeldTools tools;

    const float Box = 48;
    const float Gap = 6;
    const float Edge = 9;

    readonly Dictionary<string, Texture2D> pictures = new();

    void Update()
    {
        // Draw each picture once, the first time it's needed.
        foreach (InventorySpace space in inventory.Spaces)
        {
            if (!pictures.ContainsKey(space.id))
            {
                pictures.Add(space.id, MakePicture(space));
            }
        }
    }

    // Null if it's no longer in the game.
    static Texture2D MakePicture(InventorySpace space)
    {
        if (space.kind == ItemKind.Bone)
        {
            BoneType bone = BoneBook.Find(space.id);
            if (bone != null)
            {
                return BonePicture.DrawCard(bone);
            }
        }
        else
        {
            BugType bug = ResearchPay.FindBug(space.id);
            if (bug != null)
            {
                return BugPicture.Draw(bug);
            }
        }
        return null;
    }

    void OnGUI()
    {
        // Sit behind the collection book and the letter.
        GUI.depth = 1;
        if (Event.current.type != EventType.Repaint || camp.clock.MenuOpen || camp.walker.testing)
        {
            return;
        }
        // There's nowhere to put anything until the backpack is on.
        if (!camp.HasBackpack)
        {
            return;
        }
        float scale = GameHud.Scale();
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);

        // An old save can hold more than the bar has room for, so never hide anything.
        int count = Mathf.Max(inventory.SpaceCount, inventory.Spaces.Count);
        float width = Edge * 2 + count * Box + (count - 1) * Gap;
        float height = Edge * 2 + Box;
        Rect bar = new((Screen.width / scale - width) * .5f, Screen.height / scale - height - 12, width, height);
        GameHud.Panel(bar, 1);
        for (int i = 0; i < count; i++)
        {
            Rect box = new(bar.x + Edge + i * (Box + Gap), bar.y + Edge, Box, Box);
            GameHud.Fill(box, GameHud.Muted, .18f);
            if (i < inventory.Spaces.Count)
            {
                DrawSpace(inventory.Spaces[i], box);
            }
        }
        if (camp.objectives.IsDone(CampTask.OpenTools))
        {
            DrawTools(bar);
        }
        GUI.matrix = oldMatrix;
    }

    void DrawSpace(InventorySpace space, Rect box)
    {
        if (pictures.TryGetValue(space.id, out Texture2D picture) && picture != null)
        {
            GUI.DrawTexture(new Rect(box.x + 4, box.y + 4, 40, 40), picture);
        }
    }

    void DrawTools(Rect bar)
    {
        const float icon = 24;
        const float step = icon + 10;
        float width = Edge * 2 + ToolBook.All.Length * step - 10;
        Rect box = new(bar.x - width - 8, bar.yMax - icon - Edge * 2, width, icon + Edge * 2);
        GameHud.Panel(box, 1);
        for (int i = 0; i < ToolBook.All.Length; i++)
        {
            ToolType tool = ToolBook.All[i];
            float x = box.x + Edge + i * step;
            Color colour = GameHud.Muted;
            if (tool.kind == tools.Selected)
            {
                colour = GameHud.Accent;
                GameHud.Fill(new Rect(x - 4, box.y + Edge - 4, icon + 8, icon + 8), GameHud.Muted, .25f);
            }
            GameHud.Icon(tool.icon, x, box.y + Edge, 2, colour);
        }
    }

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
