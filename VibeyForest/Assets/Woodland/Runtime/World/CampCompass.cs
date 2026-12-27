using UnityEngine;

// A strip at the top of the screen with the way to camp and how far it is.
public sealed class CampCompass : MonoBehaviour
{
    public CampObjectives objectives;
    public ForestWalker walker;
    public ForestTime clock;
    public Transform camp;
    [Tooltip("Degrees shown to each side of straight ahead.")]
    [Range(30, 120)] public float viewAngle = 70;

    float alpha;

    // North is +Z, towards the lake.
    public float CampBearing
    {
        get
        {
            Vector3 gap = camp.position - walker.transform.position;
            return Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg;
        }
    }

    public int CampDistance
    {
        get
        {
            Vector3 gap = camp.position - walker.transform.position;
            gap.y = 0;
            return Mathf.RoundToInt(gap.magnitude);
        }
    }

    public void Hide()
    {
        alpha = 0;
    }

    void Update()
    {
        float target = 0;
        if (objectives.CompassWanted)
        {
            target = 1;
        }
        alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * 1.8f);
    }

    void OnGUI()
    {
        // The F1 panel can reach the middle of a narrow window, so hide while it's open.
        if (Event.current.type != EventType.Repaint || alpha <= 0 || clock.MenuOpen)
        {
            return;
        }
        float scale = GameHud.Scale();
        float screenWidth = Screen.width / scale;
        // Leave room for the objective box on narrow windows.
        float width = Mathf.Min(280, screenWidth - 648);
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Rect strip = new((screenWidth - width) * .5f, 12, width, 30);
        GameHud.Panel(strip, alpha);

        for (int bearing = 0; bearing < 360; bearing += 15)
        {
            DrawBearing(strip, bearing);
        }
        DrawCamp(strip);
        // Notch for straight ahead.
        GameHud.Fill(new Rect(strip.center.x - 1, strip.yMax - 6, 2, 6), GameHud.Cream, alpha);

        Rect distance = new(strip.center.x - 60, strip.yMax + 3, 120, 20);
        Rect shadow = new(distance.x + 1, distance.y + 1, distance.width, distance.height);
        string text = $"Camp  {CampDistance} m";
        GameHud.Text(shadow, text, 13, Color.black, .8f * alpha, TextAnchor.MiddleCenter);
        GameHud.Text(distance, text, 13, GameHud.Cream, alpha, TextAnchor.MiddleCenter);
        GUI.matrix = oldMatrix;
    }

    float OffsetFromAhead(float bearing)
    {
        return Mathf.DeltaAngle(walker.transform.eulerAngles.y, bearing) / viewAngle;
    }

    void DrawBearing(Rect strip, int bearing)
    {
        float offset = OffsetFromAhead(bearing);
        if (Mathf.Abs(offset) > 1)
        {
            return;
        }
        float x = strip.center.x + offset * (strip.width * .5f - 14);
        // Fade towards both ends of the strip.
        float strength = alpha * Mathf.Clamp01((1 - Mathf.Abs(offset)) * 5);
        if (bearing % 90 == 0)
        {
            string[] names = { "N", "E", "S", "W" };
            GameHud.Text(new Rect(x - 10, strip.y + 5, 20, 20), names[bearing / 90], 14, GameHud.Cream, strength,
                TextAnchor.MiddleCenter);
        }
        else
        {
            float height = 4;
            if (bearing % 45 == 0)
            {
                height = 8;
            }
            GameHud.Fill(new Rect(x - .5f, strip.center.y - height * .5f, 1, height), GameHud.Muted, strength);
        }
    }

    // A small tent. It stops at the nearer end when camp is out of view.
    void DrawCamp(Rect strip)
    {
        float offset = Mathf.Clamp(OffsetFromAhead(CampBearing), -1, 1);
        float x = Mathf.Round(strip.center.x + offset * (strip.width * .5f - 14));
        float y = strip.y + 7;
        GameHud.Fill(new Rect(x - 11, y - 2, 22, 19), GameHud.Ink, alpha);
        for (int row = 0; row < 7; row++)
        {
            float half = 1 + row * 1.3f;
            GameHud.Fill(new Rect(x - half, y + row * 2, half * 2, 2), GameHud.Accent, alpha);
        }
        GameHud.Fill(new Rect(x - 1.5f, y + 8, 3, 6), GameHud.Ink, alpha);
    }
}
