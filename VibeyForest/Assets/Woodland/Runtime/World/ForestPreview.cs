using UnityEngine;

public sealed class ForestPreview : MonoBehaviour
{
    public ForestTime clock;
    public CampSetup camp;
    readonly string[] seasons = { "Spring", "Summer", "Autumn", "Winter" };
    readonly string[] times = { "Dawn", "Noon", "Dusk", "Midnight" };
    readonly float[] hours = { 6,12,18,0 };
    readonly float[] speeds = { 1,4,12 };
    readonly Color ink = new(.052f,.125f,.14f,.97f);
    readonly Color pale = new(.88f,.94f,.91f);
    readonly Color muted = new(.62f,.77f,.75f);
    readonly Color accent = new(.99f,.77f,.42f);
    GUIStyle label;
    bool weatherPage;
    bool openingPage;
    ResearchLog research;
    CollectionLog log;
    readonly FrameLimiter limiter = new();
    public FrameRateReadout Readout { get; private set; }

    // Unity also calls OnEnable after recompiling scripts during Play. That clears these
    // links, but the readout component is still there, so find it before adding a new one.
    void OnEnable()
    {
        Readout = GetComponent<FrameRateReadout>();
        if (Readout == null)
        {
            Readout = gameObject.AddComponent<FrameRateReadout>();
        }
        Readout.Limiter = limiter;

        WorldHud worldHud = GetComponent<WorldHud>();
        if (worldHud == null)
        {
            worldHud = gameObject.AddComponent<WorldHud>();
        }
        worldHud.clock = clock;
        research = FindAnyObjectByType<ResearchLog>();
        worldHud.research = research;
        worldHud.camp = camp;

        TentSleep tentSleep = GetComponent<TentSleep>();
        if (tentSleep == null)
        {
            tentSleep = gameObject.AddComponent<TentSleep>();
        }
        tentSleep.clock = clock;
        tentSleep.camp = camp;
        tentSleep.catcher = FindAnyObjectByType<BugCatcher>();
        log = FindAnyObjectByType<CollectionLog>();

        string[] arguments = System.Environment.GetCommandLineArgs();
        bool unlimited = System.Array.Exists(arguments, a => a == "-unlimitedFps");
        bool testing = System.Array.Exists(arguments, a => a == "-checkWalk");
        if (unlimited || testing)
        {
            limiter.Apply(FrameLimit.Unlimited);
        }
        else
        {
            limiter.Apply(FrameLimit.VSync);
        }
    }

    void FrameRateRow()
    {
        if (Button(18, 496, 77, "FPS   F8", Readout.enabled))
        {
            Readout.Toggle();
        }
        if (Button(101, 496, 77, "VSync", limiter.Current == FrameLimit.VSync))
        {
            limiter.Apply(FrameLimit.VSync);
        }
        if (Button(184, 496, 77, "60 FPS", limiter.Current == FrameLimit.Sixty))
        {
            limiter.Apply(FrameLimit.Sixty);
        }
        if (Button(267, 496, 77, "No limit", limiter.Current == FrameLimit.Unlimited))
        {
            limiter.Apply(FrameLimit.Unlimited);
        }
    }

    // Shortcuts for testing, so the opening doesn't have to be played every time.
    void CampRows()
    {
        if (camp == null)
        {
            return;
        }
        if (Button(18, 538, 157, "Skip opening"))
        {
            camp.SkipOpening();
        }
        if (Button(186, 538, 158, "Restart opening"))
        {
            camp.Restart();
        }
        string startLabel = "Start ready: Off";
        if (CampSetup.StartReady)
        {
            startLabel = "Start ready: On";
        }
        if (Button(18, 576, 157, startLabel, CampSetup.StartReady))
        {
            CampSetup.StartReady = !CampSetup.StartReady;
        }
        if (Button(186, 576, 158, "Refill all spots"))
        {
            camp.RefillSpots();
            camp.ShowMessage("Stones, trees and glowing cracks refilled", 3);
        }
    }

    // Jump straight to any step of the opening, so nothing before it has to be played again.
    void OpeningSteps()
    {
        Text(new Rect(18, 47, 322, 41), "Opening", 24, pale);
        Text(new Rect(18, 91, 326, 28), "Jump to a step. Finds and credits are kept.", 13, muted);
        if (Button(18, 134, 326, "At the boat (also removes upgrades)"))
        {
            camp.Restart();
        }
        JumpButton(172, "Camp built, time to rest", CampTask.Rest);
        JumpButton(210, "Day 1    Tool crate falls", CampTask.OpenTools);
        JumpButton(248, "Day 1    First bug, with tools", CampTask.CatchBug);
        JumpButton(286, "Day 2    Letter and more bugs", CampTask.ReadLetter);
        JumpButton(324, "Day 3    Stones", CampTask.LookUnderStones);
        JumpButton(362, "Day 4    Laptop crate falls", CampTask.OpenLaptop);
        JumpButton(400, "Day 4    Set up the laptop", CampTask.PlaceLaptop);
        if (Button(18, 438, 326, "Everything done"))
        {
            camp.SkipOpening();
        }
        if (research != null && Button(18, 490, 157, "+100 credits"))
        {
            research.AddTestCredits(100);
        }
        // Only changes what the books show. Nothing is saved.
        if (log != null && Button(186, 490, 158, "Show all cards", log.showEverything))
        {
            log.showEverything = !log.showEverything;
        }
        Text(new Rect(18, 538, 326, 26), "Esc   Back to walk", 13, muted);
    }

