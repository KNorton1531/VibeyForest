using UnityEngine;

public enum FrameLimit { VSync, Sixty, Unlimited }

// Stops the game drawing far more frames than the monitor can show.
// ForestPreview owns this and applies the starting limit.
public sealed class FrameLimiter
{
    public FrameLimit Current { get; private set; }
    public string Description { get; private set; } = "none";

    public void Apply(FrameLimit limit)
    {
        Current = limit;
        if (limit == FrameLimit.VSync)
        {
            MatchMonitor();
        }
        else if (limit == FrameLimit.Sixty)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            Description = "60 FPS";
        }
        else
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Description = "none";
        }
    }

    void MatchMonitor()
    {
        if (Application.isEditor)
        {
            // The Game view has its own VSync button, so limit the Editor by frame rate instead.
            int refreshRate = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
            if (refreshRate <= 0)
            {
                refreshRate = 60;
            }
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = refreshRate;
            Description = $"{refreshRate} FPS";
        }
        else
        {
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = -1;
            Description = "VSync";
        }
    }
}
