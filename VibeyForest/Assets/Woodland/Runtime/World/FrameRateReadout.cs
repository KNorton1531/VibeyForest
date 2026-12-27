using UnityEngine;

// A small performance readout in the top right corner. F8 shows and hides it.
// ForestPreview creates this component, so the scene does not need to know about it.
// The component is disabled while hidden, so it costs nothing until it is needed.
public sealed class FrameRateReadout : MonoBehaviour
{
    // Adds up measurements for a group of frames.
    sealed class FrameGroup
    {
        public int frames;
        public float seconds;
        public float slowestSeconds;
        public int cpuSamples;
        public double cpuMilliseconds;
        public int gpuSamples;
        public double gpuMilliseconds;

        public void Clear()
        {
            frames = 0;
            seconds = 0;
            slowestSeconds = 0;
            cpuSamples = 0;
            cpuMilliseconds = 0;
            gpuSamples = 0;
            gpuMilliseconds = 0;
        }

        public void Add(FrameGroup other)
        {
            frames += other.frames;
            seconds += other.seconds;
            slowestSeconds = Mathf.Max(slowestSeconds, other.slowestSeconds);
            cpuSamples += other.cpuSamples;
            cpuMilliseconds += other.cpuMilliseconds;
            gpuSamples += other.gpuSamples;
            gpuMilliseconds += other.gpuMilliseconds;
        }
    }

    const float RefreshSeconds = .25f;
    const float LogSeconds = 5;

    // Four quarter-second groups cover roughly the last second.
    readonly FrameGroup[] recent = { new(), new(), new(), new() };
    readonly FrameGroup lastSecond = new();
    readonly FrameGroup logGroup = new();
    readonly FrameTiming[] timings = new FrameTiming[1];
    readonly GUIContent content = new("Measuring...");
    public FrameLimiter Limiter { get; set; }
    GUIStyle label;
    int currentGroup;
    bool writeLog;

    public float FramesPerSecond { get; private set; }
    public float AverageMilliseconds { get; private set; }
    public float SlowestMilliseconds { get; private set; }

    void Awake()
    {
        useGUILayout = false;
        writeLog = System.Array.Exists(System.Environment.GetCommandLineArgs(), a => a == "-showFps");
        enabled = writeLog;
    }

    void OnEnable()
    {
        foreach (FrameGroup group in recent)
        {
            group.Clear();
        }
        logGroup.Clear();
        currentGroup = 0;
        content.text = "Measuring...";
    }

    public void Toggle()
    {
        enabled = !enabled;
    }

    void Update()
    {
        FrameGroup group = recent[currentGroup];
        float frameSeconds = Time.unscaledDeltaTime;
        group.frames++;
        group.seconds += frameSeconds;
        group.slowestSeconds = Mathf.Max(group.slowestSeconds, frameSeconds);
        ReadCpuAndGpu(group);

        if (group.seconds >= RefreshSeconds)
        {
            Refresh();
            logGroup.Add(group);
            currentGroup = (currentGroup + 1) % recent.Length;
            recent[currentGroup].Clear();
        }

        if (logGroup.seconds >= LogSeconds)
        {
            if (writeLog)
            {
                WriteSummary();
            }
            logGroup.Clear();
        }
    }

    // Unity reports these a few frames late. Zero means the value is not available.
    void ReadCpuAndGpu(FrameGroup group)
    {
        FrameTimingManager.CaptureFrameTimings();
        if (FrameTimingManager.GetLatestTimings(1, timings) == 0)
        {
            return;
        }
        if (timings[0].cpuMainThreadFrameTime > 0)
        {
            group.cpuSamples++;
            group.cpuMilliseconds += timings[0].cpuMainThreadFrameTime;
        }
        if (timings[0].gpuFrameTime > 0)
        {
            group.gpuSamples++;
            group.gpuMilliseconds += timings[0].gpuFrameTime;
        }
    }

    void Refresh()
    {
        lastSecond.Clear();
        foreach (FrameGroup group in recent)
        {
            lastSecond.Add(group);
        }
        FramesPerSecond = lastSecond.frames / lastSecond.seconds;
        AverageMilliseconds = lastSecond.seconds * 1000 / lastSecond.frames;
        SlowestMilliseconds = lastSecond.slowestSeconds * 1000;
        content.text = $"{FramesPerSecond:F0} FPS   {AverageMilliseconds:F2} ms\n" +
            $"Slowest frame   {SlowestMilliseconds:F2} ms\n" +
            $"CPU {CpuText(lastSecond)}   GPU {GpuText(lastSecond)}\n" +
            $"{Screen.width} x {Screen.height}   Limit {Limiter.Description}";
    }

    void WriteSummary()
    {
        float average = logGroup.seconds * 1000 / logGroup.frames;
        string summary = $"FPS SUMMARY {logGroup.frames / logGroup.seconds:F1} fps, average {average:F2} ms, " +
            $"slowest {logGroup.slowestSeconds * 1000:F2} ms, CPU {CpuText(logGroup)}, GPU {GpuText(logGroup)}, " +
            $"{Screen.width}x{Screen.height}, limit {Limiter.Description}";
        Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, this, "{0}", summary);
    }

    static string CpuText(FrameGroup group)
    {
        if (group.cpuSamples == 0)
        {
            return "n/a";
        }
        return $"{group.cpuMilliseconds / group.cpuSamples:F2} ms";
    }

    static string GpuText(FrameGroup group)
    {
        if (group.gpuSamples == 0)
        {
            return "n/a";
        }
        return $"{group.gpuMilliseconds / group.gpuSamples:F2} ms";
    }

    const float Height = 88;
    const float Margin = 12;

    static float Scale => Mathf.Clamp(Screen.height / 800f, 1, 1.65f);

    // Lower edge in pixels, so other panels can sit underneath.
    public static float Bottom => (Margin + Height) * Scale;

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint)
        {
            return;
        }
        if (label == null)
        {
            label = new GUIStyle(GUI.skin.label);
            label.fontSize = 14;
            label.alignment = TextAnchor.MiddleLeft;
            label.normal.textColor = new Color(.88f, .94f, .91f);
        }
        const float width = 230;
        float scale = Scale;
        Matrix4x4 oldMatrix = GUI.matrix;
        Color oldColor = GUI.color;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Rect box = new(Screen.width / scale - width - Margin, Margin, width, Height);
        GUI.color = new Color(.052f, .125f, .14f, .85f);
        GUI.DrawTexture(box, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(box.x + Margin, box.y, width - Margin * 2, Height), content, label);
        GUI.color = oldColor;
        GUI.matrix = oldMatrix;
    }
}
