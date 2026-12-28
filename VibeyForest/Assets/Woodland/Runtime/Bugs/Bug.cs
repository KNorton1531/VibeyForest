using UnityEngine;

// One bug flying, crawling or resting in the world. BugSpawner creates it and BugCatcher catches it.
public sealed class Bug : MonoBehaviour
{
    const float GrowSeconds = .6f;
    const float FleeSeconds = 1.5f;
    const float FleeSpeedBonus = 1.5f;
    // Crawling bugs are tiny and low down, so real sizes would only be a few pixels tall.
    // Every one is drawn at least this long, in metres, plus a bit more for each centimetre of real size.
    const float CrawlShortest = .17f;
    const float CrawlPerCentimetre = .045f;
    const float CrawlStaySeconds = 40;
    // The same idea for bugs on trees. Moths are already big, so real size counts for less.
    const float RestShortest = .19f;
    const float RestPerCentimetre = .017f;
    // Tree trunks are a little thinner than their colliders. This far out from the bark is always clear of them.
    public const float TrunkSpace = .12f;
    // Crawling bugs turn back before the ground gets this close to the lake surface.
    const float LowestCrawl = .2f;

    public BugType Type { get; private set; }
    // In centimetres. Every bug gets its own size.
    public float Size { get; private set; }
    // Made with the F9 test key. These never go in the collection log.
    public bool IsTest { get; private set; }
    // The time it gets bored and leaves.
    public float LeaveTime { get; private set; }

    // Where the player has to be able to see to catch it.
    public Vector3 CatchPoint
    {
        get
        {
            if (Type.home == BugHome.OnTrees)
            {
                return transform.position + transform.up * TrunkSpace;
            }
            else
            {
                // Aim a little high, so the ground can't hide a crawling bug.
                return transform.position + Vector3.up * .05f;
            }
        }
    }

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

    // Only for bugs from under stones. The way it is heading, flat along the ground.
    bool crawls;
    Vector3 heading;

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
        model = new BugModel(type, transform, spawner.material);
        crawls = type.home == BugHome.UnderStones;
        if (crawls)
        {
            fullScale = CrawlShortest + size * CrawlPerCentimetre;
            LeaveTime = Time.time + CrawlStaySeconds;
            longestRest = 1.6f;
            CrawlAway(transform.forward);
        }
        else if (type.home == BugHome.OnTrees)
        {
            fullScale = RestShortest + size * RestPerCentimetre;
        }
        else
        {
            SetFlightStyle(type.flight);
            height = transform.position.y;
            PickTarget();
        }
    }

    // Sit flat against the bark, facing up the trunk.
    public void RestOn(TreePerch perch)
    {
        Vector3 upTheTrunk = Vector3.ProjectOnPlane(Vector3.up, perch.outward);
        transform.position = perch.spot + perch.outward * model.StandHeight * fullScale;
        transform.rotation = Quaternion.LookRotation(upTheTrunk, perch.outward);
    }

    // Head off in this direction straight away, to get clear of the stone.
    public void CrawlAway(Vector3 direction)
    {
        direction.y = 0;
        if (direction.magnitude < .01f)
        {
            direction = Vector3.forward;
        }
        heading = direction.normalized;
        restEnds = 0;
        targetEnds = Time.time + 1.2f / Type.speed;
        FollowGround(transform.position);
        transform.rotation = Quaternion.LookRotation(heading);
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
        if (crawls)
        {
            Crawl(seconds);
            return;
        }
        if (Type.home == BugHome.OnTrees)
        {
            return;
        }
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

    // Wander along the ground, with a rest now and then.
    void Crawl(float seconds)
    {
        if (Time.time < restEnds)
        {
            model.Walk(0);
            return;
        }
        if (Time.time > targetEnds)
        {
            // Rest, then carry on in roughly the same direction.
            restEnds = Time.time + Random.Range(longestRest * .3f, longestRest);
            targetEnds = restEnds + Random.Range(2f, 5f);
            heading = Quaternion.Euler(0, Random.Range(-60f, 60f), 0) * heading;
            return;
        }
        Vector3 before = transform.position;
        Vector3 next = before + heading * Type.speed * seconds;
        if (IsBlocked(before) || !FollowGround(next))
        {
            // A tree, a big rock or the lake. Turn around and try another way.
            heading = Quaternion.Euler(0, Random.Range(120f, 240f), 0) * heading;
            return;
        }
        // Lean with the slope.
        Vector3 forward = transform.position - before;
        if (forward.magnitude > .0001f)
        {
            Quaternion facing = Quaternion.LookRotation(forward);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, 240 * seconds);
        }
        model.Walk(Mathf.Sin((Time.time + bobOffset) * 22) * 14);
    }

    bool IsBlocked(Vector3 position)
    {
        Vector3 start = position + Vector3.up * .1f;
        if (!Physics.Raycast(start, heading, out RaycastHit hit, .35f))
        {
            return false;
        }
        // It can climb the ground and squeeze past loose stones.
        return hit.collider != spawner.ground && hit.rigidbody == null;
    }

    // Stand on the ground at this spot. False if it's off the map or too close to the water.
    bool FollowGround(Vector3 position)
    {
        if (!spawner.FindGround(position, out float ground) || ground < LowestCrawl)
        {
            return false;
        }
        position.y = ground + model.StandHeight * fullScale;
        transform.position = position;
        return true;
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
