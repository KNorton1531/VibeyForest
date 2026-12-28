using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

// Inert unless the standalone player is launched with -checkWalk.
public sealed class WalkCheck : MonoBehaviour
{
    public Vector2[] route;
    public float shoreZ;
    IEnumerator Start()
    {
        var walker=GetComponent<ForestWalker>();
        if(!walker.testing || Application.isEditor) yield break;
        Application.runInBackground=true;
        string folder=Path.GetDirectoryName(Application.dataPath);
        var view=walker.eyes.transform;
        var target=new RenderTexture(1920,1080,24);
        walker.eyes.targetTexture=target;
        var end=new WaitForEndOfFrame();
        yield return null;
        yield return end;
        int errors=0;
        void Shot(string name,int block=0)
        {
            walker.eyes.Render();
            var tex=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            var old=RenderTexture.active;
            RenderTexture.active=target;
            tex.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            tex.Apply();
            RenderTexture.active=old;
            File.WriteAllBytes(Path.Combine(folder,name+".png"),tex.EncodeToPNG());
            if (block>0)
            {
                int edges=0, broken=0;
                for(int y=0;y<target.height;y+=block*5)
                for(int x=0;x<target.width-block;x+=block)
                {
                    Color a=tex.GetPixel(x,y);
                    if(a!=tex.GetPixel(x+block,y)) edges++;
                    if(a!=tex.GetPixel(x+block-1,y+block-1)) broken++;
                }
                Check(edges>100 && broken==0,name+" pixel grid");
            }
            Destroy(tex);
        }

        var clock=FindAnyObjectByType<ForestTime>();
        void Check(bool condition,string name)
        {
            if(condition) return;
            Debug.LogError("Failed: "+name);
            errors++;
        }
        var camp=FindAnyObjectByType<CampSetup>();
        Check(camp && camp.Ready && !clock.held,"starts with camp ready");
        clock.paused=true;
        var picture=walker.picture;
        picture.enabled=false;
        Shot("Original");
        picture.enabled=true;
        picture.lines=Handheld.Lines.Fine;
        Shot("Fine360",3);
        picture.lines=Handheld.Lines.Chunky;
        Shot("Chunky192");
        picture.lines=Handheld.Lines.Classic;
        Shot("Camp",4);
        float shimmer=picture.shimmer;
        picture.campStudy=false;
        picture.sceneryMotion=false;
        picture.shimmer=0;
        Shot("BeforeCampStudy");
        picture.campStudy=true;
        picture.sceneryMotion=true;
        picture.shimmer=shimmer;
        yield return new WaitForSecondsRealtime(.34f);
        Shot("CampMotion");
        void Resize(int width,int height)
        {
            walker.eyes.targetTexture=null;
            target.Release();
            Destroy(target);
            target=new RenderTexture(width,height,24);
            walker.eyes.targetTexture=target;
        }
        Resize(1440,1080);
        Shot("Classic4x3",4);
        Resize(1280,720);
        var colliders=FindObjectsByType<Collider>().Where(c=>!c.attachedRigidbody).ToArray();
        var positions=System.Array.ConvertAll(colliders,c=>c.transform.position);
        var origin=transform.position;
        clock.SetHour(12);
        foreach(Season season in System.Enum.GetValues(typeof(Season)))
        {
            clock.SelectSeason(season);
            clock.Apply();
            yield return end;
            Shot(season.ToString());
            Check(transform.position==origin && FindObjectsByType<Collider>().Count(c=>!c.attachedRigidbody)==colliders.Length,"stable scene");
            for(int i=0;i<colliders.Length;i++)
                if(!colliders[i] || colliders[i].transform.position!=positions[i]) {Check(false,"collider moved"); break;}
        }
        clock.SetHour(23.999f);
        double frozen=clock.Hours;
        clock.Tick(120);
        Check(clock.Hours==frozen,"freeze");
        clock.paused=false;
        int today=clock.Day;
        clock.Tick(.1);
        Check(clock.Day==today && clock.Hour<.01 && clock.Current==Season.Winter,"midnight");
        clock.SetHour(24.999f);
        clock.Tick(.1);
        Check(clock.Day==today && clock.Bedtime && clock.Current==Season.Winter,"time stops at 1am");
        double bedtime=clock.Hours;
        clock.Tick(clock.minutesPerDay*60);
        Check(clock.Hours==bedtime,"1am waits for sleep");
        clock.StartNextDay();
        Check(clock.Day==today+1 && clock.Hour==6 && !clock.Bedtime && clock.Current==Season.Winter,"next day");
        for(int i=0;i<5;i++)
        {
            clock.Tick(clock.minutesPerDay*61);
            Check(clock.Bedtime,"full day reaches bedtime");
            clock.StartNextDay();
        }
        Check(clock.Day==today+6 && clock.Current==Season.Winter,"several days");
        double start=clock.Hours;
        for(int i=0;i<600;i++) clock.Tick(1d/60);
        Check(System.Math.Abs(clock.Hours-start-19d/6/clock.minutesPerDay)<.00001,"frame rate");
        clock.paused=true;
        clock.SleepOvernight();
        Check(clock.Current==Season.Spring && clock.Hour==6 && clock.Day==today+7 && clock.paused,"sleep");
        clock.SelectSeason(Season.Autumn);
        foreach(int hour in new[]{6,18,0})
        {
            clock.SetHour(hour);
            clock.Apply();
            yield return end;
            Shot("Hour"+hour);
        }
        var weather=clock.Weather;
        const int forecastSeed=47821;
        int summerWet=0, autumnWet=0, summerClear=0, autumnClear=0;
        foreach(Season season in System.Enum.GetValues(typeof(Season)))
        {
            int clear=0, cloudyDry=0, wet=0;
            bool valid=true;
            for(int day=0;day<240;day++)
            {
                var morning=ForestWeather.Sample(day*24+2,season,forecastSeed);
                var evening=ForestWeather.Sample(day*24+21,season,forecastSeed);
                bool cloudy=morning.y>=ForestWeather.CloudThreshold;
                valid&=morning==evening && morning.z>0 && (morning.x==0 || cloudy);
                if(!cloudy) clear++;
                else if(morning.x==0) cloudyDry++;
                else wet++;
            }
            Check(valid && clear>0 && cloudyDry>0 && wet>0,"daily forecasts in "+season);
            if(season==Season.Summer) { summerWet=wet; summerClear=clear; }
            if(season==Season.Autumn) { autumnWet=wet; autumnClear=clear; }
        }
        Check(summerWet<autumnWet && summerClear>autumnClear,"summer is clearer and drier");
        Debug.Log($"Forecast sample (240 days): summer {summerClear} clear, {summerWet} wet; autumn {autumnClear} clear, {autumnWet} wet.");
        int summerFog=0, autumnFog=0;
        foreach(Season season in System.Enum.GetValues(typeof(Season)))
        {
            int mist=0, dense=0, crisp=0;
            bool valid=true, previousMisty=false;
            for(int day=0;day<1024;day++)
            {
                double dawn=day*24+6.5;
                var forecast=ForestWeather.Sample(dawn,season,forecastSeed);
                var early=ForestWeather.SampleVisibility(dawn,season,forecastSeed,forecast);
                var noon=ForestWeather.SampleVisibility(day*24+12,season,forecastSeed,forecast);
                bool misty=early.x>0;
                valid&=noon.x==0 && (!misty || !previousMisty) &&
                    (early.y==0 || (forecast.x==0 && !misty && early.y==noon.y));
                if(misty) mist++;
                if(early.x>.48f) dense++;
                if(early.y>0) crisp++;
                previousMisty=misty;
            }
            Check(valid && mist>0 && mist<155 && dense<45 && crisp>0,"rare dawn fog and clearer days in "+season);
            if(season==Season.Summer) summerFog=mist;
            if(season==Season.Autumn) autumnFog=mist;
            Debug.Log($"Visibility sample (1024 {season} days): {mist} misty mornings, {dense} denser mornings, {crisp} especially clear.");
        }
        Check(summerFog<autumnFog,"mist is less common in summer");
        clock.SetHour(12);
        int forecastDay=clock.Day;
        clock.AdvanceDay();
        Check(clock.Day==forecastDay+1 && clock.Hour==12,"preview next day holds hour");
        weather.automatic=false;
        weather.clouds=.2f;
        weather.precipitation=1;
        clock.Apply();
        Check(weather.Amounts.x==0,"manual precipitation requires clouds");
        Vector3 dryForecast=weather.Amounts;
        weather.automaticFog=false;
        weather.fog=.8f;
        clock.Apply();
        Check(weather.Amounts==dryForecast && Mathf.Approximately(weather.Visibility.x,.8f),"fog override leaves forecast alone");
        weather.automaticFog=true;
        weather.wind=.16f;
        yield return new WaitForSecondsRealtime(1.5f);
        int lightWind=weather.LiveWind;
        weather.wind=1;
        yield return new WaitForSecondsRealtime(1.5f);
        Check(weather.LiveWind>lightWind*2 && weather.LiveWind>0,"stronger wind emits more streaks");
        yield return end;
        Shot("HighWind");
        if(weather.LiveWind>0)
        {
            Debug.Log($"Wind sample: {lightWind} light, {weather.LiveWind} strong.");
        }
        clock.SetHour(12);
        weather.automatic=false;
        weather.clouds=.83f;
        weather.wind=.6f;
        weather.precipitation=.18f;
        clock.Apply();
        yield return new WaitForSecondsRealtime(1.35f);
        int lightRain=weather.LiveParticles;
        float lightPuddles=weather.PuddleAmount;
        Check(lightPuddles>0,"rain forms puddles");
        yield return end;
        Shot("LightRain");
        weather.precipitation=.95f;
        yield return new WaitForSecondsRealtime(1.45f);
        Check(lightRain>0 && weather.LiveParticles>lightRain*2 &&
            Shader.GetGlobalVector("_WoodlandWeather").w==0,"stronger rain outside winter");
        Check(weather.PuddleAmount>lightPuddles,"heavy rain grows puddles");
        yield return end;
        Shot("HeavyRain");
        weather.precipitation=.18f;
        clock.SelectSeason(Season.Winter);
        clock.Apply();
        Check(weather.LiveParticles==0 && Shader.GetGlobalVector("_WoodlandWeather").w==1,"winter changes precipitation type");
        Check(weather.PuddleAmount==0,"snow does not form rain puddles");
        yield return new WaitForSecondsRealtime(3f);
        int lightSnow=weather.LiveParticles;
        yield return end;
        Shot("LightSnow");
        weather.precipitation=.95f;
        yield return new WaitForSecondsRealtime(3f);
        Check(lightSnow>0 && weather.LiveParticles>lightSnow*2,"stronger snow in winter");
        yield return end;
        Shot("HeavySnow");
        clock.SelectSeason(Season.Spring);
        clock.Apply();
        Check(weather.LiveParticles==0 && Shader.GetGlobalVector("_WoodlandWeather").w==0,"snow clears outside winter");
        weather.automatic=true;
        if(FindObjectsByType<Camera>().Length!=1 ||
           FindObjectsByType<AudioListener>().Length!=1 ||
           FindObjectsByType<Light>().Length!=1) errors++;
        Vector2 Here()=>new(transform.position.x,transform.position.z);
        for(int sign=1;sign>=-1;sign-=2)
        {
            clock.SetHour(sign==1?12:0);
            clock.SelectSeason(sign==1?Season.Autumn:Season.Winter);
            clock.Apply();
            int ticks=0;
            for(int j=0;j<=route.Length;j++)
            {
                int index=(j*sign+route.Length)%route.Length;
                int limit=180;
                while(Vector2.Distance(Here(),route[index])>.1f && --limit>0)
                {
                    var d=(route[index]-Here()).normalized;
                    var dir=new Vector3(d.x,0,d.y);
                    transform.forward=dir;
                    walker.Step(dir,1/60f);
                    ticks++;
                    if(transform.position.y<-.2f || transform.position.y>12) {errors++; break;}
                }
                if(limit==0) { Debug.LogError("Blocked near "+Here()); errors++; break; }
                if(j%12==6)
                {
                    view.rotation=Quaternion.Euler(9,j==30?0:transform.eulerAngles.y,0);
                    yield return end;
                    Shot((sign==1?"Trail":"WinterNight")+index);
                    if(sign==1 && j==30)
                    {
                        weather.automatic=false;
                        weather.precipitation=0;
                        weather.clouds=.9f;
                        view.rotation=Quaternion.Euler(-9,0,0);
                        yield return end;
                        Shot("CloudsOverLake");
                        weather.clouds=.26f;
                        weather.wind=.18f;
                        weather.automaticFog=false;
                        weather.fog=.64f;
                        clock.SetHour(7);
                        view.rotation=Quaternion.Euler(2,0,0);
                        yield return end;
                        Shot("MorningMist");
                        weather.fog=0;
                        yield return end;
                        Shot("MorningMistOff");
                        clock.SetHour(12);
                        yield return end;
                        Shader.SetGlobalVector("_ForestVisibility",new Vector4(0,.82f,0,0));
                        Shot("CrispLake");
                        weather.automatic=true;
                        weather.automaticFog=true;
                    }
                }
                if(j%6==0) yield return null;
            }
            Debug.Log($"Route {sign} took {ticks/60f:F1} simulated seconds, ending {Here()}");
        }
        void Contact(Vector3 p,Vector3 direction,float distance)
        {
            var controller=GetComponent<CharacterController>();
            controller.enabled=false;
            transform.position=p;
            controller.enabled=true;
            for(int i=0;i<130;i++) walker.Step(direction,1/60f);
            float moved=Vector3.Dot(transform.position-p,direction);
            Debug.Log($"Contact at {p}, moved {moved}");
            if(Mathf.Abs(moved-distance)>.7f) errors++;
        }
        Contact(new(20,.8f,shoreZ-3),Vector3.forward,2.5f);
        Contact(new(0,7,-46),Vector3.back,1.2f);
        Contact(new(-.7f,6,6),Vector3.forward,1.4f);
        var movementController=GetComponent<CharacterController>();
        void ResetWalker()
        {
            movementController.enabled=false;
            transform.position=origin;
            movementController.enabled=true;
            for(int i=0;i<6;i++) walker.Step(Vector3.zero,1/60f);
        }
        ResetWalker();
        Vector3 startWalk=transform.position;
        for(int i=0;i<24;i++) walker.Step(Vector3.back,1/60f);
        float walkDistance=startWalk.z-transform.position.z;
        ResetWalker();
        Vector3 startSprint=transform.position;
        for(int i=0;i<24;i++) walker.Step(Vector3.back,1/60f,sprint:true);
        float sprintDistance=startSprint.z-transform.position.z;
        Check(sprintDistance>walkDistance*1.45f && sprintDistance<walkDistance*1.72f,"sprint pace");
        ResetWalker();
        float floor=transform.position.y, apex=floor;
        for(int i=0;i<65;i++)
        {
            walker.Step(Vector3.zero,1/60f,jump:i==0 || i==10);
            apex=Mathf.Max(apex,transform.position.y);
        }
        Check(apex-floor>.33f && apex-floor<.53f && movementController.isGrounded,"short jump, no air jump, lands");
        Debug.Log($"Movement check: walked {walkDistance:F2} m, sprinted {sprintDistance:F2} m, jump height {apex-floor:F2} m.");

        clock.SelectSeason(Season.Autumn);
        walker.Footsteps.Advance(.99f,false,true,false);
        Check(!walker.Footsteps.LastClip,"walk gap stays quiet at the old stride");
        walker.Footsteps.Advance(.49f,false,true,false);
        var dirtClip=walker.Footsteps.LastClip;
        Check(dirtClip && dirtClip.name.StartsWith("Dirt") && dirtClip.samples>1000,"dirt footstep plays");
        clock.SelectSeason(Season.Winter);
        walker.Footsteps.Advance(1,false,false,false);
        Check(walker.Footsteps.LastClip==dirtClip,"no steps in the air");
        walker.Footsteps.Advance(1.12f,true,true,false);
        Check(walker.Footsteps.LastClip==dirtClip,"sprint gap stays quiet at the old stride");
        walker.Footsteps.Advance(.72f,true,true,false);
        var snowClip=walker.Footsteps.LastClip;
        Check(snowClip && snowClip.name.StartsWith("Snow") && snowClip.samples>1000,"winter footstep plays");
        walker.Footsteps.Advance(0,false,true,false);
        Check(walker.Footsteps.LastClip==snowClip,"no steps while stationary");
        yield return new WaitForSecondsRealtime(.3f);

        var grabber=GetComponent<CampGrabber>();
        if (!grabber)
        {
            Check(false,"camp grabber present");
        }
        else
        {
            var controller=GetComponent<CharacterController>();
            clock.SetHour(17);
            clock.SelectSeason(Season.Autumn);
            clock.Weather.automatic=false;
            clock.Weather.precipitation=0;
            clock.Weather.clouds=.31f;
            clock.Weather.automaticFog=false;
            clock.Weather.fog=0;
            var stand=grabber.props.Find("Anchored lamppost");
            var standPosition=stand.position;
            var standRotation=stand.rotation;
            Check(!stand.GetComponent<Rigidbody>(),"post stays fixed");
            foreach (var body in grabber.props.GetComponentsInChildren<Rigidbody>().OrderBy(b=>b.mass))
            {
                var materialProperties=new MaterialPropertyBlock();
                body.GetComponent<MeshRenderer>().GetPropertyBlock(materialProperties);
                Check(materialProperties.GetFloat("_PropLocalDetail")==1,"object-space texture for "+body.name);
                // Start each grab from a settled prop with an unobstructed centre ray.
                Vector3 before=body.worldCenterOfMass;
                var chain=body.GetComponent<CharacterJoint>();
                controller.enabled=false;
                transform.position=new Vector3(before.x,5.72f,before.z-1.34f);
                transform.rotation=Quaternion.identity;
                controller.enabled=true;
                view.rotation=Quaternion.LookRotation(body.worldCenterOfMass-view.position);
                Physics.SyncTransforms();
                bool targeted=grabber.TryTarget(out var hit) && hit.rigidbody==body;
                Check(targeted && grabber.TryGrab() && grabber.Held==body,"grab "+body.name);
                if(!targeted) continue;
                view.rotation=Quaternion.Euler(-12,24,0);
                yield return new WaitForSecondsRealtime(.65f);
                float lift=body.worldCenterOfMass.y-before.y;
                float motion=(body.worldCenterOfMass-before).magnitude;
                Debug.Log($"Grab {body.name}: moved {motion:F2} m, lifted {lift:F2} m.");
                Check(motion>.11f,"moves "+body.name);
                if(body.mass<4 && !chain) Check(lift>.35f,"small rock lifts");
                if(body.mass>25) Check(lift<.30f,"heavy rock stays low");
                if(body==clock.movingLantern.GetComponentInParent<Rigidbody>())
                {
                    Check(chain && Vector3.Distance(body.transform.TransformPoint(chain.anchor),chain.connectedAnchor)<.08f,
                        "lantern stays chained to the post");
                    Check(stand.position==standPosition && stand.rotation==standRotation,"fixed post during pull");
                    Vector4 lamp=Shader.GetGlobalVector("_ForestLamp");
                    Check(Vector3.Distance(new(lamp.x,lamp.y,lamp.z),clock.movingLantern.position)<.06f,"lantern light follows prop");
                }
                grabber.Release();
                Check(!grabber.Held,"release "+body.name);
                yield return new WaitForSecondsRealtime(.48f);
                if(chain)
                    Check(Vector3.Distance(body.transform.TransformPoint(chain.anchor),chain.connectedAnchor)<.08f,
                        "swing stays attached after release");
            }
            controller.enabled=false;
            transform.position=origin;
            transform.rotation=Quaternion.Euler(0,20,0);
            controller.enabled=true;
            view.localRotation=Quaternion.Euler(7,0,0);
            yield return end;
            Shot("CampProps");
        }
        var preview=FindAnyObjectByType<ForestPreview>();
        var readout=preview.Readout;
        Check(!readout.enabled,"frame readout starts hidden");
        readout.Toggle();
        Check(readout.enabled,"frame readout turns on");
        // Draw to the window so the captures include the readout.
        walker.eyes.targetTexture=null;
        yield return new WaitForSecondsRealtime(1.4f);
        float expectedFrames=1000/readout.AverageMilliseconds;
        Check(readout.AverageMilliseconds>0 && readout.SlowestMilliseconds>=readout.AverageMilliseconds*.999f &&
            Mathf.Abs(readout.FramesPerSecond-expectedFrames)<expectedFrames*.01f,"frame readout numbers");
        Debug.Log($"Frame readout: {readout.FramesPerSecond:F0} FPS, average {readout.AverageMilliseconds:F2} ms, slowest {readout.SlowestMilliseconds:F2} ms.");
        ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Readout.png"));
        yield return new WaitForSecondsRealtime(.3f);
        clock.ToggleMenu();
        yield return new WaitForSecondsRealtime(.3f);
        ScreenCapture.CaptureScreenshot(Path.Combine(folder,"ReadoutMenu.png"));
        yield return new WaitForSecondsRealtime(.3f);
        readout.Toggle();
        Check(!readout.enabled,"frame readout turns off");
        Debug.Log("WALK ERRORS "+errors);
        Application.Quit(errors);
    }
}


