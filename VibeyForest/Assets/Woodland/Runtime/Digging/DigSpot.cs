using UnityEngine;

// One glowing crack that can be dug up. DigSpots looks after all of them, and hides the ones that aren't used today.
public sealed class DigSpot : MonoBehaviour
{
    public const int DigsNeeded = 3;
    // Each dig lets out this much more light.
    const float ExtraGlow = .3f;
    // How much the glow changes in a second.
    const float GlowSpeed = 2.5f;
    const float CloseSeconds = .8f;

    // Holds everything below, and shrinks when the crack closes.
    public Transform crack;
    public MeshRenderer walls;
    public MeshRenderer sparks;

    int digs;
    float glow;
    float openAmount;
    MaterialPropertyBlock properties;

    public int Digs => digs;
    public bool HasFind => gameObject.activeSelf && digs < DigsNeeded;
    // Where the player aims, and where the find comes from.
    public Vector3 Middle => transform.position + Vector3.up * .06f;

    // A fresh crack with something in it.
    public void Refill()
    {
        digs = 0;
        glow = 1;
        openAmount = 1;
        ShowCrack();
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Dig()
    {
        digs++;
    }

    void Update()
    {
        float target = 1 + digs * ExtraGlow;
        if (digs == DigsNeeded)
        {
            // The light dies and the ground closes up again.
            target = 0;
            openAmount = Mathf.MoveTowards(openAmount, 0, Time.deltaTime / CloseSeconds);
        }
        glow = Mathf.MoveTowards(glow, target, Time.deltaTime * GlowSpeed);
        ShowCrack();
        if (openAmount == 0)
        {
            // Nothing is left behind.
            Hide();
        }
    }

    void ShowCrack()
    {
        if (properties == null)
        {
            properties = new MaterialPropertyBlock();
        }
        properties.SetFloat("_Glow", glow);
        walls.SetPropertyBlock(properties);
        sparks.SetPropertyBlock(properties);
        // It keeps its depth and only gets narrower.
        crack.localScale = new Vector3(openAmount, 1, openAmount);
    }
}
