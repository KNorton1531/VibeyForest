using UnityEngine;

// Something the player moves to its outline at camp: the backpack, or an item from inside it.
[RequireComponent(typeof(Rigidbody))]
public sealed class CampSupply : MonoBehaviour
{
    public string label;
    [Min(.1f)] public float snapDistance = 1.2f;
    [Tooltip("Height of the object's middle when it rests on the ground.")]
    public float restHeight = .2f;
    [Tooltip("Extra pull when it trails behind the player. 0 for light items, about 1 for the backpack.")]
    [Range(0,2)] public float catchUp;
    // Where it starts, and where it returns if it gets lost.
    public Transform home;
    // The see-through outline at camp, and the real object that replaces it.
    public GameObject ghost;
    public GameObject finished;
    [HideInInspector] public bool placed;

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

    // Show it in the world, ready to be moved.
    public void PutOut()
    {
        placed = false;
        finished.SetActive(false);
        ghost.SetActive(true);
        gameObject.SetActive(true);
        GoHome();
    }

    // Hide it completely while it is still packed in the bag.
    public void PutAway()
    {
        placed = false;
        finished.SetActive(false);
        ghost.SetActive(false);
        gameObject.SetActive(false);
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
