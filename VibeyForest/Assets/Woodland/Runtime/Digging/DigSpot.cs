using UnityEngine;

// One glowing crack that can be dug up. DigSpots looks after all of them, and hides the ones that aren't used today.
public sealed class DigSpot : MonoBehaviour
{
    public const int DigsNeeded = 3;
    // How big the hole gets with each dig. It closes again after the last one.
    const float FirstHole = .55f;
    const float SecondHole = .8f;
    const float LastHole = 1;
    const float OpenSeconds = 1.2f;
    // How much of the hole opens or closes in a second.
    const float HoleSpeed = 4;

    public MeshRenderer crack;
    public Transform hole;

    int digs;
    float holeSize;
    float closesAt;

    public int Digs => digs;
    public bool HasFind => gameObject.activeSelf && digs < DigsNeeded;
    // Where the player aims, and where the find comes from.
    public Vector3 Middle => transform.position + Vector3.up * .06f;

    // A fresh crack with something in it.
    public void Refill()
    {
        digs = 0;
        holeSize = 0;
        ShowHole();
        crack.enabled = true;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Dig()
    {
        digs++;
        if (digs == DigsNeeded)
        {
            // The glow goes out with the find.
            crack.enabled = false;
            closesAt = Time.time + OpenSeconds;
        }
    }

    void Update()
    {
        float target = TargetSize();
        holeSize = Mathf.MoveTowards(holeSize, target, Time.deltaTime * HoleSpeed);
        ShowHole();
        if (digs == DigsNeeded && target == 0 && holeSize == 0)
        {
            // Closed up, and nothing is left behind.
            Hide();
        }
    }

    void ShowHole()
    {
        // Only grows sideways, so it always stays just above the crack.
        hole.localScale = new Vector3(holeSize, 1, holeSize);
    }

    float TargetSize()
    {
        if (digs == 0)
        {
            return 0;
        }
        else if (digs == 1)
        {
            return FirstHole;
        }
        else if (digs == 2)
        {
            return SecondHole;
        }
        else if (Time.time < closesAt)
        {
            return LastHole;
        }
        else
        {
            return 0;
        }
    }
}
