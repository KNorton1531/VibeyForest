using UnityEngine;

// Something that jumps out of a hole, hangs in the air for a moment and then goes in the inventory.
public sealed class FindPop : MonoBehaviour
{
    const float RiseSeconds = .35f;
    const float HoldSeconds = 1.5f;
    const float ShrinkSeconds = .3f;
    // In metres.
    const float Height = .75f;
    const float Size = .5f;

    Transform eyes;
    Vector3 start;
    float age;

    // Destroys the mesh when it's finished with it.
    public static void Make(Mesh mesh, Material material, Vector3 place, Transform eyes)
    {
        GameObject thing = new("Find");
        thing.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = thing.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        // Keeps the surface markings fixed to it while it moves.
        MaterialPropertyBlock properties = new();
        properties.SetFloat("_PropLocalDetail", 1);
        renderer.SetPropertyBlock(properties);
        FindPop pop = thing.AddComponent<FindPop>();
        pop.start = place;
        pop.eyes = eyes;
        pop.Move();
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age > RiseSeconds + HoldSeconds + ShrinkSeconds)
        {
            Destroy(gameObject);
            return;
        }
        Move();
    }

    void Move()
    {
        float rise = Mathf.SmoothStep(0, 1, age / RiseSeconds);
        float shrink = Mathf.Clamp01((age - RiseSeconds - HoldSeconds) / ShrinkSeconds);
        transform.position = start + Vector3.up * (rise * Height + Mathf.Sin(age * 4) * .02f);
        transform.localScale = Vector3.one * Size * Mathf.Lerp(.3f, 1, rise) * (1 - shrink);
        // Turn towards the player, rocking a little from side to side.
        Vector3 away = transform.position - eyes.position;
        away.y = 0;
        if (away.sqrMagnitude > .01f)
        {
            transform.rotation = Quaternion.LookRotation(away) * Quaternion.Euler(0, Mathf.Sin(age * 3) * 25, 0);
        }
    }

    // Meshes made from code stay in memory until they are destroyed.
    void OnDestroy()
    {
        Destroy(GetComponent<MeshFilter>().sharedMesh);
    }
}
