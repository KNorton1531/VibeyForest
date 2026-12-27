using UnityEngine;

public sealed class ForestPreview : MonoBehaviour
{
    public ForestTime clock;
    readonly string[] seasons = { "Spring", "Summer", "Autumn", "Winter" };
    readonly string[] times = { "Dawn", "Noon", "Dusk", "Midnight" };
    readonly float[] hours = { 6,12,18,0 };
    readonly float[] speeds = { 1,4,12 };
    readonly Color ink = new(.052f,.125f,.14f,.97f);
    readonly Color pale = new(.88f,.94f,.91f);
    readonly Color muted = new(.62f,.77f,.75f);
    readonly Color accent = new(.99f,.77f,.42f);
    GUIStyle label;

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

    void OnGUI()
    {
        if (!clock.MenuOpen) return;
        label ??= new GUIStyle(GUI.skin.label) { padding=new RectOffset() };
        var old=GUI.matrix;
        float scale=Mathf.Min(Mathf.Clamp(Screen.height/800f,1,1.65f),Screen.width/386f,Screen.height/573f);
        GUI.matrix=Matrix4x4.TRS(new Vector3(12*scale,12*scale,0),Quaternion.identity,Vector3.one*scale);
        Fill(new Rect(0,0,362,548),ink);
        Fill(new Rect(0,0,362,3),accent);
        Text(new Rect(18,10,260,24),"VIBEY FOREST    /    VISUAL PREVIEW",12,muted);
        if (Button(300,10,44,"F1")) clock.ToggleMenu();
        int minutes=Mathf.FloorToInt(clock.Hour*60);
        Text(new Rect(18,38,115,40),$"{minutes/60:00}:{minutes%60:00}",30,pale);
        Text(new Rect(123,40,220,36),$"{clock.Current}    /    Day {clock.Day}",16,accent);
        float hour=GUI.HorizontalSlider(new Rect(18,87,326,22),clock.Hour,0,24f);
        if (Mathf.Abs(hour-clock.Hour)>.0001f) { clock.SetHour(hour); clock.paused=true; }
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
        if(Button(18,150,122,clock.paused?"Resume   F2":"Pause   F2")) clock.paused=!clock.paused;
        for(int i=0;i<3;i++)
            if(Button(147+i*68,150,61,speeds[i]+"x",clock.speed==speeds[i])) clock.speed=speeds[i];
        Text(new Rect(18,195,310,22),"SEASON    /    F4 TO CYCLE",12,muted);
        if(Button(18,266,326,"Sleep to 07:00    /    Next season")) clock.SleepOvernight();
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
        Text(new Rect(18,508,330,26),"F3   +1 hour      F5   Noon      Esc   Back to walk",13,muted);
        GUI.matrix=old;
    }
}


