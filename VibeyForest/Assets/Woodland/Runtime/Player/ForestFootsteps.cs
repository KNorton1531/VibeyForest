using UnityEngine;

sealed class ForestFootsteps
{
    readonly AudioSource source;
    readonly AudioClip[] dirt;
    readonly AudioClip[] snow;
    readonly ForestTime clock;
    float distance;
    int lastDirt = -1, lastSnow = -1;

    public ForestFootsteps(ForestWalker walker)
    {
        clock=walker.GetComponentInParent<ForestTime>();
        dirt=Resources.LoadAll<AudioClip>("Footsteps/Dirt");
        snow=Resources.LoadAll<AudioClip>("Footsteps/Snow");
        source=walker.gameObject.AddComponent<AudioSource>();
        source.playOnAwake=false;
        source.spatialBlend=0;
    }

    internal AudioClip LastClip { get; private set; }

    public void Advance(float movement, bool running, bool grounded, bool landed)
    {
        if (!grounded)
        {
            distance=0;
            return;
        }
        if (landed)
        {
            Play(.13f);
            distance=0;
            return;
        }
        if (movement<.001f) return;
        distance+=movement;
        float stride=running?1.80f:1.42f;
        if (distance<stride) return;
        distance-=stride;
        Play(running?.12f:.095f);
    }

    void Play(float gain)
    {
        bool winter=clock && clock.Current==Season.Winter;
        var clips=winter?snow:dirt;
        if(clips.Length==0) return;
        int last=winter?lastSnow:lastDirt;
        int index=Random.Range(0,clips.Length);
        if(index==last && clips.Length>1) index=(index+1)%clips.Length;
        if(winter) lastSnow=index;
        else lastDirt=index;
        source.pitch=Random.Range(.93f,1.055f);
        LastClip=clips[index];
        source.PlayOneShot(LastClip,gain);
    }
}
