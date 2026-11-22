#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Menu: Tools > SciFi Lab > Vytvořit materiál Pipes
// Očekává textury v Assets/SciFiPipes/Textures, vytvoří Assets/SciFiPipes/Materials/SciFi_Pipes.mat (URP Lit).
public static class SciFiPipesMaterialBuilder
{
    const string TexDir = "Assets/SciFiPipes/Textures/";
    const string MatDir = "Assets/SciFiPipes/Materials";

    [MenuItem("Tools/SciFi Lab/Vytvořit materiál Pipes")]
    static void Build()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) { Debug.LogError("URP/Lit nenalezen - projekt nepoužívá URP."); return; }

        // Import: barva = sRGB zapnuté, vše ostatní (data) = vypnuté
        Config("SciFi_Pipes_Albedo.png",         TextureImporterType.Default,   true);
        Config("SciFi_Pipes_Normal.png",         TextureImporterType.NormalMap, true);
        Config("SciFi_Pipes_MetallicSmooth.png", TextureImporterType.Default,   false);
        Config("SciFi_Pipes_AO.png",             TextureImporterType.Default,   false);
        Config("SciFi_Pipes_Height.png",         TextureImporterType.Default,   false);

        if (!AssetDatabase.IsValidFolder(MatDir))
            AssetDatabase.CreateFolder("Assets/SciFiPipes", "Materials");

        var m = new Material(lit) { name = "SciFi_Pipes" };
        m.SetTexture("_BaseMap",          Load("SciFi_Pipes_Albedo.png"));
        m.SetTexture("_BumpMap",          Load("SciFi_Pipes_Normal.png"));
        m.SetTexture("_MetallicGlossMap", Load("SciFi_Pipes_MetallicSmooth.png")); // R = metallic, A = smoothness
        m.SetTexture("_OcclusionMap",     Load("SciFi_Pipes_AO.png"));
        m.SetTexture("_ParallaxMap",      Load("SciFi_Pipes_Height.png"));

        m.EnableKeyword("_NORMALMAP");
        m.EnableKeyword("_METALLICSPECGLOSSMAP");
        m.EnableKeyword("_OCCLUSIONMAP");
        m.EnableKeyword("_PARALLAXMAP");

        m.SetFloat("_Smoothness", 1f);        // násobič alfa kanálu mapy (mapa už smoothness obsahuje)
        m.SetFloat("_OcclusionStrength", 1f);
        m.SetFloat("_BumpScale", 1f);
        m.SetFloat("_Parallax", 0.02f);       // 0.005-0.08; vyšší hodnoty plazí obraz

        AssetDatabase.CreateAsset(m, MatDir + "/SciFi_Pipes.mat");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Materiál SciFi_Pipes vytvořen v " + MatDir);
    }

    static Texture2D Load(string file) => AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + file);

    static void Config(string file, TextureImporterType type, bool srgb)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(TexDir + file);
        if (imp == null) { Debug.LogWarning("Chybí textura: " + file); return; }
        imp.textureType = type;
        if (type != TextureImporterType.NormalMap) imp.sRGBTexture = srgb;
        if (file.Contains("MetallicSmooth"))
        {
            imp.alphaSource = TextureImporterAlphaSource.FromInput; // smoothness je v alfa kanálu
            imp.alphaIsTransparency = false;
        }
        imp.wrapMode = TextureWrapMode.Repeat;
        imp.filterMode = FilterMode.Trilinear;
        imp.anisoLevel = 4;
        imp.maxTextureSize = 1024;
        imp.SaveAndReimport();
    }
}
#endif
