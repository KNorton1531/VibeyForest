using UnityEngine;

// One place that can be dug up. DigSpots looks after all of them, and hides the ones that aren't used today.
public sealed class DigSpot : MonoBehaviour
{
    public const int DigsNeeded = 3;

    public MeshFilter shape;

    // How many times it has been dug today.
    [HideInInspector] public int digs;

    public bool HasFind => gameObject.activeSelf && digs < DigsNeeded;
    // Where the player aims, and where the find comes from.
    public Vector3 Middle => transform.position + Vector3.up * .06f;

    public void Show(Mesh look)
    {
        shape.sharedMesh = look;
        // Keeps the surface markings the same on every spot.
        MaterialPropertyBlock properties = new();
        properties.SetFloat("_PropLocalDetail", 1);
        shape.GetComponent<MeshRenderer>().SetPropertyBlock(properties);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        digs = 0;
        gameObject.SetActive(false);
    }
}
