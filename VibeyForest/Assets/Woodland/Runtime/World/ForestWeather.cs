using UnityEngine;

/// <summary>Daily seasonal weather and a pair of bounded, player-centred emitters.</summary>
public sealed class ForestWeather
{
    public const float CloudThreshold = .55f;
    public bool automatic = true;
    public float precipitation = .35f;
    public float clouds = .55f;
    public float wind = .4f;
    public bool automaticFog = true;
    public float fog;

    public Vector3 Amounts { get; private set; }
    public Vector2 Visibility { get; private set; }
    public int LiveParticles => emitter != null ? emitter.particleCount : 0;
    public int LiveWind => windEmitter != null ? windEmitter.particleCount : 0;
    public float PuddleAmount { get; private set; }

    ParticleSystem emitter;
    ParticleSystem windEmitter;
    Material material;
    Material windMaterial;
    Transform eyes;
    bool snow;
    bool hasSeason;
    float cloudTravel;
    readonly int forecastSeed = System.Guid.NewGuid().GetHashCode();

    public static Vector3 Sample(double hours, Season season, int seed)
    {
        int day = (int)System.Math.Floor(hours / 24);
        uint state = unchecked((uint)seed + (uint)day * 0x9E3779B9u + (uint)season * 0x85EBCA6Bu);

        // Clear chance, overcast chance, precipitation chance on cloudy days.
        Vector3 weights = season switch
        {
            Season.Spring => new(.30f,.24f,.48f),
            Season.Summer => new(.64f,.11f,.29f),
            Season.Autumn => new(.20f,.36f,.60f),
            _ => new(.25f,.36f,.54f),
        };
        float skyRoll = NextRoll(ref state);
        bool clear = skyRoll < weights.x;
        bool overcast = skyRoll >= 1 - weights.y;
        float coverRoll = NextRoll(ref state);
        float cover = clear ? Mathf.Lerp(.12f,.38f,coverRoll) :
            overcast ? Mathf.Lerp(.82f,1,coverRoll) : Mathf.Lerp(.56f,.8f,coverRoll);
        float wetRoll = NextRoll(ref state);
        float wetChance = weights.z * (overcast ? 1.35f : .76f);
        float intensityRoll = NextRoll(ref state);
        float falling = !clear && wetRoll < wetChance ?
            Mathf.Lerp(.14f,overcast ? 1 : .7f,intensityRoll) : 0;
        float breeze = Mathf.Clamp01(Mathf.Lerp(.12f,.57f,NextRoll(ref state)) +
            (overcast ? .11f : 0) + .29f * falling);
        return new Vector3(falling, cover, breeze);
    }

    static float NextRoll(ref uint state)
    {
        state = unchecked(state + 0x9E3779B9u);
        uint mixed = state;
        mixed = unchecked((mixed ^ (mixed >> 16)) * 0x85EBCA6Bu);
        mixed = unchecked((mixed ^ (mixed >> 13)) * 0xC2B2AE35u);
        return ((mixed ^ (mixed >> 16)) >> 8) / 16777216f;
    }

