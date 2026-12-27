using UnityEngine;

/// <summary>Seasonal weather amounts and one bounded, player-centred emitter.</summary>
public sealed class ForestWeather
{
    public bool automatic = true;
    public float precipitation = .35f;
    public float clouds = .55f;
    public float wind = .4f;

    public Vector3 Amounts { get; private set; }
    public int LiveParticles => emitter != null ? emitter.particleCount : 0;

    ParticleSystem emitter;
    Material material;
    Transform eyes;
    bool snow;
    bool hasSeason;
    float cloudTravel;

    public static Vector3 Sample(double hours, Season season)
    {
        float phase = (float)(hours % 168) * Mathf.PI / 12;
        float front = .5f + .5f * Mathf.Sin(phase * 2 + 2.4f + (int)season);
        float threshold = season == Season.Summer ? .72f : season == Season.Autumn ? .48f : .59f;
        float precipitation = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(threshold, .98f, front));
        float clouds = Mathf.Clamp01(.18f + .46f * front + .31f * precipitation);
        float wind = Mathf.Clamp01(.14f + .34f * (.5f + .5f * Mathf.Sin(phase * 3 + 1)) + .37f * precipitation);
        return new Vector3(precipitation, clouds, wind);
    }

    public void Apply(double hours, Season season, float elapsed)
    {
        Amounts = automatic ? Sample(hours, season) : new Vector3(
            Mathf.Clamp01(precipitation), Mathf.Clamp01(clouds), Mathf.Clamp01(wind));
        cloudTravel += elapsed * Mathf.Lerp(.028f, .12f, Amounts.z);
        Shader.SetGlobalVector("_WoodlandWeather", new Vector4(Amounts.x, Amounts.y, Amounts.z, season == Season.Winter ? 1 : 0));
        Shader.SetGlobalFloat("_WeatherCloudTravel", cloudTravel);
    }

    public void Attach(Transform camera)
    {
        eyes = camera;
        var shader = Resources.Load<Shader>("ForestPrecipitation");
        if (!shader) return;
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        var instance = new GameObject("Weather particles") { hideFlags = HideFlags.DontSave };
        instance.SetActive(false);
        emitter = instance.AddComponent<ParticleSystem>();
        var main = emitter.main;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.maxParticles = 5000;
        main.startSpeed = 0;
        main.gravityModifier = 0;
        var shape = emitter.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(23, .25f, 23);
        var rendering = instance.GetComponent<ParticleSystemRenderer>();
        rendering.sharedMaterial = material;
        rendering.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        rendering.receiveShadows = false;
        var emission = emitter.emission;
        emission.rateOverTime = 0;
        instance.SetActive(true);
        emitter.Play();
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
    }

    public void Detach()
    {
        if (emitter) Object.Destroy(emitter.gameObject);
        if (material) Object.Destroy(material);
        hasSeason = false;
        Shader.SetGlobalVector("_WoodlandWeather", Vector4.zero);
        Shader.SetGlobalFloat("_WeatherCloudTravel", 0);
    }
}