    void JumpButton(float y, string text, CampTask task)
    {
        if (Button(18, y, 326, text, camp.objectives.IsCurrent(task)))
        {
            camp.JumpTo(task);
            if (task == CampTask.ReadLetter && !research.HasLetter)
            {
                // Nothing was packed the day before, so there is no letter to wait for.
                camp.objectives.Complete(CampTask.ReadLetter);
            }
        }
    }

    void Fill(Rect rect,Color color)
    {
        GUI.color=color;
        GUI.DrawTexture(rect,Texture2D.whiteTexture);
        GUI.color=Color.white;
    }

    void Text(Rect rect,string text,int size,Color color,bool centered=false)
    {
        label.fontSize=size;
        label.normal.textColor=color;
        label.alignment=centered?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        GUI.Label(rect,text,label);
    }

    bool Button(float x,float y,float width,string text,bool active=false)
    {
        Rect r=new(x,y,width,32);
        bool hover=r.Contains(Event.current.mousePosition);
        Fill(r,active?accent:hover?new Color(.22f,.39f,.39f):new Color(.12f,.25f,.26f));
        Text(r,text,13,active?ink:pale,true);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }

    void Update()
    {
        var keys=UnityEngine.InputSystem.Keyboard.current;
        if(keys==null || clock.walker.testing) return;
        var picture=clock.walker.picture;
        if(keys.f8Key.wasPressedThisFrame)
        {
            Readout.Toggle();
        }
        if(keys.f6Key.wasPressedThisFrame) picture.enabled=!picture.enabled;
        if(keys.f7Key.wasPressedThisFrame)
        {
            picture.enabled=true;
            picture.lines=picture.lines switch {
                Handheld.Lines.Fine => Handheld.Lines.Classic,
                Handheld.Lines.Classic => Handheld.Lines.Chunky,
                _ => Handheld.Lines.Fine
            };
        }
    }

    bool WeatherSlider(int y, string name, ref float amount)
    {
        Text(new Rect(18,y,145,26),$"{name}   {amount:P0}",14,pale);
        float value=GUI.HorizontalSlider(new Rect(174,y+7,170,22),amount,0,1);
        if(Mathf.Abs(value-amount)<.0001f) return false;
        amount=value;
        return true;
    }

    void WeatherPage()
    {
        var weather=clock.Weather;
        bool winter=clock.Current==Season.Winter;
        Text(new Rect(18,47,322,41),$"{clock.Current}  /  Day {clock.Day}",24,pale);
        Text(new Rect(18,91,322,28),winter?"Snow requires 55% cloud cover":"Rain requires 55% cloud cover",13,muted);
        if(Button(18,134,154,"Auto",weather.automatic)) weather.automatic=true;
        if(Button(188,134,156,"Manual",!weather.automatic) && weather.automatic)
        {
            weather.precipitation=weather.Amounts.x;
            weather.clouds=weather.Amounts.y;
            weather.wind=weather.Amounts.z;
            weather.automatic=false;
        }
        Vector3 amounts=weather.automatic ? weather.Amounts :
            new Vector3(weather.precipitation,weather.clouds,weather.wind);
        bool fell=WeatherSlider(174,winter?"Snow":"Rain",ref amounts.x);
        bool changed=WeatherSlider(211,"Cloud cover",ref amounts.y) | fell;
        changed|=WeatherSlider(248,"Wind",ref amounts.z);
        if(changed)
        {
            if(fell && amounts.x>0) amounts.y=Mathf.Max(amounts.y,ForestWeather.CloudThreshold);
            weather.automatic=false;
            weather.precipitation=amounts.x;
            weather.clouds=amounts.y;
            weather.wind=amounts.z;
        }
        if(!weather.automatic && amounts.y<ForestWeather.CloudThreshold && amounts.x>0)
            Text(new Rect(18,275,326,23),winter?"Snow held by low cloud cover":"Rain held by low cloud cover",12,muted);
        float fog=weather.automaticFog ? weather.Visibility.x : weather.fog;
        if(WeatherSlider(304,"Ground fog",ref fog))
        {
            weather.fog=fog;
            weather.automaticFog=false;
        }
        if(Button(18,340,115,"Fog auto",weather.automaticFog)) weather.automaticFog=true;
        string visibility=weather.Visibility.x>.35f?"Misty":weather.Visibility.x>.025f?"Light mist":
            weather.Visibility.y>0?"Exceptionally clear":"Normal visibility";
        Text(new Rect(149,340,195,32),visibility,13,muted);
        for(int i=0;i<seasons.Length;i++)
            if(Button(18+83*i,389,77,seasons[i],(int)clock.Current==i))
                clock.SelectSeason((Season)i);
        if(Button(18,452,143,"Next day")) clock.AdvanceDay();
        Text(new Rect(177,456,167,24),"F2 Pause   F5 Noon",13,muted);
        Text(new Rect(18,508,326,26),"Esc   Back to walk",13,muted);
    }

