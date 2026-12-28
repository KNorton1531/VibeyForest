using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum Season { Spring, Summer, Autumn, Winter }

[DefaultExecutionOrder(-100)]
public sealed class ForestTime : MonoBehaviour
{
    public Light sun;
    public ForestWalker walker;
    public Vector3 lantern;
    public Transform movingLantern;
    [Min(.1f)] public float minutesPerDay = 12;
    [Range(0,24)] public float startHour = 16;
    public Season initialSeason = Season.Autumn;
    public bool paused;
    // Camp setup holds the afternoon until the lantern is hung. F2 also ends the hold.
    [HideInInspector] public bool held;
    public bool Frozen => paused || held;
    public float speed = 1;
    public Season Current { get; private set; }
    public double Hours { get; private set; }
    public float Hour => (float)(Hours % 24);
    public int Day => 1 + (int)(Hours / 24);
    // Starts again at 1 whenever the season changes.
    public int DayOfSeason => Day - seasonFirstDay + 1;
    public bool MenuOpen { get; private set; }
    public ForestWeather Weather { get; } = new();
    int seasonFirstDay = 1;

    void Awake()
    {
        Hours = startHour;
        Current = initialSeason;
        Apply();
    }

    void OnEnable() => Weather.Attach(walker.eyes.transform);

    public void Tick(double seconds)
    {
        if (!Frozen) Hours += seconds * speed * 24 / (60 * Math.Max(.1, minutesPerDay));
    }

    public void SetHour(float hour) => Hours = Math.Floor(Hours / 24) * 24 + Mathf.Clamp(hour,0,23.999f);
    public void TogglePause()
    {
        paused = !Frozen;
        held = false;
    }

    public void AdvanceHour() => Hours += 1;
    public void AdvanceDay() => Hours += 24;
    public void SelectSeason(Season value)
    {
        if (value != Current)
        {
            Current = value;
            seasonFirstDay = Day;
        }
    }

    public void NextSeason() => SelectSeason((Season)(((int)Current + 1) % 4));

    // The sleep action is deliberately separate from midnight and debug time changes.
    public void SleepOvernight()
    {
        Hours = Day * 24.0 + 7;
        NextSeason();
    }

    public void ToggleMenu()
    {
        MenuOpen = !MenuOpen;
        walker.SetMenu(MenuOpen);
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (keys != null && !walker.testing)
        {
            if (keys.f1Key.wasPressedThisFrame || (MenuOpen && keys.escapeKey.wasPressedThisFrame)) ToggleMenu();
            if (keys.f2Key.wasPressedThisFrame) TogglePause();
            if (keys.f3Key.wasPressedThisFrame) AdvanceHour();
            if (keys.f4Key.wasPressedThisFrame) NextSeason();
            if (keys.f5Key.wasPressedThisFrame) SetHour(12);
        }
        Tick(Time.deltaTime);
    }

    void LateUpdate() => Apply(Time.deltaTime);

    public void Apply(float elapsed = 0)
    {
        Weather.Apply(Hours, Current, elapsed);
        Weather.UpdateParticles(Current);
        float phase = (Hour - 6) * Mathf.PI / 12;
        float altitude = Mathf.Sin(phase);
        float day = Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.19f,.33f,altitude));
        float dusk = 1 - Mathf.SmoothStep(0,1,Mathf.Abs(altitude) / .35f);
        Vector3 east = new Vector3(-.55f,0,-.835f).normalized;
        Vector3 direction = east * Mathf.Cos(phase) + new Vector3(-.49f,.81f,.323f).normalized * altitude;
        sun.transform.rotation = Quaternion.LookRotation(-direction);
        sun.intensity = Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.015f,.32f,altitude)) *
            Mathf.Lerp(1,.48f,Weather.Amounts.y);
        sun.color = Color.Lerp(new Color(1,.53f,.26f),new Color(1,.95f,.83f),Mathf.Clamp01(altitude*1.8f));
        Shader.SetGlobalVector("_ForestTime",new Vector4(day,dusk,(int)Current,1));
        Shader.SetGlobalVector("_ForestSun",direction);
        Vector3 lamp = lantern;
        if (movingLantern)
        {
            lamp = movingLantern.position;
            if (!movingLantern.gameObject.activeInHierarchy)
            {
                // The lantern isn't hung yet, so move its glow far out of sight.
                lamp = Vector3.down * 5000;
            }
        }
        Shader.SetGlobalVector("_ForestLamp",lamp);
    }

    void OnDisable()
    {
        Weather.Detach();
        Shader.SetGlobalVector("_ForestTime",Vector4.zero);
        if (MenuOpen) ToggleMenu();
    }
}
