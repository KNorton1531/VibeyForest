using UnityEngine;

// One bug flying around in the world. BugSpawner creates it and BugCatcher catches it.
public sealed class Bug : MonoBehaviour
{
    const float GrowSeconds = .6f;
    const float FleeSeconds = 1.5f;
    const float FleeSpeedBonus = 1.5f;

    public BugType Type { get; private set; }
    // In centimetres. Every bug gets its own size.
    public float Size { get; private set; }
    // Made with the F9 test key. These never go in the collection log.
    public bool IsTest { get; private set; }
    // The time it gets bored and flies off.
    public float LeaveTime { get; private set; }

    BugSpawner spawner;
    BugModel model;
    float fullScale;
    float grown;
    bool leaving;

    Vector3 home;
    Vector3 target;
    Vector3 velocity;
    float height;
    float targetEnds;
    float restEnds;
    float fleeEnds;
    float bobOffset;

    // These depend on the flight style.
    float bob;
    float steering;
    float longestRest;
    float flapSpeed;

    public void Begin(BugSpawner owner, BugType type, float size, bool isTest)
    {
        spawner = owner;
        Type = type;
        Size = size;
        IsTest = isTest;
        LeaveTime = Time.time + spawner.staySeconds;
        home = transform.position;
        bobOffset = Random.value * 10;
        // Real bugs are too small to see on a handheld-sized picture, so they are drawn larger.
        fullScale = size / 100 * spawner.drawScale;
        transform.localScale = Vector3.zero;
        SetFlightStyle(type.flight);
        model = new BugModel(type, transform, spawner.material);
        height = transform.position.y;
        PickTarget();
    }

    void SetFlightStyle(BugFlight flight)
    {
        switch (flight)
        {
            case BugFlight.Flutter:
                bob = .16f;
                steering = 5;
                longestRest = 0;
                flapSpeed = 16;
                break;
            case BugFlight.Dart:
                // Quick straight dashes with a hover in between.
                bob = .03f;
                steering = 16;
                longestRest = 1.8f;
                flapSpeed = 45;
                break;
            case BugFlight.Drift:
                bob = .22f;
                steering = 1.2f;
                longestRest = .6f;
                flapSpeed = 20;
                break;
            default:
                // Buzz. Heavy and slow to turn.
                bob = .05f;
                steering = 2.5f;
                longestRest = 0;
                flapSpeed = 40;
                break;
        }
    }

    // Shrink away, then disappear.
    public void Leave()
    {
        leaving = true;
    }

    void Update()
    {
        if (Type == null)
        {
            // Unity recompiled the scripts during Play, which clears everything this bug knew.
            Destroy(gameObject);
            return;
        }
        float seconds = Mathf.Min(Time.deltaTime, .05f);
        Grow(seconds);
        CheckForPlayer();
        Move(seconds);
        model.Flap(15 + Mathf.Sin((Time.time + bobOffset) * flapSpeed) * 45);
    }

    void Grow(float seconds)
    {
        if (leaving)
        {
            grown -= seconds / GrowSeconds;
        }
        else
        {
            grown += seconds / GrowSeconds;
        }
        grown = Mathf.Clamp01(grown);
        transform.localScale = Vector3.one * fullScale * grown;
        if (leaving && grown <= 0)
        {
            Destroy(gameObject);
        }
    }

    void CheckForPlayer()
    {
        Vector3 away = transform.position - spawner.walker.eyes.transform.position;
        away.y = 0;
        if (away.magnitude < Type.shyDistance && Time.time > fleeEnds)
        {
            fleeEnds = Time.time + FleeSeconds;
            restEnds = 0;
            SetTarget(transform.position + away.normalized * 5);
        }
    }

    void Move(float seconds)
    {
        Vector3 gap = target - new Vector3(transform.position.x, height, transform.position.z);
        if (gap.magnitude < .4f || Time.time > targetEnds)
        {
            restEnds = Time.time + Random.Range(longestRest * .3f, longestRest);
            PickTarget();
        }

        Vector3 wanted = Vector3.zero;
        if (Time.time >= restEnds)
        {
            wanted = gap.normalized * Type.speed;
            if (Time.time < fleeEnds)
            {
                wanted *= FleeSpeedBonus;
            }
        }
        velocity = Vector3.MoveTowards(velocity, wanted, steering * seconds);

        // Keep the bobbing separate from the real height, so it never drifts up or down.
        Vector3 position = transform.position + velocity * seconds;
        height += velocity.y * seconds;
        if (spawner.FindGround(position, out float ground))
        {
            height = Mathf.Max(height, ground + .3f);
        }
        position.y = height + Mathf.Sin((Time.time + bobOffset) * 5) * bob;
        transform.position = position;

        Vector3 forward = new(velocity.x, 0, velocity.z);
        if (forward.magnitude > .1f)
        {
            Quaternion facing = Quaternion.LookRotation(forward);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, 540 * seconds);
        }
    }

    // Somewhere near home, so a bug stays in its own patch.
    void PickTarget()
    {
        Vector2 around = Random.insideUnitCircle * spawner.wanderRadius;
        SetTarget(home + new Vector3(around.x, 0, around.y));
    }

    void SetTarget(Vector3 spot)
    {
        // Long enough to arrive, but it gives up if something goes wrong.
        targetEnds = Time.time + 6;
        if (!spawner.FindGround(spot, out float ground))
        {
            // Off the edge of the map, so go home instead.
            spot = home;
            spawner.FindGround(home, out ground);
        }
        spot.y = ground + Random.Range(Type.lowest, Type.highest);
        if (Physics.Linecast(transform.position, spot))
        {
            // A tree or rock is in the way. Hover here and try another way in a moment.
            target = new Vector3(transform.position.x, height, transform.position.z);
            targetEnds = Time.time + .3f;
        }
        else
        {
            target = spot;
        }
    }

    void OnDestroy()
    {
        if (model != null)
        {
            model.Clear();
        }
    }
}