    void OnGUI()
    {
        if (!clock.MenuOpen) return;
        label ??= new GUIStyle(GUI.skin.label) { padding=new RectOffset() };
        var old=GUI.matrix;
        float scale=Mathf.Min(Mathf.Clamp(Screen.height/800f,1,1.65f),Screen.width/386f,Screen.height/677f);
        GUI.matrix=Matrix4x4.TRS(new Vector3(12*scale,12*scale,0),Quaternion.identity,Vector3.one*scale);
        Fill(new Rect(0,0,362,652),ink);
        Fill(new Rect(0,0,362,3),accent);
        Text(new Rect(18,10,90,32),"VIBEY FOREST",12,muted);
        if (Button(112, 10, 72, "Opening", openingPage))
        {
            openingPage = !openingPage;
            weatherPage = false;
        }
        string weatherLabel = "Weather";
        if (weatherPage)
        {
            weatherLabel = "Visual preview";
        }
        if (Button(190, 10, 104, weatherLabel, weatherPage))
        {
            weatherPage = !weatherPage;
            openingPage = false;
        }
        if (Button(300,10,44,"F1")) clock.ToggleMenu();
        if (openingPage)
        {
            OpeningSteps();
            GUI.matrix=old;
            return;
        }
        if(weatherPage)
        {
            WeatherPage();
            GUI.matrix=old;
            return;
        }
        int minutes=Mathf.FloorToInt(clock.Hour*60);
        Text(new Rect(18,38,115,40),$"{minutes/60:00}:{minutes%60:00}",30,pale);
        Text(new Rect(123,40,220,36),$"{clock.Current}    /    Day {clock.Day}",16,accent);
        float dayHour=(float)clock.DayHour;
        float hour=GUI.HorizontalSlider(new Rect(18,87,326,22),dayHour,ForestTime.DayStart,ForestTime.DayEnd);
        if (Mathf.Abs(hour-dayHour)>.0001f)
        {
            clock.SetHour(hour);
            clock.paused=true;
        }
        for(int i=0;i<4;i++)
        {
            if(Button(18+83*i,110,77,times[i],Mathf.Abs(clock.Hour-hours[i])<.01f))
            {
                clock.SetHour(hours[i]);
                clock.paused=true;
            }
            if(Button(18+83*i,225,77,seasons[i],(int)clock.Current==i))
                clock.SelectSeason((Season)i);
        }
        if(Button(18,150,122,clock.Frozen?"Resume   F2":"Pause   F2")) clock.TogglePause();
        for(int i=0;i<3;i++)
            if(Button(147+i*68,150,61,speeds[i]+"x",clock.speed==speeds[i])) clock.speed=speeds[i];
        Text(new Rect(18,195,310,22),"SEASON    /    F4 TO CYCLE",12,muted);
        if(Button(18,266,326,"Sleep to 06:00    /    Next season")) clock.SleepOvernight();
        var picture=clock.walker.picture;
        Text(new Rect(18,310,310,22),"HANDHELD    /    F6 TOGGLE    F7 SIZE",12,muted);
        if(Button(18,338,77,"Original",!picture.enabled)) picture.enabled=false;
        void Grid(int column, Handheld.Lines size)
        {
            if(!Button(18+83*column,338,77,(int)size+"p",picture.enabled && picture.lines==size)) return;
            picture.lines=size;
            picture.enabled=true;
        }
        Grid(1,Handheld.Lines.Fine);
        Grid(2,Handheld.Lines.Classic);
        Grid(3,Handheld.Lines.Chunky);
        Text(new Rect(18,382,135,25),$"Colour   {picture.colour:P0}",13,pale);
        float amount=GUI.HorizontalSlider(new Rect(148,389,196,22),picture.colour,0,1);
        if(amount!=picture.colour) { picture.colour=amount; picture.enabled=true; }
        Text(new Rect(18,415,135,25),$"Shimmer   {picture.shimmer:P0}",13,pale);
        picture.shimmer=GUI.HorizontalSlider(new Rect(148,422,196,22),picture.shimmer,0,1);
        if(Button(18,454,157,"Camp art",picture.campStudy)) picture.campStudy=!picture.campStudy;
        if(Button(186,454,158,"Scenery motion",picture.sceneryMotion)) picture.sceneryMotion=!picture.sceneryMotion;
        FrameRateRow();
        CampRows();
        Text(new Rect(18,616,330,26),"F3   +1 hour      F5   Noon      Esc   Back to walk",13,muted);
        GUI.matrix=old;
    }
}


