// Nástroj editoru (Tools > SciFi Lab > Vytvořit materiál Pipes): vytvoří URP materiál potrubí.
// Do aplikace se nesestavuje.
// Pozor: cesty míří na Assets/SciFiPipes, ale textury jsou v Assets/textures/Pipes/SciFiPipes.

#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class SciFiPipesMaterialBuilder
{
    // Vstupní a výstupní složka.
    const string TexDir = "Assets/SciFiPipes/Textures/";
    const string MatDir = "Assets/SciFiPipes/Materials";

    // Nastaví import textur a sestaví materiál.
    [MenuItem("Tools/SciFi Lab/Vytvořit materiál Pipes")]
    static void Build()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) { Debug.LogError("URP/Lit nenalezen - projekt nepoužívá URP."); return; }

        // Barevná textura používá sRGB, datové mapy ne.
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

        // V mapě je kovovost v kanálu R a hladkost v alfa kanálu.
        m.SetTexture("_MetallicGlossMap", Load("SciFi_Pipes_MetallicSmooth.png"));
        m.SetTexture("_OcclusionMap",     Load("SciFi_Pipes_AO.png"));
        m.SetTexture("_ParallaxMap",      Load("SciFi_Pipes_Height.png"));

        m.EnableKeyword("_NORMALMAP");
        m.EnableKeyword("_METALLICSPECGLOSSMAP");
        m.EnableKeyword("_OCCLUSIONMAP");
        m.EnableKeyword("_PARALLAXMAP");

        // Násobič hladkosti z mapy.
        m.SetFloat("_Smoothness", 1f);
        m.SetFloat("_OcclusionStrength", 1f);
        m.SetFloat("_BumpScale", 1f);

        // Síla hloubkového efektu (0,005–0,08); vyšší hodnoty obraz deformují.
        m.SetFloat("_Parallax", 0.02f);

        AssetDatabase.CreateAsset(m, MatDir + "/SciFi_Pipes.mat");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Materiál SciFi_Pipes vytvořen v " + MatDir);
    }

    // Načte texturu ze vstupní složky.
    static Texture2D Load(string file) => AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + file);

    // Nastaví import jedné textury.
    static void Config(string file, TextureImporterType type, bool srgb)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(TexDir + file);
        if (imp == null) { Debug.LogWarning("Chybí textura: " + file); return; }
        imp.textureType = type;
        if (type != TextureImporterType.NormalMap) imp.sRGBTexture = srgb;
        if (file.Contains("MetallicSmooth"))
        {
            imp.alphaSource = TextureImporterAlphaSource.FromInput;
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