    // x is ground mist density, y is extra clarity in distant scenery.
    public static Vector2 SampleVisibility(double hours, Season season, int seed, Vector3 weather)
    {
        int day = (int)System.Math.Floor(hours / 24);
        float hour = (float)(hours - day * 24.0);
        float chance = season switch
        {
            Season.Spring => .09f,
            Season.Summer => .035f,
            Season.Autumn => .135f,
            _ => .07f,
        };
        uint state = VisibilityState(day, season, seed);
        uint yesterday = VisibilityState(day - 1, season, seed);
        float morningRoll = NextRoll(ref state);
        float densityRoll = NextRoll(ref state);
        float clarityRoll = NextRoll(ref state);
        // Space out misty mornings and favour calm or lightly breezy days.
        bool misty = morningRoll < chance && NextRoll(ref yesterday) >= chance &&
            weather.z < .54f && weather.x < .5f;
        if (misty)
        {
            float liftHour = season == Season.Summer ? 9.2f : season == Season.Winter ? 11f : 10.4f;
            float morning = Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.1f,6.4f,hour));
            morning *= 1 - Mathf.SmoothStep(0,1,Mathf.InverseLerp(6.7f,liftHour,hour));
            return new Vector2(Mathf.Lerp(.24f,.72f,densityRoll*densityRoll) * morning, 0);
        }
        bool crisp = weather.x == 0 && weather.y < .62f && clarityRoll < .20f;
        return new Vector2(0, crisp ? Mathf.Lerp(.53f,.88f,densityRoll) : 0);
    }

    static uint VisibilityState(int day, Season season, int seed) =>
        unchecked((uint)seed ^ 0xE7BA91A3u ^ ((uint)day * 0xD1B54A35u) ^ ((uint)season * 0x94D049BBu));

    public void Apply(double hours, Season season, float elapsed)
    {
        float manualCover = Mathf.Clamp01(clouds);
        Amounts = automatic ? Sample(hours, season, forecastSeed) : new Vector3(
            manualCover >= CloudThreshold ? Mathf.Clamp01(precipitation) : 0, manualCover, Mathf.Clamp01(wind));
        Visibility = automaticFog ? SampleVisibility(hours, season, forecastSeed, Amounts) :
            new Vector2(Mathf.Clamp01(fog), 0);
        float rain = season == Season.Winter ? 0 : Amounts.x;
        PuddleAmount = season == Season.Winter ? 0 :
            Mathf.MoveTowards(PuddleAmount, rain, elapsed * (rain > PuddleAmount ? .7f : .26f));
        cloudTravel += elapsed * Mathf.Lerp(.028f, .12f, Amounts.z);
        Shader.SetGlobalVector("_WoodlandWeather", new Vector4(Amounts.x, Amounts.y, Amounts.z, season == Season.Winter ? 1 : 0));
        Shader.SetGlobalFloat("_WeatherCloudTravel", cloudTravel);
        Shader.SetGlobalFloat("_WeatherPuddles", PuddleAmount);
        Shader.SetGlobalVector("_ForestVisibility", new Vector4(Visibility.x, Visibility.y, 0, 0));
    }

    public void Attach(Transform camera)
    {
        eyes = camera;
        var shader = Resources.Load<Shader>("ForestPrecipitation");
        if (!shader) return;
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        windMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        windMaterial.SetFloat("_WindStreak", 1);
        emitter = CreateEmitter("Weather particles", material, new Vector3(23,.25f,23), 5000);
        windEmitter = CreateEmitter("Wind streaks", windMaterial, new Vector3(20,4,20), 128);
        var main = windEmitter.main;
        main.startLifetime = new(.55f,1.3f);
        main.startSize = new(.023f,.046f);
        main.startColor = new Color(.8f,.88f,.83f,.31f);
        var rendering = windEmitter.GetComponent<ParticleSystemRenderer>();
        rendering.renderMode = ParticleSystemRenderMode.Stretch;
        rendering.lengthScale = 7;
        rendering.velocityScale = .07f;
    }

    static ParticleSystem CreateEmitter(string name, Material material, Vector3 bounds, int budget)
    {
        var instance = new GameObject(name) { hideFlags = HideFlags.DontSave };
        instance.SetActive(false);
        var emitter = instance.AddComponent<ParticleSystem>();
        var main = emitter.main;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.maxParticles = budget;
        main.startSpeed = 0;
        main.gravityModifier = 0;
        var shape = emitter.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = bounds;
        var rendering = instance.GetComponent<ParticleSystemRenderer>();
        rendering.sharedMaterial = material;
        rendering.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        rendering.receiveShadows = false;
        var emission = emitter.emission;
        emission.rateOverTime = 0;
        instance.SetActive(true);
        emitter.Play();
        return emitter;
    }

    public void UpdateParticles(Season season)
    {
        if (!emitter || !eyes) return;
        bool winter = season == Season.Winter;
        emitter.transform.position = eyes.position + Vector3.up * 6;
        if (!hasSeason || snow != winter)
        {
            // Clear the previous precipitation type at a season boundary.
            emitter.Clear();
            snow = winter;
            hasSeason = true;
            var main = emitter.main;
            main.startLifetime = snow ? new(4.5f, 7f) : new(.96f, 1.23f);
            main.startSize = snow ? new(.036f, .10f) : new(.018f, .031f);
            main.startColor = snow ? new Color(.92f, .95f, 1, .88f) : new Color(.7f, .82f, .92f, .59f);
            var rendering = emitter.GetComponent<ParticleSystemRenderer>();
            rendering.renderMode = snow ? ParticleSystemRenderMode.Billboard : ParticleSystemRenderMode.Stretch;
            rendering.lengthScale = snow ? 1 : 3;
            rendering.velocityScale = snow ? 0 : .024f;
            rendering.cameraVelocityScale = 0;
        }
        var velocity = emitter.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        float drift = Mathf.Lerp(.18f, snow ? 2.3f : 3.7f, Amounts.z);
        velocity.x = new ParticleSystem.MinMaxCurve(drift * .72f, drift);
        velocity.y = snow ? new(-2.15f, -1.25f) : new(-15, -12);
        velocity.z = new ParticleSystem.MinMaxCurve(drift * .2f, drift * .42f);
        var emission = emitter.emission;
        emission.rateOverTime = Amounts.x * (snow ? 620 : 1850);
        windEmitter.transform.position = eyes.position + Vector3.up * .35f;
        var streaks = windEmitter.velocityOverLifetime;
        streaks.enabled = true;
        streaks.space = ParticleSystemSimulationSpace.World;
        float gustSpeed = Mathf.Lerp(3, 13, Amounts.z);
        streaks.x = new(gustSpeed*.82f,gustSpeed);
        streaks.y = new(-.18f,.36f);
        streaks.z = new(gustSpeed*.25f,gustSpeed*.41f);
        var gustEmission = windEmitter.emission;
        gustEmission.rateOverTime = Mathf.Pow(Amounts.z,1.5f)*57;
    }

    public void Detach()
    {
        if (emitter) Object.Destroy(emitter.gameObject);
        if (windEmitter) Object.Destroy(windEmitter.gameObject);
        if (material) Object.Destroy(material);
        if (windMaterial) Object.Destroy(windMaterial);
        hasSeason = false;
        Shader.SetGlobalVector("_WoodlandWeather", Vector4.zero);
        Shader.SetGlobalFloat("_WeatherCloudTravel", 0);
        Shader.SetGlobalFloat("_WeatherPuddles", 0);
        Shader.SetGlobalVector("_ForestVisibility", Vector4.zero);
    }
}
