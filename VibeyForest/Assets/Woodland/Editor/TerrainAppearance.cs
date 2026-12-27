using System.IO;
using UnityEditor;
using UnityEngine;

static partial class Woodland
{
    const string TerrainMaskPath = Gen + "Terrain Blend.png";

    [MenuItem("Forest/Bake Terrain Appearance")]
    public static void BakeTerrainAppearance()
    {
        var forestMaterial = AssetDatabase.LoadAssetAtPath<Material>(Gen + "Forest.mat");
        if (!forestMaterial)
            throw new System.InvalidOperationException("Assemble Woodland before baking terrain appearance.");

        Trace();
        // Keep the bounds in sync with Canopy.shader and Landscape.Land.
        const int width = 768, height = 614;
        var pixels = new Color32[width * height];
        for (int row = 0; row < height; row++)
        for (int column = 0; column < width; column++)
        {
            float x = -75f + (column + .5f) * 150f / width;
            float z = -57.5f + (row + .5f) * 120f / height;
            float broad = Mathf.PerlinNoise(47 + x * .18f, 80 + z * .18f);
            float fringe = Mathf.PerlinNoise(15 + x * 1.4f, 22 + z * 1.4f) - .5f;
            float trailEdge = .86f + .44f * broad + .46f * fringe - Trail(x, z);
            float campEdge = 4.1f + broad + .54f * fringe - new Vector2(x, z).magnitude;
            float dirt = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.56f, .24f, Mathf.Max(trailEdge, campEdge)));
            float shore = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.8f, .75f, z - Shore(x) + 2 + fringe * .6f));
            pixels[row * width + column] = new Color(dirt, shore, broad, 1);
        }

        var image = new Texture2D(width, height, TextureFormat.RGB24, false, true);
        try
        {
            image.SetPixels32(pixels);
            image.Apply();
            File.WriteAllBytes(TerrainMaskPath, image.EncodeToPNG());
        }
        finally
        {
            Object.DestroyImmediate(image);
        }
        AssetDatabase.ImportAsset(TerrainMaskPath, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(TerrainMaskPath);
        if (importer.sRGBTexture || !importer.mipmapEnabled || importer.npotScale != TextureImporterNPOTScale.None ||
            importer.wrapMode != TextureWrapMode.Clamp || importer.filterMode != FilterMode.Trilinear ||
            importer.textureCompression != TextureImporterCompression.Uncompressed)
        {
            importer.sRGBTexture = false;
            importer.mipmapEnabled = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Trilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var mask = AssetDatabase.LoadMainAssetAtPath(TerrainMaskPath) as Texture2D;
        if (!mask)
            throw new System.InvalidOperationException("Unity did not load the baked terrain blend texture.");
        forestMaterial.SetTexture("_TerrainBlend", mask);
        forestMaterial.SetFloat("_HasTerrainBlend", 1);
        EditorUtility.SetDirty(forestMaterial);
        AssetDatabase.SaveAssets();
    }
}
