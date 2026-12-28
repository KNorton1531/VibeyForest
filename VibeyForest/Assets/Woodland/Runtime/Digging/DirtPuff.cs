using UnityEngine;

// A few lumps of dirt that fly up when the shovel hits the ground.
public sealed class DirtPuff : MonoBehaviour
{
    const int Lumps = 8;
    const float Seconds = .6f;

    readonly Transform[] lumps = new Transform[Lumps];
    readonly Vector3[] speeds = new Vector3[Lumps];
    float age;

    public static void Make(Mesh clod, Material material, Vector3 place)
    {
        GameObject holder = new("Dirt puff");
        holder.transform.position = place;
        DirtPuff puff = holder.AddComponent<DirtPuff>();
        for (int i = 0; i < Lumps; i++)
        {
            GameObject lump = new("Lump");
            lump.transform.SetParent(holder.transform, false);
            lump.transform.localScale = Vector3.one * Random.Range(.5f, 1.2f);
            lump.transform.localRotation = Random.rotation;
            lump.AddComponent<MeshFilter>().sharedMesh = clod;
            lump.AddComponent<MeshRenderer>().sharedMaterial = material;
            float angle = i * Mathf.PI * 2 / Lumps;
            Vector3 outward = new(Mathf.Sin(angle), 0, Mathf.Cos(angle));
            puff.lumps[i] = lump.transform;
            puff.speeds[i] = outward * Random.Range(.5f, 1.1f) + Vector3.up * Random.Range(1.4f, 2.4f);
        }
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age > Seconds)
        {
            Destroy(gameObject);
            return;
        }
        for (int i = 0; i < Lumps; i++)
        {
            speeds[i] += Physics.gravity * Time.deltaTime;
            lumps[i].position += speeds[i] * Time.deltaTime;
        }
    }
}
