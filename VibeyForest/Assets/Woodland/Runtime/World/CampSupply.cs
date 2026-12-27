using UnityEngine;

// One item the player carries from the boat to camp.
[RequireComponent(typeof(Rigidbody))]
public sealed class CampSupply : MonoBehaviour
{
    public string label;
    [Min(.1f)] public float snapDistance = 1.2f;
    // The see-through outline at camp, and the real object that replaces it.
    public GameObject ghost;
    public GameObject finished;
    [HideInInspector] public bool placed;

    Rigidbody body;
    Vector3 startPosition;
    Quaternion startRotation;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    // Ignore height, so it doesn't matter how high the item is being carried.
    public bool IsNearGhost()
    {
        Vector3 gap = transform.position - ghost.transform.position;
        gap.y = 0;
        return gap.magnitude < snapDistance;
    }

    public void Place()
    {
        placed = true;
        // The lantern may have been swinging when camp was restarted, so straighten it first.
        finished.transform.SetPositionAndRotation(ghost.transform.position, ghost.transform.rotation);
        finished.SetActive(true);
        ghost.SetActive(false);
        gameObject.SetActive(false);
    }

    public void Restore()
    {
        placed = false;
        finished.SetActive(false);
        ghost.SetActive(true);
        gameObject.SetActive(true);
        ReturnToBoat();
    }

    public void ReturnToBoat()
    {
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = startPosition;
        body.rotation = startRotation;
        transform.SetPositionAndRotation(startPosition, startRotation);
    }
}
