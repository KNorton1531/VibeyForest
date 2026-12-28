using UnityEngine;

// Something that ends up at its outline at camp: the backpack, or an item from inside it.
[RequireComponent(typeof(Rigidbody))]
public sealed class CampSupply : MonoBehaviour
{
    public string label;
    [Min(.1f)] public float snapDistance = 1.2f;
    [Tooltip("Height of the object's middle when it rests on the ground.")]
    public float restHeight = .2f;

    [Header("Work at the outline")]
    [Tooltip("The objective this finishes.")]
    public CampTask task;
    [Tooltip("Seconds to hold left click. 0 finishes as soon as it reaches the outline.")]
    [Min(0)] public float workSeconds;
    public string prompt;
    [Tooltip("Raise the finished object from the ground while working.")]
    public bool risesUp;

    [Header("Scene links")]
    // Where it starts, and where it returns if it gets lost.
    public Transform home;
    // The see-through outline at camp, and the real object that replaces it.
    public GameObject ghost;
    public GameObject finished;
    // Solid part of the finished object. Switched off until the work is done.
    public Collider finishedCollider;

    // Loose at first, then settled at the outline, then placed once the work is done.
    // Only the backpack is ever worn, on the way from the boat to camp.
    [HideInInspector] public bool worn;
    [HideInInspector] public bool settled;
    [HideInInspector] public bool placed;
    [HideInInspector] public float progress;
    Quaternion settledRotation;

    // Ignore height, so it doesn't matter how high the item is being carried.
    public bool IsNearGhost()
    {
        Vector3 gap = transform.position - ghost.transform.position;
        gap.y = 0;
        return gap.magnitude < snapDistance;
    }

    // Where the player looks to work on it. The backpack is put down by looking at its outline.
    public Vector3 WorkPosition
    {
        get
        {
            if (worn)
            {
                return ghost.transform.position;
            }
            else
            {
                return transform.position;
            }
        }
    }

    // Rest at the outline and wait for the player to do the work.
    public void Settle(Vector3 position)
    {
        Settle(position, ghost.transform.rotation);
    }

    public void Settle(Vector3 position, Quaternion rotation)
    {
        var body = GetComponent<Rigidbody>();
        // Unity warns about setting the speed of a body that is already held still.
        body.isKinematic = false;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
        settledRotation = rotation;
        body.position = position;
        body.rotation = settledRotation;
        transform.SetPositionAndRotation(position, settledRotation);
        settled = true;
        progress = 0;
    }

    public void AddProgress(float seconds)
    {
        progress = Mathf.Clamp01(progress + seconds / workSeconds);
        // A little rummaging, in steps to match the scenery motion.
        float beat = Mathf.Floor(Time.time * 10);
        float lean = Mathf.Sin(beat * 2.3f) * 3;
        transform.rotation = settledRotation * Quaternion.Euler(lean * .4f, 0, lean);
        if (risesUp)
        {
            // The rising tent shows the spot now, so the outline would only be clutter.
            ghost.SetActive(false);
            finishedCollider.enabled = false;
            finished.transform.SetPositionAndRotation(ghost.transform.position, ghost.transform.rotation);
            finished.transform.localScale = new Vector3(1, Mathf.Lerp(.25f, 1, progress), 1);
            finished.SetActive(true);
        }
    }

    public void StopShaking()
    {
        if (settled)
        {
            transform.rotation = settledRotation;
        }
    }

    // Out of sight on the player's back until it's put down.
    public void Wear()
    {
        settled = false;
        worn = true;
        progress = 0;
        gameObject.SetActive(false);
    }

    public void Place()
    {
        ClearWork();
        placed = true;
        // The lantern may have been swinging when camp was restarted, so straighten it first.
        finished.transform.SetPositionAndRotation(ghost.transform.position, ghost.transform.rotation);
        finished.SetActive(true);
        ghost.SetActive(false);
        gameObject.SetActive(false);
    }

    // Show it in the world, ready to be moved.
    public void PutOut()
    {
        ClearWork();
        placed = false;
        finished.SetActive(false);
        ghost.SetActive(true);
        gameObject.SetActive(true);
        GoHome();
    }

    // Hide it completely while it is still packed in the bag.
    public void PutAway()
    {
        ClearWork();
        placed = false;
        finished.SetActive(false);
        ghost.SetActive(false);
        gameObject.SetActive(false);
    }

    void ClearWork()
    {
        settled = false;
        worn = false;
        progress = 0;
        GetComponent<Rigidbody>().isKinematic = false;
        finished.transform.localScale = Vector3.one;
        if (finishedCollider)
        {
            finishedCollider.enabled = true;
        }
    }

    public void GoHome()
    {
        Vector3 position = home.position + home.up * (restHeight + .03f);
        var body = GetComponent<Rigidbody>();
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = position;
        body.rotation = home.rotation;
        transform.SetPositionAndRotation(position, home.rotation);
    }
}
