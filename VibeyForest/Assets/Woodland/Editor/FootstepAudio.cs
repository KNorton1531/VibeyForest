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
        float duration=(snow?.29f:.25f)+Uniform()*.025f;
        int length=Mathf.RoundToInt(FootstepRate*duration);
        var samples=new float[length];
        float rumble=0, body=0, brightness=0, variation=0;
        float maxSample=0;
        for(int i=0;i<samples.Length;i++)
        {
            float t=(float)i/FootstepRate;
            float noise=Uniform()*2-1;
            rumble+=.048f*(noise-rumble);
            body+=.155f*(noise-body);
            brightness+=.34f*(noise-brightness);
            variation+=.006f*(Mathf.Abs(noise)-variation);
            // Filtered, non-tonal friction with a gradual weight transfer.
            float brush=(body-rumble)+(brightness-body)*(snow?.57f:.21f);
            float attack=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/(snow?.062f:.044f)));
            float fade=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.083f,duration,t));
            samples[i]=brush*attack*fade*(.74f+.42f*variation);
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
            wav.Write((short)Mathf.RoundToInt(sample/maxSample*14500));
    }
}
