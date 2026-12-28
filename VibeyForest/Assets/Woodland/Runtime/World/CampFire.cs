using UnityEngine;

// Lights the ground around the fire through Canopy.shader and makes the flames jump.
public sealed class CampFire : MonoBehaviour
{
    static readonly int FireId = Shader.PropertyToID("_ForestFire");

    public Transform flames;
    [Range(0, 2)] public float brightness = 1;
    [Range(0, .5f)] public float flicker = .16f;
    public CampUpgrades upgrades;
    [Tooltip("How much bigger the fire gets with the campfire upgrade.")]
    [Min(1)] public float upgradedSize = 1.4f;

    void LateUpdate()
    {
        float size = 1;
        if (upgrades.Has(UpgradeBook.BigFire))
        {
            size = upgradedSize;
        }
        transform.localScale = Vector3.one * size;

        // Ten steps a second matches the scenery motion.
        float beat = Mathf.Floor(Time.time * 10) * .1f;
        float jump = Mathf.Sin(beat * 9) * .6f + Mathf.Sin(beat * 23) * .4f;
        flames.localScale = new Vector3(1 - jump * flicker * .4f, 1 + jump * flicker, 1 - jump * flicker * .4f);

        Vector4 light = transform.position + Vector3.up * .45f * size;
        light.w = brightness * size * (1 + jump * .07f);
        Shader.SetGlobalVector(FireId, light);
    }

    void OnDisable()
    {
        Shader.SetGlobalVector(FireId, Vector4.zero);
    }
}
