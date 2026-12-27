using System.IO;
using UnityEditor;
using UnityEngine;

static partial class Woodland
{
    const int FootstepRate=24000;
    const string FootstepFolder="Assets/Woodland/Art/Resources/Footsteps/";

    [MenuItem("Forest/Bake Footstep Audio")]
    public static void BakeFootstepAudio()
    {
        foreach(var surface in new[]{"Dirt","Snow"})
        {
            string folder=FootstepFolder+surface;
            Directory.CreateDirectory(folder);
            for(int take=1;take<=5;take++)
                WriteFootstep($"{folder}/{surface} Step {take}.wav",surface=="Snow",take);
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    static void WriteFootstep(string path,bool snow,int take)
    {
        var random=new System.Random((snow?990:304)+37*take);
        float Uniform() => (float)random.NextDouble();
        int length=Mathf.RoundToInt(FootstepRate*(snow?.23f:.19f));
        var samples=new float[length];
        float low=0, mid=0, amplitude=0;
        float nextGrain=.007f;
        float maxSample=0;
        for(int i=0;i<samples.Length;i++)
        {
            float t=(float)i/FootstepRate;
            float noise=Uniform()*2-1;
            low+=.043f*(noise-low);
            mid+=.30f*(noise-mid);
            if(t>=nextGrain)
            {
                amplitude=.28f+Uniform()*.74f;
                nextGrain+=(snow?.0018f:.0038f)+Uniform()*(snow?.0044f:.0091f);
            }
            amplitude*=snow?.986f:.978f;
            float attack=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/.012f));
            float roll=Mathf.Exp(-t*(snow?18:26));
            float heel=low*Mathf.Exp(-t*47)*.94f+
                Mathf.Sin(t*(snow?72:85)*2*Mathf.PI)*Mathf.Exp(-t*67)*.19f;
            float grains=(snow?(noise-mid)*.20f+(mid-low)*.92f:(mid-low)*.65f+(noise-mid)*.10f)
                * amplitude;
            float toe=(mid-low)*Mathf.Exp(-Mathf.Abs(t-(snow?.086f:.052f))*(snow?48:67))*.22f;
            float tail=Mathf.SmoothStep(0,1,Mathf.Clamp01((samples.Length-i)/(FootstepRate*.024f)));
            samples[i]=(heel+roll*grains+toe)*attack*tail;
            maxSample=Mathf.Max(maxSample,Mathf.Abs(samples[i]));
        }

        using var wav=new BinaryWriter(File.Create(path));
        void Tag(string text) => wav.Write(System.Text.Encoding.ASCII.GetBytes(text));
        int bytes=length*2;
        Tag("RIFF"); wav.Write(36+bytes); Tag("WAVE");
        Tag("fmt "); wav.Write(16); wav.Write((short)1); wav.Write((short)1);
        wav.Write(FootstepRate); wav.Write(FootstepRate*2); wav.Write((short)2); wav.Write((short)16);
        Tag("data"); wav.Write(bytes);
        foreach(float sample in samples)
            wav.Write((short)Mathf.RoundToInt(sample/maxSample*20000));
    }
}
