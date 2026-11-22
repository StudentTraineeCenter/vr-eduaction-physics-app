#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Menu: Tools > SciFi Lab > Vytvořit materiály
// Očekává složku Assets/SciFiLab/Textures s PNG a vytvoří Assets/SciFiLab/Materials.
public static class SciFiMaterialBuilder
{
    const string TexDir = "Assets/SciFiLab/Textures/";
    const string MatDir = "Assets/SciFiLab/Materials/";

    [MenuItem("Tools/SciFi Lab/Vytvořit materiály")]
    static void Build()
    {
        // Shader: URP Lit. Pokud projekt používá Built-in RP, Find vrátí null.
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null)
        {
            Debug.LogError("URP/Lit nenalezen - projekt nejspíš nepoužívá URP. Viz poznámky.");
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/SciFiLab/Materials"))
            AssetDatabase.CreateFolder("Assets/SciFiLab", "Materials");

        ConfigureImporters();

        // Stěna: tiling 1 = 1 dlaždice (4x4 panely) na UV 0-1; uprav podle velikosti modelu
        var wall = NewMat("SciFi_Wall", lit);
        SetTex(wall, "_BaseMap", "SciFi_Panel_Albedo.png");
        SetTex(wall, "_BumpMap", "SciFi_Panel_Normal.png");
        SetTex(wall, "_MetallicGlossMap", "SciFi_Panel_MetalSmooth.png");
        SetTex(wall, "_EmissionMap", "SciFi_Panel_Emission.png");
        wall.EnableKeyword("_NORMALMAP");
        wall.EnableKeyword("_METALLICSPECGLOSSMAP");
        wall.EnableKeyword("_EMISSION");
        wall.SetFloat("_BumpScale", 1f);
        wall.SetColor("_EmissionColor", Color.white * 1.5f); // HDR intenzita
        wall.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
        Save(wall);

        // Podlaha: tmavší albedo, bez emise
        var floor = NewMat("SciFi_Floor", lit);
        SetTex(floor, "_BaseMap", "SciFi_Floor_Albedo.png");
        SetTex(floor, "_BumpMap", "SciFi_Panel_Normal.png");
        SetTex(floor, "_MetallicGlossMap", "SciFi_Panel_MetalSmooth.png");
        floor.EnableKeyword("_NORMALMAP");
        floor.EnableKeyword("_METALLICSPECGLOSSMAP");
        Save(floor);

        // Světelné pruhy / panely: plná emise, RGB(0, 200, 255)
        var strip = NewMat("SciFi_EmissiveStrip", lit);
        strip.SetColor("_BaseColor", new Color32(20, 30, 35, 255));
        strip.EnableKeyword("_EMISSION");
        strip.SetColor("_EmissionColor", new Color(0f, 200f / 255f, 1f) * 2.5f);
        strip.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
        Save(strip);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("SciFi materiály vytvořeny v " + MatDir);
    }

    static Material NewMat(string name, Shader s) => new Material(s) { name = name };

    static void SetTex(Material m, string prop, string file) =>
        m.SetTexture(prop, AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + file));

    static void Save(Material m) =>
        AssetDatabase.CreateAsset(m, MatDir + m.name + ".mat");

    static void ConfigureImporters()
    {
        // Normal map musí mít správný typ, ostatní (metal/smooth, emise) lineárně, ne sRGB
        Config("SciFi_Panel_Normal.png", TextureImporterType.NormalMap, true);
        Config("SciFi_Panel_MetalSmooth.png", TextureImporterType.Default, false);
        Config("SciFi_Panel_Albedo.png", TextureImporterType.Default, true);
        Config("SciFi_Floor_Albedo.png", TextureImporterType.Default, true);
        Config("SciFi_Panel_Emission.png", TextureImporterType.Default, true);
    }

    static void Config(string file, TextureImporterType type, bool srgb)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(TexDir + file);
        if (imp == null) { Debug.LogWarning("Chybí textura: " + file); return; }
        imp.textureType = type;
        if (type != TextureImporterType.NormalMap) imp.sRGBTexture = srgb;
        imp.wrapMode = TextureWrapMode.Repeat;
        imp.filterMode = FilterMode.Trilinear;
        imp.anisoLevel = 4;
        imp.maxTextureSize = 1024;
        imp.SaveAndReimport();
    }
}
#endif
