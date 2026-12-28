using UnityEngine;

// One stone the player can lift to look underneath. StoneField looks after all of them.
[RequireComponent(typeof(Rigidbody))]
public sealed class LooseStone : MonoBehaviour
{
    [Tooltip("How far it has to move from its spot before you can see underneath, in metres.")]
    [Min(.1f)] public float clearDistance = .5f;

    // Each stone is only checked once a day.
    [HideInInspector] public bool looked;
    [HideInInspector] public bool needsReset;
    // True once the player has seen the result for this pick-up.
    [HideInInspector] public bool told;

    Rigidbody body;
    Vector3 startPosition;
    Quaternion startRotation;

    public Rigidbody Body => body;
    public Vector3 StartPosition => startPosition;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;
        // Keeps the surface markings fixed to the stone while it moves.
        MaterialPropertyBlock properties = new();
        properties.SetFloat("_PropLocalDetail", 1);
        GetComponent<MeshRenderer>().SetPropertyBlock(properties);
    }

    // Stones sit still in the ground until they are grabbed, so nothing else can knock them loose.
    public void Loosen()
    {
        if (body.isKinematic)
        {
            body.isKinematic = false;
            // Ease out of the ground instead of popping up.
            body.maxDepenetrationVelocity = 1;
            body.WakeUp();
        }
    }

    public bool IsClear()
    {
        return Vector3.Distance(transform.position, startPosition) > clearDistance;
    }

    public void PutBack()
    {
        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
        }
        body.position = startPosition;
        body.rotation = startRotation;
        transform.SetPositionAndRotation(startPosition, startRotation);
        looked = false;
        needsReset = false;
    }
}
