using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum Season { Spring, Summer, Autumn, Winter }

[DefaultExecutionOrder(-100)]
public sealed class ForestTime : MonoBehaviour
{
    // Each day runs from 6 in the morning to 1 the next morning. Time waits there until the player sleeps.
    public const float DayStart = 6;
    public const float DayEnd = 25;

    public Light sun;
    public ForestWalker walker;
    public Vector3 lantern;
    public Transform movingLantern;
    [Tooltip("Real minutes from 6am to 1am.")]
    [Min(.1f)] public float minutesPerDay = 12;
    [Range(0,24)] public float startHour = 16;
    public Season initialSeason = Season.Autumn;
    public bool paused;
    // Camp setup holds the afternoon until the lantern is hung. F2 also ends the hold.
    [HideInInspector] public bool held;
    public bool Frozen => paused || held;
    public float speed = 1;
    public Season Current { get; private set; }
    public double Hours { get; private set; } = DayStart;
    public float Hour => (float)(Hours % 24);
    // Changes at 6 in the morning, so just after midnight is still the same day.
    public int Day => 1 + (int)Math.Floor((Hours - DayStart) / 24);
    // Goes from 6 to 25, so 24.5 is half past midnight.
    public double DayHour => Hours - (Day - 1) * 24.0;
    // Separate from paused, so F2 still only means the player stopped time.
    public bool Bedtime => DayHour >= DayEnd;
    // Starts again at 1 whenever the season changes.
    public int DayOfSeason => Day - seasonFirstDay + 1;
    public bool MenuOpen { get; private set; }
    public ForestWeather Weather { get; } = new();
    int seasonFirstDay = 1;

    void Awake()
    {
        SetHour(startHour);
        Current = initialSeason;
        Apply();
    }

    void OnEnable() => Weather.Attach(walker.eyes.transform);

    public void Tick(double seconds)
    {
        if (!Frozen)
        {
            MoveForward(seconds * speed * (DayEnd - DayStart) / (60 * Math.Max(.1, minutesPerDay)));
        }
    }

    void MoveForward(double hours)
    {
        double bedtime = (Day - 1) * 24.0 + DayEnd;
        Hours = Math.Min(Hours + hours, bedtime);
    }

    public void SetHour(float hour)
    {
        if (hour <= DayEnd - 24)
        {
            // Just after midnight belongs to the end of the day.
            hour += 24;
        }
        Hours = (Day - 1) * 24.0 + Mathf.Clamp(hour, DayStart, DayEnd - .001f);
    }

    public void TogglePause()
    {
        paused = !Frozen;
        held = false;
    }

    public void AdvanceHour() => MoveForward(1);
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

    // Sleeping in the tent uses this. The season stays the same.
    public void StartNextDay()
    {
        Hours = Day * 24.0 + DayStart;
    }

    // Wake up on a certain day. The opening and its debug buttons use this, so it can go backwards.
    public void StartDay(int day)
    {
        Hours = (day - 1) * 24.0 + DayStart;
        if (day < seasonFirstDay)
        {
            seasonFirstDay = 1;
        }
    }

    // Used by the F1 button, to preview the next season as well.
    public void SleepOvernight()
    {
        StartNextDay();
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
        if (keys != null && !walker.testing && !walker.asleep)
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
        // The forecast changes at midnight, so keep the evening's weather until the day ends.
        double weatherHours = Hours;
        if (Hour < DayStart)
        {
            weatherHours = Day * 24.0 - .01;
        }
        Weather.Apply(weatherHours, Current, elapsed);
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
